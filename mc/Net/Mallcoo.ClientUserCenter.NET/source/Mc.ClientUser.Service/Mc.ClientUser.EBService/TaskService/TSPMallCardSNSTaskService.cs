using System;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using Mallcoo.Extensions;
using Mc.ClientUser.Business.MemberOpenCenter;
using Mc.ClientUser.EBService.MpExportTacticCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Task;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.HF.Staging;
using Mc.HF.Staging.Client.Factories;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Bson.IO;
using MongoDB.Driver;
using MongoDB.Repository;
using NLog;
using Org.BouncyCastle.Asn1.Ocsp;

namespace Mc.ClientUser.EBService
{
    /// <summary>
    /// 
    /// </summary>
    public class TSPMallCardSNSTaskService
    {
        private static int SyncTimes = 3;

        private readonly Logger _logger = NLogFactory.Instance;
        private static readonly MallCardRepo mallCardRepo = RepositoryContainer.Resolve<MallCardRepo>();
        private static readonly MallCardSNSTaskRepo mallCardSNSTaskRepo = RepositoryContainer.Resolve<MallCardSNSTaskRepo>();


        /// <summary>
        /// SNS平台会员同步
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> MallCardSNSBusiness(MallCardSNSTask item)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                item = await mallCardSNSTaskRepo.GetAsync(item.ID, readPreference: ReadPreference.Primary);
                if (item == null)
                {
                    res.Code = 1;
                    res.Message = "任务不存在";
                    return res;
                }

                var mallcard = await mallCardRepo.GetAsync(t => t.MallID == item.MallID && t.UID == item.UserID && t.IsBindUser == true && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (mallcard != null)
                {

                    try
                    {
                        //先触发一次同步线下会员卡数据到用户中心(不能直接调用3rd，因为云saas的不能走3rd)
                        //var mcdmodel = await ThirdPartAgent.Business.UserInfoMapBusinese.SyncMallCard(mallcard.MallID, mallcard);

                        #region 触发会员数据同步
                        //同步会员数据
                        var getMallCardRes = MallCardService.GetMallCard(new MallCardGetRequest()
                        {
                            MallID = mallcard.MallID,
                            Mobile = mallcard.Mobile,
                            UserID = mallcard.UID,
                            ISRealBonus = true
                        }).Result;
                        #endregion
                    }
                    catch (Exception ex) { }

                    try
                    {
                        //更新第三方平台会员卡
                        if (item.Act == 3)
                            NLogFactory.Instance.Info($"SNS删卡任务发送 TaskID={item.ID}, MallID={item.MallID}, UserID={item.UserID}, CreateTime={item.CreateTime:O}");
                        var resnotify = item.SNSType == SNSType.AliPay && item.MallCardSNSID > 0 && !string.IsNullOrWhiteSpace(item.AliPayTargetTemplateID)
                            ? await Mc.ClientUser.Business.AliPayCardMigrationBusiness.ExecuteCompensationAsync(item.MallID, item.UserID,
                                item.MallCardSNSID, item.RefID, item.AliPayTargetTemplateID, item.AliPayMigrationTaskID)
                            : await CRMSubject.MallCardNotify(new MallCardNotifyRequest()
                            {
                                UserID = item.UserID, Act = (item.Act == 0 ? 2 : item.Act), MallID = item.MallID,
                                AuthToken = item.AuthToken, Bonus = item.Bonus, OpenID = item.OpenID,
                                RefID = item.RefID, SNSType = item.SNSType, MallCardSNSID = item.MallCardSNSID,
                                AliPayTargetTemplateID = item.AliPayTargetTemplateID,
                                AliPayMigrationTaskID = item.AliPayMigrationTaskID,
                                AliPayH5OpenID = item.AliPayH5OpenID,
                                AliPayDeleteTaskCreateTime = item.Act == 3 ? item.CreateTime : (DateTime?)null
                            });
                        //await MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { UserID = item.UserID, Act = 2, MallID = item.MallID, AuthToken = item.AuthToken, Bonus = item.Bonus, OpenID = item.OpenID, RefID = item.RefID, SNSType = item.SNSType });
                        if (resnotify.Code == 1)
                        {
                            item.SyncState = SyncState.Success;
                            await mallCardSNSTaskRepo.DeleteOneAsync(t => t.ID == item.ID);
                            res.Code = resnotify.Code;
                            res.Message = resnotify.Message;
                            return res;
                        }
                        if (resnotify.Code == 2)
                        {
                            return new ResponseModel { Code = 2, Message = resnotify.Message };
                        }
                        else
                        {
                            res.Code = resnotify.Code;
                            res.Message = resnotify.Message;
                        }
                        //item.SyncMessage = mcdmodel.Message;
                    }
                    catch (Exception ex)
                    {
                        item.SyncState = SyncState.Fail;
                        item.SyncMessage = ex.Message + ex.StackTrace;
                        res.Code = -1;
                        res.Message = ex.Message;
                    }
                }
                else
                {
                    item.SyncState = SyncState.Processing;
                    item.SyncMessage = "不存在正常绑定会员信息[mallcard]";

                    //需要进行重试
                    res.Code = -1;
                    res.Message = item.SyncMessage;
                }
            }
            catch (Exception ex)
            {
                item.SyncMessage = ex.Message + ex.StackTrace;
                res.Code = -1;
                res.Message = ex.Message;
            }

            item.SyncTimes++;
            item.UpdateTime = DateTime.Now;

            if (item.SyncState != SyncState.Success)
            {
                if (item.SyncTimes >= SyncTimes)
                {
                    item.SyncState = SyncState.Fail;
                }
            }
            await mallCardSNSTaskRepo.UpdateOneAsync(t => t.ID == item.ID, item);
            return res;
        }
    }
}
