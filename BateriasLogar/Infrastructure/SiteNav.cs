namespace BateriasLogar;

public record NavItem(string Title, string? Page = null, bool Published = false, IReadOnlyList<NavItem>? Children = null)
{
    public IEnumerable<NavItem> VisibleChildren =>
        (Children ?? Array.Empty<NavItem>()).Where(c => c.Published);

    public bool HasChildren => VisibleChildren.Any();

    public bool IsVisible => Published || HasChildren;
}

// Published = true solo cuando la página destino existe. Cada etapa activa sus enlaces.
public static class SiteNav
{
    public static readonly IReadOnlyList<NavItem> Items = new List<NavItem>
    {
        new("Inicio", "/", Published: true),
        new("Soluciones", Children: new List<NavItem>
        {
            new("Automotores y camionetas", "/soluciones/automotores", true),
            new("Motocicletas", "/soluciones/motocicletas", true),
            new("Industria y fabricación a medida", "/soluciones/industriales", true),
            new("Ciclo profundo y estacionarias", "/soluciones/ciclo-profundo", true),
        }),
        new("Servicios", Children: new List<NavItem>
        {
            new("Revisión, carga y asesoramiento", "/servicios/revision-carga-y-asesoramiento", true),
            new("Instalación a domicilio", "/servicios/instalacion-a-domicilio", true),
        }),
        new("La empresa", "/empresa", true),
        new("Contacto", "/contacto", true),
    };
}
