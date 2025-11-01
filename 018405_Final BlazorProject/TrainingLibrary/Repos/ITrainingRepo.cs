using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITrainingRepo
    {
        Task NewTrainingAsync(Training training);
        Task UpdateTrainingAsync(int id, Training training);
        Task DeleteTrainingAsync(int id);
        Task<Training> GetTrainingAsync(int id);
        Task<List<Training>> GetAllTrainingsAsync();
        Task<List<Training>> GetAllTrainingsByTrainerAsync(int trainerId);
        Task<List<Training>> GetAllTechnologiesInTrainingAsync(int techId);

        Task InsertTrainer(Trainer trainer);

        Task InsertTechnologies(Technology technology);
    }
}
