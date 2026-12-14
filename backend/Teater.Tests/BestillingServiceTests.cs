using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Teater.Api.Data;
using Teater.Api.Dtos;
using Teater.Api.Services;

namespace Teater.Tests;

public class BestillingServiceTests
{
    private AppDbContext LavDataBase()
    {
        var forbindelse = new SqliteConnection("DataSource=:memory:");
        forbindelse.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(forbindelse)
            .Options;

        var db = new AppDbContext(options);
        db.Database.EnsureCreated();
        SeedData.Seed(db);
        return db;
    }

    [Fact]
    public void Samme_plads_kan_ikke_reserveres_to_gange()
    {
        //Arrange
        var db = LavDataBase();
        var service = new BestillingService(db);
        var dto = new ReservationDto { OpforelseId = 1, PladsId = 81 };

        // Act 
        var foerste = service.Reserver(dto);
        var anden = service.Reserver(dto);

        // Assert
        Assert.Equal("OK", foerste.Status);
        Assert.Equal("Optaget", anden.Status);
    }

    [Fact]
    public void Udloebet_reservation_frigiver_pladser()
    {
        //Arrange
        var db = LavDataBase();
        var service = new BestillingService(db);
        var dto = new ReservationDto { OpforelseId = 1, PladsId = 81 };
        var foerste = service.Reserver(dto);

        var bestilling = db.Bestillinger.First(b => b.Id == foerste.BestillingId);
        bestilling.UdloeberKl = DateTime.Now.AddMinutes(-1);
        db.SaveChanges();
        
        // Act
        var anden = service.Reserver(dto);

        // Assert
        Assert.Equal("OK", anden.Status);
    }

    [Fact]
    public void Udloebet_reservation_kan_ikke_godkendes()
    {
        //Arrange
        var db = LavDataBase();
        var service = new BestillingService(db);
        var svar = service.Reserver(new ReservationDto { OpforelseId = 1, PladsId = 81 });
        var bestilling = db.Bestillinger.First(b => b.Id == svar.BestillingId);
        bestilling.UdloeberKl = DateTime.Now.AddMinutes(-1);
        db.SaveChanges();

        // Act 
        var resultat = service.Godkend(svar.BestillingId, new GodkendDto { Navn = "Test", Telefon = "12345678" });

        // Assert
        Assert.Equal("Udloebet", resultat);    }
}    