using System;

namespace Mc.ClientUser.Service.ContractModel
{

    public class DouyinMemberCardCreateRequest : RequestModel
    {

        /// <summary>
        /// 抖音用户的唯一标记id；
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 商家抖音来客品牌户 id，类似于集团ID
        /// </summary>
        public string AccountId { get; set; }

        /// <summary>
        /// 用户绑定手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 门店Id
        /// </summary>
        public string PoiId { get; set; }

        /// <summary>
        /// 抖音主播ID
        /// </summary>
        public string DouYinId { get; set; }
    }
}