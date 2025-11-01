using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public class EFTrainingRepo : ITrainingRepo
    {
        ZelisTrainingDBContext ctx = new ZelisTrainingDBContext();
        public async Task DeleteTrainingAsync(int id)
        {
            Training training = await GetTrainingAsync(id);
            try
            {
                ctx.Training.Remove(training);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Training>> GetAllTechnologiesInTrainingAsync(int techId)
        {
            try
            {
                List<Training> tech = await (from c in ctx.Training where c.TechnologyId == techId select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No technology found ");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<List<Training>> GetAllTrainingsAsync()
        {
            return await ctx.Training.ToListAsync();
        }

        public async Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerId)
        {
            try
            {
                List<Training> tech = await (from c in ctx.Training where c.TrainerId == trainerId select c).ToListAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Trainers found ");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task<Training> GetTrainingAsync(int id)
        {
            try
            {
                Training tech = await (from c in ctx.Training where c.TrainingId == id select c).FirstAsync();
                if (tech == null)
                {
                    throw new TrainingException("No Tarining found ");
                }
                return tech;
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task NewTrainingAsync(Training training)
        {
            try
            {
                await ctx.Training.AddAsync(training);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task UpdateTrainingAsync(int id, Training training)
        {
            Training training1 = await GetTrainingAsync(id);
            try
            {
                training1.TrainerId = training.TrainerId;
                training1.TechnologyId = training.TechnologyId;
                training1.StartDate = training.StartDate;
                training1.EndDate = training.EndDate;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task InsertTrainer(Trainer trainer)
        {
            try
            {
                ctx.Trainers.Add(trainer);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }

        public async Task InsertTechnologies(Technology technology)
        {
            try
            {
                ctx.Technologies.Add(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TrainingException(ex.Message);
            }
        }
    }
}
