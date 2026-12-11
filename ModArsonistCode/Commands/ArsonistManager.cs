namespace ModArsonist.ModArsonistCode.Commands;

public class ArsonistManager
{
    public static ArsonistManager Instance { get; } = new ArsonistManager();
    public ArsonistHistory History { get;  }= new ArsonistHistory();
}