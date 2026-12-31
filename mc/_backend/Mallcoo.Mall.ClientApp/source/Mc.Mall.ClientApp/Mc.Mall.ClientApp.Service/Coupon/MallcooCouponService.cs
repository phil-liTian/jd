
using Mc.Mall.Entity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CouponThird.API.ContractModel.DTO;

using Mc.CouponThird.Enum;
using Mc.CouponThird.ClientCode;
using Mc.Coupon.API.ContractModel.DTO.V1.PutIn;
using Mc.ClientUser.Service.ContractModel;

/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/11 13:44:55
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.ClientApp.Service
{
    public class MallcooCouponService : ICouponService
    {
        // 

        public long MallID { get; set; }
        public long UpdaterID { get; set; }
        public string Updater { get; set; }
        public List<RewardPlan> RewardPlanList { get; set; }

        public MallcooCouponService()
        {

        }
        public MallcooCouponService(List<RewardPlan> rewardPlanList) 
        {
            RewardPlanList = rewardPlanList;
        }

        public MallcooCouponService(long mallID, long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
        }




    }
}
