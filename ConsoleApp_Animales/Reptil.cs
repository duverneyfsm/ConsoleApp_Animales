public class Reptil : Animal, IComportamiento {
    public override void HacerSonido() => System.Console.WriteLine($"{Nombre} sisea");
    public void Accion() => System.Console.WriteLine($"{Nombre} se arrastra");
}