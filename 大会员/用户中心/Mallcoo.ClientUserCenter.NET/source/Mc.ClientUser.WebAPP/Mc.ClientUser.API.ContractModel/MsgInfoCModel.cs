using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class MsgInfoCModel
    {
        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        public string MsgId { get; set; }

        /// <summary>
        /// 发送时间
        /// </summary>
        public DateTime SendDate { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
    }

    public class GetMsgInfoByIDRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 消息ID
        /// </summary>
        public string MsgID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},id:{1}", MallID.ToString(), MsgID);
        }
    }

    public class GetMsgInfoByIDResponse : ResponseModel<MsgInfoCModel>
    {

    }
}
