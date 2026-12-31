using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Repository;
using Mc.ClientUser.ThirdPartAgent;
using Mc.Mall.Enum;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Code;
using Mc.ClientUser.Service.ContractModel;
using Mc.Mall.Entity;
using MongoDB.Driver;
using Mc.CouponCenter.Enum;

namespace Mc.ClientUser.Business
{
    /// <summary>
    ///用户Merge
    /// </summary>
    public class UserMergeBusiness
    {
        #region 仓储
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        private static UserRepo userRepo
        {
            get
            {
                ;
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        private static UserSNSInfoRepo usersnsinfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }
        private static BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }

        private static MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        #endregion
        /// <summary>
        /// 用户数据merge
        /// </summary>
        /// <returns></returns>
        public static async Task UserMerge(long mallid, string mobile, string oauthid, User user, UserSNSInfo usersnsinfo)
        {
            var usersnsinfocurrent = await usersnsinfoRepo.GetAsync(t => t.MallID == mallid && t.UserID == user.ID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
            //微信 OauthID关联合并到轻应用的user上
            usersnsinfo.Status = Status.Deleted;
            usersnsinfo.LogicID = usersnsinfo.ID;
            usersnsinfo.UpdateTime = DateTime.Now;
            await usersnsinfoRepo.UpdateOneAsync(t => t.ID == usersnsinfo.ID && t.MallID == usersnsinfo.MallID, usersnsinfo, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            //生成新的绑定关系
            var usersnsinfonew = new UserSNSInfo()
            {
                MallID = mallid,
                OauthID = usersnsinfo.OauthID,
                MallName = usersnsinfo.MallName,
                ProjectType = usersnsinfo.ProjectType,
                SNSEnum = usersnsinfo.SNSEnum,
                UserID = user.ID,
            };

            await usersnsinfoRepo.InsertAsync(usersnsinfonew, writeConcern: MongoDB.Driver.WriteConcern.Acknowledged);
            #region SNS用户绑定事件发布订阅
            UserBusniess.SendUserSNSInfoMQ(usersnsinfonew);
            #endregion
            //登出当前用户token
            if (usersnsinfocurrent != null)
            {
                await Mc.ClientUser.Business.UserBusniess.RemoveToken(user.Token);
                await usersnsinfoRepo.UpdateOneAsync(t => t.ID == usersnsinfocurrent.ID,
                    UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                    .Set(t => t.LogicID, usersnsinfocurrent.ID)
                    .Set(t => t.UpdateTime, DateTime.Now));
            }

            //登出之前用户token
            var userold = await userRepo.GetAsync(t => t.ID == usersnsinfo.UserID);
            if (userold != null)
            {
                await Mc.ClientUser.Business.UserBusniess.RemoveToken(userold.Token);
            }
        }
        /// <summary>
        /// 会员积分数据merge
        /// </summary>
        /// <returns></returns>
        public static async Task MallCardMerge(long mallID, long userID_from, long userID_to)
        {
            //合并之前的业务数据 (将微信用户生成的mallcard 数据及券数据合并到轻应用开卡数据) 

            //会员积分
            var mallcardsns = await mallCardRepo.GetAsync(t => t.UID == userID_from && t.MallID == mallID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            var mallcarduser = await mallCardRepo.GetAsync(t => t.UID == userID_to && t.MallID == mallID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcardsns != null && mallcarduser != null)
            {
                if (!string.IsNullOrEmpty(mallcardsns.Mobile) && !mallcardsns.Mobile.StartsWith("Phone") && !string.IsNullOrEmpty(mallcarduser.Mobile))
                {
                    return;
                }
                var usercontext = await ThirdPartContext.GetUserHelper(mallID);
                if (usercontext != null)
                {
                    /*积分操作事务*/
                    //1、扣除来源积分
                    var res1 = await usercontext.UpdateBonus(mallID, userID_from, -mallcardsns.Bonus, "", BonusAction.MergeMallCard, BonusAction.MergeMallCard.GetDesc());
                    if (res1.DStatus != 1)
                    {
                        //记录失败异常

                        return;
                    }
                    //2、生成扣除记录
                    //会员积分历史
                    var model1 = new BonusHistoryUser();
                    model1.MallID = mallID;
                    model1.MallCardID = mallcardsns.ID;
                    model1.UserID = userID_from;
                    model1.RefID = "-" + mallcardsns.ID.ToString();
                    model1.BonusAction = BonusAction.MergeMallCard;
                    model1.ActionName = BonusAction.MergeMallCard.GetDesc();
                    model1.Bonus = -mallcardsns.Bonus;
                    model1.Desc = "会员合并,减少积分";
                    model1.CardNo = mallcardsns.CardNo;
                    model1.OpenCardNo = mallcardsns.RefID;
                    model1.Mobile = mallcardsns.Mobile;
                    model1.BonusTime = DateTime.Now;
                    model1.UpdateTime = DateTime.Now;
                    await bonushistoryuserrep.InsertAsync(model1, MongoDB.Driver.WriteConcern.Acknowledged);


                    //3、添加目的积分
                    var res2 = await usercontext.UpdateBonus(mallID, userID_to, mallcardsns.Bonus, "", BonusAction.MergeMallCard, BonusAction.MergeMallCard.GetDesc());
                    if (res2.DStatus != 1)
                    {
                        //记录失败异常

                        return;
                    }
                    //4、生成添加记录
                    //会员积分历史
                    var model = new BonusHistoryUser();
                    model.MallID = mallID;

                    model.UserID = userID_to;
                    model.RefID = mallcardsns.ID.ToString();
                    model.BonusAction = BonusAction.MergeMallCard;
                    model.ActionName = BonusAction.MergeMallCard.GetDesc();
                    model.Bonus = mallcardsns.Bonus;
                    model.Desc = "会员合并,增加积分";
                    model.MallCardID = mallcarduser.ID;
                    model.CardNo = mallcarduser.CardNo;
                    model.OpenCardNo = mallcarduser.RefID;
                    model.Mobile = mallcarduser.Mobile;
                    model.BonusTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    await bonushistoryuserrep.InsertAsync(model, MongoDB.Driver.WriteConcern.Acknowledged);
                }
            }
        }
        /// <summary>
        /// 券数据merge
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID_from"></param>
        /// <param name="userID_to"></param>
        /// <returns></returns>
        public static async Task CouponMerge(long mallID, long userID_from, long userID_to)
        {
            var userfrom = await userRepo.GetAsync(t => t.ID == userID_from);
            var user = await userRepo.GetAsync(t => t.ID == userID_to);
            if (user == null)
            {
                return;
            }
            if (!string.IsNullOrEmpty(userfrom.Mobile) && !userfrom.Mobile.StartsWith("Phone") && !string.IsNullOrEmpty(user.Mobile))
            {
                return;
            }
            Coupon.API.ContractModel.DTO.V1.OperatingCoupon.MergeParam request = new Coupon.API.ContractModel.DTO.V1.OperatingCoupon.MergeParam()
            {
                MallID = mallID,
                OldUserID = userID_from,
                NewUserID = userID_to,
                Mobile = user.Mobile,
                NickName = user.NickName,
                ChangeChannel = CouponChangeChannelV2.UserSystem,
                ChangePlatform = CouponChangePlatformV2.Web
            };
            var resCoupon = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.MergeAsync(request);
            //var resCoupon = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.CouponMerge(request);//(request.MallID, usercoupon.LaunchID, usercoupon.UserID, "", "", "", "", platType, CardVoucher.Enum.ReceiveState.Receive, request.TranID);
            if (resCoupon.Code == Coupon.API.ClientCode.APIClientCode.Success)
            {

            }
        }
    }
}

