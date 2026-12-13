using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using ClaudeCodeSessionViewer.Services;

namespace ClaudeCodeSessionViewer
{
    /// <summary>
    /// 內容搜尋結果的欄位排序。依 SearchHit 的原始值比較（日期、數字不以顯示文字比較，
    /// 否則「9999+」或日期格式會排錯），值相同時依找到的先後順序，讓排序結果穩定。
    /// </summary>
    internal sealed class SearchResultSorter : IComparer
    {
        public const int ColumnProject = 0;
        public const int ColumnSession = 1;
        public const int ColumnModified = 2;
        public const int ColumnCount = 3;
        public const int ColumnSnippet = 4;

        /// <summary>-1 表示未排序（依找到的順序）。</summary>
        public int Column { get; private set; } = -1;
        public bool Descending { get; private set; }

        /// <summary>回到未排序（依找到的順序）。</summary>
        public void Reset()
        {
            Column = -1;
            Descending = false;
        }

        /// <summary>點選欄位標題：同一欄切換方向；換欄時，日期與數字預設由大到小，文字由小到大。</summary>
        public void OnColumnClick(int column)
        {
            if (column == Column)
            {
                Descending = !Descending;
            }
            else
            {
                Column = column;
                Descending = column == ColumnModified || column == ColumnCount;
            }
        }

        public int Compare(object x, object y)
        {
            var a = (SearchHit)((ListViewItem)x).Tag;
            var b = (SearchHit)((ListViewItem)y).Tag;
            int result;
            switch (Column)
            {
                case ColumnProject:
                    result = CompareText(a.Target.Project.DisplayName, b.Target.Project.DisplayName);
                    break;
                case ColumnSession:
                    result = CompareText(a.Target.Session.DisplayTitle, b.Target.Session.DisplayTitle);
                    break;
                case ColumnModified:
                    result = a.Target.Session.LastWriteTime.CompareTo(b.Target.Session.LastWriteTime);
                    break;
                case ColumnCount:
                    result = a.Count.CompareTo(b.Count);
                    break;
                case ColumnSnippet:
                    result = CompareText(a.Snippet, b.Snippet);
                    break;
                default:
                    result = 0;
                    break;
            }
            if (Descending) result = -result;
            // 次要排序固定依找到的順序（不隨方向反轉），相同值的項目才不會在切換方向時跳動
            return result != 0 ? result : a.Order.CompareTo(b.Order);
        }

        private static int CompareText(string a, string b)
        {
            return StringComparer.CurrentCultureIgnoreCase.Compare(a ?? string.Empty, b ?? string.Empty);
        }

        #region 欄位標題排序箭頭

        private const int LVM_GETHEADER = 0x101F;
        private const int HDM_GETITEMW = 0x120B;
        private const int HDM_SETITEMW = 0x120C;
        private const int HDI_FORMAT = 0x0004;
        private const int HDF_SORTDOWN = 0x0200;
        private const int HDF_SORTUP = 0x0400;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct HDITEM
        {
            public int mask;
            public int cxy;
            public IntPtr pszText;
            public IntPtr hbm;
            public int cchTextMax;
            public int fmt;
            public IntPtr lParam;
            public int iImage;
            public int iOrder;
            public uint type;
            public IntPtr pvFilter;
            public uint state;
        }

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, ref HDITEM lParam);

        /// <summary>
        /// WinForms 的 ListView 沒有提供排序箭頭，直接設定原生標題列的 HDF_SORTUP / HDF_SORTDOWN，
        /// 外觀與檔案總管一致，也會隨視覺樣式與 DPI 正確繪製。
        /// </summary>
        public void UpdateHeaderArrows(ListView listView)
        {
            if (!listView.IsHandleCreated) return;
            var header = SendMessage(listView.Handle, LVM_GETHEADER, IntPtr.Zero, IntPtr.Zero);
            if (header == IntPtr.Zero) return;

            for (int i = 0; i < listView.Columns.Count; i++)
            {
                var item = new HDITEM { mask = HDI_FORMAT };
                SendMessage(header, HDM_GETITEMW, (IntPtr)i, ref item);
                item.fmt &= ~(HDF_SORTUP | HDF_SORTDOWN);
                if (i == Column) item.fmt |= Descending ? HDF_SORTDOWN : HDF_SORTUP;
                SendMessage(header, HDM_SETITEMW, (IntPtr)i, ref item);
            }
        }

        #endregion
    }
}
