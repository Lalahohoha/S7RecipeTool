using Avalonia.Controls;
using Avalonia.Controls.Models.TreeDataGrid;
using Avalonia.Controls.Selection;
using Avalonia.Controls.Templates;
using Avalonia.Data;
using DynamicData;
using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using RecipeToolTest.Helper;
using RecipeToolTest.Model;
using RecipeToolTest.Views;
//using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RecipeToolTest.ViewModels
{
    public class EditViewModel : ViewModelBase
    {
        private RecipeInformation recipe = new RecipeInformation();

        private ObservableCollection<FileNode> _filetree = new ObservableCollection<FileNode>();
        private ObservableCollection<RecipeEditRow> _recipetree = new ObservableCollection<RecipeEditRow>();
        private FileNode? SelectedFile { get; set; }
        private bool _isvisible = true;
        private string _recipemodelname = string.Empty;

        public HierarchicalTreeDataGridSource<FileNode> FileSource { get; }
        public HierarchicalTreeDataGridSource<RecipeEditRow> RecipeSource { get; }

        public bool RecipeIsVisible { get => _isvisible; set => this.RaiseAndSetIfChanged(ref _isvisible, value); }

        private UserControl _uc = new UserControl();
        public UserControl UserWindow { get => _uc; set => this.RaiseAndSetIfChanged(ref _uc, value); }
        public string RecipeModelName { get => _recipemodelname; set => this.RaiseAndSetIfChanged(ref _recipemodelname, value); }

        public EditViewModel()
        { 
            FileSource = new HierarchicalTreeDataGridSource<FileNode>(_filetree)
            {
                Columns =
                {
                    new HierarchicalExpanderColumn<FileNode>(
                    new TemplateColumn<FileNode>("",new FuncDataTemplate<FileNode>((a,e)=>new PathIcon(){
                        [!PathIcon.DataProperty] = new Binding("Icon"),
                    })),x=>x.Children),
                    new TextColumn<FileNode,string>("名称",x=>x.Name),
                    new TextColumn<FileNode,DateTime>("时间",x=>x.Time),
                },
            };
            FileSource.RowSelection!.SelectionChanged += TreeSelectionChanging;

            RecipeSource = new HierarchicalTreeDataGridSource<RecipeEditRow>(_recipetree)//recipe.RecipeRows
            {
                Columns =
                {
                    new HierarchicalExpanderColumn<RecipeEditRow>(
                        new TextColumn<RecipeEditRow,string>("名称",x=>x.Name),
                        x=>x.Children),
                    new TemplateColumn<RecipeEditRow>("参数",new FuncDataTemplate<RecipeEditRow>((a,e)=> new RecipeRowView(){
                        [!RecipeRowView.DataContextProperty] = new Binding("Model"),
                        //DataContext = SetModel(a)
                    })),
                    //new TextColumn<RecipeEditRow,string>("值",x=>x.Value),
                },
            };
            LoadTree();
        }
        public RecipeRowViewModel SetModel(RecipeEditRow editRow)
        {
            if (editRow != null)
            {
                return editRow.Model;
            }
            else
                return new RecipeRowViewModel();
        }

        public async void BuildFile()
        {
            if (SelectedFile != null)
            {
                UserWindow = UserBoxHelper.BuildNewFile(SelectedFile.Address!);
            }
            else
            {
                UserWindow = UserBoxHelper.BuildNewFile(FileBaseDirectory.RecipeDirectory);
            }
            var value = UserWindow as NewFileView;
            var result = await value!.GetResult();
            if (result)
            {
                LoadTree();
            }
        }

        public async void DeleteFile()
        {
            UserWindow = UserBoxHelper.MessageBox("是否删除该文件？", "注意", true);
            var value = UserWindow as MessageView;
            var result = await value!.GetResult();
            if (result)
            {
                try
                {
                    switch (SelectedFile!.Class)
                    {
                        case EditFileEnum.Directory:
                            Directory.Delete(SelectedFile!.Address!);
                            break;
                        case EditFileEnum.UnKnown: break;
                        case EditFileEnum.UnLockedFile:
                            File.Delete(SelectedFile!.Address! + @"/" + SelectedFile!.Name);//
                            break;
                        case EditFileEnum.LockedFile:
                            File.Delete(SelectedFile!.Address! + @"/" + SelectedFile!.Name);//
                            break;
                    }
                }
                catch(Exception e)
                {
                    UserWindow = UserBoxHelper.MessageBox(e.Message, "错误");
                }
                LoadTree();
            }
        }

        public void LoadTree()
        {
            try
            {
                _filetree.Clear();
                DirectoryInfo fdir = new DirectoryInfo(FileBaseDirectory.RecipeDirectory);
                DirectoryInfo[] directory = fdir.GetDirectories();
                if (directory.Length > 0)
                {
                    foreach (var d in directory)
                    {
                        _filetree.Add(LoadChildren(d));
                    }
                }
                FileInfo[] file = fdir.GetFiles("*.rep");
                if (file.Length > 0)
                {
                    foreach (var f in file)
                    {
                        if (f.Attributes == FileAttributes.Hidden)
                        {
                            _filetree.Add(new LockedFileNode() { Name = f.Name, Time = f.LastWriteTime, Address = f.DirectoryName });
                        }
                        else if (f.Attributes == FileAttributes.Archive)
                        {
                            _filetree.Add(new UnLockedFileNode() { Name = f.Name, Time = f.LastWriteTime, Address = f.DirectoryName });
                        }
                    }
                }
            }
            catch (Exception e)
            {
                UserWindow = UserBoxHelper.MessageBox("配方文件目录出错:" + e.Message, "错误");
            }
        }
        private FileNode LoadChildren(DirectoryInfo d)
        {
            FileNode nodeClass = new DirectorieNode() {Name = d.Name, Time = d.LastWriteTime ,Address = d.FullName};
            DirectoryInfo[] directory = d.GetDirectories();
            if (directory.Length > 0)
            {
                foreach (var c in directory)
                {
                    nodeClass.Children.Add(LoadChildren(c));
                }
            }
            FileInfo[] childfile = d.GetFiles("*.rep");
            if (childfile.Length > 0)
            {
                foreach (var c in childfile)
                {
                    if (c.Attributes == FileAttributes.Hidden)
                    {
                        nodeClass.Children.Add(new LockedFileNode() { Name = c.Name, Time = c.LastWriteTime, Address = c.DirectoryName });
                    }
                    else if (c.Attributes == FileAttributes.Archive)
                    {
                        nodeClass.Children.Add(new UnLockedFileNode() { Name = c.Name, Time = c.LastWriteTime, Address = c.DirectoryName });
                    }
                }
            }
            return nodeClass;
        }

        private void TreeSelectionChanging(object? sender, TreeSelectionModelSelectionChangedEventArgs<FileNode> e)
        { 
            var source = FileSource.Selection as ITreeDataGridRowSelectionModel<FileNode>;
            SelectedFile = source!.SelectedItem as FileNode;
            switch (SelectedFile!.Class)
            {
                case EditFileEnum.Directory:break;
                case EditFileEnum.UnKnown:break;
                case EditFileEnum.UnLockedFile:
                    using (StreamReader file = File.OpenText(SelectedFile.Address + @"/" + SelectedFile.Name))
                    {
                        JsonSerializer serializer = new JsonSerializer();
                        recipe = (RecipeInformation)serializer.Deserialize(file, typeof(RecipeInformation))!;
                    }//
                    RecipeModelName = recipe.RecipeDefine!.Name;
                    _recipetree.Clear();
                    _recipetree.Add(recipe.RecipeRows!);
                    RecipeIsVisible = true;
                    break;
                case EditFileEnum.LockedFile:
                    using (StreamReader file = File.OpenText(SelectedFile.Address + @"/" + SelectedFile.Name))
                    {
                        JsonSerializer serializer = new JsonSerializer();
                        recipe = (RecipeInformation)serializer.Deserialize(file, typeof(RecipeInformation))!;
                    }//
                    RecipeModelName = recipe.RecipeDefine!.Name;
                    _recipetree.Clear();
                    UserWindow = UserBoxHelper.CheckPassword(recipe.Password!);//检查密码
                    Task.Factory.StartNew(() => {
                        if (UserBoxHelper.GetPasswordResult().Result)
                        {
                            _recipetree.Add(recipe.RecipeRows!);
                            RecipeIsVisible = true;
                        }
                    });
                    break;
            }
        }

        public void HideRecipe()
        {
            RecipeIsVisible = false;
        }

        public void DownloadRecipe()
        {
            try
            {
                S7ConnectHelper.Connect(true);
                int index = 0;
                foreach (RecipeColumSaveClass item in recipe.RecipeDefine!.ColumClasses)
                {
                    if (item.IsArray)
                    {
                        for (int i = 0; i < item.ArrayNum; i++)
                        {
                            S7ConnectHelper.WriteADD(item.typeEnum, item.Offset + (i * item.ArrayOffset), item.DBid, recipe.RecipeRows[index].Children[i].DefultValue);
                        }
                    }
                    else
                    {
                        S7ConnectHelper.WriteADD(item.typeEnum, item.Offset, item.DBid, recipe.RecipeRows[index].DefultValue);
                    }
                    index++;
                }
                UserWindow = UserBoxHelper.MessageBox("已下载配方", "消息");
            }
            catch
            {
                UserWindow = UserBoxHelper.MessageBox("下载失败", "错误");
            }
            finally
            {
                S7ConnectHelper.Connect(false);
            }
        }

        public void LoadRecipe()
        { }

        public void SaveRecipe()
        {
            string data = string.Empty;
            switch (SelectedFile!.Class)
            {
                case EditFileEnum.UnLockedFile:
                    data = JsonConvert.SerializeObject(recipe);
                    File.WriteAllText(SelectedFile.Address + @"/" + SelectedFile.Name, data);
                    File.SetAttributes(SelectedFile.Address + @"/" + SelectedFile.Name, FileAttributes.Archive);
                    break;
                case EditFileEnum.LockedFile:
                    data = JsonConvert.SerializeObject(recipe);
                    File.WriteAllText(SelectedFile.Address + @"/" + SelectedFile.Name, data);
                    File.SetAttributes(SelectedFile.Address + @"/" + SelectedFile.Name, FileAttributes.Hidden);
                    break;
                default:
                    break;
            }
        }
    }
}
