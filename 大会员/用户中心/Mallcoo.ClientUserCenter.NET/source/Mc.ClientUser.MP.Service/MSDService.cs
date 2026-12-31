using Mc.ClientUser.Repository;
using MongoDB.Repository;
using Mc.Mall.Entity;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.ClientUser.Entity.MemberServiceDesk;
using Mc.Mall.Enum;
using MallCoo.Framework.MongoDB;
using Newtonsoft.Json.Linq;
using System.Text;
using Mc.ClientUser.Enum;
using Newtonsoft.Json;
using MongoDB.Driver;
using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.MP.Business.DataDict;
using Mc.ClientUser.MP.Business;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Service.ContractModel.MPAPI;
using ContractModel = Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Repository.MallBase;
using Microsoft.AspNetCore.Mvc;
using Mc.MVip.Contract.Model;
using System.Collections.Generic;

namespace Mc.ClientUser.MP.Service
{
    /// <summary>
    /// 会员客服台接口
    /// </summary>
    public static class MSDService
    {
        #region 仓储 
        private static ConsBonusHistoryRepo consBonusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsBonusHistoryRepo>();
            }
        }
        

        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        private static BonusRemarkConfigRepo bonusRemarkConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<BonusRemarkConfigRepo>();
            }
        }

        private static MallConfigRepo mallConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static InternationalMobileCodeRepo internationalMobileCodeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<InternationalMobileCodeRepo>();
            }
        }

        private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
            }
        }

        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }

        //public static UserTokenRepo userTokenRepo = new UserTokenRepo();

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

        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }

        private static ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }
        
        private static MemberTagRepo memberTagRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberTagRepo>();
            }
        }

        private static ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }

        }

        private static MemberServiceDeskConfigRepo memberServiceDeskConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberServiceDeskConfigRepo>();
            }

        }

        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }

        }

        private static ConsumeRepo consumeRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ConsumeRepo>();
            }

        }
        
        #endregion

        #region 会员客服台查询

        /// <summary>
        /// 用户会员查询
        /// 平台ID查询会员
        /// 对应mp中MemberSearchResultView和PlatFormSearchResultView接口
        //返回ViewBag.User、ViewBag.MallCard、ViewBag.MSDUserInfoViewModelList、ViewBag.ViewableTagList、ViewBag.CustomJumpList、ViewBag.OperateList、ViewBag.JumpList、ViewBag.ManagerRealName
        //ViewBag.mallConfig、ViewBag.internationalMobileCodeList: 修改手机号时需要验证国际手机号，可以后置
        //ViewBag.GradeCommentList、ViewBag.MccList：等级备注预设，调整等级弹窗使用，可以后置
        //ViewBag.BonusRemarkConfig：积分备注预设，调整积分弹窗使用，可以后置
        /// </summary>
        /// <param name="request"></param>    
        /// <returns></returns>
        public static async Task<MemberSearchResponse> MemberSearch(MemberSearchRequest request)
        {
            MemberSearchResponse res = new MemberSearchResponse() { Data = new MemberSearchCModel() };
            if (request == null || request.MallID == 0 || string.IsNullOrEmpty(request.Key))
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            long mallID = request.MallID;
            int type = request.Type;
            string key = request.Key;

            User user = null;
            MallCard mallCard = null;

            var memberServiceDeskConfig = await memberServiceDeskConfigRepo.GetAsync(t => t.MallID == mallID);
            if (memberServiceDeskConfig == null) memberServiceDeskConfig = new MemberServiceDeskConfig();
            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(mallID) && s.Status != Status.Deleted);
            if (projectconfigObj == null || projectconfigObj.IDList == null || projectconfigObj.IDList.Count == 0)
            {
                res.Code = CodeEnum.MallNotExist.GetValue();
                res.Message = CodeEnum.MallNotExist.GetDesc();
                return res;
            }
            List<long> mallids = projectconfigObj.IDList;

            #region 查询用户和会员

            if (type == 1)
            {
                //根据手机号查询
                user = await userRepo.GetAsync(t => mallids.Contains(t.MallID) && t.Mobile == key && t.Status != Status.Deleted, sortExp: t => t.ID, sortType: SortType.Descending);
            }
            else if (type == 2)
            {
                //根据会员卡号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.CardNo == key && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if (mallCard != null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }
            else if (type == 3)
            {
                //根据用户ID查询
                long myuserID;
                if (long.TryParse(key, out myuserID))
                {
                    user = await userRepo.GetAsync(x => x.ID == myuserID && x.Status != Status.Deleted); //冻结也可以修改会员
                }
            }
            else if (type == 4)
            {
                //根据外部编号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.RefID == key && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if (mallCard != null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }
            else if (type == 5)
            {
                //根据动态会员卡号查询
                var cardNoFromDynamicMemberNo = await MemberCardBusiness.GetMallCardNoByDynamicMemberNo(key);
                //根据会员卡号查询
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.CardNo == cardNoFromDynamicMemberNo && x.Status != Status.Deleted && x.IsBindUser == true); //冻结也可以修改会员
                if (mallCard != null && mallCard.ID > 0)
                {
                    user = await userRepo.GetAsync(x => x.ID == mallCard.UID);
                }
            }
            else if (type == 6)
            {
                //根据公众号openid查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                if (userSnsInfo != null)
                {
                    long userId = userSnsInfo.UserID;
                    user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted);
                }
            }
            else if (type == 7)
            {
                //根据小程序openid查询
                var wxOpenIDAndMini = await wxOpenidAndMimiRepo.GetAsync(t => t.MallID == mallID && t.MiniOpenID == key && t.Status == Status.Normal);
                if (wxOpenIDAndMini != null)
                {
                    var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == wxOpenIDAndMini.OpenID && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                    if (userSnsInfo != null)
                    {
                        long userId = userSnsInfo.UserID;
                        user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted);
                    }
                }
            }
            else if (type == 8)
            {
                //根据支付宝UID查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.AliPay);
                if (userSnsInfo != null)
                {
                    long userId = userSnsInfo.UserID;
                    user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted);
                }

            }
            else if (type == 9)
            {
                //根据云闪付userId查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.Yunshanfu);
                if (userSnsInfo != null)
                {
                    long userId = userSnsInfo.UserID;
                    user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted);
                }

            }
            else if (type == 10)
            {
                //根据抖音小程序openid查询
                var userSnsInfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.OauthID == key && t.Status == Status.Normal && t.SNSEnum == SNSType.DouYin);
                if (userSnsInfo != null)
                {
                    long userId = userSnsInfo.UserID;
                    user = await userRepo.GetAsync(x => x.ID == userId && x.Status != Status.Deleted);
                }
            }

            #endregion

            //用户
            if (user == null)
            {
                res.Code = CodeEnum.UserIsNull.GetValue();
                res.Message = CodeEnum.UserIsNull.GetDesc();
                return res;
            }
            res.Data.User = ModelConverter.ConvertObject<Mall.Entity.User, UserMSDModel>(user);

            var mall =await mallRepo.GetAsync(user.MallID);
            if (mall != null)
            {
                res.Data.User.MallName = mall.Name;
            }

            //查询用户资料
            var userinfo = await userInfoRepo.GetAsync(x => x.UID == user.ID);
            if (userinfo != null)
            {
                #region 用户资料的生日处理

                if (userinfo.Birthday.HasValue)
                {
                    //生日填写过的以生日为准计算年龄
                    var nowNum = 0;
                    var birNum = 0;
                    if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                        int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                    {
                        userinfo.Age = (nowNum - birNum) / 10000;
                    }
                }
                //出生年份有值的以出生年份为准计算年龄
                if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
                {
                    var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                    userinfo.Age = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value) : 0;
                }

                #endregion
            }

            var msdUserInfoViewModelList = getViewableUserInfo(userinfo, memberServiceDeskConfig.VisibleFieldsList, memberServiceDeskConfig.SensitiveFieldsList);
            res.Data.MSDUserInfoViewModelList = msdUserInfoViewModelList;

            //查询标签
            var viewableTagList = getViewableUserTag(mallID, userinfo, memberServiceDeskConfig);
            res.Data.ViewableTagList = viewableTagList;

            //查询会员卡(补充查询一次)
            if (mallCard == null || mallCard.ID <= 0)
            {
                mallCard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == user.ID && x.Status != Status.Deleted && x.IsBindUser == true);
            }
            if (mallCard != null)
            {
                res.Data.MallCard = ModelConverter.ConvertObject<MallCard, MallCardMSDModel>(mallCard);
            }

            //客服台自定义跳转业务操作
            var cardNo = mallCard != null ? mallCard.CardNo : String.Empty;
            var customJumplist = getCustomJumpConfig(user.ID, user.Mobile, cardNo, memberServiceDeskConfig.CustomJumpList);
            res.Data.CustomJumpList = customJumplist;

            //客服台可操作、客服台可跳转业务操作
            res.Data.OperateList = memberServiceDeskConfig.OperateList;
            res.Data.JumpList = memberServiceDeskConfig.JumpList;

            return res;
        }

        /// <summary>
        /// 获取可见的用户资料
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="visibleFieldsList"></param>
        /// <param name="sensitiveFieldsList"></param>
        /// <returns></returns>
        private static List<UserInfoMSDModel> getViewableUserInfo(UserInfo userinfo, List<MallCardFieldsSetting> visibleFieldsList, List<MallCardFieldsSetting> sensitiveFieldsList)
        {
            List<UserInfoMSDModel> data = new List<UserInfoMSDModel>();
            if (visibleFieldsList == null) { return data; }
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (sensitiveFieldsList != null && sensitiveFieldsList.Count > 0)
            {
                foreach (var item in sensitiveFieldsList)
                {
                    switch (item.Name)
                    {
                        case "UserName":
                            isSName = true; break;
                        case "IDNum":
                            isSIdCardNumber = true; break;
                        case "??":
                            isSMobile = true; break;
                        case "Address":
                            isSHomeAddress = true; break;
                        case "Email":
                            isSEmail = true; break;
                        case "CarNO":
                            isSCarNumber = true; break;
                    }
                }
            }

            foreach (var item in visibleFieldsList)
            {
                UserInfoMSDModel model = new UserInfoMSDModel();
                model.Key = item.Desc;

                if (item.Type == MallCardFieldsType.Password) { continue; }
                if (item.Type == MallCardFieldsType.Credentials)
                {
                    var credentialsType = userinfo.CredentialsType;
                    var value = userinfo.Credentials;
                    model.Key = "证件类型";
                    model.Value = credentialsType == CredentialsType.Nil ? "" : credentialsType.Description();
                    data.Add(model);

                    UserInfoMSDModel model_2 = new UserInfoMSDModel();
                    model_2.Key = "证件";
                    model_2.Value = value;
                    data.Add(model_2);
                }
                else if (item.Type == MallCardFieldsType.Text || item.Type == MallCardFieldsType.VehicleNumber || item.Type == MallCardFieldsType.Area)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.UserName)
                    {
                        value = userinfo.UserName;
                        if (isSName && !string.IsNullOrEmpty(userinfo.UserName))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.UserName, 1, 0, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.IDNum)
                    {
                        value = userinfo.IDNum;
                        if (isSIdCardNumber && !string.IsNullOrEmpty(userinfo.IDNum))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.IDNum, 3, 4, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Address)
                    {
                        value = userinfo.Address;
                        if (isSHomeAddress && !string.IsNullOrEmpty(userinfo.Address))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.Address, 3, 0, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Business)
                    {
                        value = userinfo.Business;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Email)
                    {
                        value = userinfo.Email;
                        if (isSEmail && !string.IsNullOrEmpty(userinfo.Email))
                        {
                            var emailIndex = userinfo.Email.LastIndexOf("@");
                            var endEmailIndex = 0;
                            if (emailIndex != -1)
                            {
                                endEmailIndex = userinfo.Email.Length - emailIndex;
                            }
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.Email, 3, endEmailIndex, isReplace: true);
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Wechat)
                    {
                        value = userinfo.Wechat;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Reference)
                    {
                        value = userinfo.Reference;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.InviteCode)
                    {
                        value = userinfo.InviteCode;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ThirdCardNo)
                    {
                        value = userinfo.ThirdCardNo;
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.CarNO)
                    {
                        value = userinfo.CarNO;
                        if (isSCarNumber && !string.IsNullOrEmpty(userinfo.CarNO))
                        {
                            value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(userinfo.CarNO, 3, 1, isReplace: true);
                        }
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Dropdownbox || item.Type == MallCardFieldsType.Radiobutton)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.Gender)
                    {
                        value = userinfo.Gender.HasValue && DataDict.GenderTypeFullDicts.ContainsKey(userinfo.Gender.Value) ? DataDict.GenderTypeFullDicts[userinfo.Gender.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Education)
                    {
                        value = userinfo.Education.HasValue && DataDict.EducationDicts.ContainsKey(userinfo.Education.Value) ? DataDict.EducationDicts[userinfo.Education.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Marital)
                    {
                        value = userinfo.Marital.HasValue && DataDict.MaritalDicts.ContainsKey(userinfo.Marital.Value) ? DataDict.MaritalDicts[userinfo.Marital.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.HasChildren)
                    {
                        value = userinfo.HasChildren.HasValue && DataDict.HasChildrenDicts.ContainsKey(userinfo.HasChildren.Value) ? DataDict.HasChildrenDicts[userinfo.HasChildren.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Income)
                    {
                        value = userinfo.Income.HasValue && DataDict.IncomeDicts.ContainsKey(userinfo.Income.Value) ? DataDict.IncomeDicts[userinfo.Income.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Conveyance)
                    {
                        value = userinfo.Conveyance.HasValue && DataDict.ConveyanceDicts.ContainsKey(userinfo.Conveyance.Value) ? DataDict.ConveyanceDicts[userinfo.Conveyance.Value] : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.IsPostal)
                    {
                        value = userinfo.IsPostal.HasValue && DataDict.IsPostalDicts.ContainsKey(userinfo.IsPostal.Value) ? DataDict.IsPostalDicts[userinfo.IsPostal.Value] : "";
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Datepicker)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.Birthday)
                    {
                        value = userinfo.Birthday.HasValue ? userinfo.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday1)
                    {
                        value = userinfo.ChildrenBirthday1.HasValue ? userinfo.ChildrenBirthday1.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday2)
                    {
                        value = userinfo.ChildrenBirthday2.HasValue ? userinfo.ChildrenBirthday2.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ChildrenBirthday3)
                    {
                        value = userinfo.ChildrenBirthday3.HasValue ? userinfo.ChildrenBirthday3.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Number)
                {
                    var value = "";
                    if (item.OpenMallCardField == OpenMallCardField.ChildrenCount)
                    {
                        value = userinfo.ChildrenCount.ToString();
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.Age)
                    {
                        value = userinfo.Age.ToString();
                    }
                    model.Value = value;
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.Checkbox || item.Type == MallCardFieldsType.ManyCheckBox)
                {
                    var value = "";
                    List<string> checkboxsstring = new List<string>();
                    if (item.OpenMallCardField == OpenMallCardField.Hobby && userinfo.HobbyList != null)
                    {
                        foreach (var dict in DataDict.HobbyDicts)
                        {
                            if (userinfo.HobbyList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.FocusInfo && userinfo.FocusInfoList != null)
                    {
                        foreach (var dict in DataDict.FocusInfoDicts)
                        {
                            if (userinfo.FocusInfoList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.AcceptInfoType && userinfo.AcceptInfoTypeList != null)
                    {
                        foreach (var dict in DataDict.AcceptInfoTypeDicts)
                        {
                            if (userinfo.AcceptInfoTypeList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ShoppingInterest && userinfo.ShoppingInterestList != null)
                    {
                        foreach (var dict in DataDict.ShoppingInterestDicts)
                        {
                            if (userinfo.ShoppingInterestList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else if (item.OpenMallCardField == OpenMallCardField.ActiveInterest && userinfo.ActiveInterestList != null)
                    {
                        foreach (var dict in DataDict.ActiveInterestDicts)
                        {
                            if (userinfo.ActiveInterestList.Contains(dict.Key))
                            {
                                checkboxsstring.Add(dict.Value);
                            }
                        }
                    }
                    else
                    {
                        value = getRemarkValue(item, userinfo);
                    }
                    model.Value = string.Join(",", checkboxsstring);
                    data.Add(model);
                }
                else if (item.Type == MallCardFieldsType.ProCityArea)
                {
                    var remarks = "";
                    List<string> area = new List<string>();
                    if (item.OpenMallCardField == OpenMallCardField.Province)
                    {
                        remarks = userinfo.ProvincialAreas;
                    }

                    if (!string.IsNullOrEmpty(remarks))
                    {
                        try
                        {
                            var vmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<ProvinceCityAreaViewModel>(remarks);
                            if (!vmodel.ProvinceID.HasValue || !vmodel.CityID.HasValue)
                            {
                                remarks = "";
                            }
                            else
                            {
                                area.Add(vmodel.Province);
                                area.Add(vmodel.City);
                                area.Add(vmodel.Districts);
                            }
                        }
                        catch { }
                    }
                    model.Value = string.Join(" ", area.Where(x => string.IsNullOrEmpty(x) == false).ToList());
                    data.Add(model);
                }
                else
                {
                    model.Value = getRemarkValue(item, userinfo);
                    data.Add(model);
                }
            }

            return data;
        }

        private static string getRemarkValue(MallCardFieldsSetting item, UserInfo userinfo)
        {
            string value = "";
            if (item.OpenMallCardField == OpenMallCardField.Remark1)
            {
                value = userinfo.Remark1;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark2)
            {
                value = userinfo.Remark2;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark3)
            {
                value = userinfo.Remark3;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark4)
            {
                value = userinfo.Remark4;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark5)
            {
                value = userinfo.Remark5;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark6)
            {
                value = userinfo.Remark6;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark7)
            {
                value = userinfo.Remark7;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark8)
            {
                value = userinfo.Remark8;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark9)
            {
                value = userinfo.Remark9;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark10)
            {
                value = userinfo.Remark10;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark11)
            {
                value = userinfo.Remark11;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark12)
            {
                value = userinfo.Remark12;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark13)
            {
                value = userinfo.Remark13;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark14)
            {
                value = userinfo.Remark14;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark15)
            {
                value = userinfo.Remark15;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark16)
            {
                value = userinfo.Remark16;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark17)
            {
                value = userinfo.Remark17;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark18)
            {
                value = userinfo.Remark18;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark19)
            {
                value = userinfo.Remark19;
            }
            else if (item.OpenMallCardField == OpenMallCardField.Remark20)
            {
                value = userinfo.Remark20;
            }

            return value;
        }

        /// <summary>
        /// 获取可见的用户标签
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="canViewUserTag"></param>
        /// <param name="canViewBITag"></param>
        /// <param name="selectBITagList"></param>
        /// <returns></returns>
        private static List<string> getViewableUserTag(long mallID, UserInfo userinfo, MemberServiceDeskConfig memberServiceDeskConfig)
        {
            List<string> data = new List<string>();
            //用户标签
            if (memberServiceDeskConfig.CanViewUserTag && userinfo.MemberTagIDList != null && userinfo.MemberTagIDList.Count > 0)
            {
                var userTags = userinfo.MemberTagIDList;
                List<MemberTag> memberTagList = memberTagRepo.GetList(w => w.MallID == mallID);
                var memberTagSelectedList = memberTagList.Where(x => userinfo.MemberTagIDList.Contains(x.ID)).ToList();
                if (memberTagSelectedList.Count > 0)
                {
                    var tagNames = memberTagSelectedList.Select(x => x.TagName).ToList();
                    data.AddRange(tagNames);
                }
            }

            //BI标签
            #region 查询BI用户标签
            if (memberServiceDeskConfig.CanViewBITag && memberServiceDeskConfig.SelectBITagList != null && memberServiceDeskConfig.SelectBITagList.Count > 0)
            {
                var targetMallID = string.IsNullOrEmpty(memberServiceDeskConfig.BIMallID) ? mallID : long.Parse(memberServiceDeskConfig.BIMallID);

                var url = System.Configuration.ConfigurationManager.AppSettings["BIApi"];
                string requesturl = "Query/GetUserTags";
                string postUrl = url + requesturl;
                string postparam = "mallid=" + targetMallID + "&uid=" + userinfo.UID;

                string result = ClientUser.Util.Common.GetReponseByURL(postUrl, postparam, contentType: "application/json");

                if (!string.IsNullOrEmpty(result))
                {
                    JObject jodetail = JObject.Parse(result);
                    if (!string.IsNullOrEmpty(jodetail["status"].ToString()))
                    {
                        if (jodetail["status"].ToString() == "1" && !string.IsNullOrEmpty(jodetail["tags"].ToString()) && jodetail["tags"].ToString() != "[]")//成功
                        {
                            var biTagList = JsonConvert.DeserializeObject<List<BITagViewModel>>(jodetail["tags"].ToString());

                            if (biTagList != null && biTagList.Count > 0)
                            {
                                biTagList.ForEach(x =>
                                {
                                    if (memberServiceDeskConfig.SelectBITagList.Contains(x.tag_group))
                                    {
                                        data.Add(x.tag_name);
                                    }
                                });
                            }
                        }
                    }
                }

            }
            #endregion

            return data;
        }

        /// <summary>
        /// 获取客服台自定义跳转业务操作
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="mobile"></param>
        /// <param name="cardNo"></param>
        /// <param name="customJumpList"></param>
        /// <returns></returns>
        private static List<CustomJumpConfig> getCustomJumpConfig(long userId, string mobile, string cardNo, List<CustomJumpConfig> customJumpList)
        {
            if (customJumpList == null || customJumpList.Count == 0) { return new List<CustomJumpConfig>(); }

            foreach (var item in customJumpList)
            {
                item.Url = ReplaceUrlParametersNew(item.Url, userId, mobile, cardNo);
            }

            return customJumpList;

        }

        private static List<JumpListModel> getJumpList(List<MSDCanJumpAction> jumpList, MallCard mallCard)
        {
            if (jumpList == null || jumpList.Count == 0) { return new List<JumpListModel>(); }

            List<JumpListModel> jumpListModels = new List<JumpListModel>();
            foreach (var item in jumpList)
            {
                string url = "";
                string name = item.GetDesc(); ;
                switch (item)
                {

                    case MSDCanJumpAction.Consume:
                        url = "https://user.mp-t.mallcoo.cn/POS/CsTicketBonusEdit?mallID=12066&groupID=5&cardno=";
                        break;
                    case MSDCanJumpAction.CouponVerify:
                        //WebConfig.SiteDomain_CardVoucherMP)CardVoucher/CardVoucherVerification?mallID=@(ViewBag.MallID)&groupID=1
                        url = "https://user.mp-t.mallcoo.cn/POS/CsTicketBonusEdit?mallID=12066&groupID=5&cardno=";
                        break;
                    case MSDCanJumpAction.GiftExchange:
                        //(WebConfig.SiteDomain_GiftMP)Gift/GiftExchange/List?mallID=@(ViewBag.MallID)&groupID=6
                        url = "https://user.mp-t.mallcoo.cn/POS/CsTicketBonusEdit?mallID=12066&groupID=5&cardno=";
                        break;
                    case MSDCanJumpAction.ActivityEntry:
                        //WebConfig.SiteDomain_MallMp)Promotion/ActivityList/?mallID=@(ViewBag.MallID)&groupID=1
                        url = "https://user.mp-t.mallcoo.cn/POS/CsTicketBonusEdit?mallID=12066&groupID=5&cardno=";
                        break;
                    default:
                        break;
                }

                JumpListModel jumpListModel = new JumpListModel()
                {
                    mSDCanJumpAction = item,
                    Name = name,
                    Url = url

                };

                jumpListModels.Add(jumpListModel);
            }

            return jumpListModels;

        }

        private static string ReplaceUrlParametersNew(string url, long userId, string mobile, string cardNo)
        {
            try
            {
                Uri uri = new Uri(url);
                StringBuilder sb = new StringBuilder(uri.ToString());

                // 处理userId参数
                string userIdStr = userId.ToString();
                sb.Replace("{userId}", userIdStr);

                // 处理mobile参数
                string mobileStr = Uri.EscapeDataString(mobile);
                sb.Replace("{mobile}", mobileStr);

                // 处理cardNo参数
                string cardNoStr = Uri.EscapeDataString(cardNo);
                sb.Replace("{CardNo}", cardNoStr);

                return sb.ToString();
            }
            catch
            {
                return "#";
            }
        }

        #endregion

        #region 查询相关配置

        /// <summary>
        /// 获取【MallConfig】[含是否支持国际手机号，以及当前配置的国际手机号格式]
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MallConfigGetResponse> MallConfigGet(MallConfigGetRequest request)
        {
            MallConfigGetResponse res = new MallConfigGetResponse() { Data = new MallConfigCModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            List<InternationalMobileCodeModel> InternationalMobileCodeList = new List<InternationalMobileCodeModel>();

            var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
            if (mallConfig != null && mallConfig.IsInternationalMobileNumber)
            {
                var internationalMobileCodeList = await internationalMobileCodeRepo.GetAll();
                foreach (var codeId in mallConfig.InternationalMobileIDList)
                {
                    var code = internationalMobileCodeList.Where(x => x.ID == codeId).FirstOrDefault();
                    if (code != null)
                    {
                        InternationalMobileCodeModel internationalMobileCodeModel = new InternationalMobileCodeModel();
                        internationalMobileCodeModel.ID = code.ID;
                        internationalMobileCodeModel.Code = code.Code;
                        internationalMobileCodeModel.Name = code.Name;
                        InternationalMobileCodeList.Add(internationalMobileCodeModel);
                    }
                }

                res.Data.IsInternationalMobileNumber = mallConfig.IsInternationalMobileNumber;
                res.Data.InternationalMobileCodeList = InternationalMobileCodeList;
            }

            return res;
        }

        /// <summary>
        /// 获取【积分调整】预设的备注
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<BonusRemarkConfigGetResponse> BonusRemarkConfigGet(MallConfigGetRequest request)
        {
            BonusRemarkConfigGetResponse res = new BonusRemarkConfigGetResponse() { Data = new BonusRemarkConfig() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            //List<InternationalMobileCodeModel> InternationalMobileCodeList = new List<InternationalMobileCodeModel>();

            var bonusRemarkConfig = bonusRemarkConfigRepo.Get(x => x.MallID == request.MallID);
            if (bonusRemarkConfig != null)
            {
                //过滤掉不显示的
                if (bonusRemarkConfig.BonusRemarkList != null && bonusRemarkConfig.BonusRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusRemarkList = bonusRemarkConfig.BonusRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }

                if (bonusRemarkConfig.BonusKfRemarkList != null && bonusRemarkConfig.BonusKfRemarkList.Count > 1)
                {
                    bonusRemarkConfig.BonusKfRemarkList = bonusRemarkConfig.BonusKfRemarkList.Where(x => x.IsDisplay == 1).ToList();
                }

                res.Data = bonusRemarkConfig;
            }

            return res;
        }

        /// <summary>
        /// 获取项目下全部的【会员卡等级】
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<MemberCardConfigMPGetResponse> MemberCardConfigGet(MallConfigGetRequest request)
        {
            MemberCardConfigMPGetResponse res = new MemberCardConfigMPGetResponse() { Data =new List<MemberCardConfig>()};
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var mccList = await memberCardConfigRepo.GetList(request.MallID);
            res.Data = mccList;

            return res;
        }

        /// <summary>
        /// 默认【升降级备注】获取接口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetGradeCommentConfigResponse> GetGradeCommentConfig(MallConfigGetRequest request)
        {
            GetGradeCommentConfigResponse res = new GetGradeCommentConfigResponse() { Data = new GetGradeCommentConfigModel() };
            if (request == null || request.MallID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var gradeCommentRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeCommentConfigAsync(new ContractModel.GetGradeCommentConfigRequest()
            {
                MallID = request.MallID
            });

            if (gradeCommentRes.Code == CodeEnum.Success.GetValue() && gradeCommentRes.Data != null)
            {
                res.Data.GradeCommentList = gradeCommentRes.Data.GradeCommentList;
                res.Data.IsOpenGradeComment = gradeCommentRes.Data.IsOpenGradeComment;
            }

            return res;
        }

       
        #endregion

        /// <summary>
        /// 二级table列表获取
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<TableSearchResponse> TableSearch(TableSearchRequest request)
        {
            TableSearchResponse res = new TableSearchResponse();
            if (request == null || request.MallID == 0 || request.UserID==0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var projectconfigObj = await projectConfigRepo.GetAsync(s => s.IDList.Contains(request.MallID) && s.Status != Status.Deleted);
            if (projectconfigObj == null)
            {
                res.Code = CodeEnum.MallConfigNotCompalte.GetValue();
                res.Message = CodeEnum.MallConfigNotCompalte.GetDesc();
                return res;
            }

            if (request.Type == 11)
            {
                ChangeMobileHistoryResponse response = new ChangeMobileHistoryResponse() { List=new List<ChangeMobileHistory>()};

                var data = await changeMobileHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.UserID == request.UserID,
                     sortExp: s => s.CreateTime, sortType: SortType.Descending);
                if(data!=null && data.Count > 0)
                {
                    response.List = data;
                }
                res.Data= response;
            }else if (request.Type == 12)
            {
                ChangeUserStatusHistoryResponse response = new ChangeUserStatusHistoryResponse() { List = new List<ChangeUserStatusHistory>() };

                var data = await changeUserStatusHistoryRepo.GetListAsync(g => projectconfigObj.IDList.Contains(g.MallID) && g.TableKeyID == request.UserID 
                    && g.UserUpdateStatusType == UserUpdateStatusType.User, sortExp: s => s.ID, sortType: SortType.Descending);
                if (data != null && data.Count > 0)
                {
                    response.List = data;
                }
                res.Data = response;
            }else if(request.Type == 13)
            {
                ChangeUserStatusHistoryResponse response = new ChangeUserStatusHistoryResponse() { List = new List<ChangeUserStatusHistory>() };

                var mallcard = await mallCardRepo.GetAsync(x => x.MallID == request.MallID && x.UID == request.UserID && x.Status != Status.Deleted && x.IsBindUser == true);
                if (mallcard != null)
                {
                    var data = await changeUserStatusHistoryRepo.GetListAsync(g => g.MallID == request.MallID && g.TableKeyID == mallcard.ID && g.UserUpdateStatusType == UserUpdateStatusType.MallCard, sortExp: s => s.CreateTime, sortType: SortType.Descending);

                    response.List = data;
                }
                res.Data = response;
            }else if (request.Type == 14)
            {
                SNSAccountResponse response = new SNSAccountResponse();

                var userSnsInfo = await userSNSInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UserID == request.UserID && x.Status == Status.Normal && x.SNSEnum == SNSType.WeiXin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                if (userSnsInfo != null)
                {
                    response.UserSNSInfo = userSnsInfo;
                    //微信openid与小程序openid关联表
                    var wxMiniList = await wxOpenidAndMimiRepo.GetListAsync(t => t.MallID == request.MallID && t.OpenID == userSnsInfo.OauthID && t.Status == Status.Normal);
                    response.WXOpenidAndMimiList = wxMiniList;
                }

                //SNS用户信息(支付宝用户)
                var userSnsInfoByAli = await userSNSInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UserID == request.UserID && x.Status == Status.Normal && x.SNSEnum == SNSType.AliPay, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                response.UserSnsInfoByAli = userSnsInfoByAli;

                //SNS用户信息(抖音用户)
                var userSnsInfoDouYin = await userSNSInfoRepo.GetAsync(x => x.MallID == request.MallID && x.UserID == request.UserID && x.Status == Status.Normal && x.SNSEnum == SNSType.DouYin, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
                response.UserSnsInfoDouYin = userSnsInfoDouYin;

                res.Data = response;
            }
            else if (request.Type == 15)
            {
                GetUserInfoChangeHistoryMSDReponse response = new GetUserInfoChangeHistoryMSDReponse();

                request.PageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
                request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

                var getUserInfoChangeHistoryResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserInfoChangeHistoryAsync(new ContractModel.GetUserInfoChangeHistoryRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize
                });
                if (getUserInfoChangeHistoryResponse.Code == CodeEnum.Success.GetValue() && getUserInfoChangeHistoryResponse.Data != null)
                {
                    response.List = getUserInfoChangeHistoryResponse.Data.List;
                    response.TotalCount = getUserInfoChangeHistoryResponse.Data.TotalCount;
                    response.PageIndex = request.PageIndex;
                    response.PageSize = request.PageSize;
                }

                res.Data = response;
            }else if (request.Type == 21)
            {
                GetGradeRecordMSDReponse response = new GetGradeRecordMSDReponse() { List = new List<GradeRecordCModel>() };

                var getGradeRecordResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetGradeRecordAsync(new ContractModel.GetGradeRecordRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (getGradeRecordResponse.Code == CodeEnum.Success.GetValue() && getGradeRecordResponse.Data != null)
                {
                    response.List = getGradeRecordResponse.Data;
                }

                var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == Status.Normal);
                response.MCCList = memcardconfiglist;

                res.Data = response;
            }else if (request.Type == 31)
            {
                BonusHistoryMSDReponse response = new BonusHistoryMSDReponse() { List = new List<BonusHistoryMSDModel>() };

                request.PageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
                request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

                var bonusRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetBonusHistoryListAsyncV2(new ContractModel.BonusHistoryCModelRequest() 
                { 
                    MallID = request.MallID, UserID = request.UserID, PageIndex = request.PageIndex, PageSize = request.PageSize 
                });
                bonusRes.Data.BonusHistoryList.ForEach(t => response.List.Add(new BonusHistoryMSDModel()
                {
                    BonusTime = t.BonusTime.HasValue ? t.BonusTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "",
                    Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero),
                    Desc = t.Desc,
                    BonusType = t.BonusType,
                    MallName = t.MallName
                }));

                res.Data = response;
            }else if(request.Type == 32)
            {
                UserExpiredBounsMSDResponse response = new UserExpiredBounsMSDResponse() { ExpiredBounsDetails = new List<ExpiredBounsDetail>() };

                var expiredBounsRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserExpiredBounsAsync(new ContractModel.UserExpiredBounsRequest()
                {
                    MallID = request.MallID,
                    UserID = request.UserID
                });
                if (expiredBounsRes.Code == 1)
                {
                    if (expiredBounsRes.Data != null)
                    {
                        response.ClearTime = expiredBounsRes.Data.ClearTime;
                        response.RealClearTime = expiredBounsRes.Data.RealClearTime;
                        response.Bonus = expiredBounsRes.Data.Bonus;
                        if (expiredBounsRes.Data.ExpiredBounsDetails?.Count > 0)
                        {
                            response.ExpiredBounsDetails = new List<ExpiredBounsDetail>();
                            expiredBounsRes.Data.ExpiredBounsDetails.ForEach(t => response.ExpiredBounsDetails.Add(new ExpiredBounsDetail()
                            {
                                ClearTime = t.ClearTime,
                                Bonus = Math.Round(t.Bonus, 3, MidpointRounding.AwayFromZero)
                            }));
                        }

                    }
                }

                res.Data = response;
            }else if (request.Type == 33)
            {
                GetConsBonusHistoryListMSDReponse response = new GetConsBonusHistoryListMSDReponse();

                request.PageIndex = request.PageIndex <= 0 ? 1 : request.PageIndex;
                request.PageSize = request.PageSize <= 0 ? 10 : request.PageSize;

                var count = await consBonusHistoryRepo.GetCountWeb(request.MallID, 0, request.UserID);
                if (count>0)
                {
                    var consBonusList = await consBonusHistoryRepo.GetListWeb(request.MallID, 0, request.UserID, request.PageIndex, request.PageSize);
                    var list= ModelConverter.ConvertObject<List<ConsBonusHistory>, List<ConsBonusHistoryMSDModel>>(consBonusList);
                    if (list?.Count > 0)
                    {
                        var tradeIDs = list.Select(x => x.TradeID).ToList();
                        var consumeList = await consumeRepo.GetListAsync(t => tradeIDs.Contains(t.TradeID) && t.MallID == request.MallID, includeFieldExp: t => new { t.TotalAmount, t.TradeID });
                        list.ForEach(x =>
                        {
                            var consume = consumeList.FirstOrDefault(t => t.TradeID == x.TradeID);
                            if (consume != null)
                            {
                                x.TotalAmount = consume.TotalAmount; 
                            }
                        });
                    }

                    response.List = list;
                    response.TotalCount = (int)count;
                    response.PageIndex = request.PageIndex;
                    response.PageSize = request.PageSize;

                    var memcardconfiglist = await memberCardConfigRepo.GetListAsync(x => x.MallID == request.MallID && x.Status == Status.Normal);
                    response.MCCList = memcardconfiglist;
                }

                res.Data = response;
            }

            return res;
        }

        /// <summary>
        /// 获取升级进度、降保级进度
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetMallCardUpDeConditionReponse> GetMallCardUpDeCondition(GetMallCardUpDeConditionRequest request)
        {
            GetMallCardUpDeConditionReponse res = new GetMallCardUpDeConditionReponse() { Data=new GetMallCardUpDeConditionModel()};
            if (request == null || request.MallID == 0 || request.UserID == 0)
            {
                res.Code = CodeEnum.ParamsError.GetValue();
                res.Message = CodeEnum.ParamsError.GetDesc();
                return res;
            }

            var getMallCardUpDeConditionRes = await _GetMallCardUpDeCondition(request.MallID, request.UserID);

            res.Data.MallCardUpConditionTitle = getMallCardUpDeConditionRes.Item1;
            res.Data.MallCardDeConditionTitle = getMallCardUpDeConditionRes.Item2;

            return res;
        }

        /// <summary>
        /// 获取升级进度、降保级进度
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="userId"></param>
        /// <returns></returns>
        private static async Task<Tuple<string, string>> _GetMallCardUpDeCondition(long mallId, long userId)
        {
            var mallCardUpConditionTitle = string.Empty;
            var mallCardDeConditionTitle = string.Empty;
            #region 获取会员升级进度
            try
            {
                var mallCardUpCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardUpConditionAsync(new ContractModel.GradeMarginConditionModelRequest()
                {
                    MallID = mallId,
                    UserID = userId
                });

                if (mallCardUpCondition.Code == 1)
                {
                    if (mallCardUpCondition.Data != null && mallCardUpCondition.Data.GradeConditionList != null && mallCardUpCondition.Data.GradeConditionList.Count > 0)
                    {
                        // List<ApiCModel.GradeConditionCModel> conditionList = new List<ApiCModel.GradeConditionCModel>();
                        foreach (var item in mallCardUpCondition.Data.GradeConditionList)
                        {
                            if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
                            {
                                mallCardUpConditionTitle += "或者";
                            }
                            //var conditionTitle = string.Empty;
                            switch (item.UpGradeTimeCondition)
                            {
                                case UpGradeTimeCondition.AllTime:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "累计再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "累计再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentDay:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "今日再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "今日再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentMonth:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "本月再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "本月再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.CurrentTotalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "自升级之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.FiscalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "本财年再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "本财年再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.ForThreeMonth:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "连续三个月再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "连续三个月再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOne180Days:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近180天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近180天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneNinetyDays:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近90天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近90天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneThirtyDays:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近30天再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近30天再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.RecentlyOneYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "最近一年再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "最近一年再消费";
                                    }
                                    break;
                                case UpGradeTimeCondition.TotalYear:
                                    if (item.UpGradeCondition == UpGradeCondition.BonusGreater || item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                                    {
                                        mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再获得";
                                    }
                                    else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                                    {
                                        mallCardUpConditionTitle += "办卡之日起" + item.GradeYearCondition.GetDesc() + "内再消费";
                                    }
                                    break;
                            }

                            //ApiCModel.GradeConditionCModel condition = new ApiCModel.GradeConditionCModel();
                            if (item.UpGradeCondition == UpGradeCondition.BonusGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>积分值，";
                            }
                            else if (item.UpGradeCondition == UpGradeCondition.MoneyGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>元，";
                            }
                            else if (item.UpGradeCondition == UpGradeCondition.ConsumeBonusGreater)
                            {
                                mallCardUpConditionTitle += "<span style='color:red;'>" + item.ConditionValue + "</span>消费积分，";
                            }
                        }
                        if (!string.IsNullOrEmpty(mallCardUpConditionTitle))
                        {
                            mallCardUpConditionTitle += "升级为" + "<span style='color:red;'>" + mallCardUpCondition.Data.MemberCardName + "</span>";
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            #endregion
            #region 获取会员降级预计算记录
            try
            {
                var mallCardDeCondition = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardPreDeConditionAsync(new ContractModel.GetMallCardPreDeConditionRequest()
                {
                    MallID = mallId,
                    UserID = userId
                });
                if (mallCardDeCondition.Code == 1 && mallCardDeCondition.Data != null && mallCardDeCondition.Data.MallCardPreDeDetailList?.Count > 0)
                {
                    var mallcardDeDetail = mallCardDeCondition.Data.MallCardPreDeDetailList[0];
                    switch (mallcardDeDetail.DeGradeTimeCondition)
                    {
                        case DeGradeTimeCondition.CurrentTotalYear:
                            mallCardDeConditionTitle += "自升级之日起" + mallcardDeDetail.GradeTimeYearCondition.GetDesc();
                            break;
                        case DeGradeTimeCondition.FiscalYear:
                            mallCardDeConditionTitle += "本财年";
                            break;
                        case DeGradeTimeCondition.RecentlyOneYear:
                            mallCardDeConditionTitle += "最近一年";
                            break;
                    };

                    switch (mallcardDeDetail.DeGradeCondition)
                    {
                        case DeGradeCondition.BonusLess:
                            mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>积分值";
                            break;
                        case DeGradeCondition.MoneyLess:
                            mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>元";
                            break;
                        case DeGradeCondition.ConsumeTimeLess:
                            mallCardDeConditionTitle += "累计消费<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>次";
                            break;
                        case DeGradeCondition.ConsumeBonusLess:
                            mallCardDeConditionTitle += "累计获得<span style='color:red;'>" + mallcardDeDetail.MallCardConditionValue + "/" + mallcardDeDetail.ConditionValue + "</span>消费积分";
                            break;
                    };

                    if (mallcardDeDetail.IsDe)
                    {
                        mallCardDeConditionTitle += "，保留当前等级，否则降级为" + "<span style='color:red;'>" + mallcardDeDetail.TitleAfter + "</span>";
                    }
                    else
                    {
                        mallCardDeConditionTitle += "，保留当前等级";
                    }

                }
            }
            catch (Exception ex)
            {

            }
            #endregion

            return new Tuple<string, string>(mallCardUpConditionTitle, mallCardDeConditionTitle);
        }
    }

}
