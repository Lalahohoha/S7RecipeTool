using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.ViewModels
{
    public class MessageViewModel : ViewModelBase
    {
        private bool _isvisable = false;
        private string _title = string.Empty;
        private string _message = string.Empty;
        private bool _cancancel = false;
        private bool _isok = true;

        public bool IsVisable { get => _isvisable; set => this.RaiseAndSetIfChanged(ref _isvisable, value); }
        public string Title { get => _title; set => this.RaiseAndSetIfChanged(ref _title, value); }
        public string Message { get => _message; set => this.RaiseAndSetIfChanged(ref _message, value); }
        public bool CanCancel { get => _cancancel; set => this.RaiseAndSetIfChanged(ref _cancancel, value); }
        public bool IsOK { get => _isok; set => this.RaiseAndSetIfChanged(ref _isok, value); }

        public void Comfirm()
        {
            IsVisable = false;
        }

        public void Cancel()
        {
            IsOK = false;
        }
    }
}
