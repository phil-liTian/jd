using Mc.BI.Library.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Repository;

namespace Mc.BI.Library.Repository
{
    public class MallRepository : MallBaseRepository_Mongo<Mc.BI.Library.Entity.Mall, long>
    {

        /// <summary>
        /// GetList
        /// </summary>
        /// <returns></returns>
        public List<Mc.BI.Library.Entity.Mall> GetList()
        {
            var filter = Filter.Where(x=>x.ID>0);

            return base.GetList(filter);
        }


    }
}
