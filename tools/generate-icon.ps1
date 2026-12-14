<#
.SYNOPSIS
    產生應用程式圖示 app.ico（flat design，多解析度）。

.DESCRIPTION
    圖案：淺藍色文件（折角 + 代表 Markdown 內容的橫線）右下疊一個橘色對話泡泡，表達「對話紀錄的檢視器」。
    以向量方式依各尺寸重新繪製，而不是把大圖縮小：小尺寸會省略細節並對齊像素，避免糊成一團。
    256 以 PNG 格式存放（檔案小），其餘尺寸以 32 位元 BMP 存放，相容 .NET Framework 的 System.Drawing.Icon。

    須以 Windows PowerShell 5.1 執行（使用 System.Drawing / GDI+）：
        powershell -ExecutionPolicy Bypass -File tools\generate-icon.ps1
.PARAMETER OutFile
    輸出的 .ico 路徑，預設為專案的 Resources\app.ico。
.PARAMETER PreviewFile
    選用：輸出各尺寸並排的預覽 PNG，方便檢查小尺寸的清晰度。
#>
param(
    [string]$OutFile = (Join-Path $PSScriptRoot '..\ClaudeCodeSessionViewer\Resources\app.ico'),
    [string]$PreviewFile
)

Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'

$Sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256

# 色彩（Material Design 調色盤，與參考圖的 flat 風格一致）
$PageColor   = [Drawing.Color]::FromArgb(0x90, 0xCA, 0xF9)   # 文件：淺藍
$FoldColor   = [Drawing.Color]::FromArgb(0xE3, 0xF2, 0xFD)   # 折角：更淺的藍
$LineColor   = [Drawing.Color]::FromArgb(0x19, 0x76, 0xD2)   # 內容橫線：深藍
$BubbleColor = [Drawing.Color]::FromArgb(0xFF, 0x70, 0x43)   # 對話泡泡：橘
$DotColor    = [Drawing.Color]::White

function New-RoundRect([single]$x, [single]$y, [single]$w, [single]$h, [single]$r) {
    $p = New-Object Drawing.Drawing2D.GraphicsPath
    if ($r -le 0) { $p.AddRectangle((New-Object Drawing.RectangleF $x, $y, $w, $h)); return $p }
    $d = $r * 2
    $p.AddArc($x, $y, $d, $d, 180, 90)
    $p.AddArc($x + $w - $d, $y, $d, $d, 270, 90)
    $p.AddArc($x + $w - $d, $y + $h - $d, $d, $d, 0, 90)
    $p.AddArc($x, $y + $h - $d, $d, $d, 90, 90)
    $p.CloseFigure()
    return $p
}

function Fill([Drawing.Graphics]$g, $color, $path) {
    $b = New-Object Drawing.SolidBrush $color
    $g.FillPath($b, $path)
    $b.Dispose()
}

