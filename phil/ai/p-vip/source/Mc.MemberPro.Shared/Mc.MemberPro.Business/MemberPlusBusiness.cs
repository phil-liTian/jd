using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Business
{
    /// <summary>
    /// 付费会员 通用类
    /// </summary>
    public class MemberPlusBusiness
    {
        #region GetInstance
        private static Lazy<MemberPlusBusiness> _lazy = new Lazy<MemberPlusBusiness>(() => { return new MemberPlusBusiness(); });
        public static MemberPlusBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private MemberPlusBusiness() { }
        #endregion

        #region 将内部的 付费会员状态，转换成其它业务系统能简易识别的状态
        /// <summary>
        /// 将内部的 付费会员状态，转换成其它业务系统能简易识别的状态
        /// </summary>
        /// <param name="memberPlus">付费会员实体</param>
        /// <returns></returns>
        public Code.Common.MemberPlusStatusC ChangeStatusToExternal(MemberPlus memberPlus)
        {
            //没找到付费会员信息时，表示该用户从未购买过付费会员
            if (memberPlus == null)
            {
                return Code.Common.MemberPlusStatusC.Never;
            }
            //已冻结
            if (memberPlus.Status == 0)
            {
                return Code.Common.MemberPlusStatusC.Freeze;
            }
            //内部的付费会员状态转换为外部的付费会员状态
            switch (memberPlus.MemberPlusStatus)
            {
                case MemberPlusStatus.Expire:
                    return Code.Common.MemberPlusStatusC.Expire;
                case MemberPlusStatus.Take_Effect:
                    //可能不会即时过期，所以此处加上过期时间与当前时间的比较
                    if (memberPlus.ExpireTime <= DateTime.Now)
                    {
                        return Code.Common.MemberPlusStatusC.Expire;
                    }
                    return Code.Common.MemberPlusStatusC.Take_Effect;
                case MemberPlusStatus.Un_Effect:
                    return Code.Common.MemberPlusStatusC.Un_Effect;
                case MemberPlusStatus.Lost_Effect:
                    return Code.Common.MemberPlusStatusC.Lost_Effect;
            }

            return Code.Common.MemberPlusStatusC.Never;
        }
        #endregion


        #region 券码加星号
        /// <summary>
        /// 券码加星号
        /// </summary>
        /// <param name="vcode"></param>
        /// <returns></returns>
        public static string VCodeToAsterisk(string vcode)
        {
            if (string.IsNullOrWhiteSpace(vcode))
            {
                return "";
            }

            string start = vcode.Substring(0, 1);
            string end = vcode.Substring(vcode.Length - 1, 1);

            return $"{start}********{end}";
        }
        #endregion


        #region 生成退款单号
        /// <summary>
        /// 生成退款单号
        /// </summary>
        /// <param name="userID"></param>
        /// <returns></returns>
        public static string GetRefundNo(long userID)
        {
            long timestamp = GenerateBusiness.GetNowTimestamp();
            string userIDStr = (userID % 10000).ToString("x").PadLeft(4, '0');
            string randomStr = (new Random().Next(1, 9999)).ToString().PadLeft(4, '0');

            return $"MOR{timestamp.ToString("x")}{userIDStr}{GenerateBusiness.ProcessId}{randomStr}";
        }
        #endregion
    }
}
