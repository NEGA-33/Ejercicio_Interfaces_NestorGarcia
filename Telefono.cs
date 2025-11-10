public sealed class Telefono : IDispositivoElectronico
{
    public string Marca { get; private set; }
    public string Modelo { get; private set; }
    public bool EstaEncendido { get; private set; }

    public Telefono(string marca, string modelo, bool encendido)
    {
        Marca = marca;
        Modelo = modelo;
        EstaEncendido = encendido;
    }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine("[TELÉFONO] → Se encendió " + Marca + " " + Modelo + ".");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine("[TELÉFONO] → Se apagó " + Marca + " " + Modelo + ".");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "ENCENDIDO" : "APAGADO";
        Console.WriteLine("[TELÉFONO] Marca: " + Marca + " | Modelo: " + Modelo + " | Estado: " + estado);
    }
}
