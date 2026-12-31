using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Response
{
    /// <summary>
    ///  
    /// </summary>
    public class ChatModel
    {
        /// <summary>
        /// 当前回话唯一标识
        /// </summary>
        public string Id { get; set; }

        /// <summary>
        /// 是否结束
        /// </summary>
        public bool Finish { get; set; }

        /// <summary>
        /// 回复内容
        /// </summary>
        public List<ChoiceModel> Choices { get; set; }

        /// <summary>
        /// 接口描述信息
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 用户订单号
        /// </summary>
        public long OrderID { get; set; }

        public ChatModel()
        {
            Choices=new List<ChoiceModel>();
        }
    }
}
