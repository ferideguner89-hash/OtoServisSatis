using Microsoft.EntityFrameworkCore;
using OtoServisSatis.Data.Abstract;
using OtoServisSatis.Data.Migrations;
using OtoServisSatis.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OtoServisSatis.Data.Concrete
{
    public class CarRepository : Repository<Arac>, ICarRepository
    {
        public CarRepository(DatabaseContext context) : base(context)
        {
        }

        public async Task<Arac> GetCustomCar(int id)
        {
            return await _dbset.AsNoTracking().Include(x => x.Marka).FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Arac>> GetCustomCarList()
        {
            return await _dbset.AsNoTracking().Include(X => X.Marka).ToListAsync();
        }

     

        async Task<List<Arac>> ICarRepository.GetCustomCarList(Expression<Func<Arac, bool>> expression)
        {
            return await _dbset.Where(expression).AsNoTracking().Include(X => X.Marka).ToListAsync();
        }
    }
}