# 以 256 為設計座標；小尺寸時把座標對齊到整數像素，邊緣才會銳利
function Draw-Icon([int]$size) {
    $bmp = New-Object Drawing.Bitmap $size, $size, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = [Drawing.Drawing2D.SmoothingMode]::AntiAlias
    $g.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::HighQuality
    $g.Clear([Drawing.Color]::Transparent)

    $s = $size / 256.0
    $snap = $size -le 48
    function U([double]$v) { if ($snap) { [single][Math]::Round($v * $s) } else { [single]($v * $s) } }

    $small = $size -le 20      # 極小尺寸：省略折角與泡泡中的點
    $medium = $size -le 32     # 小尺寸：減少橫線數量

    # 文件本體（右上角切掉，留給折角）
    $px = 32; $py = 16; $pw = 160; $ph = 216; $fold = 52; $pr = 16
    $page = New-Object Drawing.Drawing2D.GraphicsPath
    $r = U $pr; $d = $r * 2
    $x0 = U $px; $y0 = U $py; $x1 = U ($px + $pw); $y1 = U ($py + $ph); $f = U $fold
    if ($small) { $f = [Math]::Max(3, $f) }
    $page.AddLine($x0 + $r, $y0, $x1 - $f, $y0)
    $page.AddLine($x1 - $f, $y0, $x1, $y0 + $f)
    $page.AddLine($x1, $y0 + $f, $x1, $y1 - $r)
    if ($d -gt 0) { $page.AddArc($x1 - $d, $y1 - $d, $d, $d, 0, 90); $page.AddArc($x0, $y1 - $d, $d, $d, 90, 90); $page.AddArc($x0, $y0, $d, $d, 180, 90) }
    else { $page.AddLine($x1, $y1, $x0, $y1); $page.AddLine($x0, $y1, $x0, $y0) }
    $page.CloseFigure()
    Fill $g $PageColor $page

    # 折角
    $foldPath = New-Object Drawing.Drawing2D.GraphicsPath
    $foldPath.AddPolygon([Drawing.PointF[]]@(
        (New-Object Drawing.PointF ($x1 - $f), $y0),
        (New-Object Drawing.PointF $x1, ($y0 + $f)),
        (New-Object Drawing.PointF ($x1 - $f), ($y0 + $f))))
    Fill $g $FoldColor $foldPath

    # 內容橫線：第一條較粗較短，代表標題
    $lines = if ($medium) { @(@(60, 84, 64, 20), @(60, 122, 104, 14)) }
             else { @(@(60, 84, 64, 18), @(60, 118, 104, 12), @(60, 146, 72, 12)) }
    foreach ($l in $lines) {
        $h = [Math]::Max(1, (U $l[3]))
        Fill $g $LineColor (New-RoundRect (U $l[0]) (U $l[1]) (U $l[2]) $h ($(if ($small) { 0 } else { $h / 2 })))
    }

    # 對話泡泡：右下角疊在文件上，尾巴朝左下
    $bx = 108; $by = 132; $bw = 136; $bh = 92; $br = 24
    $bubble = New-RoundRect (U $bx) (U $by) (U $bw) (U $bh) (U $br)
    $tail = New-Object Drawing.Drawing2D.GraphicsPath
    $tail.AddPolygon([Drawing.PointF[]]@(
        (New-Object Drawing.PointF (U ($bx + 18)), (U ($by + $bh - 8))),
        (New-Object Drawing.PointF (U ($bx + 52)), (U ($by + $bh - 8))),
        (New-Object Drawing.PointF (U ($bx + 8)), (U ($by + $bh + 28)))))
    $bubble.AddPath($tail, $false)
    $bubble.FillMode = [Drawing.Drawing2D.FillMode]::Winding
    Fill $g $BubbleColor $bubble

    # 泡泡中的三個點（打字中的意象）；極小尺寸畫不出來就省略
    if (-not $small) {
        $cy = $by + $bh / 2; $dr = 10
        foreach ($cx in @(($bx + $bw / 2 - 34), ($bx + $bw / 2), ($bx + $bw / 2 + 34))) {
            $dot = New-Object Drawing.Drawing2D.GraphicsPath
            $dd = [Math]::Max(2, (U ($dr * 2)))
            $dot.AddEllipse((U ($cx - $dr)), (U ($cy - $dr)), $dd, $dd)
            Fill $g $DotColor $dot
        }
    }

    $g.Dispose()
    return $bmp
}

