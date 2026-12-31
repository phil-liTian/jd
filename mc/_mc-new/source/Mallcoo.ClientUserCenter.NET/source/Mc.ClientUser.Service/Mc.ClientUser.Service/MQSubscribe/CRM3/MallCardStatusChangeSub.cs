
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Business.MQPublish;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ.Model;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgentOnline;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Enum;
using Mc.MessageCenter.Client;
using Mc.MessageCenter.Protocol;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 会员卡状态变更订阅
    /// </summary>
    public class MallCardStatusChangeSub
    {
        #region 仓储初始化

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallCardRepo mallcardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }

        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        private static DouyinUserSNSInfoRepo douyinUserSnsInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<DouyinUserSNSInfoRepo>();
            }
        }
        #endregion

        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_MallCardStatusChange>("crm3.memberstatusupdate.usercenter", "crm3.event", "crm3.memberstateupdate", UpdateMallCardStatus);
        }
        /// <summary>
        /// 会员卡状态变更订阅
        /// </summary>
        private static bool UpdateMallCardStatus(MQ_SubCRM3_MallCardStatusChange sub_mallcard)
        {
            #region 基础数据获取和校验

            var mallcard = mallcardRepo.GetAsync(x => x.MallID == sub_mallcard.projectId &&x.RefID==sub_mallcard.userRefId && x.IsBindUser == true && x.Status != Mall.Enum.Status.Deleted).Result;
            if (mallcard == null)
            {
                return true;
            }
            var mall = mallRepo.GetAsync(x => x.ID == sub_mallcard.projectId && x.Status == Status.Normal).Result;
            if (mall == null)
            {
                return true;
            }
            var status = CRM3MapperBusiness.CRM3Status2MpMap(sub_mallcard.bizStatus);
            if (status == Status.Deleted)
            {
                return true;
            }

            mallcard.Status = status;
            mallcard.UpdatorID = sub_mallcard.operatorId;
            mallcard.Updator = sub_mallcard.Operator;
           
            #endregion
            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal).Result;
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }

            //var malllist =  mallRepo.GetListAsync(g => g.SubGroupID == mall.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID }).Result;
            if (listMallIdList != null && listMallIdList.Count > 0)
            {
                //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                foreach (var mid in listMallIdList)
                {
                    Dispose(sub_mallcard, mallcard, mid);

                }
            }
            //else
            //{
            //    Dispose(sub_mallcard, mallcard, mallcard.MallID);
            //}

            #region 等级变更通知第三方平台
            MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { MallID = mallcard.MallID, UserID = mallcard.UID, Act = 2 }).Wait();
            /*if (status == Status.Freezed)
            {
                try
                {
                    // 抖音来客特殊处理
                    var douyinUserSnsInfo = douyinUserSnsInfoRepo.GetAsync(x => x.UserID == mallcard.UID && x.Status == Status.Normal);
                    if (douyinUserSnsInfo != null)
                    {
                        var observer = ThirdPartAgentOnlineContext.GetObserver(snstype: SNSType.DouyinByLaike);
                        observer.MallCardUpdate(new MallCardNotifyRequest() { MallID = mallcard.MallID, UserID = mallcard.UID, Act = 3, SNSType = SNSType.DouyinByLaike });
                    }
                }
                catch { }
            }*/
            #endregion

            return true;
        }
        /// <summary>
        /// 处理
        /// </summary>
        /// <param name="sub_mallcard"></param>
        /// <param name="mallcard"></param>
        /// <param name="mid"></param>
        private static void Dispose(MQ_SubCRM3_MallCardStatusChange sub_mallcard, MallCard mallcard, long mid)
        {
            var myMallcard = mallcardRepo.GetAsync(t => t.MallID == mid && t.UID == mallcard.UID && t.IsBindUser == true && t.Status != Mall.Enum.Status.Deleted).Result;
            if (myMallcard == null)
            {
                return;
            }

            long? logicID = null;
            if (mallcard.Status != Status.Normal)
            {
                logicID = myMallcard.ID;
            }

            myMallcard = mallcardRepo.FindOneAndUpdateAsync(t => t.ID == myMallcard.ID,
                MallCardRepo.Update.Set(t => t.Status, mallcard.Status)
                .Set(t => t.LogicID, logicID)
                .Set(t => t.UpdateTime, DateTime.Now)
                .Set(t => t.Updator, mallcard.Updator)
                .Set(t => t.UpdatorID, mallcard.UpdatorID)).Result;

            if (myMallcard == null)
            {
                return;
            }

            //2. 插入会员状态变更历史
            changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
            {
                Remark = sub_mallcard.remark,
                TableKeyID = myMallcard.ID,
                MallID = mid,
                CreateTime = DateTime.Now,
                UpdateStatus = myMallcard.Status,
                Updator = sub_mallcard.Operator,
                UpdatorID = sub_mallcard.operatorId,
                UserUpdateStatusType = UserUpdateStatusType.MallCard,
                Desc = sub_mallcard.remark
            });

            #region 会员冻结解冻发布订阅
            try
            {
                Mc.ClientUser.MQ.Model.MQMallCardChangeStatus mqMallCardCS = new MQ.Model.MQMallCardChangeStatus()
                {
                    MallID = mid,
                    UserID = myMallcard.UID,
                    Mobile = myMallcard.Mobile,
                    CardNo = myMallcard.CardNo,
                    RefID = myMallcard.RefID,
                    UpdateStatus = myMallcard.Status,
                    UpdatorID = myMallcard.UpdatorID,
                    Updator = myMallcard.Updator,
                    CreateTime = myMallcard.UpdateTime,
                    Remark = sub_mallcard.remark
                };
                MallCardStatusPub.Pub(mqMallCardCS);
            }
            catch
            { }

            #endregion
        }
    }
}
