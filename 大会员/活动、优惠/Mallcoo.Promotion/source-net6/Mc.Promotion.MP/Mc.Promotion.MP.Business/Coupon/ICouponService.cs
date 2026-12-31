using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.PromotionMPl.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ActEntity = Mc.Mall.Entity.Promotion;


namespace Mc.Promotion.MP.Business
{
    public interface ICouponService
    {
        //public long MallID { get; set; }
        //public long UpdaterID { get; set; }
        //public string Updater { get; set; }

        Task<List<VoucherBonusViewModel>> GetDetails();

        /// <summary>
        /// 投放
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="newModel"></param>
        /// <returns></returns>
        Task<CouponMsgRes> CouponPutIn(ActEntity oldModel, ActEntity newModel);


        Task<CouponMsgRes> SendCoupon(ActEntity promotion, PromotionSign obj, UserCModel userInfo);

    }


}
