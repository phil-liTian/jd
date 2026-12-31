using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.HL
{
    public class GetRewardListRequest:RequestModel
    {
        public long MallID { get; set; }
        public long UID { get; set; }
        public int PhoneCountryCode { get; set; } = 86;//国家电话代码
        public string MobileNumber { get; set; }
        public int RewardType { get; set; }
        /// <summary>
        /// 100000000	全部
        ///100000001 	积分换礼
        ///100000002	会员课堂
        /// </summary>
        public int RewardUse { get; set; }
        public string RewardName { get; set; }
        public string SubjectCategoryCode { get; set; }
        public int IsPromotion { get; set; }
        public int MinPoint { get; set; }
        public int MaxPoint { get; set; }
        public string ApplytoTier { get; set; }
        public string BeginDate { get; set; }
        public string EndDate { get; set; }
        public long PageIndex { get; set; }
        public long PageSize { get; set; }
        public string OrderField { get; set; }
        public string OrderType { get; set; }
        public List<string> RewardDetailTypeName { get; set; } //详细分类名称  Array 否   需传入通过2.8.查询奖赏主题分类接口获取的详细分类名称文本
        public int IncludeUnavailable { get; set; }


    }
}
