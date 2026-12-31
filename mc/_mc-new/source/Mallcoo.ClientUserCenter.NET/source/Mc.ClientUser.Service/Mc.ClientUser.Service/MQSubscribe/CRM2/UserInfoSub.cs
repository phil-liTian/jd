using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.Repository;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe
{
    public class UserInfoSub
    {
        #region
        private static ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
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
        private static MallGroupRepo mallGroupRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallGroupRepo>();
            }
        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        #endregion
        public static void Sub()
        {
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_Sub_UserInfo>("crm2.updateuserinfo.usercenter", "crm2", "crm2.updateuserinfo", UpdateUserInfo);
        }
        private static bool UpdateUserInfo(MQ_Sub_UserInfo sub_userinfo)
        {
            List<long> mallidlist = null;
            var malllist = mallRepo.GetListAsync(t => t.GroupID == sub_userinfo.GroupID && t.Status == Mall.Enum.Status.Normal, includeFieldExp: t => new { t.ID }).Result;
            if (malllist != null && malllist.Count > 0)
            {
                mallidlist = malllist.Select(t => t.ID).ToList();
            }
            if (mallidlist != null && mallidlist.Count > 0)
            {
                var mallcard = mallCardRepo.GetAsync(t => t.RefID == sub_userinfo.UserID.ToString() && mallidlist.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred).Result;
                if (mallcard != null)
                {
                    var userinfo = userInfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred).Result;
                    if (userinfo == null)
                    {
                        userinfo = new Entity.UserInfo();
                        userinfo.UID = mallcard.UID;
                    }
                    userinfo.UserName = sub_userinfo.UserName;
                    userinfo.Gender = sub_userinfo.Gender;
                    userinfo.AcceptInfoTypeList = sub_userinfo.AcceptInfoTypeList;
                    userinfo.ActiveInterestList = sub_userinfo.ActiveInterestList;
                    userinfo.Address = sub_userinfo.Address;
                    userinfo.Age = sub_userinfo.Age;
                    userinfo.Birthday = sub_userinfo.Birthday;
                    if (sub_userinfo.Birthday.HasValue)
                    {
                        //获取生日中的年份赋值到出生年份字段
                        userinfo.BirthorYear = Convert.ToInt32(sub_userinfo.Birthday.Value.ToString("yyyy"));
                    }
                    else if (sub_userinfo.Age.HasValue)
                    {
                        //根据年龄计算出出生年份
                        var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                        userinfo.BirthorYear = curYear - sub_userinfo.Age.Value;
                    }

                    userinfo.Business = sub_userinfo.Business;
                    userinfo.CarNO = sub_userinfo.CarNO;
                    userinfo.ChildrenCount = sub_userinfo.ChildrenCount;
                    userinfo.Conveyance = sub_userinfo.Conveyance;
                    userinfo.Education = sub_userinfo.Education;
                    userinfo.Email = sub_userinfo.Email;
                    userinfo.FocusInfoList = sub_userinfo.FocusInfoList;
                    userinfo.HasChildren = sub_userinfo.HasChildren;
                    userinfo.HobbyList = sub_userinfo.HobbyList;
                    userinfo.IDNum = sub_userinfo.IDNum;
                    userinfo.Income = sub_userinfo.Income;
                    userinfo.InviteCode = sub_userinfo.InviteCode;
                    userinfo.IsPostal = sub_userinfo.IsPostal;
                    userinfo.Marital = sub_userinfo.Marital;
                    userinfo.ProvincialAreas = sub_userinfo.ProvincialAreas;
                    userinfo.Reference = sub_userinfo.Reference;
                    userinfo.ShoppingInterestList = sub_userinfo.ShoppingInterestList;
                    userinfo.Wechat = sub_userinfo.Wechat;
                    userinfo.ThirdCardNo = sub_userinfo.ThirdCardNo;
                    userinfo.UpdateTime = DateTime.Now;
                    if (userinfo.ID != 0)
                    {
                        userInfoRepo.UpdateOneAsync(t => t.ID == userinfo.ID, userinfo).Wait();
                    }
                    else
                    {
                        userInfoRepo.InsertAsync(userinfo).Wait();
                    }
                }
            }
            return true;
        }
    }
}
