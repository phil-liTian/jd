using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Taskz.MPSend
{
    public class TupleUserItem
    {
        /// <summary>
        /// 投放信息
        /// </summary>
        public SendCouponUserInfo SendCouponUserInfo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 券ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 唯一
        /// </summary>
        public string GUID { get; set; }
    }

    /// <summary>
    /// 发送用户基本信息
    /// </summary>
    public class SendCouponUserInfo
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="userID">用户ID</param>
        /// <param name="nickName">用户昵称</param>
        /// <param name="cardNo">会员卡号</param>
        /// <param name="mobile">手机号</param>
        /// <param name="picmID">投放ID</param>
        public SendCouponUserInfo(long userID, string nickName, string cardNo, string mobile, long picmID)
        {
            this.UserID = userID;
            this.NickName = nickName;
            this.CardNo = cardNo;
            this.Mobile = mobile;
            this.PICMID = picmID;
        }
        #endregion
    }
}
