public class Mamifero : Animal, IComportamiento {
    public override void HacerSonido() => System.Console.WriteLine($"{Nombre} ruge");
    public void Accion() => System.Console.WriteLine($"{Nombre} corre");
}