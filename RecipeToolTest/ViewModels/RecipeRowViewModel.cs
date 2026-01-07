using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Input;
using Avalonia.Interactivity;
using Newtonsoft.Json.Linq;
using ReactiveUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Subjects;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using RecipeToolTest.Model;

namespace RecipeToolTest.ViewModels
{
    public class RecipeRowViewModel : ViewModelBase
    {
        private string _name = string.Empty;
        private string _value = string.Empty;
        private bool _visible = true;
        private TextBox _tb = new TextBox();
        private string _defultvalue = string.Empty;

        public string Name { get => _name; set => this.RaiseAndSetIfChanged(ref _name, value); }
        public string Value { get => _value; set { this.RaiseAndSetIfChanged(ref _value, value); DefultValue = value; } }
        public DataTypeEnum typeEnum { get; set; }
        public float Mix { get; set; }
        public float Max { get; set; }
        public string DefultValue { get => _defultvalue; set { _defultvalue = value; } }
        public bool Visible { get => _visible; set => this.RaiseAndSetIfChanged(ref _visible, value); }
        public TextBox TB { get => _tb; set => this.RaiseAndSetIfChanged(ref _tb, value); }

        public RecipeRowViewModel()
        {
            TB = new TextBox()
            {
                [!TextBox.TextProperty] = new Binding("Value"),
                [!TextBox.IsVisibleProperty] = new Binding("Visible")
            };
            TB.KeyDown += InputCheck;
            TB.LostFocus += LostFocusCheck;
        }

        public void LoadModel(RecipeEditRow editRow)
        {
            if (editRow != null)
            {
                typeEnum = editRow.typeEnum;
                Name = editRow.Name;
                Value = editRow.DefultValue;
                Mix = editRow.MixV;
                Max = editRow.MaxV;
                DefultValue = editRow.DefultValue;
                Visible = !editRow.Isarray;
            }
        }

        private string CheckValue(string Value)
        {
            try
            {
                switch (typeEnum)
                {
                    case DataTypeEnum.Int:
                        var intvalue = int.Parse(Value);
                        if (Value == DefultValue)
                        {
                            return DefultValue;
                        }
                        else if (intvalue < Mix)
                        {
                            return Mix.ToString();
                        }
                        else if (intvalue > Max)
                        {
                            return Max.ToString();
                        }
                        else
                        { return Value; }
                    case DataTypeEnum.Float:
                        var floatvalue = float.Parse(Value);
                        if (Value == DefultValue)
                        {
                            return DefultValue;
                        }
                        else if (floatvalue < Mix)
                        {
                            return Mix.ToString();
                        }
                        else if (floatvalue > Max)
                        {
                            return Max.ToString();
                        }
                        else
                        { return Value; }
                    case DataTypeEnum.Bool:
                        if (Value == "0")
                        {
                            return false.ToString();
                        }
                        else if (Value == "1")
                        {
                            return true.ToString();
                        }
                        else
                        {
                            var boolvalue = bool.Parse(Value);
                        }
                        return Value;
                    default:
                        return Value;
                }
            }
            catch
            {
                return string.Empty;
            }
        }

        private void InputCheck(object? sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Value = CheckValue(Value);
                SetValue?.Invoke(Value, new EventArgs());
            }
        }

        private void LostFocusCheck(object? sender, RoutedEventArgs e)
        {
            Value = CheckValue(Value);
            SetValue?.Invoke(Value, new EventArgs());
        }

        public static EventHandler? SetValue;
    }
}
