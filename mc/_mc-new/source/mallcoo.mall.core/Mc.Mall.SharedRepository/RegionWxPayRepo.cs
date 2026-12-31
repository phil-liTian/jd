using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class RegionWxPayRepo : SPMallBaseRepository_Mongo<GeneralEntity.RegionWxPay, long>
    {
        public void InsertBatchAsync(List<GeneralEntity.RegionWxPay> list, WriteConcern w1)
        {
            base.InsertBatch(list, w1);
        }
    }
}
