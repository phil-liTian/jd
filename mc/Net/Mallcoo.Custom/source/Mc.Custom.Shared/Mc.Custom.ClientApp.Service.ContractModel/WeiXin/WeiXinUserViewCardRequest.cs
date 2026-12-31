using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinUserViewCardRequest : BusinessSourceModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 事件类型，user_view_card
        /// </summary>
        public int Event { get; set; }
        /// <summary>
        /// 卡券ID
        /// </summary>
        public string CardId { get; set; }
        /// <summary>
        /// 商户自定义code值。非自定code推送为空串
        /// </summary>
        public string UserCardCode { get; set; }
        /// <summary>
        /// 消息类型，event
        /// </summary>
        public int MsgType { get; set; }
        public string Encrypt { get; set; }
        public int MsgId { get; set; }
        /// <summary>
        /// 开发者微信号
        /// </summary>
        public string ToUserName { get; set; }
        /// <summary>
        /// 发送方帐号（一个OpenID）
        /// </summary>
        public string FromUserName { get; set; }
        /// <summary>
        /// 消息创建时间
        /// </summary>
        public string CreateTime { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},UserCardCode:{UserCardCode}";
        }
    }
}
