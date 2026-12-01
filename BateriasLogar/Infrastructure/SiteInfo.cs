namespace BateriasLogar;

public static class SiteInfo
{
    public const string Name = "Baterías Logar";
    public const string WhatsAppNumber = "5491140846920";
    public const string WhatsAppDisplay = "11-4084-6920";
    public const string Email = "bateriaslogar@gmail.com";
    public const string MitoUrl = "https://bateriasmito.com.ar/";
    public const string SiteUrl = "https://www.bateriaslogar.com.ar";
    public const string Address = "Av. Fondo de la Legua 2594, B1640EEU Martínez, Provincia de Buenos Aires";

    public static readonly IReadOnlyList<(string Days, string Hours)> Hours = new[]
    {
        ("Lunes a viernes", "8:00 a 17:00"),
        ("Sábados", "8:30 a 12:30"),
        ("Domingos", "Cerrado"),
        ("Feriados", "Cerrado"),
    };

    public const string FacebookUrl = "https://www.facebook.com/logarbaterias";
    public const string InstagramUrl = "https://www.instagram.com/baterias_logar/";
    public const string MapsUrl = "https://www.google.com.ar/maps/place/Bater%C3%ADas+Logar/@-34.5111389,-58.5325851,17z/data=!3m1!4b1!4m6!3m5!1s0x95bcb08d6905a297:0x3b303689d7608370!8m2!3d-34.5111389!4d-58.5325851";
    public const double Latitude = -34.5111389;
    public const double Longitude = -58.5325851;

    public const string GeneralMessage = "Hola, quisiera realizar una consulta sobre las baterías de Baterías Logar.";
    public const string AutomotorMessage = "Hola, necesito consultar por una batería para mi vehículo. Marca, modelo y año: ____.";
    public const string MotoMessage = "Hola, quisiera consultar por una batería para mi moto. Marca, modelo y año: ____.";
    public const string IndustrialMessage = "Hola, quisiera consultar por una batería industrial a medida. Equipo y características: ____.";
    public const string InstalacionMessage = "Hola, quisiera consultar por instalación de batería a domicilio. Localidad: ____.";
    public const string RevisionMessage = "Hola, quisiera consultar por una revisión de la batería, el alternador y el sistema de arranque de mi vehículo. Marca, modelo y año: ____.";
    public const string CargaMessage = "Hola, mi batería está descargada y quisiera consultar por el servicio de carga. Marca, modelo y año del vehículo: ____.";
    public const string BateriaNuevaMessage = "Hola, necesito una batería nueva. Marca, modelo y año del vehículo: ____.";

    public static string WhatsAppUrl(string message = GeneralMessage) =>
        $"https://wa.me/{WhatsAppNumber}?text={Uri.EscapeDataString(message)}";

    public static string EmailUrl => $"mailto:{Email}";
}
