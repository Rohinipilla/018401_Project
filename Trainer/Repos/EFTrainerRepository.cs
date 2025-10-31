using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public class EFTrainerRepository : ITrainerRepository
    {
        ZelisTrainerDBContext ctx = new ZelisTrainerDBContext();
        public async Task AddTrainerAsync(Trainer trainer)
        {
            try
            {
                ctx.Add(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }

        public async Task DeleteTrainerAsync(string trainerId)
        {
            Trainer trainer2del = await GetTrainerByIdAsync(trainerId);
            try
            {
                ctx.Remove(trainer2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }

        public async Task<List<Trainer>> GetAllTrainersAsync()
        {
            List<Trainer> trainers = await ctx.Trainers.ToListAsync();
            return trainers;
        }

        public async Task<Trainer> GetTrainerByIdAsync(string trainerId)
        {
            Trainer trainer = (from t in ctx.Trainers where t.TrainerId == trainerId select t).First();
            return trainer;
        }

        public async Task<List<Trainer>> GetTrainersByTypeAsync(string type)
        {
            List<Trainer> trainers = await (from t in ctx.Trainers where t.Type == type select t).ToListAsync();
            //List<Trainer> trainers =  await ctx.Trainers.Where(t => t.Type == type).ToListAsync();
            return trainers;
        }

        public async Task UpdateTrainerAsync(string trainerId, Trainer trainer)
        {
            Trainer trainer2Update = await GetTrainerByIdAsync(trainerId);

            try
            {
                trainer2Update.TrainerName = trainer.TrainerName;
                trainer2Update.Type = trainer.Type;
                trainer2Update.Email = trainer.Email;
                trainer2Update.Phone = trainer.Phone;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainerException(ex.Message);
            }
        }
    }
}
