using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using ModArsonist.ModArsonistCode.Character;
using ModArsonist.ModArsonistCode.Extensions;

namespace ModArsonist.ModArsonistCode.Potions;

[Pool(typeof(ModArsonistPotionPool))]
public abstract class ModArsonistPotion : CustomPotionModel
{
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}