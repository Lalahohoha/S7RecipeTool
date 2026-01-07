using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Media;
namespace RecipeToolTest.Model
{
    public class FileNode 
    {
        public Geometry? Icon { get; set; }
        public EditFileEnum? Class { get; set; }
        public string? Name { get; set; }
        public DateTime Time { get; set; }
        public string? Address { get; set; }
        public ObservableCollection<FileNode> Children { get; set; } = new();

        public FileNode(string FileName = "",string AS = "")
        {
            Name = FileName;
            Address = AS;
        }
    }

    public class DirectorieNode : FileNode
    {
        public DirectorieNode()
        {
            Icon = IconClass.points;
            Class = EditFileEnum.Directory;
        }
    }
    public class UnLockedFileNode : FileNode
    {
        public UnLockedFileNode()
        {
            Icon = IconClass.UnlockIcon;
            Class = EditFileEnum.UnLockedFile;
        }
    }
    public class LockedFileNode : FileNode
    {
        public LockedFileNode()
        {
            Icon = IconClass.LockIcon;
            Class = EditFileEnum.LockedFile;
        }
    }
}
