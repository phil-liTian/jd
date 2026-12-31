using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ShoppingMall.ContractModel.DouDian
{
    /// <summary>
    /// 获取待处理的订单数据解密任务 接口回参
    /// </summary>
    public class GetDecryptTaskWaitModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 消息ID（幂等）
        /// </summary>
        public string MsgID { get; set; }

        /// <summary>
        /// 请求入参
        /// </summary>
        public string RequestJson { get; set; }
    }
}
