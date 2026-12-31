using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.Coupon
{
    /// <summary>
    /// CouponService
    /// </summary>
    public class CouponService
    {
        #region 实例化
        private static readonly Lazy<CouponService> _instance = new Lazy<CouponService>(() => new CouponService());
        public static CouponService Instance { get { return _instance.Value; } }


        #endregion


        /// <summary>
        /// 获取券配置（猫酷券2.0）
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<Mc.Coupon.API.ContractModel.DTO.V1.CouponConfigModel> GetCouponConfig(long mallId)
        {
            var parm = new Mc.Coupon.API.ContractModel.DTO.V1.GetCouponConfigParam();
            parm.mallID = mallId;

            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetCouponConfigAsync(parm);
            if (result.Code == Mc.Coupon.API.ClientCode.APIClientCode.Success)
            {
                return result.Data;
            }
            else
            {
                return null;
            }
        }

        /// <summary>
        /// 获取券系统配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<int> GetCouponSysType(long mallId)
        {
            int couponSysType = 1;//默认猫酷券

            var config = await GetCouponConfig(mallId);
            if (config !=null)
            {
                couponSysType = config.CouponSysType;
            }

            return couponSysType;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public async Task DealPromSign(IEnumerable<PromotionSign> list)
        {
            bool flag = true;
            int couponSysType = 1;

            foreach (var ps in list)
            {
                couponSysType = ps.CouponSysType;//await GetCouponSysType(ps.MallID);

                if (couponSysType == 1)//猫酷券
                {
                    flag = await MallcooCouponService.UpdateVerifyStatus(ps);
                    if (!flag) continue;
                }
                else if (couponSysType == 2)//集团券
                {
                    flag = await GroupCouponService.UpdateVerifyStatus(ps);
                    if (!flag) continue;
                }
            }
        }

    }
}
