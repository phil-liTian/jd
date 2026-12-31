using Mc.ClientUser.Entity;
using Mc.ClientUser.ThirdPartAgent.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    /// <summary>
    /// 积分更改
    /// </summary>
    public class BonusUpdateDModel : BaseModel
    {
        /// <summary>
        /// 会员卡数据
        /// </summary>
        public Mc.ClientUser.Entity.MallCard MallCard { get; set; }
        /// <summary>
        /// 会员卡当前卡等级ID(积分前会员等级)
        /// </summary>
        public long CardTypeID { get; set; }
    }
}
