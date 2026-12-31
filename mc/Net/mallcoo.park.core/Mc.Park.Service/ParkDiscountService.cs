using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;
using Mc.Park.ThirdParty.Util;
using Newtonsoft.Json.Linq;
using Mc.MVip.Contract.Param;
using Mc.MallCardHelper;
using Mc.Park.Service.ContractModel;

namespace Mc.Park.Service
{
    public class ParkDiscountService : BasicParkService
    {
        public async Task<GetParkDiscountRemain> GetParkDiscountRemainSum(long mallID,long pID,long UID,DateTime dt,decimal discountTopMinute)
        {
            GetParkDiscountRemain result = new GetParkDiscountRemain();
            result.Data = new ParkDiscountModel();

            DateTime temp = new DateTime(dt.Year, dt.Month, dt.Day);

            var list = await parkDiscountRepo.GetListAsync(x =>x.MallID == mallID && x.PID == pID && x.UID == UID && (x.CreateTime >= temp && x.CreateTime <= temp.AddDays(1)));
            if(list!=null && list.Count > 0)
            {
                decimal totalMinutes = 0;
                list.ForEach(x => { totalMinutes += x.DiscountMinutes; });
                if (totalMinutes > discountTopMinute)
                {
                    result.Data.DiscountMinutes = 0;
                }
                else
                {
                    result.Data.DiscountMinutes = discountTopMinute - totalMinutes;
                }

            }
            else
            {
                result.Data.DiscountMinutes = discountTopMinute;
            }
            return result;
        }


        public async Task<int> GetParkDiscountUsedCount(long mallID, long pID, long UID, DateTime dt)
        {
            int result = 0;

            DateTime temp = new DateTime(dt.Year, dt.Month, dt.Day);

            var list = await parkDiscountRepo.GetListAsync(x => x.MallID == mallID && x.PID == pID && x.UID == UID && (x.CreateTime >= temp && x.CreateTime <= temp.AddDays(1)));
            if (list != null && list.Count > 0)
            {
                result = list.Count;
            }
            return result;
        }
    }
}
