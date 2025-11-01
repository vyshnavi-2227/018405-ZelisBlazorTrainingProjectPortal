using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TechnologyLibrary.Models;

namespace TechnologyLibrary.Repos
{
    public class EFTechnologyRepository : ITechnologyRepository
    {
        ZelisTechnologyDBContext ctx = new ZelisTechnologyDBContext();
        public async Task AddTechnologyAsync(Technology technology)
        {
            try
            {
                await ctx.Technologies.AddAsync(technology);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }



        public async Task DeleteTechnologyAsync(int tid)
        {
            Technology tech2del = await GetTechnologyAsync(tid);
            try
            {
                ctx.Technologies.Remove(tech2del);
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException("No such technology  id");
            }
        }

        public async Task<List<Technology>> GetAllTechnologysAsync()
        {
            List<Technology> technologies = await ctx.Technologies.ToListAsync();
            return technologies;
        }

        public async Task<Technology> GetTechnologyAsync(int tid)
        {
            try
            {
                Technology technology = await (from t in ctx.Technologies where t.TechnologyId == tid select t).FirstAsync();
                return technology;
            }
            catch
            {
                throw new TechnologyException("Technology not found");
            }
        }

        public async Task<List<Technology>> GetTechnologyByLevelAsync(string level)
        {
            try
            {
                List<Technology> technology = await (from t in ctx.Technologies where t.TechLevel == level select t).ToListAsync();
                return technology;
            }
            catch
            {
                throw new TechnologyException("Technology not found");
            }
        }

        public async Task UpdateTechnologyAsync(int tid, Technology technology)
        {
            Technology tech2edit = await GetTechnologyAsync(tid);
            try
            {
                tech2edit.TechName = technology.TechName;
                tech2edit.TechLevel = technology.TechLevel;
                tech2edit.Duration = technology.Duration;
                await ctx.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new TechnologyException(ex.Message);
            }
        }
    }
}

    

