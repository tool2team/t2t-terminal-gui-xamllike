using Terminal.Gui.Input;
using Terminal.Gui.ViewBase;
using Terminal.Gui.Views;

namespace ViewShowcaseApp.Views;

public partial class TreeViewDemo : View
{
    public TreeViewDemo()
    {
        InitializeComponent();

        // Create sample tree structure
        TreeNode root = new TreeNode { Text = "Root Folder" };

        TreeNode documentsNode = new TreeNode { Text = "Documents" };
        documentsNode.Children.Add(new TreeNode { Text = "report.pdf" });
        documentsNode.Children.Add(new TreeNode { Text = "presentation.pptx" });
        documentsNode.Children.Add(new TreeNode { Text = "notes.txt" });

        TreeNode projectsNode = new TreeNode { Text = "Projects" };
        TreeNode project1 = new TreeNode { Text = "Project A" };
        project1.Children.Add(new TreeNode { Text = "source.cs" });
        project1.Children.Add(new TreeNode { Text = "README.md" });
        projectsNode.Children.Add(project1);

        TreeNode project2 = new TreeNode { Text = "Project B" };
        project2.Children.Add(new TreeNode { Text = "main.cpp" });
        project2.Children.Add(new TreeNode { Text = "CMakeLists.txt" });
        projectsNode.Children.Add(project2);

        TreeNode downloadsNode = new TreeNode { Text = "Downloads" };
        downloadsNode.Children.Add(new TreeNode { Text = "file1.zip" });
        downloadsNode.Children.Add(new TreeNode { Text = "file2.iso" });
        
        root.Children.Add(documentsNode);
        root.Children.Add(projectsNode);
        root.Children.Add(downloadsNode);
        
        // Set the tree root
        FileTree.AddObject(root);
        FileTree.ExpandAll();
    }

    private void OnSelectionChanged(object? sender, EventArgs e)
    {
        ITreeNode? selected = FileTree.SelectedObject;
        if (selected is TreeNode node)
        {
            StatusLabel.Text = $"Selected: {node.Text}";
        }
    }

    private void OnAccepted(object? sender, CommandEventArgs e)
    {
        ITreeNode? selected = FileTree.SelectedObject;
        if (selected is TreeNode node)
        {
            StatusLabel.Text = $"Activated: {node.Text}";
        }
    }
}
