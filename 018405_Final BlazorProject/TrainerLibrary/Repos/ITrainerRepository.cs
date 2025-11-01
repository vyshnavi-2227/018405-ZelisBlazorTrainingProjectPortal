using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainerLibrary.Models;

namespace TrainerLibrary.Repos
{
    public interface ITrainerRepository
    {
        Task AddTrainerAsync(Trainer trainer);
        Task<Trainer> GetTrainerByIdAsync(int trainerId);
        Task<List<Trainer>> GetAllTrainersAsync();
        Task UpdateTrainerAsync(int trainerId, Trainer trainer);
        Task DeleteTrainerAsync(int trainerId);
        Task<List<Trainer>>GetTrainerByTypeAsync(string type);
    }
}
