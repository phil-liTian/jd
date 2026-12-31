using Mc.ClientUser.Business;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.ClientUser.MQ.Model.SubModel.CRM3;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.MQSubscribe.CRM3
{
    /// <summary>
    /// 用户资料更新
    /// </summary>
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
            Mc.ClientUser.MQ.MQClient.Instance.Subscribe<MQ_SubCRM3_UserInfo>("crm3.updateuserinfo.usercenter", "crm3.event", "crm3.updateuserinfo", UpdateUserInfo);
        }
        private static bool UpdateUserInfo(MQ_SubCRM3_UserInfo sub_userinfo)
        {
            List<long> mallidlist = null;
            var malllist = mallRepo.GetListAsync(t => t.GroupID == sub_userinfo.groupId && t.Status != Mall.Enum.Status.Deleted, includeFieldExp: t => new { t.ID }).Result;
            if (malllist != null && malllist.Count > 0)
            {
                mallidlist = malllist.Select(t => t.ID).ToList();
            }
            if (mallidlist != null && mallidlist.Count > 0)
            {
                var mallcard = mallCardRepo.GetAsync(t => t.RefID == sub_userinfo.userRefId && mallidlist.Contains(t.MallID) && t.Status == Mall.Enum.Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred).Result;
                if (mallcard != null)
                {
                    var userinfo = userInfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Mall.Enum.Status.Normal, readPreference: ReadPreference.PrimaryPreferred).Result;
                    if (userinfo == null)
                    {
                        userinfo = new Entity.UserInfo();
                        userinfo.UID = mallcard.UID;
                    }
                    userinfo.UserName = sub_userinfo.userInfo.userName;
                    userinfo.Gender = (GenderType)sub_userinfo.userInfo.gender;
                    userinfo.AcceptInfoTypeList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.AcceptInfoType>(sub_userinfo.userInfo.acceptInfoTypeList);
                    userinfo.ActiveInterestList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ActiveInterest>(sub_userinfo.userInfo.activeInterestList);
                    userinfo.Address = sub_userinfo.userInfo.address;
                    userinfo.Age = sub_userinfo.userInfo.age;
                    userinfo.Birthday = sub_userinfo.userInfo.birthday;
                    if (sub_userinfo.userInfo.birthday.HasValue)
                    {
                        //获取生日中的年份赋值到出生年份字段
                        userinfo.BirthorYear = Convert.ToInt32(sub_userinfo.userInfo.birthday.Value.ToString("yyyy"));
                    }
                    else if (sub_userinfo.userInfo.age.HasValue)
                    {
                        //根据年龄计算出出生年份
                        var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                        userinfo.BirthorYear = curYear - sub_userinfo.userInfo.age.Value;
                    }

                    userinfo.Business = sub_userinfo.userInfo.business;
                    userinfo.CarNO = sub_userinfo.userInfo.carNo;
                    userinfo.ChildrenCount = sub_userinfo.userInfo.childrenCount;
                    if (sub_userinfo.userInfo.conveyance == 0)
                    {
                        userinfo.Conveyance = null;
                    }
                    else
                    {
                        userinfo.Conveyance = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Conveyance>(sub_userinfo.userInfo.conveyance);
                    }
                    if (sub_userinfo.userInfo.education == 0)
                    {
                        userinfo.Education = null;
                    }
                    else
                    {
                        userinfo.Education = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Education>(sub_userinfo.userInfo.education);

                    }

                    userinfo.Email = sub_userinfo.userInfo.email;
                    userinfo.FocusInfoList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.FocusInfo>(sub_userinfo.userInfo.focusInfoList);
                    if (sub_userinfo.userInfo.hasChildren == 0)
                    {
                        userinfo.HasChildren = null;
                    }
                    else
                    {
                        userinfo.HasChildren = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.HasChildren>(sub_userinfo.userInfo.hasChildren);
                    }

                    userinfo.HobbyList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Hobby>(sub_userinfo.userInfo.hobbyList);
                    userinfo.IDNum = sub_userinfo.userInfo.idNum ;
                    if (sub_userinfo.userInfo.income == 0)
                    {
                        userinfo.Income = null;
                    }
                    else
                    {
                        userinfo.Income = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Income>(sub_userinfo.userInfo.income);
                    }
                    userinfo.InviteCode = sub_userinfo.userInfo.inviteCode;
                    if (sub_userinfo.userInfo.isPostal == 0)
                    {
                        userinfo.IsPostal = null;
                    }
                    else if (sub_userinfo.userInfo.isPostal == 1)
                    {
                        userinfo.IsPostal = false;
                    }
                    else
                    {
                        userinfo.IsPostal = true;
                    }
                    //userinfo.IsPostal = sub_userinfo.userInfo.isPostal;
                    if (sub_userinfo.userInfo.marital == 0)
                    {
                        userinfo.Marital = null;
                    }
                    else
                    {
                        userinfo.Marital = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Marital>(sub_userinfo.userInfo.marital);
                    }

                    if (sub_userinfo.userInfo.provinceId == 0 || sub_userinfo.userInfo.cityId == 0)
                    {
                        userinfo.ProvincialAreas = "";
                    }
                    else
                    {
                        var provinceID = sub_userinfo.userInfo.provinceId;
                        var cityID = sub_userinfo.userInfo.cityId;
                        var districtsID = sub_userinfo.userInfo.districtsId;
                        var province = !string.IsNullOrEmpty(sub_userinfo.userInfo.province) ? sub_userinfo.userInfo.province : "";
                        var city = !string.IsNullOrEmpty(sub_userinfo.userInfo.city) ? sub_userinfo.userInfo.city : "";
                        var districts = !string.IsNullOrEmpty(sub_userinfo.userInfo.districts) ? sub_userinfo.userInfo.districts : "";

                        userinfo.ProvincialAreas = "{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
                    }
                    //userinfo.ProvincialAreas = string.Format("{{\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":{3},\"City\":{4},\"Districts\":{5}}}", sub_userinfo.userInfo.provinceId, sub_userinfo.userInfo.cityId, sub_userinfo.userInfo.districtsId, sub_userinfo.userInfo.province != null ? sub_userinfo.userInfo.province : "", sub_userinfo.userInfo.city != null ? sub_userinfo.userInfo.city : "", sub_userinfo.userInfo.districts != null ? sub_userinfo.userInfo.districts : "");

                    userinfo.Reference = sub_userinfo.userInfo.reference;
                    userinfo.ShoppingInterestList = Mc.ClientUser.Business.CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ShoppingInterest>(sub_userinfo.userInfo.shoppingInterestList);
                    userinfo.Wechat = sub_userinfo.userInfo.wechat;
                    userinfo.ThirdCardNo = sub_userinfo.userInfo.thirdCardNo;

                    userinfo.CredentialsType = (Mall.Enum.CredentialsType)sub_userinfo.userInfo.credentialsType;
                    userinfo.Credentials = sub_userinfo.userInfo.credentials;

                    DateTime cBirthday1;
                    if (DateTime.TryParse(sub_userinfo.userInfo.childBirthday1, out cBirthday1))
                    {
                        userinfo.ChildrenBirthday1 = cBirthday1;
                    }
                    DateTime cBirthday2;
                    if (DateTime.TryParse(sub_userinfo.userInfo.childBirthday2, out cBirthday2))
                    {
                        userinfo.ChildrenBirthday2 = cBirthday2;
                    }
                    DateTime cBirthday3;
                    if (DateTime.TryParse(sub_userinfo.userInfo.childBirthday3, out cBirthday3))
                    {
                        userinfo.ChildrenBirthday3 = cBirthday3;
                    }
                    userinfo.Remark1 = sub_userinfo.userInfo.remark1;
                    userinfo.Remark2 = sub_userinfo.userInfo.remark2;
                    userinfo.Remark3 = sub_userinfo.userInfo.remark3;
                    userinfo.Remark4 = sub_userinfo.userInfo.remark4;
                    userinfo.Remark5 = sub_userinfo.userInfo.remark5;
                    userinfo.Remark6 = sub_userinfo.userInfo.remark6;
                    userinfo.Remark7 = sub_userinfo.userInfo.remark7;
                    userinfo.Remark8 = sub_userinfo.userInfo.remark8;
                    userinfo.Remark9 = sub_userinfo.userInfo.remark9;
                    userinfo.Remark10 = sub_userinfo.userInfo.remark10;
                    userinfo.Remark11 = sub_userinfo.userInfo.remark11;
                    userinfo.Remark12 = sub_userinfo.userInfo.remark12;
                    userinfo.Remark13 = sub_userinfo.userInfo.remark13;
                    userinfo.Remark14 = sub_userinfo.userInfo.remark14;
                    userinfo.Remark15 = sub_userinfo.userInfo.remark15;
                    userinfo.Remark16 = sub_userinfo.userInfo.remark16;
                    userinfo.Remark17 = sub_userinfo.userInfo.remark17;
                    userinfo.Remark18 = sub_userinfo.userInfo.remark18;
                    userinfo.Remark19 = sub_userinfo.userInfo.remark19;
                    userinfo.Remark20 = sub_userinfo.userInfo.remark20;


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
