using NetTopologySuite.Geometries;
using Spotter.Api.Domain;

namespace Spotter.Api.Data;

/// <summary>
/// Seed data shipped with the migrations. Places are public spaces in Buenos Aires
/// and Mendoza with approximate coordinates, used to exercise distance queries.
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

        // Mendoza
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000001", "Parque General San Martín (Portones)", "Av. Emilio Civit y Av. Boulogne Sur Mer, Mendoza", -32.8886, -68.8619),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000002", "Lago del Parque San Martín", "Av. Libertador, Parque General San Martín, Mendoza", -32.8925, -68.8750),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000003", "Cerro de la Gloria", "Parque General San Martín, Mendoza", -32.8916, -68.8907),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000004", "Plaza Independencia", "Patricias Mendocinas y Espejo, Mendoza", -32.8894, -68.8458),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000005", "Plaza España", "Montevideo y 9 de Julio, Mendoza", -32.8931, -68.8415),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000006", "Plaza Italia", "Montevideo y Patricias Mendocinas, Mendoza", -32.8858, -68.8409),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000007", "Plaza Chile", "Gutiérrez y 25 de Mayo, Mendoza", -32.8853, -68.8475),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000008", "Plaza San Martín", "España y Gutiérrez, Mendoza", -32.8889, -68.8382),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000009", "Parque Central", "Av. Mitre y Av. Las Heras, Mendoza", -32.8790, -68.8450),
        PublicSpace("0b6c5f6e-0002-4000-8000-000000000010", "Plaza Departamental de Godoy Cruz", "Perito Moreno y Rivadavia, Godoy Cruz", -32.9268, -68.8445),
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
