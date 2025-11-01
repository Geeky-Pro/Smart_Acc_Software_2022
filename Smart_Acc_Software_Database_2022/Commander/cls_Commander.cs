using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Acc_Software_Database_2022.Commander
{
    public class cls_Commander<TEntity> : ICommander<TEntity> where TEntity : class
    {
        SMART_ACC_DB_2022Entities Context = new SMART_ACC_DB_2022Entities();
        
        //inserting method for insert data by entity
        public void Insert_Data(TEntity entity)
        {
            Context.Set<TEntity>().Add(entity);
            Context.SaveChanges();
        }

        //updating method for update data by entity
        public void Update_Data(TEntity entity)
        {
            Context.Set<TEntity>().AddOrUpdate(entity);
            Context.SaveChanges();
        }

        //deleting method for delete data by entity
        public void Delete_Data(TEntity entity)
        {
            Context.Set<TEntity>().Remove(entity);
            Context.SaveChanges();
        }

        //selecting method for select data by entity [ select* ]
        public IEnumerable<TEntity> GetAll()
        {
            return Context.Set<TEntity>().ToList();
        }

        //selecting method for select data with expression [ select .. where p ]
        public IEnumerable<TEntity> GetBy(Expression<Func<TEntity, bool>> P)
        {
            return Context.Set<TEntity>().Where(P);
        }

        //selecting method for select data with expression [ select max(id) where p ]
        public IEnumerable<TEntity> MAX_ID(Expression<Func<TEntity, bool>> P)
        {
            return Context.Set<TEntity>().Where(P);
        }
    }
}
