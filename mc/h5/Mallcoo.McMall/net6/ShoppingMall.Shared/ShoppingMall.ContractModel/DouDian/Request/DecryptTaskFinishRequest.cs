using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.DouDian
{
    /// <summary>
    /// 待处理的订单数据解密任务执行结束接口 入参
    /// </summary>
    public class DecryptTaskFinishRequest : RequestModel
    {
        /// <summary>
        /// 任务主键ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 任务是否执行成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 任务执行结果描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 解密接口返回Data的Json字符串
        /// </summary>
        public string ResponseJson { get; set; }
    }
}
