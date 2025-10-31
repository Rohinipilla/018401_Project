using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public interface ITrainerRepository
    {
        Task AddTrainerAsync(Trainer trainer);
        Task<Trainer> GetTrainerByIdAsync(string trainerId);
        Task<List<Trainer>> GetAllTrainersAsync();

        Task<List<Trainer>> GetTrainersByTypeAsync(string type);
        Task UpdateTrainerAsync(string trainerId, Trainer trainer);
        Task DeleteTrainerAsync(string trainerId);
    }
}
