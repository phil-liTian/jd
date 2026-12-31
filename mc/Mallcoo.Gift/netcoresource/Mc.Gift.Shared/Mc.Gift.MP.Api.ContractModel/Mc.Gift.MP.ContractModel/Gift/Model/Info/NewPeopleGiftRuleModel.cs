using Mc.Gift.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class NewPeopleGiftRuleModel
    {
        /// <summary>
        /// 新人礼校验类型
        /// </summary>
        public NewPeopleGiftType NewPeopleGiftType { get; set; } = NewPeopleGiftType.Not;

        /// <summary>
        /// 开卡开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }

        /// <summary>
        /// 开卡结束时间  
        /// </summary>
        public DateTime? CreateEndTime { get; set; }

        /// <summary>
        /// 指定开卡天数
        /// </summary>
        public int? Day { get; set; }
    }
}
