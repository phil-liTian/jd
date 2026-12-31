using System;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class MyBlessSModel
    {
        /// <summary>
        /// 祝福唯一Code
        /// </summary>
        public string BlessCode { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string HeadImg { get; set; }
        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }
        /// <summary>
        /// 祝福是否已经被接受
        /// </summary>
        public bool IsAcceptBless { get; set; }
        /// <summary>
        /// 祝福收下时间
        /// </summary>
        public DateTime? AcceptTime { get; set; }
        /// <summary>
        /// 祝福是否获得券
        /// </summary>
        public bool IsGetCoupon { get; set; }
        /// <summary>
        /// 活动是否已结束
        /// </summary>
        public bool IsActFinished { get; set; }
    }
}