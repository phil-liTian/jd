using System;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.WineBlessAct.Response
{
    public class GetBlessSModel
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
        /// 祝福发起人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 祝福发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 祝福发起人头像
        /// </summary>
        public string HeadImg { get; set; }

        /// <summary>
        /// 祝福接受人昵称
        /// </summary>
        public string AcceptNickName { get; set; }

        /// <summary>
        /// 祝福语
        /// </summary>
        public string BlessMsg { get; set; }
        /// <summary>
        /// 祝福是否已经被接受
        /// </summary>
        public bool IsAccetpBless { get; set; }
        /// <summary>
        /// 祝福是否已被自己领取
        /// </summary>
        public bool IsMyselfAceepted { get; set; }
    }
}