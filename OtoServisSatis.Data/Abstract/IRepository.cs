using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace OtoServisSatis.Data.Abstract
{
    public interface IRepository<T>where T :class 

    {
        List<T> GetAll();
        List<T> GetAll(Expression<Func<T,bool>>expression);
        T Get(Expression<Func<T, bool>> expression);
        T Find(int id);
        void Add(T entity);

        void update(T entity);
        void delete(T entity);
        int Save();
        Task<T> FindAsync(int id);
        Task<T> GetAsync(Expression<Func<T, bool>> expression);
       Task <List<T>> GetAllAsync();
        Task<List<T>> GetAllASync(Expression<Func<T, bool>> expression);
        Task AddASync(T entity);

        Task<int> SaveAsync();



    }
}
