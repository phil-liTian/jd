using MallCoo.Framework.MongoDB;
using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum.Member;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 付费会员价格规格
    /// </summary>
    public class PriceSpecRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<PriceSpec, long>
    {
        /// <summary>
        /// 获取有效价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isRedeeming"></param>
        /// <param name="skuID"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetActivePriceSpecByCardLevel(long mallID,long cardLevelID,long skuID = 0)
        {
            List<PriceSpec> PriceSpecList = new List<PriceSpec>();

            //兑换码兑换时，仅返回对应卡级和价格规格信息
            if (skuID > 0)
            {
                PriceSpecList = await base.GetListAsync(A => A.ID == skuID);
            }
            else
            {
                PriceSpecList = await base.GetListAsync(A => (A.Active_StartTime == null || A.Active_StartTime < DateTime.Now)//生效开始时间小于当前时间的规格
                                                    && (A.Active_EndTime == null || A.Active_EndTime > DateTime.Now)//生效结束时间大于当前时间的规格
                                                    && (A.IsSaleOnClient == true)//C端购买为是的规格
                                                    && (A.Status == 1 && A.Del == false)
                                                    && (A.CardLevelID==cardLevelID)
                                                    &&(A.MallID==mallID));
            }

            return PriceSpecList.OrderByDescending(A => A.Rank).ToList();
        }

        /// <summary>
        /// 获取所有有效的价格规格
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="skuID"></param>
        /// <returns></returns>
        public async Task<List<PriceSpec>> GetAllActivePriceSpecList(long mallID,long skuID=0)
        {
            List<PriceSpec> PriceSpecList = new List<PriceSpec>();

            //兑换码兑换时，仅返回对应卡级和价格规格信息
            if (skuID > 0)
            {
                PriceSpecList = await base.GetListAsync(A => A.ID == skuID);
            }
            else
            {
                PriceSpecList = await base.GetListAsync(A => (A.Active_StartTime == null || A.Active_StartTime < DateTime.Now)//生效开始时间小于当前时间的规格
                                                    && (A.Active_EndTime == null || A.Active_EndTime > DateTime.Now)//生效结束时间大于当前时间的规格
                                                    && (A.IsSaleOnClient == true)//C端购买为是的规格
                                                    && (A.Status == 1 && A.Del == false)
                                                    && (A.MallID == mallID),x=>new { x.ID,x.CardLevelID,x.Rank});
            }

            return PriceSpecList.OrderByDescending(A => A.Rank).ToList();
        }


        /// <summary>
        /// 获取默认的价格规格
        ///  1. 初次购买
        ///  2. Active_StartTime, Active_EndTime有效
        /// </summary>
        /// <param name="mallID"></param>
        ///  <param name="skuID"></param>
        /// <returns></returns>
        public async Task<PriceSpec> GetDefaultPriceSpec(long mallID, long? cardLevelID)
        {

            PriceSpec priceSpec = null;
            if (cardLevelID.HasValue && cardLevelID.Value > 0)
            {
                priceSpec = await base.GetAsync(A => (A.Active_StartTime == null || A.Active_StartTime < DateTime.Now)//生效开始时间小于当前时间的规格
                                                            && (A.Active_EndTime == null || A.Active_EndTime > DateTime.Now)//生效结束时间大于当前时间的规格
                                                            && (A.IsSaleOnClient == true)//C端购买为是的规格
                                                            && (A.Status == 1 && A.Del == false)
                                                            && (A.MallID == mallID)
                                                            &&(A.CardLevelID==cardLevelID)
                                                            , null, x => x.Rank, SortType.Descending);
            }
            else
            {
                priceSpec = await base.GetAsync(A => (A.Active_StartTime == null || A.Active_StartTime < DateTime.Now)//生效开始时间小于当前时间的规格
                                                            && (A.Active_EndTime == null || A.Active_EndTime > DateTime.Now)//生效结束时间大于当前时间的规格
                                                            && (A.IsSaleOnClient == true)//C端购买为是的规格
                                                            && (A.Status == 1 && A.Del == false)
                                                            && (A.MallID == mallID)
                                                            , null, x => x.Rank, SortType.Descending);
            }

            return priceSpec;
        }
    }
}
