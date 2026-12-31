using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.Service.ContractModel.XMJZ;
using Mc.Custom.Entity.XMJZ;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class XMJZFreezeMembersService: BaseBusiness
    {
        private MLong_CustomRepostory<FreezeMembers> FreezeMembersRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<FreezeMembers>>();

        public async Task<ContractModel.ResponseModel> MQFreezeMembers(MQBonusLimitRequestSub mQBonusLimitRequest)
        { 
            ContractModel.ResponseModel result = new ContractModel.ResponseModel();
            try
            {
                var mallCard = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(new ClientUser.Service.ContractModel.MallCardGetRequest()
                {
                    UserID = mQBonusLimitRequest.UserID,
                    MallID = mQBonusLimitRequest.MallID
                }); 
                var user = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(new ClientUser.Service.ContractModel.UserGetRequest() { UID = mQBonusLimitRequest.UserID, MallID = mQBonusLimitRequest.MallID });

                if (mallCard.Code == 1)
                {
                    var changeStatus = await Mc.ClientUser.Service.Client.APIClient.GetInstance.ChangeMallCardStatusAsync(new ClientUser.Service.ContractModel.ChangeMallCardStatusRequest()
                    {
                        MallID = mQBonusLimitRequest.MallID,
                        UID = mQBonusLimitRequest.UserID,
                        Status = Mall.Enum.Status.Freezed
                    });
                    if (changeStatus.Code == 1 && mallCard.Data.Status != Mall.Enum.Status.Freezed)
                    {
                        mallCard.Data.Status = Mall.Enum.Status.Freezed;
                    }
                    if (mallCard.Code == 1 && mallCard.Data != null)
                    {
                        var freeze = new FreezeMembers()
                        {
                            CreateTime = DateTime.Now,
                            Creator = "积分上限MQ订阅服务生成",
                            CreatorID = 0,
                            IsDel = false,
                            UpdateTime = DateTime.Now,
                            Updator = "积分上限MQ订阅服务生成",
                            UpdatorID = 0,
                            FreezeTime = mQBonusLimitRequest.CreateTime,
                            MallID = mQBonusLimitRequest.MallID,
                            UserId = mQBonusLimitRequest.UserID,
                            CardNo = mallCard.Data.CardNo,
                            Integral = mallCard.Data.Bonus,
                            Mobile = mallCard.Data.Mobile,
                            UserName = user.Data.UserName,
                            Desc = mQBonusLimitRequest.Desc,
                            BonusAction = (int)mQBonusLimitRequest.BonusAction,
                            BonusLimitActionType = mQBonusLimitRequest.BonusLimitActionType,
                            BonusLimitObjType = mQBonusLimitRequest.BonusLimitObjType,
                            BonusLimitSceneType = mQBonusLimitRequest.BonusLimitSceneType,
                            BonusLimitTimeType = mQBonusLimitRequest.BonusLimitTimeType,
                            CurBonusAction = (int)mQBonusLimitRequest.CurBonusAction,
                            RuleValue = mQBonusLimitRequest.RuleValue,
                            ShopID = mQBonusLimitRequest.ShopID,
                            Value = mQBonusLimitRequest.Value,
                            MsgDetails = new List<MsgDetail>()
                        };
                        var senConfigs = await MessageCenter.Client.TemplateMessageService.Instance.GetSendConfigsAsync("UpperLimit", "UpperLimitFreeze");
                        if (senConfigs.Code == 0 && senConfigs.Data != null)
                        {
                            senConfigs.Data.ForEach(item =>
                            {
                                if (item.Enabled == true&& item.MallBizNode.MallId== mQBonusLimitRequest.MallID)
                                {
                                    var msgStatus = MessageCenter.Client.TemplateMessageService.Instance.Send(new MessageCenter.Protocol.TemplateMessage()
                                    {
                                        MallId = (int)mQBonusLimitRequest.MallID,
                                        UserId = mQBonusLimitRequest.UserID,
                                        Channel = item.Channel,
                                        // 业务模块编号
                                        BusinessModuleId = "UpperLimit",
                                        // 节点编号
                                        BusinessNodeId = "UpperLimitFreeze",
                                        Parameters = new Dictionary<string, string>
                                        {
                                            { "description",freeze.Reason},
                                            { "MemberName",string.IsNullOrEmpty(freeze.UserName)?"用户":freeze.UserName},
                                            { "Status",mallCard.Data.StatusStr(1)},
                                        },
                                    });
                                    freeze.MsgDetails.Add(new MsgDetail()
                                    {
                                        msgSendStatus = msgStatus.Code,
                                        msgSendRemark = msgStatus.Message,
                                        Channel = item.Channel.ToString()
                                    });
                                }
                            });
                        }
                        await FreezeMembersRepostory.InsertAsync(freeze);
                    }
                }
                else
                {
                    result.Code = 0;
                    result.Message = mallCard.Message;
                }
            }catch(Exception ex)
            {
                result.Code = 0;
                result.Message = ex.Message;

            }
            return result;
        }

    }
}
