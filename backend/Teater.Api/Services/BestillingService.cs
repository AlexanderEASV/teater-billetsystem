using Microsoft.EntityFrameworkCore;
using Teater.Api.Data;
using Teater.Api.Dtos;
using Teater.Api.Entities;

namespace Teater.Api.Services;

public class BestillingService
{
    private readonly AppDbContext _db;

    public BestillingService(AppDbContext db)
    {
        _db = db;
    }

    public ReservationSvarDto Reserver(ReservationDto dto)
    {
        var opforelse = _db.Opforelser.FirstOrDefault(o => o.Id == dto.OpforelseId);

        if (opforelse == null)
        {
            return new ReservationSvarDto { Status = "IkkeFundet" };
        }

        var bestilling = new Bestilling
        {
            OpforelseId = dto.OpforelseId,
            Status = "Reserveret",
            UdloeberKl = DateTime.Now.AddMinutes(10)
        };

        _db.Bestillinger.Add(bestilling);

        return GemPlads(bestilling, dto.PladsId);
    }

    private ReservationSvarDto GemPlads(Bestilling bestilling, int pladsId)
    {
        var opforelse = _db.Opforelser
            .Include(o => o.Forestilling)
            .First(o => o.Id == bestilling.OpforelseId);
        var forestilling = opforelse.Forestilling!;

        bool pladsFindes = _db.Pladser
            .Any(p => p.Id == pladsId && p.SalId == forestilling.SalId);
        if (!forestilling.SalgAabent || !pladsFindes)
        {
            return new ReservationSvarDto { Status = "IkkeFundet" };
        }

        var eksisterende = _db.Bestillingspladser
            .Include(bp => bp.Bestilling)
            .FirstOrDefault(bp => bp.OpforelseId == bestilling.OpforelseId && bp.PladsId == pladsId);
        if (eksisterende != null)
        {
            var gammel = eksisterende.Bestilling!;
            bool udloebet = gammel.Status == "Reserveret" && gammel.UdloeberKl <= DateTime.Now;
            bool annulleret = gammel.Status == "Annulleret";

            if (udloebet || annulleret)
            {
                _db.Bestillingspladser.Remove(eksisterende);
            }
            else
            {
                return new ReservationSvarDto { Status = "Optaget" };
            }
        }

        _db.Bestillingspladser.Add(new BestiltPlads
        {
            Bestilling = bestilling,
            OpforelseId = bestilling.OpforelseId,
            PladsId = pladsId
        });

        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            return new ReservationSvarDto { Status = "Optaget" };
        }

        return new ReservationSvarDto
        {
            Status = "OK",
            BestillingId = bestilling.Id,
            UdloeberKl = bestilling.UdloeberKl
        };
    }

    public ReservationSvarDto TilfoejPlads(int bestillingId, int pladsId)
    {
        var bestilling = _db.Bestillinger.FirstOrDefault(b => b.Id == bestillingId);
        if (bestilling == null)
        {
            return new ReservationSvarDto { Status = "IkkeFundet" };
        }

        if (bestilling.Status != "Reserveret" || bestilling.UdloeberKl <= DateTime.Now)
        {
            return new ReservationSvarDto { Status = "Udloebet" };
        }

        return GemPlads(bestilling, pladsId);
    }

    public bool FjernPlads(int bestillingId, int pladsId)
    {
        var bestiltPlads = _db.Bestillingspladser
            .FirstOrDefault(bp => bp.BestillingId == bestillingId && bp.PladsId == pladsId);

        if (bestiltPlads == null)
        {
            return false;
        }

        _db.Bestillingspladser.Remove(bestiltPlads);
        _db.SaveChanges();
        return true;
    }

    public BestillingDto? HentBestilling(int bestillingId)
    {
        var bestilling = _db.Bestillinger
            .Include(b => b.Opforelse)
            .ThenInclude(o => o!.Forestilling)
            .FirstOrDefault(b => b.Id == bestillingId);
        if (bestilling == null)
        {
            return null;
        }

        var opforelse = bestilling.Opforelse!;
        var forestilling = opforelse.Forestilling!;

        var bestiltePladser = _db.Bestillingspladser
            .Include(bp => bp.Plads)
            .Where(bp => bp.BestillingId == bestillingId)
            .ToList();

        var dto = new BestillingDto()
        {
            BestillingId = bestillingId,
            Bestillingsnummer = bestilling.Bestillingsnummer,
            Status = bestilling.Status,
            ForestillingTitel = forestilling.Titel,
            Tidspunkt = opforelse.Tidspunkt,
            UdloeberKl = bestilling.UdloeberKl,
        };

        foreach (var bp in bestiltePladser)
        {
            var plads = bp.Plads!;

            decimal pris = forestilling.PrisC;
            if (!bp.ErBarn && plads.Kategori == "A") pris = forestilling.PrisA;
            if (!bp.ErBarn && plads.Kategori == "B") pris = forestilling.PrisB;

            dto.Pladser.Add(new PladsDto
            {
                Id = plads.Id,
                Omraade = plads.Omraade,
                Raekke = plads.Raekke,
                Nummer = plads.Nummer,
                Kategori = plads.Kategori,
                Pris = pris,
                Optaget = true
            });

            dto.TotalPris = dto.TotalPris + pris;
        }

        return dto;
    }

    public string Godkend(int bestillingId, GodkendDto dto)
    {
        var bestilling = _db.Bestillinger.FirstOrDefault(b => b.Id == bestillingId);

        if (bestilling == null)
        {
            return "IkkeFundet";
        }

        if (bestilling.Status != "Reserveret" || bestilling.UdloeberKl <= DateTime.Now)
        {
            return "Udloebet";
        }

        var bestiltePladser = _db.Bestillingspladser
            .Where(bp => bp.BestillingId == bestillingId)
            .ToList();

        if (bestiltePladser.Count == 0)
        {
            return "IngenPladser";
        }

        foreach (var bp in bestiltePladser)
        {
            bp.ErBarn = dto.BoernePladsIder.Contains(bp.PladsId);
        }

        bestilling.Navn = dto.Navn;
        bestilling.Telefon = dto.Telefon;
        bestilling.Status = "Betales ved afhentning";
        bestilling.Bestillingsnummer = LavBestillingsnummer();

        _db.SaveChanges();
        return "OK";
    }

    private string LavBestillingsnummer()
    {
        var random = new Random();
        string nummer;

        do
        {
            nummer = "KLT-" + random.Next(10000, 100000);
        } while (_db.Bestillinger.Any(b => b.Bestillingsnummer == nummer));

        return nummer;
    }

    public string Annuller(int bestillingId)
    {
        var bestilling = _db.Bestillinger.FirstOrDefault(b => b.Id == bestillingId);
        if (bestilling == null)
        {
            return "IkkeFundet";
        }

        if (bestilling.Status != "Reserveret")
        {
            return "KanIkkeAnnulleres";
        }

        var bestiltePladser = _db.Bestillingspladser
            .Where(bp => bp.BestillingId == bestillingId)
            .ToList();

        _db.Bestillingspladser.RemoveRange(bestiltePladser);
        bestilling.Status = "Annulleret";

        _db.SaveChanges();
        return "OK";
    }
}