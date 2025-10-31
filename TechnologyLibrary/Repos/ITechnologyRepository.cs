using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public interface ITechnologyRepository
    {
        Task AddTechnologyAsync(Technology technology);
        Task<Technology> GetTechnologyByIdAsync(string technologyId);
        Task<List<Technology>> GetAllTechnologiesAsync();
        Task<List<Technology>> GetTechnologiesByLevelAsync(string level);
        Task<List<Technology>> GetTechnologiesByDurationAsync(int duration);
        Task UpdateTechnologyAsync(string technologyId, Technology technology);
        Task DeleteTechnologyAsync(string technologyId);
    }
}
