using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Util
{
    public static class MemberPlusStatusHelper
    {
        public static Tuple<int?, MemberPlusStatus?> GetPlusStatusPair(int? extStaus)
        {
            int? status = null;
            MemberPlusStatus? plusStatus = null;

            if (extStaus == null)
            {
                return new Tuple<int?, MemberPlusStatus?>(status, plusStatus);
            }

            switch (extStaus)
            {
                case -1000://冻结
                    status = 0;
                    break;

                case (int)MemberPlusStatus.Take_Effect://生效中
                    status = 1;
                    plusStatus = MemberPlusStatus.Take_Effect;
                    break;

                case (int)MemberPlusStatus.Expire://已过期
                    status = 1;
                    plusStatus = MemberPlusStatus.Expire;
                    break;
                case (int)MemberPlusStatus.Un_Effect: //未生效
                    status = 1;
                    plusStatus = MemberPlusStatus.Un_Effect;
                    break;
                case (int)MemberPlusStatus.Lost_Effect: //已生效
                    status = 1;
                    plusStatus = MemberPlusStatus.Lost_Effect;
                    break;
                default:
                    break;
            }

            return new Tuple<int?, MemberPlusStatus?>(status, plusStatus);
        }

        public static MemberPlusStatus? GetPlusStatus(int? extStaus)
        {
            if (!extStaus.HasValue || extStaus.Value == -1000)//这里的-1000是已冻结
            {
                return null;
            }
            MemberPlusStatus status;
            if (System.Enum.TryParse(extStaus.Value.ToString(), out status))
            {
                return status;
            }
            else
            {
                return null;
            }
        }

        public static int? GetStatus(int? extStaus)
        {
            if (extStaus == -1000)
            {
                return 0;
            }
            return null;
        }

        private static int GetExtStatus(MemberPlusStatus memberProStatus, int status)
        {
            if (status == 0)
            {
                return -1000;
            }
            return (int)memberProStatus;
        }

        public static string GetExtStatusDesc(MemberPlusStatus memberProStatus, int status)
        {
            var extStatus = GetExtStatus(memberProStatus, status);
            if (!Dicts.MemberPlusExtStatusDict.ContainsKey(extStatus))
            {
                throw new Exception("会员未知状态值：" + extStatus);
            }
            return Dicts.MemberPlusExtStatusDict[extStatus];
        }
    }
}