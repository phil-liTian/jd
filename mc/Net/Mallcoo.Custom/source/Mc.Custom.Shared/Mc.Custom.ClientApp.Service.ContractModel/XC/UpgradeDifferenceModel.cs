using Mc.ClientUser.Enum;
using Mc.MVip.Contract.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    public class UpgradeDifferenceModel
    {
        /// <summary>
        /// 当前卡等级
        /// </summary>
        public CardLevel CurrCardLevel { get; set; }
        /// <summary>
        /// 当前卡title
        /// </summary>
        public string CurrCardTitle { get; set; }
        /// <summary>
        /// 目标卡等级
        /// </summary>
        public CardLevel AimsCardLevel { get; set; }
        /// <summary>
        /// 目标卡title
        /// </summary>
        public string AimsCardTitle { get; set; }

        public List<ClientUser.Service.ContractModel.GradeConditionModel> GradeConditionList { get; set; }
        /// <summary>
        /// 是否是最高等级
        /// </summary>
        public bool IsHighest { get; set; }
    }



    public class UpgradeDifferenceModelV2
    {
        /// <summary>
        /// 当前卡等级
        /// </summary>
        public CardLevel CurrCardLevel { get; set; }
        /// <summary>
        /// 当前卡title
        /// </summary>
        public string CurrCardTitle { get; set; }
        /// <summary>
        /// 目标卡等级
        /// </summary>
        public CardLevel AimsCardLevel { get; set; }
        /// <summary>
        /// 目标卡title
        /// </summary>
        public string AimsCardTitle { get; set; }

        public List<Mc.ClientUser.Service.ContractModel.GradeConditionModel> GradeConditionList { get; set; }
        /// <summary>
        /// 是否是最高等级
        /// </summary>
        public bool IsHighest { get; set; }
    }
}
