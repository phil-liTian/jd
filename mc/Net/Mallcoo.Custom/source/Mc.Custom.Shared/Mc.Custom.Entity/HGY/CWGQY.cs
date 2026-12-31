using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.HGY
{
    /// <summary>
    /// 花果园储物柜权益
    /// </summary>
    public class CWGQY:LBaseMPEntity
    {
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public List<long> CardIds { get; set; }
        /// <summary>
        /// 周
        /// </summary>
        public List<int> Weeks { get; set; }
        /// <summary>
        /// 每天次数
        /// </summary>
        public int DayNum { get; set; }
        /// <summary>
        /// 每次时长
        /// </summary>
        public int TimeLong { get; set; }
    }
}
