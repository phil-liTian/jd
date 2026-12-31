using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    public class BonusRollbackDModel:BaseModel
    {
        //
        // 摘要:
        //     此次回滚积分
        public double Bonus { get; set; }
        //
        // 摘要:
        //     当前积分
        public double CurrentBonus { get; set; }
    }
}
