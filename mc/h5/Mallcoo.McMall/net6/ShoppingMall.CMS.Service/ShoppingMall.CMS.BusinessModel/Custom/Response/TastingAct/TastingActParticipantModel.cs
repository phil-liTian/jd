using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取酒局活动对应的参与人列表 接口回参Model
    /// </summary>
    public class TastingActParticipantModel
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
        /// 品鉴会酒局ID（TastingActivity.ID）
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
        /// 组局人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public string CreateTime { get; set; }
    }
}
