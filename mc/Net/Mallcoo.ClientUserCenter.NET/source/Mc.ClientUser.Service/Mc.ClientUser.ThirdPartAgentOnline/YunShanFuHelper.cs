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
    public static class YunShanFuHelper
    {
        //支付宝开卡模板实体
        public class YunShanFuOpenCardModel
        {
            /// <summary>
            /// 会员模板
            /// </summary>
            public string BizContent { get; set; }
            /// <summary>
            /// 是否再次执行修改操作
            /// </summary>
            public bool IsExecuteUpd { get; set; }
        }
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
        private static MallCardSNSRepo mallCardSNSRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSNSRepo>();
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

        /// <summary>
        /// 会员模板
        /// </summary>
        /// <param name="MallID"></param>
        /// <param name="UserID"></param>
        /// <param name="state">1:新增，2:修改，3:删除</param>
        /// <param name="bonus">变更积分值(单次加减积分值)</param>
        /// <returns></returns>
        public static async Task<YunShanFuOpenCardModel> MallCardDTO(long MallID, long UserID, int state, double bonus = 0)
        {
            YunShanFuOpenCardModel yunShanFuOCModel = new YunShanFuOpenCardModel();
            //var bizContent = "";
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == MallID && t.UID == UserID && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                if (state == 1)
                {
                    //new 获取商场默认卡等级
                    var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.IsDefault && t.Status == Mall.Enum.Status.Normal);
                    //old 获取的是当前会员卡的卡样信息
                    //var mcc = await memberCardConfigRepo.GetAsync(t => t.MallID == MallID && t.ID == mallcard.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                    if (mcc != null)
                    {
                        var mccsns = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == MallID && t.MemberCardConfigID == mcc.ID && t.SNSType == Mall.Enum.SNSType.AliPay);
                        if (mccsns != null)
                        {
                            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == MallID && t.UserID == mallcard.UID && t.Status == Mall.Enum.Status.Normal && t.SNSEnum == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                            if (usersnsinfo != null)
                            {
                                dynamic ss = new
                                {
                                    out_serial_no = Guid.NewGuid().ToString(),
                                    card_template_id = mccsns.RefID,
                                    card_user_info = new
                                    {
                                        user_uni_id = usersnsinfo.OauthID,
                                        user_uni_id_type = "UID"
                                    },
                                    card_ext_info = new
                                    {
                                        open_date = mallcard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                        valid_date = "2120-01-01 23:59:59",
                                        //biz_card_no = mallcard.UID,
                                        external_card_no = mallcard.CardNo,
                                        point = mallcard.Bonus,
                                        level = mallcard.CardTitle,

                                    },
                                };
                                yunShanFuOCModel.BizContent = JsonConvert.SerializeObject(ss);
                                if (mallcard.CardTypeID.HasValue && mallcard.CardTypeID.Value != mcc.ID)
                                {
                                    yunShanFuOCModel.IsExecuteUpd = true;
                                }
                            }
                        }
                    }
                }
                else if (state == 2)
                {
                    var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    var membercard = await memberCardConfigSNSRepo.GetAsync(t => t.MallID == MallID && t.MemberCardConfigID == mallcard.CardTypeID && t.SNSType == Mall.Enum.SNSType.AliPay);
                    if (mallcardsns != null && membercard != null)
                    {
                        dynamic ss = new
                        {
                            target_card_no = mallcardsns.RefID,
                            target_card_no_type = "BIZ_CARD",
                            occur_time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                            card_info = new
                            {
                                external_card_no = mallcard.CardNo,
                                open_date = mallcard.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"),
                                valid_date = "2120-01-01 23:59:59",
                                point = mallcard.Bonus,
                                level = mallcard.CardTitle,
                                template_id = membercard.RefID
                            },
                            merchant_card_msg_info = new
                            {
                                changed_point = bonus == 0 ? "0" : bonus.ToString()
                            }
                        };
                        yunShanFuOCModel.BizContent = JsonConvert.SerializeObject(ss);
                    }
                }
                else if (state == 3)
                {
                    var mallcardsns = await mallCardSNSRepo.GetAsync(t => t.MallID == MallID && t.Status == Mall.Enum.Status.Normal && t.UserID == UserID && t.SNSType == Mall.Enum.SNSType.AliPay, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    if (mallcardsns != null)
                    {
                        dynamic ss = new
                        {
                            //2021-8-20 支付宝删卡需要32位唯一标识，之前是mallcard.ID现改成GUID
                            //out_serial_no = mallcard.ID,
                            out_serial_no = Guid.NewGuid().ToString("N"),
                            target_card_no = mallcardsns.RefID,
                            target_card_no_type = "BIZ_CARD",
                            reason_code = "USER_UNBUND",
                        };
                        yunShanFuOCModel.BizContent = JsonConvert.SerializeObject(ss);
                    }
                }
            }
            return yunShanFuOCModel;
        }
    }
}
