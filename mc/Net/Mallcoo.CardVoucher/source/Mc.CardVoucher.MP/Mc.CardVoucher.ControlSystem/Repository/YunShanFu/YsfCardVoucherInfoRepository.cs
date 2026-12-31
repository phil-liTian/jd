using Mc.CardVoucher.ControlSystem.Entity.YunShanFu;
using Mc.CardVoucher.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ControlSystem.Repository.YunShanFu
{
    /// <summary>
    /// 云闪付券表仓储
    /// </summary>
    public class YsfCardVoucherInfoRepository : YunShanFuCouponBaseRepository_Mongo<CardVoucherInfo, long>
    {
        /// <summary>
        /// 获取一批指定券码的券
        /// </summary>
        /// <param name="vcodes"></param>
        /// <returns></returns>
        public async Task<List<CardVoucherInfo>> GetListByVCodes(IEnumerable<string> vcodes)
        {
            var filter = Filter.Where(x => vcodes.Contains(x.VCode));
            return await GetListAsync(filter);
        }

        /// <summary>
        /// 给云闪付内部券码字段赋值
        /// </summary>
        /// <param name="vcode"></param>
        /// <param name="couponCd"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCouponCd(string vcode, string couponCd)
        {
            var filter = Filter.Where(x => x.VCode == vcode);
            var update = Update.Set(x => x.CouponCd, couponCd);

            UpdateResult result = await UpdateOneAsync(filter, update, false, WriteConcern.Acknowledged);
            return result.ModifiedCount == 1;
        }

        /// <summary>
        /// 给云闪付内部券码字段赋值、以及更新券状态
        /// </summary>
        /// <param name="vcode"></param>
        /// <param name="couponCd"></param>
        /// <returns></returns>
        public async Task<bool> UpdateCouponCdAndUseState(string vcode, string couponCd, UseCouponState useState)
        {
            var filter = Filter.Where(x => x.VCode == vcode);
            var update = Update.Set(x => x.CouponCd, couponCd).Set(x => x.UseState, useState).Set(x => x.UpdateTime, DateTime.Now);

            UpdateResult result = await UpdateOneAsync(filter, update, false, WriteConcern.Acknowledged);
            return result.ModifiedCount == 1;
        }
    }
}
