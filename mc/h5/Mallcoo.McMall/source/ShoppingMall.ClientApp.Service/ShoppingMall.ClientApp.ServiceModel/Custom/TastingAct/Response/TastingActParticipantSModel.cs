using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.TastingAct.Response
{
    /// <summary>
    /// 酒局活动参与人Model
    /// </summary>
    public class TastingActParticipantSModel
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会活动ID（WineActivity.ID）
        /// </summary>
        public long TaID { get; set; }

        /// <summary>
        /// 参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 参与人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 参与人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
    }
}
