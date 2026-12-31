using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class MsgAuthApplyRecordRepository : ShoppingMallBaseRepository_Mongo<MsgAuthApplyRecord, long>
    {

        public MsgAuthApplyRecord GetOne(Expression<Func<MsgAuthApplyRecord, bool>> filterExp)
        {
            var project = Projection.Include(x => x.AuthApplyId);
            return this.Get(filterExp, projection: project);
        }
    }
}
