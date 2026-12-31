using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class WineBlessDetailModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 祝福Code，GUID格式
        /// </summary>
        public string BlessCode { get; set; }
        /// <summary>
        /// 参与活动配置ID
        /// </summary>
        public long ActConfigID { get; set; }
        /// <summary>
        /// 活动期数标识
        /// </summary>
        public string ActConfigRoundNo { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 祝福发起人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 祝福发起人用户中心昵称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 祝福发起人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 祝福接受人ID
        /// </summary>
        public long AcceptUID { get; set; }

        /// <summary>
        /// 祝福接受人昵称
        /// </summary>
        public string AcceptNickName { get; set; }

        /// <summary>
        /// 祝福接收人用户中心昵称
        /// </summary>
        public string AcceptUserName { get; set; }

        /// <summary>
        /// 祝福接受人手机号
        /// </summary>
        public string AcceptMobile { get; set; }

        /// <summary>
        /// 祝福发起时间
        /// </summary>
        public DateTime FirstTime { get; set; }

        /// <summary>
        /// 祝福发起时间
        /// </summary>
        public string FirstTimeDesc { get; set; }

        /// <summary>
        /// 祝福收下时间
        /// </summary>
        public DateTime? FirstAcceptTime { get; set; }

        /// <summary>
        /// 祝福收下时间
        /// </summary>
        public string FirstAcceptTimeDesc { get; set; }

        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }

        /// <summary>
        /// 祝福是否已经被接受
        /// </summary>
        public bool IsAccetpBless { get; set; }

        /// <summary>
        /// 祝福发起人是否获得券
        /// </summary>
        public bool IsGetCoupon { get; set; }
        /// <summary>
        /// 祝福接受人是否获得券
        /// </summary>
        public bool IsAcceptBless { get; set; }
    }
}
