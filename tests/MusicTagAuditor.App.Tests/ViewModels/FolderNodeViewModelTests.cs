using System.IO;
using MusicTagAuditor.App.ViewModels;

namespace MusicTagAuditor.App.Tests.ViewModels;

/// <summary>
/// フォルダツリーの並び順のテスト（docs/SPEC.md 5.1）。
///
/// エクスプローラーと見比べながら作業するため、同じ順に並ぶことをここで固定する。
/// </summary>
public sealed class FolderNodeViewModelTests
{
    /// <summary>
    /// 番号が数として並ぶことを確認する。文字列比較なら 1, 10, 15, 4, 5 になる。
    /// </summary>
    [Fact]
    public void フォルダの番号は数として並ぶ()
    {
        AssertSorted(
            "ショスタコーヴィチ  森の歌 - フェドセーエフ",
            "ショスタコーヴィチ 1- ザンデルリンク",
            "ショスタコーヴィチ 4 - ゲルギエフ",
            "ショスタコーヴィチ 5 - ムラヴィンスキー 1978",
            "ショスタコーヴィチ 5 - ムラヴィンスキー 1984",
            "ショスタコーヴィチ 10 - ショルティ",
            "ショスタコーヴィチ 15 - ザンデルリンク");
    }

    /// <summary>
    /// 番号の前の空白の有無が混ざっても、エクスプローラーと同じ順になることを確認する。
    ///
    /// 辞書タブの <see cref="NaturalOrder"/> に差し替えるとここで落ちる。
    /// </summary>
    [Fact]
    public void 番号の前の空白が揃っていなくてもエクスプローラーと同じ順に並ぶ()
    {
        AssertSorted(
            "シューベルト 8 - カラヤン",
            "シューベルト 9 - サヴァリッシュ",
            "シューベルト8 - バーンスタイン");
    }

    /// <summary>
    /// 期待する順の逆順で渡し、ルート直下と 1 段下の両方で期待どおりに並ぶことを確認する。
    /// </summary>
    /// <param name="expected">期待する順に並べたフォルダ名。</param>
    private static void AssertSorted(params string[] expected)
    {
        IEnumerable<string> reversed = Enumerable.Reverse(expected);

        FolderNodeViewModel flat = FolderNodeViewModel.BuildTree(
            "Classic",
            reversed.Select(name => Path.Combine(name, "01.flac")));
        FolderNodeViewModel nested = FolderNodeViewModel.BuildTree(
            "Classic",
            reversed.Select(name => Path.Combine("作曲家", name, "01.flac")));

        Assert.Equal(expected, flat.Children.Select(node => node.Name));
        Assert.Equal(expected, Assert.Single(nested.Children).Children.Select(node => node.Name));
    }
}
