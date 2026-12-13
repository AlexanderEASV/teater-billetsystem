using Microsoft.EntityFrameworkCore;
using Teater.Api.Data;
using Teater.Api.Dtos;

namespace Teater.Api.Services;

public class PladskortService
{
    private readonly AppDbContext _db;

    public PladskortService(AppDbContext db)
    {
        _db = db;
    }

    public List<PladsDto>? HentPladskort(int opforelseId)
    {
        var opforelse = _db.Opforelser
            .Include(o => o.Forestilling)
            .FirstOrDefault(o => o.Id == opforelseId);

        if (opforelse == null)
        {
            return null;
        }

        var forestilling = opforelse.Forestilling!;
        var nu = DateTime.Now;

        var optagne = _db.Bestillingspladser
            .Where(bp => bp.OpforelseId == opforelseId)
            .Where(bp => bp.Bestilling!.Status != "Annulleret")
            .Where(bp => bp.Bestilling!.Status != "Reserveret" || bp.Bestilling!.UdloeberKl > nu)
            .Select(bp => bp.PladsId)
            .ToList();

        var pladser = _db.Pladser
            .Where(p => p.SalId == forestilling.SalId)
            .OrderBy(p => p.Omraade)
            .ThenBy(p => p.Raekke)
            .ThenBy(p => p.Nummer)
            .ToList();

        var resultat = new List<PladsDto>();

        foreach (var p in pladser)
        {
            decimal pris = forestilling.PrisC;
            if (p.Kategori == "A") pris = forestilling.PrisA;
            if (p.Kategori == "B") pris = forestilling.PrisB;
            resultat.Add(new PladsDto
            {
                Id = p.Id,
                Omraade = p.Omraade,
                Raekke = p.Raekke,
                Nummer = p.Nummer,
                Kategori = p.Kategori,
                Pris = pris,
                Optaget = optagne.Contains(p.Id)
            });
        }

        return resultat;
    }
}
