using Mc.Custom.ClientApp.Repository.IMS;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.IMS
{
    public class ToBMarketingNotifyService
    {
        private const string MallExconfigKey_EMailForm = "IMSToBMarketingNotify_EMailForm";
        Lazy<ToBMarketingNotifyConfigRepo> toBMarketingNotifyConfigRepo = new Lazy<ToBMarketingNotifyConfigRepo>(() =>
        {
            return RepositoryContainer.Resolve<ToBMarketingNotifyConfigRepo>();
        });

        public async Task<Service.ContractModel.MQ.MQNoResultResponse> MQMarketingRule(MQMarketingRuleActiveRequest request)
        {
            var data = request.Data;
            var config = await toBMarketingNotifyConfigRepo.Value.GetAsync(o => o.MallID == data.MallID && o.IMSRuleID == data.PlanID && !o.IsDel);
            if (config != null && config.Status == Enum.BasicStatus.Active)
            {
                var eventData = data.EventDetail.OrderByDescending(o => o.EventTime).First();
                var imsUser = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    MallID = data.MallID,
                    UserID = data.UserID,
                });
                string mallName = "";
                if (imsUser.Data.SourceMallID > 0)
                {
                    var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest()
                    {
                        MallID = imsUser.Data.SourceMallID,
                    });
                    if (mallRes.Code == 1)
                    {
                        mallName = mallRes.Data.MallName;
                    }
                }
                //Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync
                if (imsUser.Code != 1 || imsUser.Data == null)
                {
                    return new MQNoResultResponse() { Code = imsUser.Code, Message = imsUser.Message };
                }

                Dictionary<string, string> parameters = new Dictionary<string, string>();

                parameters.Add("IMSUserId", data.UserID.ToString());
                parameters.Add("IMSUserMobile", imsUser.Data.Mobile);
                parameters.Add("IMSUserMallCardNo", imsUser.Data.CardNo);
                parameters.Add("IMSUserSourceMallName", mallName);
                parameters.Add("IMSUserConsumeTime", eventData.RealEventTime.ToString("yyyy-MM-dd HH:mm:ss"));
                parameters.Add("IMSUserConsumeAmount", eventData.Data.payment_amount);
                parameters.Add("IMSUserConsumeShopName", eventData.Data.shopname);

                //Tuple<string, string, string> emailFormConfig = new Tuple<string, string, string>("", "", "");
                //string emailBody = config.EmailTemplate;
                //if (config.IsSendEmail)
                //{
                //    emailFormConfig = await CommonService.GetInstance.GetEmailFrom(data.MallID, MallExconfigKey_EMailForm);
                //    foreach (var item in parameters)
                //    {
                //        var itemKey = "{{" + item.Key + "}}";
                //        emailBody = emailBody.Replace(itemKey, item.Value);
                //    }
                //}


                foreach (var item in config.NotifyUsers)
                {
                    if (config.IsSendSMS || config.IsSendWeChat)
                    {
                        Mc.MessageCenter2.Client.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.contract.SendMessageRequest()
                        {
                            MallId = data.MallID,
                            Parameters = parameters,
                            Module = "custombusiness",
                            Event = "IMS_ToBMarketingNotify",
                            UserAuth = new MessageCenter2.Client.contract.UserAuth()
                            {
                                UserId = item.UID
                            },
                        });
                    }
                    if (config.IsSendEmail && !string.IsNullOrWhiteSpace(item.Email))
                    {
                        //CommonService.GetInstance.SendEmail(new string[] { item.Email }, null, config.Name, emailBody, true, emailFormConfig.Item1, emailFormConfig.Item2, emailFormConfig.Item3);
                        Mc.MessageCenter2.Client.MessageService.Instance.SendMessageSync(new MessageCenter2.Client.contract.SendMessageRequest()
                        {
                            MallId = data.MallID,
                            Parameters = parameters,
                            Module = "custombusiness",
                            Event = "IMS_ToBMarketingNotify_Email",
                            UserAuth = new MessageCenter2.Client.contract.UserAuth()
                            {
                                Source = 5,
                                SourceUserId = item.Email,
                            },
                        });
                    }
                }
            }
            return Service.ContractModel.MQ.MQNoResultResponse.MQNoResultResponseSuccess();
        }
    }
}
