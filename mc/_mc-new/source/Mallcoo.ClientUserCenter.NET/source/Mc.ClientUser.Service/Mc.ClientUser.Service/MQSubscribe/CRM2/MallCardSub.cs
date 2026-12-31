
using Mc.ClientUser.Business;
using Mc.ClientUser.Business.BonusTacticCenter;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MQ;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using Mc.ClientUser.ThirdPartAgentOnline;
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

namespace Mc.ClientUser.Service.MQSubscribe
{
    /// <summary>
    /// 会员变更订阅
    /// </summary>
    public class MallCardSub
    {
        #region
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static AliPayVipMemberRepo aliPayVipMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AliPayVipMemberRepo>();
            }
        }
        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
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
        private static UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }

        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_MallCard>("crm2.updatemallcard.usercenter", "crm2", "crm2.updatemallcard", UpdateMallCard);
        }
        /// <summary>
        /// 更新会员卡
        /// </summary>
        private static bool UpdateMallCard(MQ_Sub_MallCard sub_mallcard)
        {
            var projectconfig = projectConfigRepo.GetAsync(t => t.IDList.Contains(sub_mallcard.MallID)).Result;
            if (projectconfig == null)
            {
                return false;
            }
            //会员池
            List<long> listMallIdList = new List<long>();
            var userBusinessBonusPool = userBusinessPoolRepo.GetAsync(t => t.GroupID == sub_mallcard.GroupID && t.IDList.Contains(sub_mallcard.MallID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal).Result;
            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
            {
                listMallIdList = userBusinessBonusPool.IDList;
            }
            //var malllist = mallRepo.GetListAsync(t => t.SubGroupID == sub_mallcard.SubGroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID }).Result;
            if (listMallIdList != null && listMallIdList.Count > 0)
            {
                //var mallIDList = malllist.Select(t => t.ID).ToList();
                //生成会员
                var membercardconfig = memberCardConfigRepo.GetAsync(t => t.MallID == sub_mallcard.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallcard.MemberCardTypeID.ToString()).Result;

                var mallcardlist = mallCardRepo.GetListAsync(t => listMallIdList.Contains(t.MallID) && t.RefID == sub_mallcard.UserID.ToString() && t.CardNo == sub_mallcard.CardNO && t.Status != Mall.Enum.Status.Deleted && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred).Result;
                if (mallcardlist != null && mallcardlist.Count > 0)
                {
                    foreach (var mc in mallcardlist)
                    {
                        var curMcc = memberCardConfigRepo.GetAsync(t => t.MallID == mc.MallID && t.Status == Mall.Enum.Status.Normal && t.Code == sub_mallcard.MemberCardTypeID.ToString()).Result;

                        mc.ApplyTime = sub_mallcard.ApplyTime;
                        mc.Bonus = sub_mallcard.Bonus;
                        mc.CardNo = sub_mallcard.CardNO;
                        mc.CardTitle = curMcc != null ? curMcc.Title : "";// sub_mallcard.CardTitle;

                        mc.IsBindUser = sub_mallcard.IsBindUser;
                        //mc.IsBindCard = sub_mallcard.IsBindCard;
                        mc.CardLevel = curMcc != null ? curMcc.CardLevel : 0;// membercardconfig != null ? membercardconfig.CardLevel : 0;
                        mc.CardTypeID = curMcc != null ? curMcc.ID : 0; //membercardconfig != null ? membercardconfig.ID : 0;
                        //mc.Mobile = sub_mallcard.Mobile;
                        mc.Status = sub_mallcard.Status;
                        mc.DataSource = sub_mallcard.DataSource;
                        mc.SourceMallID = sub_mallcard.MallID;
                        mc.UpdateTime = DateTime.Now;

                        long? logicID = null;
                        if (mc.Status != Status.Normal)
                        {
                            logicID = mc.ID;
                        }

                        mallCardRepo.UpdateOneAsync(t => t.ID == mc.ID, MallCardRepo.Update.Set("ApplyTime", mc.ApplyTime)
                            .Set("Bonus", mc.Bonus)
                            .Set("CardNo", mc.CardNo)
                            .Set("CardTitle", mc.CardTitle)
                            .Set("IsBindUser", mc.IsBindUser)
                            .Set("IsBindCard", mc.IsBindCard)
                            //.Set("CardLevel", mc.CardLevel)
                            .Set("CardTypeID", mc.CardTypeID)
                            //.Set("Mobile", mc.Mobile)
                            .Set("Status", mc.Status)
                            .Set(t => t.LogicID, logicID)
                            .Set("DataSource", mc.DataSource)
                            .Set("UpdateTime", mc.UpdateTime)
                            ).Wait();
                        MallCardSNSTaskBusiness.AddTask(new Entity.Task.MallCardSNSTask() { Act = 2, UserID = mc.UID, MallID = mc.MallID }).Wait();

                    }
                }
            }
            return true;
        }
    }
}
