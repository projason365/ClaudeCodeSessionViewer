using System;
using System.IO;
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

            // 支援以命令列參數（或檔案總管「開啟檔案」）直接指定要檢視的 jsonl
            string startupFile = args.Length > 0 && File.Exists(args[0]) ? Path.GetFullPath(args[0]) : null;
            Application.Run(new MainForm(startupFile));
        }
    }
}
