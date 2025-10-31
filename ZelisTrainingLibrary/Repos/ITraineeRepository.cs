using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public interface ITraineeRepository
    {
        Task AddTraineeAsync(Trainee trainee);
        Task<Trainee> GetTraineeAsync(string trainingId, string empId);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task<List<Trainee>> GetTraineesByTrainingIdAsync(string trainingId);
        Task<List<Trainee>> GetTraineesByEmpIdAsync(string empId);
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task UpdateTraineeStatusAsync(string trainingId, string empId, Trainee trainee);
        Task DeleteTraineeAsync(string trainingId, string empId);
        Task AddEmployee(Employee employee);
    }
}
