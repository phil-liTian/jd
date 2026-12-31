using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.MallCardUpDeCenter.Model
{
    public class MallCardUpDeModel
    {
        /// <summary>
        /// 是否发生升级
        /// </summary>
        public bool IsUp { get; set; }
        /// <summary>
        /// 调级之前卡等级
        /// </summary>
        public string CardTypeBefore { get; set; }
        /// <summary>
        /// 调级之后卡等级
        /// </summary>
        public string CardTypeAfter { get; set; }

        /// <summary>
        /// 总积分/消费
        /// </summary>
        public double TotalNumber { get; set; }
        /// <summary>
        /// 当前卡等级
        /// </summary>
        public long CurrentMemberCardConfigID { get; set; }


    }
}
