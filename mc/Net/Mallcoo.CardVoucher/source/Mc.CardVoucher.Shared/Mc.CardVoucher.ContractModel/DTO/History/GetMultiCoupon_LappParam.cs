using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 多券领取接口【C端接口】
    /// </summary>
    public class GetMultiCoupon_LappParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallID { get; set; }
        /// <summary>
        /// 投放券模板ID集合
        /// </summary>
        public List<long> picmIDList { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long userID { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string userName { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string nickName { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string mobile { get; set; }

        /// <summary>
        /// 领取平台类型
        /// </summary>
        public OPType getType { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState receiveState { get; set; }

        /// <summary>
        /// 事务ID【非必传】
        /// </summary>
        public string bussinessID { get; set; }

        /// <summary>
        /// 是否启用追踪ID[一旦启用请使用【PicmIDAndTraceID】字段，【picmIDList】字段将要失效]
        /// </summary>
        public bool IsTraceID { get; set; }

        /// <summary>
        /// Key:追踪ID + Value：投放ID
        /// </summary>
        public Dictionary<string, long> PicmIDAndTraceID { get; set; }

        /// <summary>
        /// 券变更渠道
        /// </summary>
        public CouponChangeChannel ChangeChannel { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetMultiCoupon_LappParam()
        {
            IsTraceID = false;
            bussinessID = null;
            PicmIDAndTraceID = new Dictionary<string, long>();
        }
    }
}
