using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.YouFang
{
    /// <summary>
    /// 悠方会员积分修改记录
    /// </summary>
    public class YFModifyBonusLog : LBaseMPEntity
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 本次修改积分值
        /// </summary>
        public double ModifyBonus { get; set; }
        /// <summary>
        /// 修改后积分值
        /// </summary>
        public double CurrentBonus { get; set; }
        /// <summary>
        /// 是否成功
        /// </summary>
        public bool IsSuc { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string Exception { get; set; }
    }
}
