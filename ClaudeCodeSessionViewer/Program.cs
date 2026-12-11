using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace ClaudeCodeSessionViewer
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 支援以命令列參數（或檔案總管「開啟檔案」）直接指定要檢視的 jsonl，多個檔案各開一個分頁
            var startupFiles = args.Where(File.Exists).Select(Path.GetFullPath).ToArray();
            Application.Run(new MainForm(startupFiles));
        }
    }
}
