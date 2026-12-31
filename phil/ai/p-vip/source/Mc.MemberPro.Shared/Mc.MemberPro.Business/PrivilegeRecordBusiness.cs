using Mc.MemberPro.Code;
using Mc.MemberPro.ContractModel.ClientApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Business
{
    /// <summary>
    /// 付费会员权益发放记录
    /// </summary>
    public class PrivilegeRecordBusiness
    {
        #region GetInstance
        private static Lazy<PrivilegeRecordBusiness> _lazy = new Lazy<PrivilegeRecordBusiness>(() => { return new PrivilegeRecordBusiness(); });
        public static PrivilegeRecordBusiness GetInstance
        {
            get { return _lazy.Value; }
        }
        private PrivilegeRecordBusiness() { }
        #endregion

        /// <summary>
        /// 获取付费会员的详情描述
        /// </summary>
        /// <param name="item"></param>
        /// <param name="isWhole">true为完整内容</param>
        /// <returns></returns>
        public Tuple<string, string> GetGrantContent(Entity.PrivilegeRecord item, bool isWhole=false)
        {
            var grantContent = item.GrantContent;
            var grantContentExt = "";

            if (item.Type == Enum.PrivilegeType.Third_Party && string.IsNullOrWhiteSpace(item.GrantContent))
            {
                grantContent = item.GrantType.GetDesc();
            }

            var split = " | ";
            var list = item.ResourceContentList;
            if (item.Type == Enum.PrivilegeType.Marketing_Automation && list != null && list.Count>0)
            {
                grantContent = "";
                for (var i = 0; i < list.Count; i++)
                {
                    var prName = list[i].Name;

                    switch (list[i].Type)
                    {
                        case Enum.PrivilegeResourceType.Coupon:
                            grantContent += (!isWhole && prName != null && prName.Length > 10 ? prName.Substring(0, 10) + "..." : prName);
                            grantContent += " X" + list[i].Quantity;
                            break;
                        case Enum.PrivilegeResourceType.integral:
                            grantContent += list[i].Quantity + " 积分";
                            break;
                        default:
                            grantContent += (!isWhole && prName != null && prName.Length > 10 ? prName.Substring(0, 10) + "..." : prName);
                            break;
                    }

                    //非完整的仅执行一次
                    if (!isWhole)
                    {
                        break;
                    }
                    grantContent += split;
                }
                if (grantContent.EndsWith(split))
                {
                    grantContent = grantContent.Substring(0, grantContent.Length - split.Length);
                }
                if (!isWhole)
                {
                    grantContentExt = list.Count > 1 ? "等" : "";
                }
            }

            return new Tuple<string, string>(grantContent, grantContentExt);
        }
    }
}
