using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace RecipeToolTest.ViewModels
{
    public class TextBoxViewModel : ViewModelBase
    {
        private bool _isvisable = false;
        private string _title = string.Empty;
        private string _text = string.Empty;

        public bool IsVisable { get => _isvisable; set => this.RaiseAndSetIfChanged(ref _isvisable, value); }
        public string Title { get => _title; set => this.RaiseAndSetIfChanged(ref _title, value); }
        public string MText { get => _text; set => this.RaiseAndSetIfChanged(ref _text, value); }
        public bool FinishEdit { get; set; } = false;

        public void Cancel()
        {
            MText = string.Empty;
            FinishEdit = false;
            IsVisable = false;
        }

        public void Comfirm()
        {
            FinishEdit = true;
        }
    }
}
