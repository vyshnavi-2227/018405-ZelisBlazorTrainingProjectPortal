using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrainingLibrary.Models;

namespace TrainingLibrary.Repos
{
    public interface ITraineeRepo
    {
        Task NewTraineeAsync(Trainee trainee);
        Task UpdateTraineeAsync(int Tid, int eid, Trainee trainee);
        Task DeleteTraineeAsync(int id, int eid);
        Task<Trainee> GetTraineeAsync(int id, int eid);
        Task<List<Trainee>> GetAllTraineesAsync();
        Task<List<Trainee>> GetTraineesByStatusAsync(string status);
        Task<List<Trainee>> GetAllTrainingByTraineeAsync(int Tid);
        Task<List<Trainee>> GetAllTraineesByEmployeeAsync(int eid);

        Task InsertEmployee(Employee employee);

    }
}
