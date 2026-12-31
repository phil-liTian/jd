using ShoppingMall.Enum.other;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.Request
{

    /// <summary>
    /// 获取通知消息
    /// </summary>
    public class GetMsgBatchForCQRequest: BaseForVirtualRequest
    {

        /// <summary>
        /// 消息类型集合 
        /// </summary>
        public List<SubMessageType> TypeList { get; set; }
    }
}
