using ReactiveUI;
using RecipeToolTest.Helper;
using S7.Net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RecipeToolTest.ViewModels
{
    public class SettingViewModel : ViewModelBase
    {
        public int Index { get => _index; set => this.RaiseAndSetIfChanged(ref _index, value); }

        public string IP { get => _ip; set => this.RaiseAndSetIfChanged(ref _ip, value); }

        public void ReConnect()
        {
            switch (Index)
            {
                case 0:
                    S7ConnectHelper.BuildPLC(CpuType.S71500, IP);break;
                case 1:
                    S7ConnectHelper.BuildPLC(CpuType.S71200, IP); break;
                case 2:
                    S7ConnectHelper.BuildPLC(CpuType.S7400, IP); break;
                case 3:
                    S7ConnectHelper.BuildPLC(CpuType.S7300, IP); break;
                case 4:
                    S7ConnectHelper.BuildPLC(CpuType.S7200Smart, IP); break;
                case 5:
                    S7ConnectHelper.BuildPLC(CpuType.S7200, IP); break;
                default:
                    break;
            }
        }

        private int _index = 0;
        private string _ip = "192.168.0.1";
    }
}
