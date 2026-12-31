using Mc.Mall.GeneralEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Data.MongoRepositorys
{
    public interface IRegionRepository:IMongoRepository<Region, int>
    {
        /// <summary>
        /// 获取父级邮编
        /// </summary>
        /// <param name="regionId"></param>
        /// <returns></returns>
        Task<int> GetParentRegionCode(int regionId);
    }
}
