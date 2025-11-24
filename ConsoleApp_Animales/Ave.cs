public class Ave : Animal, IComportamiento {
    public override void HacerSonido() => System.Console.WriteLine($"{Nombre} grazna");
    public void Accion() => System.Console.WriteLine($"{Nombre} vuela");
}