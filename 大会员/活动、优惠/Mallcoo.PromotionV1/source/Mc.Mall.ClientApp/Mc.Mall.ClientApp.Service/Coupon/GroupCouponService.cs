using Mc.CardVoucher.ContractModel;
using Mc.Mall.Entity;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.CouponThird.API.ContractModel.DTO;
using Mc.Mall.Enum;

using Mc.CouponThird.Enum;
using Mc.CouponThird.ClientCode;
using Mc.ClientUser.Service.ContractModel;



/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/10 18:00:43
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.ClientApp.Service
{
    public class GroupCouponService : ICouponService
    {

        public GroupCouponService()
        {

        }

        public long MallID { get; set; }
        public long UpdaterID { get; set; }
        public string Updater { get; set; }

        public List<RewardPlan> RewardPlanList { get; set; }

        public GroupCouponService(List<RewardPlan> rewardPlanList)
        {
            RewardPlanList = rewardPlanList;
        }

        public GroupCouponService(long mallID, List<RewardPlan> rewardPlanList, long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
            RewardPlanList = rewardPlanList;
        }

        public GroupCouponService(long mallID,  long updaterID, string updater)
        {
            MallID = mallID;
            Updater = updater;
            UpdaterID = updaterID;
        }


        

    }
}
