using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public class EFTrainingRepository : ITrainingRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();

        public async Task AddTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task AddTrainerAsync(Trainer trainer)
        {
            try
            {
                await ctx.AddAsync(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task AddTrainingAsync(Training training)
        {
            try
            {
                await ctx.AddAsync(training);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task DeleteTrainingAsync(string trainingId)
        {
            Training t2del = await GetTrainingByIdAsync(trainingId);

            try
            {
                ctx.Remove(t2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Training>> GetAllTrainingsAsync()
        {
            List<Training> trainings = await ctx.Trainings.ToListAsync();
            return trainings;
        }

        public async Task<Training> GetTrainingByIdAsync(string trainingId)
        {
            Training training = await (from t in ctx.Trainings where t.TrainingId == trainingId select t).FirstAsync();
            return training;
        }

        public async Task<List<Training>> GetTrainingsByTechnologyIdAsync(string technologyId)
        {
            List<Training> trainings = await (from t in ctx.Trainings where t.TechnologyId == technologyId select t).ToListAsync();
            return trainings;
        }

        public async Task<List<Training>> GetTrainingsByTrainerIdAsync(string trainerId)
        {
            List<Training> trainings = await (from t in ctx.Trainings where t.TrainerId == trainerId select t).ToListAsync();
            return trainings;
        }

        public async Task UpdateTrainingAsync(string trainingId, Training training)
        {
            Training t2update = await GetTrainingByIdAsync(trainingId);

            try
            {
                t2update.TrainerId = training.TrainerId;
                t2update.TechnologyId = training.TechnologyId;
                t2update.StartDate = training.StartDate;
                t2update.EndDate = training.EndDate;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
