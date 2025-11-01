using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Acc_Software_Database_2022.Commander
{
     interface ICommander<TEntity>
    {
        void Insert_Data(TEntity entity);
        void Update_Data(TEntity entity);
        void Delete_Data(TEntity entity);
        IEnumerable<TEntity> GetAll();
        IEnumerable<TEntity> GetBy(Expression<Func<TEntity , bool>> P);
        IEnumerable<TEntity> MAX_ID(Expression<Func<TEntity , bool>> P);

    }
}
