using BaseLib.Abstracts;
using ModArsonist.ModArsonistCode.Extensions;
using Godot;

namespace ModArsonist.ModArsonistCode.Character;

public class ModArsonistPotionPool : CustomPotionPoolModel
{
    public override Color LabOutlineColor => ModArsonist.Color;


    public override string BigEnergyIconPath => "charui/arsonist_energy_big2.png".ImagePath();
    public override string TextEnergyIconPath => "charui/arsonist_energy.png".ImagePath();
}