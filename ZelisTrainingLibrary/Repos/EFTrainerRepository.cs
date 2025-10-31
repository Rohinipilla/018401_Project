using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public class EFTrainerRepository:ITrainerRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task AddTrainerAsync(Trainer trainer)
        {
            try
            {
                ctx.Add(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
