using System;
class Program{
 static void Main(){
    var aguila=new Aguila();
    var tigre=new Tigre();
    var tortuga=new Tortuga();

    aguila.HacerSonido();
    aguila.Accion();

    tigre.HacerSonido();
    tigre.Accion();

    tortuga.HacerSonido();
    tortuga.Accion();
 }
}