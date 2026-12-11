using BaseLib.Abstracts;
using ModArsonist.ModArsonistCode.Extensions;
using Godot;

namespace ModArsonist.ModArsonistCode.Character;

public class ModArsonistRelicPool : CustomRelicPoolModel
{
    public override Color LabOutlineColor => ModArsonist.Color;

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}