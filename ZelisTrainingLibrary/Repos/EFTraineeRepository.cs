using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;
using ZelisTrainingLibrary.Repos;

namespace ZelisTrainingLibrary.Repos
{
    public class EFTraineeRepository : ITraineeRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();

        public async Task AddEmployee(Employee employee)
        {
            try
            {
                await ctx.Employees.AddAsync(employee);
                await ctx.SaveChangesAsync();
            }
            catch(TrainingException ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task AddTraineeAsync(Trainee trainee)
        {
            try
            {
                await ctx.Trainees.AddAsync(trainee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task DeleteTraineeAsync(string trainingId, string empId)
        {
            Trainee trainee2del = await GetTraineeAsync(trainingId, empId);
            try
            {
                ctx.Remove(trainee2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            List<Trainee> trainees = await ctx.Trainees.ToListAsync();
            return trainees;
        }

        public async Task<Trainee> GetTraineeAsync(string trainingId, string empId)
        {
            Trainee trainee = await (from e in ctx.Trainees where e.TrainingId == trainingId && e.EmpId == empId select e).FirstAsync();
            return trainee;
        }

        public async Task<List<Trainee>> GetTraineesByEmpIdAsync(string empId)
        {
            List<Trainee> trainee = await (from e in ctx.Trainees where e.EmpId == empId select e).ToListAsync();
            return trainee;
        }

        public async Task<List<Trainee>> GetTraineesByStatusAsync(string status)
        {
            List<Trainee> trainees = await (from e in ctx.Trainees where e.Status == status select e).ToListAsync();
            return trainees;
        }

        public async Task<List<Trainee>> GetTraineesByTrainingIdAsync(string trainingId)
        {
            List<Trainee> trainees = await (from e in ctx.Trainees where e.TrainingId == trainingId select e).ToListAsync();
            return trainees;
        }

        public async Task UpdateTraineeStatusAsync(string trainingId, string empId, Trainee trainee)
        {
            Trainee trainee2update = await GetTraineeAsync(trainingId, empId);
            try
            {
                trainee2update.Status = trainee.Status;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
