using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 保存 消息推送接口入参
    /// </summary>
    public class SaveMessageConfigRequest
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 消息配置
        /// </summary>
        public List<MessageConfigModel> Configs { get; set; }

        public SaveMessageConfigRequest()
        {
            Configs = new List<MessageConfigModel>();
        }
    }

    public class MessageConfigModel
    {
        /// <summary>
        /// 消息推送模板类型 1 提前多少天& 提前少小时   2 仅提前少小时
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public ClientMessageType MessageType { get; set; }

        /// <summary>
        /// 推送类型 1 提前多少天 2 提前少小时
        /// </summary>
        public int PushType { get; set; }

        /// <summary>
        /// 多少天 
        /// </summary>
        public int Days { get; set; }

        /// <summary>
        /// 多少小时
        /// </summary>
        public int Hours { get; set; }

        /// <summary>
        /// 时间点
        /// </summary>
        public string Time { get; set; }
    }
}
