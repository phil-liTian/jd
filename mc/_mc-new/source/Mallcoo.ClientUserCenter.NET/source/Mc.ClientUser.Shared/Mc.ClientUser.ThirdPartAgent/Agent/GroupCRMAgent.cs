using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    public class GroupCRMAgent : ThirdAgent
    {
        #region
        private MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        private MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        private MallCardThirdRepo mallCardThirdRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardThirdRepo>();
            }
        }
        private static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        private static UserInfoRepo userinfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }
        private BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        private MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        private UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        #endregion

        public new async Task<BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "")
        {
            BaseModel resBaseModel = new Model.BaseModel();
            var addmember = await addMemberRepo.GetAsync(t => t.MallID == mallcard.MallID && t.UID == mallcard.UID && t.SyncState == SyncState.Processing && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);

            Mc.MallCardHelper.Entity.MemberMallCard thmallcard = new Mc.MallCardHelper.Entity.MemberMallCard();
            thmallcard.Address = addmember.Address;
            thmallcard.Birthday = addmember.Birthday;
            thmallcard.UserName = addmember.UserName;
            thmallcard.Email = addmember.Email;
            thmallcard.ApplyTime = addmember.CreateTime;
            thmallcard.Gender = addmember.Gender.HasValue ? (int)addmember.Gender.Value : 0;
            thmallcard.IDCard = addmember.IDNum;
            thmallcard.Mobile = addmember.Mobile;
            thmallcard.VipGrade = cardCode;
            thmallcard.VipGradeName = mallcard.CardTitle;
            thmallcard.UID = mallcard.UID;
            thmallcard.DisplayCardNo = mallcard.CardNo;
            thmallcard.CardNo = mallcard.RefID;
            thmallcard.DataSource = (int)addmember.DataSource;
            //thmallcard.

            if (!string.IsNullOrEmpty(mallcard.RefID))
            {
                mallcard.IsBindCard = true;
            }
            //thmallcard.Password = "";

            //存在第三方线下卡的情况下，默认走选卡流程
            BindSearchType bindsearchType = BindSearchType.BindCard;
            //if (IsChangeCard)
            //{
            //    bindsearchType = BindSearchType.ChangBindCard;
            //}
            var res = await GetThirdMallCardList(mallcard.MallID, mallcard.Mobile, mallcard.UID, bindSearchType: bindsearchType, openID: addmember.OauthID);
            //选卡
            if (res != null && res.Count > 0)
            {
                var kvp = res.FirstOrDefault(t => t.Key.RefID == mallcard.RefID);

                if (kvp.Key == null)
                {
                    kvp = res.FirstOrDefault();
                }

                if (kvp.Key != null)
                {
                    var bindmallcard = kvp.Key;
                    mallcard.Address = string.IsNullOrEmpty(bindmallcard.Address) ? mallcard.Address : bindmallcard.Address;
                    mallcard.ApplyTime = bindmallcard.ApplyTime;
                    mallcard.Birthday = bindmallcard.Birthday.HasValue ? mallcard.Birthday : bindmallcard.Birthday;
                    //mallcard.Mobile = bindmallcard.Mobile;
                    mallcard.UserName = string.IsNullOrEmpty(bindmallcard.UserName) ? mallcard.UserName : bindmallcard.UserName;
                    //mallcard.CardLevel = bindmallcard.CardLevel;
                    mallcard.CardTypeID = bindmallcard.CardTypeID;
                    mallcard.CardTitle = bindmallcard.CardTitle;
                    mallcard.RefID = bindmallcard.RefID;
                    mallcard.CardNo = bindmallcard.CardNo;
                    mallcard.Bonus = bindmallcard.Bonus;
                    mallcard.TotalBonus = bindmallcard.TotalBonus;
                    //mallcard.IsBindCard = true;
                    await InsertGroupMallCard(mallcard);
                    //await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);

                    //换卡同步集团下其他卡
                    await UpdateGroupMallCard(mallcard);
                    //更新userinfo
                    var binduserinfo = kvp.Value;//res.Values.FirstOrDefault(t => t.Remark1 == mallcard.RefID);
                    if (binduserinfo != null && binduserinfo.ID != 0)
                    {
                        await userinfoRepo.UpdateOneAsync(t => t.ID == binduserinfo.ID, binduserinfo, writeConcern: WriteConcern.Acknowledged);
                    }
                    else
                    {
                        binduserinfo.UID = mallcard.UID;
                        await userinfoRepo.InsertAsync(binduserinfo, writeConcern: WriteConcern.Acknowledged);
                    }

                    return resBaseModel;
                }
            }
            else
            {
                // MallCardHelper.MallCardOutSideHelper.SetError(1);
                var result = CreateUser_Trd(mallcard.MallID, thmallcard, addmember);//MallCardHelper.MallCardOutSideHelper.CreateUser(mallcard.MallID, thmallcard);// 
                if (result.m == 1)
                {

                }
                else
                {
                    resBaseModel.DStatus = result.m;
                    resBaseModel.Message = result._e;
                }
            }
            return resBaseModel;
        }
    }
}
