using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// 手机号变更订阅
    /// </summary>
    public class UpdateMobileSub
    {
        #region
        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }
       
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static AutoIncrementedRepo autoIncrementedRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AutoIncrementedRepo>();
            }
        }
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static AddMemberRepo addMemberRepo
        {
            get { return RepositoryContainer.Resolve<AddMemberRepo>(); }
        }
        #endregion
        private static ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_UpdateMobile>("crm2.updatemobile.usercenter", "crm2", "crm2.updatemobile", UpdateMobile);
        }

        /// <summary>
        /// 更新会员卡
        /// </summary>
        private static bool UpdateMobile(MQ_Sub_UpdateMobile sub_userinfo)
        {
            return true;
            /*
            var mall =mallRepo.GetAsync(t => t.ID == sub_userinfo.MallID && t.Status == Status.Normal).Result;
            
            var projectconfig = projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_userinfo.MallID)).Result;
            if (projectconfig != null)
            {
                var mallcardlist = mallCardRepo.GetListAsync(t => projectconfig.IDList.Contains(t.MallID) && t.RefID == sub_userinfo.UserID.ToString(), includeFieldExp: t => new { t.UID, t.MallID, t.Mobile }).Result;
                if (mallcardlist != null && mallcardlist.Count > 0)
                {
                    var mallcard = mallcardlist.FirstOrDefault();
                    var oldMobile = mallcard.Mobile;
                    userRepo.UpdateOneAsync(t => t.ID == mallcard.UID, UserRepo.Update.Set("Mobile", sub_userinfo.Mobile).Set("UpdateTime", DateTime.Now)).Wait();
                    //更改会员卡上的手机号
                    mallCardRepo.UpdateManyAsync(t => t.UID == mallcard.UID && t.ProjectType == projectconfig.ID && t.IsBindUser == true && t.Status == Status.Normal, MallCardRepo.Update.Set("Mobile", sub_userinfo.Mobile).Set("UpdateTime", DateTime.Now)).Wait();

                    //不存在会员时，查询是否有失败的异步开卡并修改手机号
                    addMemberRepo.UpdateManyAsync(t => projectconfig.IDList.Contains(t.MallID) && t.UID == mallcard.UID && t.SyncState == SyncState.Fail, AddMemberRepo.Update.Set(t => t.Mobile, sub_userinfo.Mobile).Set(t => t.UpdateTime, DateTime.Now)).Wait();

                    //更改其他业务中的手机号
                    //通知消息中心变更
                    try
                    {
                        MessageCenter.Protocol.MemberInfoRequest requestmessage = new MessageCenter.Protocol.MemberInfoRequest()
                        {
                            //MallID = request.UserPostCModel.MallID,
                            UserId = mallcard.UID
                        };
                        Mc.MessageCenter.Client.AppPushConsumerService.Instance.UpdateUserInfo(requestmessage);
                    }
                    catch { }
                    //记录变更日志
                    changeMobileHistoryRepo.InsertAsync(new ChangeMobileHistory()
                    {
                        MallID = sub_userinfo.MallID,
                        UserID = mallcard.UID,
                        NewMobile = sub_userinfo.Mobile,
                        OldMobile = oldMobile,
                        //Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                        //UpdatorID = request.UpdatorID,
                        //Remark = result.Message
                    }).Wait();

                    #region 用户手机号变更事件发布订阅
                    //用户手机号变更事件埋点
                    try
                    {
                        ClientUser.MQ.Model.MQUserMobileChange mqMobileChange = new ClientUser.MQ.Model.MQUserMobileChange()
                        {
                            MallID = sub_userinfo.MallID,
                            GroupID =mall!=null && mall.GroupID.HasValue ? mall.GroupID.Value : 0,
                            UserID = mallcard.UID,
                            ProjectType = projectconfig.ID,
                            OldMobile = oldMobile,
                            NewMobile = sub_userinfo.Mobile,
                            CreateTime = DateTime.Now,
                            //Updator = string.IsNullOrEmpty(request.Updator) ? user.NickName : request.Updator,
                            //UpdatorID = request.UpdatorID,
                            //Remark = result.Message
                        };
                        UserMobileChangePub.Pub(mqMobileChange);
                        //MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqMobileChange), "usertopic.usermobilechange." + sub_userinfo.MallID, "usertopic");
                    }
                    catch (Exception ex)
                    {

                    }
                    #endregion
                }
            }
            return true;
            */
        }
    }
}
