using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public interface ITechnologyRepository
    {
        Task AddTechnologyAsync(Technology technology);
        Task UpdateTechnologyAsync(int tid, Technology technology);
        Task DeleteTechnologyAsync(int tid);
        Task<List<Technology>> GetAllTechnologysAsync();
        Task<Technology> GetTechnologyAsync(int tid);
        Task<List<Technology>> GetTechnologyByLevelAsync(string level);
    }
}