# 32 位元 BMP 格式的 icon 項目：BITMAPINFOHEADER（高度為兩倍，含 AND 遮罩）+ 由下而上的 BGRA 像素 + 全 0 的 AND 遮罩
function Get-BmpEntry([Drawing.Bitmap]$bmp) {
    $size = $bmp.Width
    $ms = New-Object IO.MemoryStream
    $w = New-Object IO.BinaryWriter $ms
    $w.Write([int]40); $w.Write([int]$size); $w.Write([int]($size * 2))
    $w.Write([int16]1); $w.Write([int16]32); $w.Write([int]0)
    $w.Write([int]0); $w.Write([int]0); $w.Write([int]0); $w.Write([int]0); $w.Write([int]0)

    $rect = New-Object Drawing.Rectangle 0, 0, $size, $size
    $data = $bmp.LockBits($rect, [Drawing.Imaging.ImageLockMode]::ReadOnly, [Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $row = New-Object byte[] ($size * 4)
    for ($y = $size - 1; $y -ge 0; $y--) {
        [Runtime.InteropServices.Marshal]::Copy([IntPtr]($data.Scan0.ToInt64() + $y * $data.Stride), $row, 0, $row.Length)
        $w.Write($row)
    }
    $bmp.UnlockBits($data)

    $maskStride = [int]([Math]::Ceiling($size / 32.0) * 4)
    $w.Write((New-Object byte[] ($maskStride * $size)))
    $w.Flush()
    # 加逗號避免 PowerShell 把 byte 陣列攤開成多個輸出
    return ,$ms.ToArray()
}

function Get-PngEntry([Drawing.Bitmap]$bmp) {
    $ms = New-Object IO.MemoryStream
    $bmp.Save($ms, [Drawing.Imaging.ImageFormat]::Png)
    # 加逗號避免 PowerShell 把 byte 陣列攤開成多個輸出
    return ,$ms.ToArray()
}

$images = foreach ($size in $Sizes) { Draw-Icon $size }
$entries = foreach ($img in $images) { if ($img.Width -ge 256) { ,(Get-PngEntry $img) } else { ,(Get-BmpEntry $img) } }

# ICO 檔：ICONDIR + 每個尺寸一筆 ICONDIRENTRY + 影像資料
$OutFile = [IO.Path]::GetFullPath($OutFile)
[IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($OutFile)) | Out-Null
$fs = [IO.File]::Create($OutFile)
$w = New-Object IO.BinaryWriter $fs
$w.Write([int16]0); $w.Write([int16]1); $w.Write([int16]$Sizes.Count)
$offset = 6 + 16 * $Sizes.Count
for ($i = 0; $i -lt $Sizes.Count; $i++) {
    $dim = if ($Sizes[$i] -ge 256) { 0 } else { $Sizes[$i] }   # 256 以 0 表示
    $w.Write([byte]$dim); $w.Write([byte]$dim); $w.Write([byte]0); $w.Write([byte]0)
    $w.Write([int16]1); $w.Write([int16]32)
    $w.Write([int]$entries[$i].Length); $w.Write([int]$offset)
    $offset += $entries[$i].Length
}
foreach ($e in $entries) { $w.Write($e) }
$w.Close()
"已產生 $OutFile（$($Sizes -join '、') px，$((Get-Item $OutFile).Length) bytes）"

if ($PreviewFile) {
    # 預覽：各尺寸實際大小並排，另附 4 倍放大的小尺寸，方便檢查像素細節
    $pad = 16; $width = $pad; foreach ($s in $Sizes) { $width += $s + $pad }
    $zoom = 16, 24, 32
    $zoomWidth = $pad; foreach ($s in $zoom) { $zoomWidth += $s * 4 + $pad }
    $prev = New-Object Drawing.Bitmap ([Math]::Max($width, $zoomWidth)), (256 + 128 + $pad * 3)
    $g = [Drawing.Graphics]::FromImage($prev)
    $g.Clear([Drawing.Color]::White)
    $x = $pad
    for ($i = 0; $i -lt $Sizes.Count; $i++) { $g.DrawImage($images[$i], $x, $pad + 256 - $Sizes[$i], $Sizes[$i], $Sizes[$i]); $x += $Sizes[$i] + $pad }
    $g.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::NearestNeighbor
    $g.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::Half
    $x = $pad
    foreach ($s in $zoom) { $img = $images[[Array]::IndexOf($Sizes, $s)]; $g.DrawImage($img, $x, 256 + $pad * 2, $s * 4, $s * 4); $x += $s * 4 + $pad }
    $g.Dispose()
    $prev.Save($PreviewFile, [Drawing.Imaging.ImageFormat]::Png)
    "已產生預覽 $PreviewFile"
}
