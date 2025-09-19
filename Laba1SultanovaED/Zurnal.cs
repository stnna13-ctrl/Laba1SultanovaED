using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace Laba1SultanovaED
{
    public class Zurnal
{
        private readonly TextBox _textBox;

        public Zurnal(TextBox textBox)
        {
            _textBox = textBox;
        }

        public void Append(string message)
        {
            _textBox.AppendText($"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] {message}{Environment.NewLine}");
            _textBox.ScrollToEnd();
        }
    }
}
