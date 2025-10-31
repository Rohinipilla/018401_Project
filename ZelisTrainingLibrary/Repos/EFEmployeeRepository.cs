using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ZelisTrainingLibrary.Models;

namespace ZelisTrainingLibrary.Repos
{
    public class EFEmployeeRepository : IEmployeeRepository
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task AddEmployeeAsync(Employee employee)
        {
            try
            {
                ctx.Add(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
