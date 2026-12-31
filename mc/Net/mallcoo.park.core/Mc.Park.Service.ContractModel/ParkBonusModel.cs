using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ParkBonusModel
    {
        /// <summary>
        /// 积分抵扣类型 0|积分抵扣金额  1|积分抵扣时长
        /// </summary>
        public int DeductionType { get; set; }

        /// <summary>
        /// 积分抵扣字典
        /// </summary>
        public Dictionary<string, double> BonusDic { get; set; }

        /// <summary>
        /// 积分换算规则 多少积分换算X时长(0：分钟|1：小时)
        /// </summary>
        public int BonusConvertTimeUnit { get; set; }

        /// <summary>
        /// 返回消息
        /// </summary>
        public string Message { get; set; }
    }

    public class ParkBonusResponse : ResponseModel<ParkBonusModel>
    {

    }
}
