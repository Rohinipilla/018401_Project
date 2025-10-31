using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EmployeeLibrary.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLibrary.Repos
{
    public class EFEmployeeRepository : IEmployeeRepository
    {
        ZelisEmployeeDBContext ctx = new ZelisEmployeeDBContext();

        
        public async Task AddEmployeeAsync(Employee employee)
        {
            try
            {
                ctx.Add(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }
       
        public async Task UpdateEmployeeAsync(string empId, Employee employee)
        {
            Employee emp2update = await (from e in ctx.Employees where e.EmpId == empId select e).FirstAsync();
            try
            {
                emp2update.EmpName = employee.EmpName;
                emp2update.Designation = employee.Designation;
                emp2update.Email = employee.Email;
                emp2update.Phone = employee.Phone;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task DeleteEmployeeAsync(string empId)
        {
            Employee emp2del = await GetEmployeeByIdAsync(empId);

            try
            {
                ctx.Employees.Remove(emp2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new EmployeeException(ex.Message);
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            List<Employee> employees = await ctx.Employees.ToListAsync();
            return employees;
        }

        public async Task<Employee> GetEmployeeByIdAsync(string empId)
        {
            Employee employee = (from e in ctx.Employees where e.EmpId == empId select e).First();
            return employee;
        }

        public async Task<List<Employee>> GetEmployeesByDesignationAsync(string designation)
        {
            List<Employee> employees = await (from e in ctx.Employees where e.Designation == designation select e).ToListAsync();

            return employees;
        }

        
    }
}
