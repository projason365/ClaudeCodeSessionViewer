using System.IO;
using System.Net;
using Markdig;

namespace ClaudeCodeSessionViewer.Services
{
    /// <summary>Markdown → 完整 HTML 頁面（含內嵌樣式）。</summary>
    public static class HtmlRenderer
    {
        // 不使用 UseAdvancedExtensions：其中的 GenericAttributes 會把文字裡的 {...} 誤判為屬性語法，
        // 對話內容常含程式碼片段，因此只挑選安全且有用的擴充
        private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
            .UsePipeTables()
            .UseTaskLists()
            .UseAutoLinks()
            .UseEmphasisExtras()
            .UseListExtras()
            .UseSoftlineBreakAsHardlineBreak() // 對話文字的換行多半有意義，照原樣換行較符合閱讀預期
            .Build();

        private static string _css;

        /// <summary>只轉出 body 內容；內容搜尋用它取得與畫面相同的文字。</summary>
        public static string RenderBody(string markdown)
        {
            return Markdown.ToHtml(markdown ?? string.Empty, Pipeline);
        }

        public static string Render(string markdown, string title)
        {
            var body = RenderBody(markdown);

            // CSP 禁止所有腳本與外部資源：對話內容可能含任意 HTML，即使跳脫有漏網之魚也無法執行或對外連線
            return "<!DOCTYPE html>\n<html lang=\"zh-Hant-TW\">\n<head>\n<meta charset=\"utf-8\">\n"
                 + "<meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; img-src data:; style-src 'unsafe-inline'\">\n"
                 + "<meta name=\"viewport\" content=\"width=device-width, initial-scale=1\">\n"
                 + "<title>" + WebUtility.HtmlEncode(title ?? "") + "</title>\n"
                 + "<style>\n" + Css + "\n</style>\n</head>\n<body>\n<main>\n"
                 + body
                 + "\n</main>\n</body>\n</html>\n";
        }

        private static string Css
        {
            get
            {
                if (_css != null) return _css;
                var asm = typeof(HtmlRenderer).Assembly;
                using (var stream = asm.GetManifestResourceStream("ClaudeCodeSessionViewer.Resources.viewer.css"))
                {
                    if (stream == null) return _css = string.Empty;
                    using (var reader = new StreamReader(stream))
                        return _css = reader.ReadToEnd();
                }
            }
        }
    }
}
