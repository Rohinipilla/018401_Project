using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public class EFTechnologyRepository : ITechnologyRepository
    {
        ZelisTechnologyDBContext ctx = new ZelisTechnologyDBContext();
        public async Task AddTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task DeleteTechnologyAsync(string technologyId)
        {
            Technology tech2del = await GetTechnologyByIdAsync(technologyId);

            try
            {
                ctx.Remove(tech2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }

        public async Task<List<Technology>> GetAllTechnologiesAsync()
        {
            List<Technology> technologies = ctx.Technologies.ToList();
            return technologies;
        }

        public async Task<List<Technology>> GetTechnologiesByDurationAsync(int duration)
        {
            List<Technology> technologies = await (from e in ctx.Technologies where e.Duration == duration select e).ToListAsync();
            return technologies;
        }

        public async Task<List<Technology>> GetTechnologiesByLevelAsync(string level)
        {
            List<Technology> technologies = await (from e in ctx.Technologies
                                                   where e.Level == level
                                                   select e)
                                          .ToListAsync();

            return technologies;
        }

        public async Task<Technology> GetTechnologyByIdAsync(string technologyId)
        {
            Technology technology = (from e in ctx.Technologies where e.TechnologyId == technologyId select e).First();

            return technology;
        }

        public async Task UpdateTechnologyAsync(string technologyId, Technology technology)
        {
            Technology tech2update = await GetTechnologyByIdAsync(technologyId);

            try
            {
                tech2update.TechnologyName = technology.TechnologyName;
                tech2update.Level = technology.Level;
                tech2update.Duration = technology.Duration;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }
    }
}
