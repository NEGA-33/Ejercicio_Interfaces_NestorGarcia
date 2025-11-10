public sealed class Laptop : IDispositivoElectronico
{
    public string Marca { get; private set; }
    public string Modelo { get; private set; }
    public bool EstaEncendido { get; private set; }
    public int NivelBateria { get; private set; }

    public Laptop(string marca, string modelo, int nivelBateria, bool encendido)
    {
        Marca = marca;
        Modelo = modelo;
        NivelBateria = nivelBateria < 0 ? 0 : (nivelBateria > 100 ? 100 : nivelBateria);
        EstaEncendido = encendido;
    }

    public void Encender()
    {
        EstaEncendido = true;
        Console.WriteLine("[LAPTOP] → Se encendió " + Marca + " " + Modelo + ".");
    }

    public void Apagar()
    {
        EstaEncendido = false;
        Console.WriteLine("[LAPTOP] → Se apagó " + Marca + " " + Modelo + ".");
    }

    public void MostrarEstado()
    {
        string estado = EstaEncendido ? "ENCENDIDA" : "APAGADA";
        Console.WriteLine("[LAPTOP] Marca: " + Marca + " | Modelo: " + Modelo + " | Estado: " + estado + " | Batería: " + NivelBateria + "%");
    }
}
