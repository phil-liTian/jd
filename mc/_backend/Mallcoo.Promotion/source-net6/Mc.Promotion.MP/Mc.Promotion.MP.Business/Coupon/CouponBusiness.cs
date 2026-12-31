using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.PromotionMPl.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Activity = Mc.Mall.Entity.Promotion;

namespace Mc.Promotion.MP.Business
{
    public class CouponBusiness
    {
        #region 实例化
        static readonly object locker = new object();
        private static CouponBusiness _instance = null;
        public static CouponBusiness Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (locker)
                    {
                        if (_instance == null)
                            _instance = new CouponBusiness();
                    }
                }
                return _instance;
            }
        }
        #endregion
        public async Task<List<VoucherBonusViewModel>> GetCouponDetails(ICouponService service)
        {

            return await service.GetDetails();

        }


        public async Task<CouponMsgRes> PutInRewardPlanList(ICouponService service, Activity oldModel, Activity newModel)
        {
            return await service.CouponPutIn(oldModel, newModel);
        }


        public async Task<CouponMsgRes> SendCoupon(ICouponService service, Activity promotion, PromotionSign obj, UserCModel userInfo)
        {

            return await service.SendCoupon(promotion, obj, userInfo);
        }

    }
}
