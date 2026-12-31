using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WS
{
    public class MisRequest
    {
        public string memberId { get; set; }
        public string orgCode { get; set; }
        /// <summary>
        /// 券状态
        /// enable:可使用
        /// used:已使用
        /// expired:已过期
        /// </summary>
        public string state { get; set; }
        /// <summary>
        /// 券类型
        /// coupon:优惠券
        /// discount:折扣券
        /// parking:停车券
        /// cash:活动券
        /// gift:礼品券
        /// </summary>
        public string type { get; set; }
        public List<string> typeList { get; set; }
        public List<string> excludeIssueSubType { get; set; }
    }


    public class MisResponse<T>
    {
        public string status { get; set; }
        public string message { get; set; }
        public T data { get; set; }

        public bool Success()
        {
            return status == "0000";
        }

    }
    public class MisData
    {
        public List<CategoryPackages> categoryPackages { get; set; }
        public long num { get; set; }
        public string state { get; set; }
        public string type { get; set; }
    }
    public class CategoryPackages
    {
        public string categoryCode { get; set; }
        public string categoryName { get; set; }
        public List<MISCoupon> coupons { get; set; }
    }
    public class MISCoupon
    {
        /// <summary>
        /// 余额
        /// </summary>
        public long? amount { get; set; }
        /// <summary>
        /// 业务类型互斥规则
        /// </summary>
        public List<string> businessMutexTypes { get; set; }
        /// <summary>
        /// 业务类型
        /// </summary>
        public string businessType { get; set; }
        /// <summary>
        /// 券类型code
        /// </summary>
        public string categoryCode { get; set; }
        /// <summary>
        /// 券类型id
        /// </summary>
        public string categoryId { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string code { get; set; }
        /// <summary>
        /// 折扣
        /// </summary>
        public double? discount { get; set; }
        /// <summary>
        /// 起始有效期
        /// </summary>
        public string effectBegin { get; set; }
        /// <summary>
        /// 结束有效期
        /// </summary>
        public string effectEnd { get; set; }
        /// <summary>
        /// 初始面值
        /// </summary>
        public double? facedAmt { get; set; }
        /// <summary>
        /// 券图片Key
        /// </summary>
        public string fileKey { get; set; }
        /// <summary>
        /// 是否固定面额
        /// </summary>
        public bool? @fixed { get; set; }
        /// <summary>
        /// 冻结金额
        /// </summary>
        public double? frozenAmount { get; set; }
        /// <summary>
        /// 是否冻结Y:冻结 N:未冻结
        /// </summary>
        public string hasFrozen { get; set; }
        /// <summary>
        /// 是否可转赠
        /// -1:不可转赠
        /// 0：可转赠
        /// </summary>
        public string isRegifted { get; set; }
        /// <summary>
        /// 来源发放类型
        /// </summary>
        public string issueSubType { get; set; }
        /// <summary>
        /// 限制转赠次数，最大值99
        /// </summary>
        public int? limitRegiftedNum { get; set; }
        /// <summary>
        /// 会员id
        /// </summary>
        public string memberId { get; set; }
        /// <summary>
        /// 券名称
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 组织代码
        /// </summary>
        public string orgCode { get; set; }
        /// <summary>
        /// 所属活动名称
        /// </summary>
        public string ownerActivity { get; set; }
        /// <summary>
        /// 剩余可转赠次数
        /// </summary>
        public string remainRegiftedNum { get; set; }
        /// <summary>
        /// 券描述
        /// </summary>
        public string remark { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public string state { get; set; }
        /// <summary>
        /// 使用范围
        /// </summary>
        public string storeCode { get; set; }
        /// <summary>
        /// 券功能
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// 卡券使用条件金额
        /// </summary>
        public string useLimitAmount { get; set; }
    }
}
