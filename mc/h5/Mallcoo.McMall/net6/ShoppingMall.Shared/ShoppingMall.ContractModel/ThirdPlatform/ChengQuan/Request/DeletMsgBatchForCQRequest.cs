using ShoppingMall.ContractModel.ThirdPlatform.Request;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Request
{
    public class DeletMsgBatchForCQRequest: BaseForVirtualRequest
    {

        /// <summary>
        /// 消息id集合
        /// </summary>
        public List<string> MsgIdList { get; set; }
    }
}
