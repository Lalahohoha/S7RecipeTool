using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.Views;

namespace RecipeToolTest.ViewModels
{
    public class PasswordViewModel : ViewModelBase
    {
        private bool _isvisable = false;
        private bool _isok = true;
        private string _password = string.Empty;
        private string _entryword = string.Empty;
        private string _tip = string.Empty;
        private string _passwordchar = "*";
        private bool _checkPassword = false;

        private PasswordView PV = new PasswordView();

        public bool IsVisable { get => _isvisable; set => this.RaiseAndSetIfChanged(ref _isvisable, value); }
        public bool IsOK { get => _isok; set => this.RaiseAndSetIfChanged(ref _isok, value); }
        public string EntryWord { get => _entryword; set { this.RaiseAndSetIfChanged(ref _entryword, value); Tip = string.Empty; } }
        public string Tip { get => _tip; set => this.RaiseAndSetIfChanged(ref _tip, value); }
        public string PasswordChar { get => _passwordchar; set => this.RaiseAndSetIfChanged(ref _passwordchar, value); }

        public void Comfirm()
        {
            if (_password.Equals(EntryWord))
            {
                Tip = "密码正确";
                IsVisable = false;
                EntryWord = string.Empty;
                IsOK = true;
            }
            else
            {
                Tip = "密码错误";
                IsOK = false;
            }
            
        }

        public void Cancel()
        {
            IsOK = false;
            IsVisable = false;
            EntryWord = string.Empty;
        }

        public void CheckCommand()
        {
            _checkPassword = !_checkPassword;
            if (_checkPassword)
            {
                PasswordChar = string.Empty;
            }
            else
            {
                PasswordChar = "*";
            }
        }

        public PasswordView BuildView(string Password)
        {
            IsOK = false;
            IsVisable = true;
            _password = Password;
            PV.DataContext = this;
            //GetPassword += PV.EntryWord;
            return PV;
        }
    }
}
