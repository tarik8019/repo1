using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WPF.Utils
{
    public class ChangeViewMessage
    {
        public string ViewModelName { get; }

        public ChangeViewMessage(string viewModelName)
        {
            ViewModelName = viewModelName;
        }
    }
}
