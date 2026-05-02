using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace JsonViewerApp;

public partial class Form1 : Form
{
    private const string PlaceholderNodeText = "...";
    private static readonly Color DirectoryItemColor = Color.FromArgb(25, 85, 180);
    private static readonly Color FileItemColor = Color.FromArgb(40, 40, 40);
    private static readonly Regex JsonKeyRegex = new("\"(?:[^\"\\\\]|\\\\.)*\"(?=\\s*:)", RegexOptions.Compiled);
    private static readonly Regex JsonStringValueRegex = new("(?<=:\\s*)\"(?:[^\"\\\\]|\\\\.)*\"", RegexOptions.Compiled);
    private static readonly Regex JsonNumberRegex = new("(?<=:\\s*)-?\\d+(?:\\.\\d+)?(?:[eE][+-]?\\d+)?", RegexOptions.Compiled);
    private static readonly Regex JsonLiteralRegex = new("(?<=:\\s*)(true|false|null)(?=\\s*[,}\\]])", RegexOptions.Compiled);
    private static readonly Regex JsonCommentRegex = new("^\\s*//.*$", RegexOptions.Compiled | RegexOptions.Multiline);

    private static readonly string SettingsDirectoryPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "JsonViewerApp");
    private static readonly string SettingsFilePath = Path.Combine(SettingsDirectoryPath, "settings.json");
    private bool suppressPersistLastFolder;

    private enum JsonNodeColorKind
    {
        Object,
        Array,
        String,
        Number,
        Boolean,
        Null,
        Other
    }

    public Form1()
    {
        InitializeComponent();
        jsonNodeTree.DrawMode = TreeViewDrawMode.OwnerDrawText;
        jsonNodeTree.HideSelection = false;
        jsonNodeTree.DrawNode += jsonNodeTree_DrawNode;
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        suppressPersistLastFolder = true;

        try
        {
            LoadDriveRoots();

            string? lastFolderPath = TryGetLastFolderPath();
            if (string.IsNullOrWhiteSpace(lastFolderPath) || !Directory.Exists(lastFolderPath))
            {
                return;
            }

            TrySelectFolderInTree(lastFolderPath);
        }
        finally
        {
            suppressPersistLastFolder = false;
        }
    }

    private void btnChooseFolder_Click(object sender, EventArgs e)
    {
        using FolderBrowserDialog dialog = new();
        dialog.Description = "Choose a folder to browse";
        dialog.ShowNewFolderButton = false;

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        NavigateToFolder(dialog.SelectedPath, showErrorMessage: true);
    }

    private void txtCurrentPath_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
        NavigateToFolder(txtCurrentPath.Text, showErrorMessage: true);
    }

    private void folderTree_BeforeExpand(object sender, TreeViewCancelEventArgs e)
    {
        if (e.Node is null)
        {
            return;
        }

        PopulateChildDirectories(e.Node);
    }

    private void folderTree_AfterSelect(object sender, TreeViewEventArgs e)
    {
        if (e.Node is null)
        {
            return;
        }

        string? path = e.Node.Tag as string;
        if (string.IsNullOrWhiteSpace(path))
        {
            return;
        }

        txtCurrentPath.Text = path;

        if (!suppressPersistLastFolder)
        {
            SaveLastFolder(path);
        }

        PopulateFileList(path);
    }

    private void fileList_DoubleClick(object sender, EventArgs e)
    {
        if (fileList.SelectedItems.Count == 0)
        {
            return;
        }

        ListViewItem item = fileList.SelectedItems[0];
        string? fullPath = item.Tag as string;

        if (string.IsNullOrWhiteSpace(fullPath))
        {
            return;
        }

        if (Directory.Exists(fullPath))
        {
            NavigateToFolder(fullPath, showErrorMessage: true);
            return;
        }

        if (!File.Exists(fullPath))
        {
            return;
        }

        if (!IsSupportedJsonFile(fullPath))
        {
            SetPreviewMessage("Only .json and .jsonl files are supported for preview.");
            return;
        }

        ShowPrettyContent(fullPath);
    }

    private void LoadDriveRoots()
    {
        folderTree.Nodes.Clear();

        foreach (DriveInfo drive in DriveInfo.GetDrives().Where(d => d.IsReady))
        {
            TreeNode node = new(drive.Name)
            {
                Tag = drive.RootDirectory.FullName
            };

            AddPlaceholderIfHasChildren(node);
            folderTree.Nodes.Add(node);
        }

        if (folderTree.Nodes.Count > 0)
        {
            folderTree.SelectedNode = folderTree.Nodes[0];
            folderTree.Nodes[0].Expand();
        }
    }

    private void OpenFolder(string folderPath)
    {
        folderTree.Nodes.Clear();

        DirectoryInfo info = new(folderPath);
        TreeNode root = new(info.Name)
        {
            Tag = info.FullName
        };

        AddPlaceholderIfHasChildren(root);
        folderTree.Nodes.Add(root);
        root.Expand();
        folderTree.SelectedNode = root;
        SaveLastFolder(folderPath);
    }

    private void PopulateChildDirectories(TreeNode node)
    {
        if (node.Nodes.Count != 1 || node.Nodes[0].Text != PlaceholderNodeText)
        {
            return;
        }

        node.Nodes.Clear();

        if (node.Tag is not string path)
        {
            return;
        }

        try
        {
            foreach (string directory in Directory.GetDirectories(path).OrderBy(d => d))
            {
                DirectoryInfo info = new(directory);
                TreeNode child = new(info.Name)
                {
                    Tag = info.FullName
                };
                AddPlaceholderIfHasChildren(child);
                node.Nodes.Add(child);
            }
        }
        catch (UnauthorizedAccessException)
        {
            // Skip directories the current user cannot access.
        }
        catch (IOException)
        {
            // Skip invalid/unavailable directories.
        }
    }

    private void AddPlaceholderIfHasChildren(TreeNode node)
    {
        if (node.Tag is not string path)
        {
            return;
        }

        try
        {
            if (Directory.EnumerateDirectories(path).Any())
            {
                node.Nodes.Add(new TreeNode(PlaceholderNodeText));
            }
        }
        catch
        {
            // Ignore inaccessible paths.
        }
    }

    private void PopulateFileList(string folderPath)
    {
        fileList.BeginUpdate();
        fileList.Items.Clear();

        try
        {
            foreach (string directory in Directory.GetDirectories(folderPath).OrderBy(d => d))
            {
                DirectoryInfo info = new(directory);
                ListViewItem item = new(info.Name);
                item.SubItems.Add("Folder");
                item.SubItems.Add(string.Empty);
                item.SubItems.Add(info.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
                item.Tag = info.FullName;
                item.ForeColor = DirectoryItemColor;
                item.Font = new Font(fileList.Font, FontStyle.Bold);
                fileList.Items.Add(item);
            }

            foreach (string filePath in Directory.GetFiles(folderPath).OrderBy(f => f))
            {
                FileInfo info = new(filePath);
                ListViewItem item = new(info.Name);
                item.SubItems.Add(info.Extension.ToLowerInvariant());
                item.SubItems.Add($"{info.Length:N0} bytes");
                item.SubItems.Add(info.LastWriteTime.ToString("yyyy-MM-dd HH:mm:ss"));
                item.Tag = info.FullName;
                item.ForeColor = FileItemColor;
                fileList.Items.Add(item);
            }

            SetPreviewMessage("Double-click a .json or .jsonl file to preview formatted content.");
        }
        catch (UnauthorizedAccessException)
        {
            SetPreviewMessage("Access denied for this folder.");
        }
        catch (IOException ex)
        {
            SetPreviewMessage($"Folder read error: {ex.Message}");
        }
        finally
        {
            fileList.EndUpdate();
        }
    }

    private static bool IsSupportedJsonFile(string filePath)
    {
        string extension = Path.GetExtension(filePath);
        return string.Equals(extension, ".json", StringComparison.OrdinalIgnoreCase)
            || string.Equals(extension, ".jsonl", StringComparison.OrdinalIgnoreCase);
    }

    private void ShowPrettyContent(string filePath)
    {
        string extension = Path.GetExtension(filePath);

        if (string.Equals(extension, ".jsonl", StringComparison.OrdinalIgnoreCase))
        {
            ShowPrettyJsonLines(filePath);
            return;
        }

        ShowPrettyJson(filePath);
    }

    private void ShowPrettyJson(string filePath)
    {
        try
        {
            string raw = ReadTextWithBomDetection(filePath);
            using JsonDocument document = JsonDocument.Parse(raw);

            JsonSerializerOptions options = CreatePrettyJsonOptions();

            string pretty = JsonSerializer.Serialize(document.RootElement, options);
            PopulateTreeFromJsonElement(document.RootElement, "$root");
            DisplayJsonWithColor(pretty);
        }
        catch (JsonException ex)
        {
            SetPreviewMessage($"Invalid JSON: {ex.Message}");
        }
        catch (IOException ex)
        {
            SetPreviewMessage($"File read error: {ex.Message}");
        }
    }

    private void ShowPrettyJsonLines(string filePath)
    {
        try
        {
            string content = ReadTextWithBomDetection(filePath);
            List<string> prettyLines = new();
            List<(int lineNumber, JsonElement element)> records = new();
            using StringReader reader = new(content);
            string? line;
            int lineNumber = 0;

            while ((line = reader.ReadLine()) is not null)
            {
                lineNumber++;
                string trimmed = line.Trim();
                if (string.IsNullOrWhiteSpace(trimmed))
                {
                    continue;
                }

                using JsonDocument document = JsonDocument.Parse(trimmed);
                JsonSerializerOptions options = CreatePrettyJsonOptions();

                string pretty = JsonSerializer.Serialize(document.RootElement, options);
                prettyLines.Add($"// record {lineNumber}");
                prettyLines.Add(pretty);
                prettyLines.Add(string.Empty);
                records.Add((lineNumber, document.RootElement.Clone()));
            }

            if (prettyLines.Count == 0)
            {
                SetPreviewMessage("JSONL file is empty.");
                return;
            }

            PopulateTreeFromJsonLines(records);
            DisplayJsonWithColor(string.Join(Environment.NewLine, prettyLines));
        }
        catch (JsonException ex)
        {
            SetPreviewMessage($"Invalid JSONL content: {ex.Message}");
        }
        catch (IOException ex)
        {
            SetPreviewMessage($"File read error: {ex.Message}");
        }
    }

    private void NavigateToFolder(string requestedPath, bool showErrorMessage)
    {
        string trimmed = requestedPath.Trim();
        if (string.IsNullOrWhiteSpace(trimmed))
        {
            if (showErrorMessage)
            {
                SetPreviewMessage("Please enter a folder path.");
            }

            return;
        }

        string fullPath;
        try
        {
            fullPath = Path.GetFullPath(trimmed);
        }
        catch
        {
            if (showErrorMessage)
            {
                SetPreviewMessage("Invalid folder path.");
            }

            return;
        }

        if (!Directory.Exists(fullPath))
        {
            if (showErrorMessage)
            {
                SetPreviewMessage("Folder does not exist.");
            }

            return;
        }

        if (!TrySelectFolderInTree(fullPath))
        {
            txtCurrentPath.Text = fullPath;
            SaveLastFolder(fullPath);
            PopulateFileList(fullPath);
        }
    }

    private void SetPreviewMessage(string message)
    {
        jsonNodeTree.Nodes.Clear();

        txtJsonPreview.SuspendLayout();
        txtJsonPreview.Text = message;
        txtJsonPreview.SelectionStart = 0;
        txtJsonPreview.SelectionLength = txtJsonPreview.TextLength;
        txtJsonPreview.SelectionColor = Color.Black;
        txtJsonPreview.SelectionLength = 0;
        txtJsonPreview.ResumeLayout();

        previewTabs.SelectedTab = tabText;
    }

    private void DisplayJsonWithColor(string content)
    {
        txtJsonPreview.SuspendLayout();
        txtJsonPreview.Text = content;
        txtJsonPreview.SelectionStart = 0;
        txtJsonPreview.SelectionLength = txtJsonPreview.TextLength;
        txtJsonPreview.SelectionColor = Color.Black;

        ApplyColorForPattern(JsonCommentRegex, Color.ForestGreen);
        ApplyColorForPattern(JsonKeyRegex, Color.RoyalBlue);
        ApplyColorForPattern(JsonStringValueRegex, Color.SaddleBrown);
        ApplyColorForPattern(JsonNumberRegex, Color.DarkCyan);
        ApplyColorForPattern(JsonLiteralRegex, Color.Firebrick);

        txtJsonPreview.SelectionLength = 0;
        txtJsonPreview.SelectionStart = 0;
        txtJsonPreview.ResumeLayout();

        previewTabs.SelectedTab = tabTree;
    }

    private void ApplyColorForPattern(Regex pattern, Color color)
    {
        foreach (Match match in pattern.Matches(txtJsonPreview.Text))
        {
            txtJsonPreview.SelectionStart = match.Index;
            txtJsonPreview.SelectionLength = match.Length;
            txtJsonPreview.SelectionColor = color;
        }
    }

    private static JsonSerializerOptions CreatePrettyJsonOptions()
    {
        return new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
    }

    private static string ReadTextWithBomDetection(string filePath)
    {
        using StreamReader reader = new(filePath, Encoding.UTF8, detectEncodingFromByteOrderMarks: true);
        return reader.ReadToEnd();
    }

    private string? TryGetLastFolderPath()
    {
        try
        {
            if (!File.Exists(SettingsFilePath))
            {
                return null;
            }

            string json = File.ReadAllText(SettingsFilePath);
            AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json);
            return settings?.LastFolderPath;
        }
        catch
        {
            return null;
        }
    }

    private bool TrySelectFolderInTree(string folderPath)
    {
        string normalizedTarget = NormalizePath(folderPath);
        TreeNode? current = folderTree.Nodes
            .Cast<TreeNode>()
            .FirstOrDefault(node =>
            {
                if (node.Tag is not string rootPath)
                {
                    return false;
                }

                string normalizedRoot = NormalizePath(rootPath);
                return normalizedTarget.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase);
            });

        if (current is null)
        {
            return false;
        }

        string currentPath = NormalizePath((string)current.Tag!);
        if (string.Equals(currentPath, normalizedTarget, StringComparison.OrdinalIgnoreCase))
        {
            folderTree.SelectedNode = current;
            current.EnsureVisible();
            return true;
        }

        string remaining = normalizedTarget.Substring(currentPath.Length)
            .TrimStart(Path.DirectorySeparatorChar);
        string[] segments = remaining.Split(Path.DirectorySeparatorChar, StringSplitOptions.RemoveEmptyEntries);

        foreach (string segment in segments)
        {
            PopulateChildDirectories(current);

            TreeNode? next = current.Nodes
                .Cast<TreeNode>()
                .FirstOrDefault(node => string.Equals(node.Text, segment, StringComparison.OrdinalIgnoreCase));

            if (next is null)
            {
                return false;
            }

            current = next;
            current.Expand();
        }

        folderTree.SelectedNode = current;
        current.EnsureVisible();
        return true;
    }

    private static string NormalizePath(string path)
    {
        return Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar);
    }

    private void SaveLastFolder(string folderPath)
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectoryPath);
            AppSettings settings = new()
            {
                LastFolderPath = folderPath
            };

            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(SettingsFilePath, json);
        }
        catch
        {
            // Keep UI responsive even if settings persist fails.
        }
    }

    private sealed class AppSettings
    {
        public string LastFolderPath { get; set; } = string.Empty;
    }

    private void PopulateTreeFromJsonElement(JsonElement rootElement, string rootLabel)
    {
        jsonNodeTree.BeginUpdate();
        jsonNodeTree.Nodes.Clear();

        TreeNode rootNode = CreateNodeForElement(rootLabel, rootElement);
        jsonNodeTree.Nodes.Add(rootNode);
        rootNode.Expand();

        jsonNodeTree.EndUpdate();
    }

    private void PopulateTreeFromJsonLines(IEnumerable<(int lineNumber, JsonElement element)> records)
    {
        jsonNodeTree.BeginUpdate();
        jsonNodeTree.Nodes.Clear();

        foreach ((int lineNumber, JsonElement element) in records)
        {
            TreeNode node = CreateNodeForElement($"record {lineNumber}", element);
            jsonNodeTree.Nodes.Add(node);
        }

        if (jsonNodeTree.Nodes.Count > 0)
        {
            jsonNodeTree.Nodes[0].Expand();
        }

        jsonNodeTree.EndUpdate();
    }

    private static TreeNode CreateNodeForElement(string label, JsonElement element)
    {
        TreeNode node = new(GetNodeCaption(label, element));
        node.Tag = GetColorKind(element);

        switch (element.ValueKind)
        {
            case JsonValueKind.Object:
                foreach (JsonProperty property in element.EnumerateObject())
                {
                    node.Nodes.Add(CreateNodeForElement(property.Name, property.Value));
                }

                break;
            case JsonValueKind.Array:
                int index = 0;
                foreach (JsonElement child in element.EnumerateArray())
                {
                    node.Nodes.Add(CreateNodeForElement($"[{index}]", child));
                    index++;
                }

                break;
        }

        return node;
    }

    private static string GetNodeCaption(string label, JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => $"{label}: {{}}",
            JsonValueKind.Array => $"{label}: []",
            JsonValueKind.String => $"{label}: \"{element.GetString()}\"",
            JsonValueKind.Number => $"{label}: {element.GetRawText()}",
            JsonValueKind.True => $"{label}: true",
            JsonValueKind.False => $"{label}: false",
            JsonValueKind.Null => $"{label}: null",
            _ => $"{label}: {element.GetRawText()}"
        };
    }

    private static JsonNodeColorKind GetColorKind(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.Object => JsonNodeColorKind.Object,
            JsonValueKind.Array => JsonNodeColorKind.Array,
            JsonValueKind.String => JsonNodeColorKind.String,
            JsonValueKind.Number => JsonNodeColorKind.Number,
            JsonValueKind.True => JsonNodeColorKind.Boolean,
            JsonValueKind.False => JsonNodeColorKind.Boolean,
            JsonValueKind.Null => JsonNodeColorKind.Null,
            _ => JsonNodeColorKind.Other
        };
    }

    private void jsonNodeTree_DrawNode(object? sender, DrawTreeNodeEventArgs e)
    {
        Color foreground = Color.Black;

        if (e.Node.Tag is JsonNodeColorKind kind)
        {
            foreground = kind switch
            {
                JsonNodeColorKind.Object => Color.RoyalBlue,
                JsonNodeColorKind.Array => Color.DarkOrange,
                JsonNodeColorKind.String => Color.SaddleBrown,
                JsonNodeColorKind.Number => Color.DarkCyan,
                JsonNodeColorKind.Boolean => Color.Firebrick,
                JsonNodeColorKind.Null => Color.Gray,
                _ => Color.Black
            };
        }

        bool selected = (e.State & TreeNodeStates.Selected) == TreeNodeStates.Selected;
        Color backColor = selected ? SystemColors.Highlight : jsonNodeTree.BackColor;
        Color textColor = selected ? SystemColors.HighlightText : foreground;

        using SolidBrush backgroundBrush = new(backColor);
        e.Graphics.FillRectangle(backgroundBrush, e.Bounds);

        TextRenderer.DrawText(
            e.Graphics,
            e.Node.Text,
            jsonNodeTree.Font,
            e.Bounds,
            textColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoClipping);
    }
}
