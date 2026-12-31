using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.Web.Util;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace Mc.ClientUser.ThirdPartAgentOnline
{
    public static class KouBeiHelper
    {
        private static string SiteDomain_User = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_User"];
        private static string SiteDomain_Home = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_Home"];
        //private static string DynamicImagePath = System.Configuration.ConfigurationManager.AppSettings["DynamicImagePath"];
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MemberCardConfigSNSRepo memberCardConfigSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigSNSRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }
        private static AliPayCRMConfigRepo aliPayCRMConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayCRMConfigRepo>();
            }
        }
        private static AliPayVipMemberRepo aliPayVipMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayVipMemberRepo>();
            }
        }

        /// <summary>
        /// 会员模板
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserID"></param>
        /// <param name="state">1:新增，2:修改，3:删除</param>
        /// <returns></returns>
        public static async Task<string> MallCardDTO(long MallID, long UserID, double Bonus,string RefID)
        {
            var bizContent = "";
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == MallID && t.UID == UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                var aliPayVip = await aliPayVipMemberRepo.GetAsync(t => t.MallID == MallID && t.UserID == UserID && t.Status == Mall.Enum.Status.Normal);
                if (aliPayVip != null)
                {
                    dynamic ss = new
                    {
                        scene_type = "MEMBER_POINTS",
                        user_id = aliPayVip.AliPayUserID,
                        out_request_no = Guid.NewGuid().ToString(),
                        biz_info = new
                        {
                            out_biz_no= RefID,
                            mall_id="#mall_id",
                            oper_type=Bonus>0?"ADD":"DECR",
                            modify_time=DateTime.Now.ToLocalTime().ToString("yyyy-MM-dd HH:ss:mm"),
                            points_balance=mallcard.Bonus
                        }
                    };
                    bizContent = JsonConvert.SerializeObject(ss);
                }
            }
            return bizContent;
        }
    }
}
