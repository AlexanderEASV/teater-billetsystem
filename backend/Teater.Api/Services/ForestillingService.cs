using Microsoft.EntityFrameworkCore;
using Teater.Api.Data;
using Teater.Api.Dtos;
using Teater.Api.Entities;

namespace Teater.Api.Services;

public class ForestillingService
{
    private readonly AppDbContext _db;

    public ForestillingService(AppDbContext db)
    {
        _db = db;
    }

    public List<ForestillingDto> HentAlle()
    {
        var forestillinger = _db.Forestillinger
            .Include(f => f.Sal)
            .Where(f => f.SalgAabent)
            .ToList();

        var resultat = new List<ForestillingDto>();

        foreach (var f in forestillinger)
        {
            var datoer = _db.Opforelser
                .Where(o => o.ForestillingId == f.Id)
                .OrderBy(o => o.Tidspunkt)
                .Select(o => o.Tidspunkt)
                .ToList();

            resultat.Add(new ForestillingDto
            {
                Id = f.Id,
                Titel = f.Titel,
                Beskrivelse = f.Beskrivelse,
                SalNavn = f.Sal!.Navn,
                Datoer = datoer,
                HarLedigeBilletter = true
            });
        }

        return resultat;
    }

    public List<OpforelseDto> HentOpforelser(int forestillingId)
    {
        return _db.Opforelser
            .Where(o => o.ForestillingId == forestillingId)
            .OrderBy(o => o.Tidspunkt)
            .Select(o => new OpforelseDto
            {
                Id = o.Id,
                Tidspunkt = o.Tidspunkt
            })
            .ToList();
    }

    public bool SaetSalg(int forestillingId, bool aaben)
    {
        var forestilling = _db.Forestillinger.FirstOrDefault(f => f.Id == forestillingId);
        if (forestilling == null)
        {
            return false;
        }

        forestilling.SalgAabent = aaben;
        _db.SaveChanges();
        return true;
    }

    public int OpretForestilling(OpretForestillingDto dto)
    {
        var forestilling = new Forestilling
        {
            Titel = dto.Titel,
            Beskrivelse = dto.Beskrivelse,
            SalId = dto.SalId,
            PrisA = dto.PrisA,
            PrisB = dto.PrisB,
            PrisC = dto.PrisC,
            SalgAabent = false
        };
        _db.Forestillinger.Add(forestilling);

        foreach (var tidspunkt in dto.Tidspunkter)
        {
            _db.Opforelser.Add(new Opforelse { Forestilling = forestilling, Tidspunkt = tidspunkt });
        }

        _db.SaveChanges();
        return forestilling.Id;
    }

    public List<AdminForestillingDto> HentAlleTilAdmin()
    {
        return _db.Forestillinger
            .OrderBy(f => f.Titel)
            .Select(f => new AdminForestillingDto
            {
                Id = f.Id,
                Titel = f.Titel,
                SalNavn = f.Sal!.Navn,
                SalgAabent = f.SalgAabent
            })
            .ToList();
    }
}