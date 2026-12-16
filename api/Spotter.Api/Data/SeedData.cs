using NetTopologySuite.Geometries;
using Spotter.Api.Domain;

namespace Spotter.Api.Data;

/// <summary>
/// Seed data shipped with the migrations. Places are public spaces in Buenos Aires
/// with approximate coordinates, used to exercise distance queries.
/// </summary>
public static class SeedData
{
    private static readonly DateTimeOffset SeededAt = new(2026, 12, 16, 0, 0, 0, TimeSpan.Zero);

    public static readonly Discipline[] Disciplines =
    [
        new() { Id = 1, Name = "Strength training" },
        new() { Id = 2, Name = "Calisthenics" },
        new() { Id = 3, Name = "Running" },
        new() { Id = 4, Name = "Functional training" },
        new() { Id = 5, Name = "CrossFit" },
        new() { Id = 6, Name = "Yoga" },
    ];

    public static readonly Place[] Places =
    [
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000001", "Bosques de Palermo", "Av. Infanta Isabel y Av. Sarmiento, Palermo", -34.5717, -58.4173),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000002", "Parque Centenario", "Av. Díaz Vélez y Av. Patricias Argentinas, Caballito", -34.6066, -58.4357),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000003", "Parque Rivadavia", "Av. Rivadavia 4900, Caballito", -34.6187, -58.4346),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000004", "Plaza Houssay", "Av. Córdoba y Junín, Recoleta", -34.5998, -58.3983),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000005", "Reserva Ecológica Costanera Sur", "Av. Tristán Achával Rodríguez 1550, Puerto Madero", -34.6104, -58.3544),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000006", "Parque Saavedra", "Av. García del Río y Pinto, Saavedra", -34.5544, -58.4870),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000007", "Parque Chacabuco", "Av. Eva Perón y Av. Asamblea, Parque Chacabuco", -34.6355, -58.4386),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000008", "Parque Avellaneda", "Av. Directorio y Lacarra, Parque Avellaneda", -34.6467, -58.4790),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000009", "Plaza Irlanda", "Av. Gaona y Donato Álvarez, Caballito", -34.6165, -58.4562),
        PublicSpace("0b6c5f6e-0001-4000-8000-000000000010", "Parque Los Andes", "Av. Corrientes y Dorrego, Chacarita", -34.5870, -58.4497),
    ];

    private static Place PublicSpace(string id, string name, string address, double lat, double lng) => new()
    {
        Id = Guid.Parse(id),
        Name = name,
        Kind = PlaceKind.PublicSpace,
        Address = address,
        Location = new Point(lng, lat) { SRID = 4326 },
        Status = PlaceStatus.Approved,
        CreatedAt = SeededAt,
    };
}
