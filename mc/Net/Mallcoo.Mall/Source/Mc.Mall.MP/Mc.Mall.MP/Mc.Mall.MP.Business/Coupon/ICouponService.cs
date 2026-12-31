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
*   创建时间：2018/5/11 11:58:11
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.MP.Business
{

    //public abstract class CouponService  建议后面用抽象更好,刚好适用于多种形态
    public  interface ICouponService
    {
        //public long MallID { get; set; }
        //public long UpdaterID { get; set; }
        //public string Updater { get; set; }

      Task< List<VoucherBonusViewModel>> GetDetails();

        /// <summary>
        /// 投放
        /// </summary>
        /// <param name="oldModel"></param>
        /// <param name="newModel"></param>
        /// <returns></returns>
       Task<CouponMsgRes> CouponPutIn(Promotion oldModel, Promotion newModel);


        Task<CouponMsgRes> SendCoupon(Promotion promotion, PromotionSign obj, UserCModel userInfo);

    }
    

}
