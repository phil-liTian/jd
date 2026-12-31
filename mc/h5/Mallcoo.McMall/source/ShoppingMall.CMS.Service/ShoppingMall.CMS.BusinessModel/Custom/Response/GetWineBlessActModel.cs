using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetWineBlessActModel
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
        /// 参与活动配置ID
        /// </summary>
        public long ActConfigID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string ActConfigRoundNo { get; set; }

        /// <summary>
        /// 单人领券上限
        /// </summary>
        public int UserLimitCount { get; set; }

        /// <summary>
        /// 发起人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 发起人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 发起人手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        ///是否分享官
        /// </summary>
        public bool IsDistributor { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        public DateTime FirstTime { get; set; }
        /// <summary>
        /// 最后一次发起时间
        /// </summary>
        public DateTime LastTime { get; set; }
        /// <summary>
        /// 最后一次接受祝福时间
        /// </summary>
        public DateTime? LastAcceptTime { get; set; }
        /// <summary>
        /// 接受祝福总数
        /// </summary>
        public int AcceptSum { get; set; }
        /// <summary>
        /// 祝福榜排序
        /// </summary>
        public int BlessSortNum { get; set; }
        /// <summary>
        /// 获得券数量
        /// </summary>
        public int GetCouponSum { get; set; }

        /// <summary>
        /// 活动开始时间
        /// </summary>
        public string ActStartTimeDesc { get; set; }

        /// <summary>
        /// 活动结束时间
        /// </summary>
        public string ActEndTimeDesc { get; set; }

        /// <summary>
        /// 活动状态
        /// </summary>
        public string ActStatus { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        public string FirstTimeDesc { get; set; }
    }
}
