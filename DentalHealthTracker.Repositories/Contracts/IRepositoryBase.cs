using System.Linq.Expressions;

namespace DentalHealthTracker.Repositories.Contracts
{
    public interface IRepositoryBase<T>             //T generic tip, yerine herhangi bir entity gelebilir
    {
        IQueryable<T> FindAll(bool trackChanges); //getir, trackChanges: veritabanı değişikliği kaydetsin mi?
        T? FindByCondition(                         //şarta göre getir
            Expression<Func<T, bool>> expression,
            bool trackChanges);

        void Create(T entity);          //oluştur
        void Update(T entity);          //güncelle
        void Delete(T entity);          //sil

    }
}