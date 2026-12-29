using System.Runtime.InteropServices;

namespace MusicTagAuditor.App.Interop;

/// <summary>
/// フォルダ名をエクスプローラーの「名前」の昇順と同じ規則で比べる。
///
/// エクスプローラーが使うシェルの比較関数をそのまま呼ぶ。**辞書タブの
/// <see cref="ViewModels.NaturalOrder"/> は使わない。** あちらは数字の手前までを
/// ひとまとまりの文字列として比べるため、<c>シューベルト8</c> と <c>シューベルト 8</c> の
/// ように空白の有無が混ざると、エクスプローラーと順序が食い違う。
/// </summary>
public sealed class ExplorerNameComparer : IComparer<string>
{
    /// <summary>使い回す実体。状態を持たない。</summary>
    public static ExplorerNameComparer Instance { get; } = new();

    /// <summary>
    /// 2 つの名前を比べる。
    /// </summary>
    /// <param name="x">比較する名前。</param>
    /// <param name="y">比較する名前。</param>
    /// <returns>左が小さければ負、等しければ 0、大きければ正。</returns>
    public int Compare(string? x, string? y)
    {
        return StrCmpLogicalW(x ?? string.Empty, y ?? string.Empty);
    }

    [DllImport("shlwapi.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
    private static extern int StrCmpLogicalW(string left, string right);
}
