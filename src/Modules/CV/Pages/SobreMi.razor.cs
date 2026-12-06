using SD.Assets;
using CV.Shared.Constants;
using CV.Shared.Resources;
using Microsoft.Extensions.Localization;

namespace CV.Pages;

public partial class SobreMi(IStringLocalizer<AboutRes> L, IStringLocalizer<CommonRes> Common)
{
    private IReadOnlyList<string> Images => AssetPaths.Gallery;
}
