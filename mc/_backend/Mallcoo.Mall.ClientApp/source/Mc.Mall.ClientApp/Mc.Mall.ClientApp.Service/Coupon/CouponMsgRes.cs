using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/5/16 10:38:07
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Mall.ClientApp.Service
{
   public  class CouponMsgRes
    {

        public int code { get; set; }

        public string msg { get; set; }

        public List<RewardPlan> newRewardPlan { get; set; }

        public long CouponID { get; set; }

    }
}
