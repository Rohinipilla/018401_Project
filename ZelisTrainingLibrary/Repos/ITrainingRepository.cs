using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public interface ITrainingRepository
    {
        Task AddTrainingAsync(Training training);

        Task AddTechnologyAsync(Technology technology);
        Task AddTrainerAsync(Trainer trainer);
        Task<Training> GetTrainingByIdAsync(string trainingId);
        Task<List<Training>> GetAllTrainingsAsync();
        Task<List<Training>> GetTrainingsByTrainerIdAsync(string trainerId);
        Task<List<Training>> GetTrainingsByTechnologyIdAsync(string technologyId);
        Task UpdateTrainingAsync(string trainingId, Training training);
        Task DeleteTrainingAsync(string trainingId);
    }
}
