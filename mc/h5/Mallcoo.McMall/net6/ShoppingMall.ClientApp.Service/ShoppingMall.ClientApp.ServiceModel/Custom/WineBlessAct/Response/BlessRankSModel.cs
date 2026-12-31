using System;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class BlessRankSModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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
        /// 发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 发起人头像
        /// </summary>
        public string HeadImg { get; set; }
    }
}