using Avalonia.Controls;
using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Data;
using System.Data.Common;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.Model;
using RecipeToolTest.Views;
using RecipeToolTest.Helper;

namespace RecipeToolTest.ViewModels
{
    public class ColumDefineModel : ViewModelBase
    {
        private RecipeDefineClass recipeModel = new RecipeDefineClass();

        private string _name = string.Empty;
        public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }

        public ObservableCollection<RecipeColumClass> recipeColumsView { get; set; } = new ObservableCollection<RecipeColumClass>();

        public RecipeColumClass? SelectedRow { get; set; }
        public int Index { get; set; } = 0;

        public List<DataTypeEnum> AS { get; set; } = Enum.GetValues(typeof(DataTypeEnum)).Cast<DataTypeEnum>().ToList();
        
        public DataTypeEnum? dataType { get; set; }

        public ObservableCollection<ModelClass> ModelList { get; set; } = new ObservableCollection<ModelClass>();
        public ModelClass? SelectedFile { get; set; }

        private UserControl _uc = new UserControl();
        public UserControl UserWindow { get => _uc; set => this.RaiseAndSetIfChanged(ref _uc, value); }

        public ColumDefineModel()
        {
            Reload();
        }

        public void Reload()
        {
            ModelList.Clear();
            DirectoryInfo fdir = new DirectoryInfo(FileBaseDirectory.FileDirectory);
            //DirectoryInfo[] directory = fdir.GetDirectories();
            //if (directory.Length > 0)
            //{
            //    foreach (var d in directory)
            //    {
            //        ModelList.Add(d.Name + "(Dir");
            //    }
            //}
            FileInfo[] file = fdir.GetFiles("*.json");
            if (file.Length > 0)
            {
                foreach (var f in file)
                {
                    ModelList.Add(new ModelClass() { Name = f.Name.Replace(".json", ""), Time = f.LastWriteTime, Location = f.DirectoryName + @"\"+ f.Name });
                }
            }
        }

        public void AddRow()
        {
            recipeColumsView.Add(new RecipeColumClass() { Name = recipeColumsView.Count.ToString() });
        }

        public void DeleteRow()
        {
            if (SelectedRow != null)
            {
                recipeColumsView.Remove(SelectedRow);
            }
        }

        public void MoveUp()
        {
            if (recipeColumsView != null && recipeColumsView.Count > Index && Index > 0)
            {
                int index = Index;
                var item = recipeColumsView[Index - 1];
                recipeColumsView[index - 1] = recipeColumsView[index];
                recipeColumsView[index] = item;
                Index = index - 1;
            }
        }

        public void MoveDown()
        {
            if (recipeColumsView != null && recipeColumsView.Count > Index + 1 && Index >= 0)
            {
                int index = Index;
                var item = recipeColumsView[Index + 1];
                recipeColumsView[index + 1] = recipeColumsView[index];
                recipeColumsView[index] = item;
                Index = index + 1;
            }
        }

        public async Task SaveModel()
        {
            try
            {
                UserWindow = UserBoxHelper.TextBox("输入模板名称：", Name);
                var value = UserWindow as TextBoxView;
                var result = await value.GetText();
                if (result.Item1)
                {
                    recipeModel.Name = result.Item2;
                    recipeModel.time = DateTime.Now;
                    recipeModel.ColumClasses.Clear();
                    foreach (var Value in recipeColumsView)
                    {
                        recipeModel.ColumClasses.Add(new RecipeColumSaveClass {
                            Name = Value.Name,
                            typeEnum = Value.typeEnum,
                            Offset = Value.Offset,
                            DBid = Value.DBid,
                            Mix = Value.Mix,
                            Max = Value.Max,
                            DefultValue = Value.DefultValue,
                            IsArray = Value.IsArray,
                            ArrayNum = Value.ArrayNum,
                            ArrayOffset = Value.ArrayOffset
                        });
                    }
                    string data = JsonConvert.SerializeObject(recipeModel);
                    if (OperatingSystem.IsAndroid())
                    {
                        File.WriteAllText(FileBaseDirectory.FileDirectory + @"/" + recipeModel.Name + @".json", data);
                    }
                    else
                    {
                        File.WriteAllText(FileBaseDirectory.FileDirectory + @"\" + recipeModel.Name + @".json", data);
                    }
                    Reload();
                }
            }
            catch (Exception e)
            {
                UserWindow = UserBoxHelper.MessageBox("配方模板保存出错:" + e.Message, "错误");
            }
        }

        public async Task DeleteModel()
        {
            try
            {
                UserWindow = UserBoxHelper.MessageBox("是否删除选中模板:" + Name + "？","提示：",true);
                var value = UserWindow as MessageView;
                var result = await value!.GetResult();
                if (result)
                {
                    if (SelectedFile != null)
                    {
                        File.Delete(SelectedFile!.Location!);
                        Reload();
                    }
                }
            }
            catch
            { }
        }

        public bool LoadFile(ModelClass ModelFile)
        {
            try
            {
                using (StreamReader file = File.OpenText(ModelFile.Location!))
                {
                    JsonSerializer serializer = new JsonSerializer();
                    var OB = (RecipeDefineClass)serializer.Deserialize(file, typeof(RecipeDefineClass))!;
                    Name = OB.Name;
                    recipeColumsView.Clear();
                    foreach (var Value in OB.ColumClasses)
                    {
                        recipeColumsView.Add(new RecipeColumClass {
                            Name = Value.Name,
                            typeEnum = Value.typeEnum,
                            Offset = Value.Offset,
                            DBid = Value.DBid,
                            Mix = Value.Mix,
                            Max = Value.Max,
                            DefultValue = Value.DefultValue,
                            IsArray = Value.IsArray,
                            ArrayNum = Value.ArrayNum,
                            ArrayOffset = Value.ArrayOffset
                        });
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
