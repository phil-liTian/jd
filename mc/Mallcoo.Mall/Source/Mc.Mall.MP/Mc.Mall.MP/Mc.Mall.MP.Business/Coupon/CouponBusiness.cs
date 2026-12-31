using Mc.CardVoucher.ContractModel;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/10 18:00:59
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.MP.Business
{
    public  class CouponBusiness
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


        public async Task<CouponMsgRes> PutInRewardPlanList(ICouponService service, Promotion oldModel, Promotion newModel)
        {
            return await service.CouponPutIn(oldModel,newModel);
        }


        public async Task<CouponMsgRes> SendCoupon(ICouponService service,Promotion promotion, PromotionSign obj, UserCModel userInfo)
        {

            return await service.SendCoupon( promotion,  obj,  userInfo);
        }

    }
}
