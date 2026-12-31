using Mallcoo.Lib.Enum;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    public class ChangeScoreParam : BaseParam
    {
        //public long MallID { get; set; } //No incoming
        public MessageType MessageType { get; set; }//= MessageType.WMS;

        public string Mobile { get; set; }
        public string MallCardNo { get; set; }
        /// <summary>
        /// 当前积分
        /// </summary>
        public int CurScore { get; set; }
        /// <summary>
        /// 变动积分
        /// </summary>
        public int ChangeScore { get; set; }
        /// <summary>
        /// 变动时间
        /// </summary>
        public DateTime ChangeTime { get; set; }
        /// <summary>
        /// 积分事件
        /// </summary>
        public ScoreEvent ScoreEvent { get; set; }

        /// <summary>
        /// 消息发送时间
        /// </summary>
        public DateTime? SendTime { get; set; }

        /// <summary>
        /// 变更备注
        /// </summary>
        public string ChangeRemark { get; set; }

        public ChangeScoreParam()
        {
            MessageType = MessageType.WMS;
        }
    }
}
