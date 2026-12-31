using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MP.Business
{
    public class CouponMsgRes
    {

        public int code { get; set; }

        public string msg { get; set; }

        public List<RewardPlan> newRewardPlan { get; set; }

        public long CouponID { get; set; }

    }
}
