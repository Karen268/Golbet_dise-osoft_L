
// GolBet.Repositories/Implementations/MatchRepository.cs
using Golbet.Entities;
using Golbet.Entities.Enums;
using GolBet.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Golbet.Repositories.Data;

namespace GolBet.Repositories.Implementations;

public class MatchRepository : GenericRepository<Match>, IMatchRepository
{
    public MatchRepository(AppDbContext context) : base(context) { }

    //public Task<Match> AddAsync(Match entity)
    //{
    // throw new NotImplementedException();
    // }

    public async Task<IEnumerable<Match>> GetAllWithTeamsAsync(MatchStatus? status = null, string? search = null)
    {
        var query = _dbSet
            .Include(m => m.HomeTeam) //El include viene siendo un JOIN en SQL
            .Include(m => m.AwayTeam)
            .Where(m => m.IsActive)
            .AsNoTracking()
            .AsQueryable(); //El asQueryable es para poder aplicar filtros dinámicos, ya que el include devuelve un IQueryable y no un Ienumerable

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(m => m.HomeTeam.Name.Contains(search) || m.AwayTeam.Name.Contains(search));

        return await query.OrderBy(m => m.Date).ToListAsync();
    }

    public async Task<Match?> GetByIdWithDetailsAsync(int id)
        => await _dbSet
            .Include(m => m.HomeTeam)
            .Include(m => m.AwayTeam)
            .Include(m => m.Bets)
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id);

}
