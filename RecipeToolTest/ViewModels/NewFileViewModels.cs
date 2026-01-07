using Newtonsoft.Json;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.Model;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RecipeToolTest.ViewModels
{
    public class NewFileViewModels : ViewModelBase
    {
        private bool _isvisable = false;
        private string _name = string.Empty;
        private string _password = string.Empty;
        private bool _isok = true;
        private string _address = string.Empty;
        private int _index = 0;
        private bool _passwordvisible = false;
        private bool _modellistvisible = false;
        private ObservableCollection<ModelClass> _recipemodel = new ObservableCollection<ModelClass>();

        public bool IsVisable { get => _isvisable; set{ this.RaiseAndSetIfChanged(ref _isvisable, value); LoadModel(); } }
        public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
        public string Password { get => _password; set => this.RaiseAndSetIfChanged(ref _password, value); }
        public bool IsOK { get => _isok; set => this.RaiseAndSetIfChanged(ref _isok, value); }
        public string Address { get => _address; set => this.RaiseAndSetIfChanged(ref _address, value); }
        public bool PasswordVisible { get => _passwordvisible; set => this.RaiseAndSetIfChanged(ref _passwordvisible, value); }
        public bool ModelListVisible { get => _modellistvisible; set => this.RaiseAndSetIfChanged(ref _modellistvisible, value); }

        public ObservableCollection<ModelClass> RecipeModel { get => _recipemodel; set => this.RaiseAndSetIfChanged(ref _recipemodel, value); }
        public ModelClass? SelectedFile { get; set; }

        public void LoadModel()
        {
            RecipeModel.Clear();
            DirectoryInfo fdir = new DirectoryInfo(FileBaseDirectory.FileDirectory);
            FileInfo[] file = fdir.GetFiles("*.json");
            if (file.Length > 0)
            {
                foreach (var f in file)
                {
                    RecipeModel.Add(new ModelClass() { Name = f.Name.Replace(".json", ""), Time = f.LastWriteTime, Location = f.DirectoryName + @"\" + f.Name });
                }
            }
        }

        public int Index 
        {
            get
            { return _index; }
            set
            {
                _index = value;
                if (_index == 0) 
                { ModelListVisible = false; }
                else 
                { ModelListVisible = true; }
                if (_index == 2)
                { PasswordVisible = true; }
                else
                { PasswordVisible = false; }
            }
        }

        public void Comfirm()
        {
            var model = new RecipeInformation();
            if (SelectedFile != null)
            {
                using (StreamReader file = File.OpenText(SelectedFile!.Location!))
                {
                    JsonSerializer serializer = new JsonSerializer();
                    var OB = (RecipeDefineClass)serializer.Deserialize(file, typeof(RecipeDefineClass))!;
                    model.RecipeDefine = OB;
                }
            }
            string data = string.Empty;
            switch (Index)
            {
                case 0:
                    Directory.CreateDirectory(Address + @"/" + Name);break;
                case 1:
                    model.Class = EditFileEnum.UnLockedFile;
                    model.BuildRecipeRows();
                    data = JsonConvert.SerializeObject(model);
                    File.WriteAllText(Address + @"/" + Name + @".rep", data);
                    File.SetAttributes(Address + @"/" + Name + @".rep", FileAttributes.Archive);
                    break;
                case 2:
                    model.Class = EditFileEnum.LockedFile;
                    model.Password = Password;
                    model.BuildRecipeRows();
                    data = JsonConvert.SerializeObject(model);
                    File.WriteAllText(Address + @"/" + Name + @".rep", data);
                    File.SetAttributes(Address + @"/" + Name + @".rep", FileAttributes.Hidden);
                    break;
                default:
                    break;
            }
            IsOK = true;
            IsVisable = false;
        }

        public void Cancel()
        {
            IsOK = false;
        }
    }
}
