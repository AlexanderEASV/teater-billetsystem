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
}