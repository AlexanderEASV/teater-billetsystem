using Microsoft.AspNetCore.Identity;
using Teater.Api.Entities;


namespace Teater.Api.Data;

public static class SeedData
{
    public static void Seed(AppDbContext db)
    {
        if (!db.Medarbejdere.Any())
        {
            var hasher = new PasswordHasher<Medarbejder>();

            var birthe = new Medarbejder { Brugernavn = "birthe", Rolle = "Admin" };
            birthe.PasswordHash = hasher.HashPassword
                (birthe, "Teater2026!");

            var malik = new Medarbejder { Brugernavn = "malik", Rolle = "Admin" };
            malik.PasswordHash = hasher.HashPassword
                (malik, "Teater2026!");

            db.Medarbejdere.AddRange(birthe, malik);
            db.SaveChanges();
        }

        if (db.Sale.Any()) return; // Modtager vi allerede data, gør vi intet.

        var storeSal = new Sal { Navn = "Store Sal" };
        var lilleSal = new Sal { Navn = "Lille Sal" };
        db.Sale.AddRange(storeSal, lilleSal);

        // Store Sal, parkereret; R1-R16 x 18 pladser
        for (int raekke = 1; raekke <= 16; raekke++)
        {
            for (int nummer = 1; nummer <= 18; nummer++)
            {
                // Søjlen u-11
                if (raekke == 15 && (nummer == 9 || nummer == 10)) continue;

                string kategori = "B";
                if (raekke >= 5 && raekke <= 12) kategori = "A";
                if ((raekke == 14 || raekke == 16) && (nummer == 9 || nummer == 10)) kategori = "C";

                db.Pladser.Add(new Plads
                    { Sal = storeSal, Omraade = "Parket", Raekke = raekke, Nummer = nummer, Kategori = kategori });
            }
        }

        // Store Sal, balkon: B1-B8 x 12 pladser
        for (int raekke = 1; raekke <= 8; raekke++)
        {
            for (int nummer = 1; nummer <= 12; nummer++)
            {
                string kategori = raekke == 1 ? "B" : "C";
                db.Pladser.Add(new Plads
                    { Sal = storeSal, Omraade = "Balkon", Raekke = raekke, Nummer = nummer, Kategori = kategori });
            }
        }

        // Lille Sal: R1-R10 x 14 pladser, alle B
        for (int raekke = 1; raekke <= 10; raekke++)
        {
            for (int nummer = 1; nummer <= 14; nummer++)
            {
                db.Pladser.Add(new Plads
                    { Sal = lilleSal, Omraade = "Parket", Raekke = raekke, Nummer = nummer, Kategori = "B" });
            }
        }

        // To forestillinger fra casen
        var hamlet = new Forestilling
        {
            Sal = storeSal, Titel = "Hamlet - genopførelsen",
            Beskrivelse = "Sæsonens store premiere.",
            PrisA = 320,
            PrisB = 240,
            PrisC = 150,
            SalgAabent = true
        };

        var julekalender = new Forestilling
        {
            Sal = lilleSal, Titel = "Julekalender på scenen",
            Beskrivelse = "Familieforestilling for hele familien",
            PrisA = 320,
            PrisB = 240,
            PrisC = 150,
            SalgAabent = true
        };

        db.Forestillinger.AddRange(hamlet, julekalender);
        db.Opforelser.AddRange(
            new Opforelse { Forestilling = hamlet, Tidspunkt = new DateTime(2026, 12, 17, 19, 30, 0) },
            new Opforelse { Forestilling = hamlet, Tidspunkt = new DateTime(2026, 12, 18, 19, 30, 0) },
            new Opforelse { Forestilling = hamlet, Tidspunkt = new DateTime(2026, 12, 19, 19, 30, 0) },
            new Opforelse { Forestilling = julekalender, Tidspunkt = new DateTime(2026, 12, 19, 14, 0, 0) },
            new Opforelse { Forestilling = julekalender, Tidspunkt = new DateTime(2026, 12, 19, 16, 0, 0) },
            new Opforelse { Forestilling = julekalender, Tidspunkt = new DateTime(2026, 12, 20, 14, 0, 0) },
            new Opforelse { Forestilling = julekalender, Tidspunkt = new DateTime(2026, 12, 20, 16, 0, 0) }
        );

        db.SaveChanges(); // Gemmer det hele i databasen på en gang
    }
}