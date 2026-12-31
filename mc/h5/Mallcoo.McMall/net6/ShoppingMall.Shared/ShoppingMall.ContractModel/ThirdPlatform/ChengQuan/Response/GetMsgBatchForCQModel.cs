using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.ThirdPlatform.ChengQuan.Response
{

    /// <summary>
    /// 获取消息列表
    /// </summary>
    public class GetMsgBatchForCQModel
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public string MsgID { get; set; }

        /// <summary>
        /// 消息类型
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 消息时间 yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string CreateTime { get; set; }

        public GetMsgBatchForCQModel()
        {
        }

        public GetMsgBatchForCQModel(string msgID, int type, string content, DateTime createTime)
        {
            MsgID = msgID;
            Type = type;
            Content = content;
            CreateTime = createTime.ToString("yyyy-MM-dd HH:mm:ss");
        }
    }
}
