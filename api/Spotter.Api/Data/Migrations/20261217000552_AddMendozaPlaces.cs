using System;
using Microsoft.EntityFrameworkCore.Migrations;
using NetTopologySuite.Geometries;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Spotter.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddMendozaPlaces : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "places",
                columns: new[] { "Id", "Address", "CreatedAt", "CreatedById", "GooglePlaceId", "Kind", "Location", "Name", "Status" },
                values: new object[,]
                {
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000001"), "Av. Emilio Civit y Av. Boulogne Sur Mer, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8619 -32.8886)"), "Parque General San Martín (Portones)", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000002"), "Av. Libertador, Parque General San Martín, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.875 -32.8925)"), "Lago del Parque San Martín", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000003"), "Parque General San Martín, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8907 -32.8916)"), "Cerro de la Gloria", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000004"), "Patricias Mendocinas y Espejo, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8458 -32.8894)"), "Plaza Independencia", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000005"), "Montevideo y 9 de Julio, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8415 -32.8931)"), "Plaza España", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000006"), "Montevideo y Patricias Mendocinas, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8409 -32.8858)"), "Plaza Italia", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000007"), "Gutiérrez y 25 de Mayo, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8475 -32.8853)"), "Plaza Chile", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000008"), "España y Gutiérrez, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8382 -32.8889)"), "Plaza San Martín", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000009"), "Av. Mitre y Av. Las Heras, Mendoza", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.845 -32.879)"), "Parque Central", "Approved" },
                    { new Guid("0b6c5f6e-0002-4000-8000-000000000010"), "Perito Moreno y Rivadavia, Godoy Cruz", new DateTimeOffset(new DateTime(2026, 12, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), null, null, "PublicSpace", (NetTopologySuite.Geometries.Point)new NetTopologySuite.IO.WKTReader().Read("SRID=4326;POINT (-68.8445 -32.9268)"), "Plaza Departamental de Godoy Cruz", "Approved" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000001"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000002"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000003"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000004"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000005"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000006"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000007"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000008"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000009"));

            migrationBuilder.DeleteData(
                table: "places",
                keyColumn: "Id",
                keyValue: new Guid("0b6c5f6e-0002-4000-8000-000000000010"));
        }
    }
}
