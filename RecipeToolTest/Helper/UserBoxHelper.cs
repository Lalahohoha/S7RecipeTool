using Avalonia.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using RecipeToolTest.Model;
using RecipeToolTest.ViewModels;
using RecipeToolTest.Views;

namespace RecipeToolTest.Helper
{
    public class UserBoxHelper : UserControl
    {
        private static MessageView MV = new MessageView();
        private static TextBoxView TBV = new TextBoxView();
        private static NewFileView NewFile = new NewFileView();
        private static PasswordViewModel PVM = new PasswordViewModel();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="Message">消息</param>
        /// <param name="Title">标题</param>
        /// <param name="CanCancel">显示取消键</param>
        /// <returns></returns>
        public static MessageView MessageBox(string Message, string Title = "",bool CanCancel = false)
        {
            MV.Title = Title;
            MV.Message = Message;
            MV.IsVisable = true;
            MV.CanCancel = CanCancel;
            return MV;
        }

        public static TextBoxView TextBox(string Title = "", string Message = "")
        {
            TBV.Title = Title;
            TBV.Message = Message;
            TBV.IsVisable = true;
            return TBV;
        }

        public static NewFileView BuildNewFile(string Directory)
        {
            NewFile.IsVisable = true;
            NewFile.address = Directory;
            return NewFile;
        }

        public static PasswordView CheckPassword(string PassWord)
        {
            return PVM.BuildView(PassWord);
        }

        public static async Task<bool> GetPasswordResult()
        {
            while (PVM.IsVisable)
            {
                await Task.Delay(100);
            }
            return PVM.IsOK;
        }
    }
}
