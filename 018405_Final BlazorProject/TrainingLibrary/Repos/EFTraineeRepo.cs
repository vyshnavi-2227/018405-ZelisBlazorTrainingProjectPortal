using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTraineeRepo : ITraineeRepo
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task DeleteTraineeAsync(int id, int eid)
        {
            Trainee training = await GetTraineeAsync(id, eid);
            try
            {
                ctx.Trainees.Remove(training);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }

        }

        public async Task<List<Trainee>> GetAllTraineesAsync()
        {
            return await ctx.Trainees.ToListAsync();
        }

        public async Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.EmpId == eid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Employee found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Trainee>> GetAllTrainingByTraineeAsync(int Tid)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.TrainingId == Tid select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Tarinings found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<Trainee> GetTraineeAsync(int id, int eid)
        {
            try
            {
                Trainee tech = await (from c in ctx.Trainees where c.EmpId == eid && c.TrainingId == id select c).FirstAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainee Found");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Trainee>> GetTraineesByStatusAsync(string status)
        {
            try
            {
                List<Trainee> tech = await (from c in ctx.Trainees where c.Status == status select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainee found based on Status");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task NewTraineeAsync(Trainee trainee)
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

        public async Task UpdateTraineeAsync(int Tid, int eid, Trainee trainee)
        {
            Trainee trainee1 = await GetTraineeAsync(Tid, eid);
            try
            {
                trainee1.Status = trainee.Status;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task InsertEmployee(Employee employee)
        {
            try
            {
                ctx.Employees.Add(employee);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

    }
}
