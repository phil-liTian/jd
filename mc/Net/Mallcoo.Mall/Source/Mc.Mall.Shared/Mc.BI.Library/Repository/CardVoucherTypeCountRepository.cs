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
    public class CardVoucherTypeCountRepository : BIBaseRepositoryAsync_Mongo<CardVoucherTypeCount, string>
    {

        /// <summary>
        /// GetListByDate
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="startDate"></param>
        /// <param name="endDate"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherTypeCount>> GetListByDate(long mallID, DateTime? startDate = null, DateTime? endDate = null)
        {
            var listType = new List<int>() { 1,2,3,4,5,7};

            var filter = Filter.Where(x=>x.MallID==mallID && listType.Contains(x.Type) && x.DateType==1 &&x.RecieveCount!=null &&x.VerificateCount!=null);

            if (startDate.HasValue)
            {
                filter = filter & Filter.Where(x => x.Date >= startDate.Value);
            }
            if (endDate.HasValue)
            {
                filter = filter & Filter.Where(x => x.Date <= endDate.Value);
            }

            return await base.GetListAsync(filter);
        }


    }
}
