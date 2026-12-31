using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.ClientUser.ThirdPartAgent.Interface;
using Mc.ClientUser.Util;
using Mc.ClientUser.ThirdPartAgent.Base;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.Mall.Entity;
using Mc.ClientUser.Repository;
using Mc.Mall.Enum;
using Mc.Mall.Code;
using MongoDB.Driver;
using MongoDB.Repository;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Entity.Task;
using Newtonsoft.Json.Linq;
using Mc.ClientUser.Repository.MallBase;
using MongoDB.Bson;
using Mc.MVip.Contract.Model;
using Mc.ClientUser.Service.ContractModel;
using Newtonsoft.Json;
using Mc.ClientUser.MQ;
using Mc.ClientUser.ThirdPartAgent.Business;
using BaseModel = Mc.ClientUser.ThirdPartAgent.Model.BaseModel;
using Mc.ClientUser.Code;
using Mc.ClientUser.MQ.Model.SubModel;
using Mc.CRM3OpenApi.Common;
using Mc.CRM3OpenApi.Impl.CRM3;
using Mc.ClientUser.ThirdPartAgent.Interface.Model;

namespace Mc.ClientUser.ThirdPartAgent.Agent
{
    /// <summary>
    /// 第三方接口代理
    /// </summary>
    public class CRM0_Agent : UserBase, IUser
    {
        public MallCardRepo mallCardRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardRepo>();
            }
        }
        public MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        public UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        public ProjectConfigRepo projectConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ProjectConfigRepo>();
            }
        }
        public MallCardThirdRepo mallCardThirdRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardThirdRepo>();
            }
        }
        public static AddMemberRepo addMemberRepo
        {
            get
            {
                return RepositoryContainer.Resolve<AddMemberRepo>();
            }
        }
        public static UserInfoRepo userinfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        public UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        public MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        public static RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }
        public BonusHistoryUserRepo bonushistoryuserrep
        {
            get
            {
                return RepositoryContainer.Resolve<BonusHistoryUserRepo>();
            }
        }
        public EventBusTaskRepo eventBusTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<EventBusTaskRepo>();
            }
        }
        public MallCardUpdateTaskRepo mallCardUpdateTaskRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardUpdateTaskRepo>();
            }
        }
        public UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
            }
        }

        public MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        public GradeChangeRuleV2Repo gradeChangeRuleV2Repo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeChangeRuleV2Repo>();
            }
        }

        public UserBusinessPoolRepo userBusinessPoolRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserBusinessPoolRepo>();
            }
        }
        public ChangeMobileHistoryRepo changeMobileHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeMobileHistoryRepo>();
            }
        }

        private FixMobileCountryCodeHistoryRepo _fixMobileCountryCodeHistoryRepo => RepositoryContainer.Resolve<FixMobileCountryCodeHistoryRepo>();

        public ChangeUserStatusHistoryRepo changeUserStatusHistoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ChangeUserStatusHistoryRepo>();
            }
        }

        private GradeRecordRepo gradeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<GradeRecordRepo>();
            }
        }
        public MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }
        public ShopRepo shopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }
        #region 用户信息

        public async Task<Model.BaseModel> ChangeUserMobile(MallCard mallCard, long mallid, long userid, string newMobile, string oldMobile, long updatorID, string updator)
        {
            Model.BaseModel res = new Model.BaseModel();

            if (string.IsNullOrWhiteSpace(mallCard.RefID))
            {
                res.DStatus = -1;
                res.Message = "会员外部编号为空";
                return res;
            }

            try
            {
                var umpara = new MVip.Contract.Param.UpdateMemberParam() { MallID = mallCard.MallID, UID = mallCard.UID, Mobile = mallCard.Mobile, CardNo = mallCard.RefID };
                var dicPara = new Dictionary<string, string>();
                dicPara.Add("NewMobile", newMobile);
                var res3 = MallCardHelper.MallCardOutSideHelper.UpdateUser(umpara, updateAction: MVip.Code.Enum.UpdateMemberAction.SetMobile, dic: dicPara);

                res.DStatus = res3.Code;
                res.Message = res3.Message;

            }
            catch (TimeoutException ex)
            {
                res.DStatus = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.TimeOut.GetDesc();
            }
            catch (TaskCanceledException ex)
            {
                res.DStatus = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                res.Message = Mc.Mall.Code.CodeEnum.TimeOut.GetDesc();
            }
            catch (Exception ex)
            {
                res.DStatus = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        public async Task<Model.BaseModel> ChangeUserMobileCheck(long mallid, string mobile)
        {
            Model.BaseModel res = new Model.BaseModel();
            var thirdlist = (await GetThirdMallCardList(mallid, mobile, 0)).Keys.ToList();
            if (thirdlist != null && thirdlist.Count > 0)
            {
                res.DStatus = CodeEnum.UserPhoneIsRegistered.GetValue();
                res.Message = CodeEnum.UserPhoneIsRegistered.GetDesc();
                return res;
            }
            return res;
        }
        #endregion

        #region 会员

        public async Task<Mc.ClientUser.Entity.MallCard> GetMallCard(long mallID, long userID = 0, long ID = 0, string cardNo = "", string mobile = "", string refID = "", bool isonlythirdCRM = false, bool isrealBonus = false, bool isIgnoreState = false, bool isNotSyncMemberInfo = false)
        {
            Mc.ClientUser.Entity.MallCard mallcard = null;
            try
            {
                if (isonlythirdCRM)
                {
                    //MallCardHelper.Result<MVip.Contract.Model.MemberInfoModel> res = null;
                    MVip.Contract.Model.ApiResult<MVip.Contract.Model.MemberInfoModel> res = null;
                    if (!string.IsNullOrEmpty(mobile))
                    {
                        //res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam() { MallID = mallID, QueryType = MVip.Code.Enum.QueryType.Mobile, Query = mobile });
                        // res = MallCardHelper.MallCardOutSideHelper.QueryUser(mallID, queryType: MallCardHelper.QueryType.Mobile, query: mobile);
                        res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
                        {
                            MallID = mallID,
                            QueryType = MVip.Code.Enum.QueryType.Mobile,
                            Query = mobile,
                            QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID, Mobile = mobile }
                        });
                    }
                    else if (!string.IsNullOrEmpty(cardNo))
                    {
                        //var s = MallCardHelper.MallCardOutSideHelper.QueryUser(mallID, queryType: MallCardHelper.QueryType.CardNo, query: cardNo);
                        var s = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
                        {
                            MallID = mallID,
                            QueryType = MVip.Code.Enum.QueryType.DisplayCardNo,
                            Query = cardNo,
                            QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID, Mobile = mobile }
                        });
                        //var s = MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, "GetMemberByDisplayCardNo", new List<string>() { cardNo });
                        if (s.Code == 1)
                        {
                            res = new MVip.Contract.Model.ApiResult<MVip.Contract.Model.MemberInfoModel>()
                            {
                                Code = 1,
                                Data = s.Data//Newtonsoft.Json.JsonConvert.DeserializeObject<MallCardHelper.Entity.MemberMallCard>(s.d)
                            };
                        }
                    }
                    //查询线下会员信息

                    if (res != null && res.Code == 1 && res.Data != null)
                    {
                        var mmc = res.Data;
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.VipGrade) : null;
                        mallcard = new Mc.ClientUser.Entity.MallCard();
                        mallcard.Address = mmc.Address;
                        mallcard.Birthday = mmc.Birthday;
                        mallcard.UserName = mmc.UserName;
                        //mallcard.CardLevel = memecc != null ? memecc.CardLevel : 0;
                        mallcard.CardTypeID = memecc != null ? memecc.ID : 0;
                        mallcard.CardTitle = memecc != null ? memecc.Title : "";
                        mallcard.RefID = mmc.CardNo;
                        mallcard.CardNo = mmc.DisplayCardNo;
                        mallcard.UpdateTime = DateTime.Now;
                        mallcard.SyncTime = DateTime.Now;
                        mallcard.ApplyTime = mmc.ApplyTime.HasValue ? mmc.ApplyTime.Value : mallcard.ApplyTime;
                        mallcard.SourceMallID = mmc.MpMallID;
                    }

                    // return mallcard;
                }
                else
                {
                    if (ID != 0)
                    {
                        mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.ID == ID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    if (userID != 0)
                    {
                        mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == userID && x.Status == Status.Normal && x.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrWhiteSpace(cardNo))
                    {
                        mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.CardNo == cardNo && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrWhiteSpace(mobile))
                    {
                        mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.Mobile == mobile && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    else if (!string.IsNullOrWhiteSpace(refID))
                    {
                        mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.RefID == refID && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                    }
                    //集团商场激活
                    if (mallcard == null)
                    {
                        mallcard = await ActiveMallCard(mallID, userID, mobile, cardNo, refID);
                    }
                    if (mallcard != null)
                    {
                        mallcard.CacheBonus = mallcard.Bonus;
                        //不同步会员信息
                        if (isNotSyncMemberInfo)
                        {
                            return mallcard;
                        }
                        //超过一小时更新一次本地会员信息
                        if (isrealBonus)
                        {
                            var mdmodel = await UserInfoMapBusinese.SyncMallCard(mallID, mallcard);
                            if (mdmodel != null && mdmodel.MallCard != null)
                            {
                                mallcard = mdmodel.MallCard;
                            }
                            if (mallcard.Status != Status.Normal)
                            {
                                mallcard = null;
                            }
                        }
                        else if (mallcard.SyncTime.AddHours(1) < DateTime.Now)
                        {
                            await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = mallcard.MallID, UserID = mallcard.UID });
                            mallcard.SyncTime = DateTime.Now;
                            //await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("SyncTime", mallcard.SyncTime));
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }
            return mallcard;
        }

        public async Task<Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo>> GetThirdMallCardList(long mallID, string mobile, long uid = 0, string userinfostr = "", UserInfo userinfotemp = null, BindSearchType? bindSearchType = null, string openID = "", string unionID = "")
        {
            //Tuple<MallCard, UserInfo> tuples = null;

            Action<List<Mc.ClientUser.Entity.MallCardFieldsSetting>, UserInfo, MallCardHelper.Entity.MemberMallCard, System.Reflection.PropertyInfo[]> userinfoaction = (requiredFieldsList, userinfo, mmc, properties) =>
            {
                Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                if (!string.IsNullOrWhiteSpace(mmc.Other))
                {
                    JToken jodetail = JToken.Parse(mmc.Other);

                    foreach (JProperty jp in jodetail)
                    {
                        var k = jp.Name;
                        var v = jp.Value.ToString();
                        if (!userinfoDic.Keys.Contains(k))
                        {
                            userinfoDic.Add(k, v);
                        }
                    }
                }
                foreach (var field in requiredFieldsList)
                {
                    System.Reflection.PropertyInfo pinfo = null;
                    if (field.Name == nameof(UserInfo.CarNO))
                    {
                        pinfo = properties.FirstOrDefault(t => t.Name == nameof(Mc.MallCardHelper.Entity.MemberMallCard.CarNo));
                    }
                    else
                    {
                        pinfo = properties.FirstOrDefault(t => t.Name == field.Name);
                    }
                    if (pinfo == null)
                    {
                        if (FieldDic.Keys.Contains(field.Name))
                        {
                            pinfo = properties.FirstOrDefault(t => t.Name == FieldDic[field.Name]);
                        }
                    }
                    if (pinfo != null)
                    {
                        var pv = pinfo.GetValue(mmc);
                        if (pv != null && !string.IsNullOrEmpty(pv.ToString()))
                        {
                            if (field.Name == nameof(UserInfo.Birthday))
                            {
                                userinfo.Birthday = mmc.Birthday;

                            }
                            else if (field.Name == nameof(UserInfo.Gender))
                            {
                                if (mmc.Gender == 0)
                                {
                                    userinfo.Gender = GenderType.Unknown;
                                }
                                else if (mmc.Gender == 1)
                                {
                                    userinfo.Gender = GenderType.Male;
                                }
                                else if (mmc.Gender == 2)
                                {
                                    userinfo.Gender = GenderType.Female;
                                }
                            }
                            else if (field.Name == nameof(UserInfo.Address))
                            {
                                userinfo.Address = mmc.Address;
                            }
                            else if (field.Name == nameof(UserInfo.UserName))
                            {
                                userinfo.UserName = mmc.UserName;
                            }
                            else if (field.Name == nameof(UserInfo.CarNO))
                            {
                                userinfo.CarNO = mmc.CarNo;
                            }
                            else if (field.Name == nameof(UserInfo.Email))
                            {
                                userinfo.Email = mmc.Email;
                            }
                        }
                        string temp = "";
                        if (field.Name == (nameof(UserInfo.Age)) && FieldDic.Keys.Contains(nameof(UserInfo.Age)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Age)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.Age)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.Age = null;
                            }
                            else
                            {
                                int age = 0;
                                if (int.TryParse(temp, out age))
                                {
                                    userinfo.Age = age;
                                }
                            }
                        }


                        else if (field.Name == (nameof(UserInfo.Education)) && FieldDic.Keys.Contains(nameof(UserInfo.Education)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Education)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.Education)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.Education = null;
                            }
                            else
                            {
                                Enum.Education education = 0;
                                if (Enum.Education.TryParse(temp, out education))
                                {
                                    userinfo.Education = education;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.Marital)) && FieldDic.Keys.Contains(nameof(UserInfo.Marital)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Marital)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.Marital)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.Marital = null;
                            }
                            else
                            {
                                Enum.Marital marital = 0;
                                if (Enum.Marital.TryParse(temp, out marital))
                                {
                                    userinfo.Marital = marital;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.HasChildren)) && FieldDic.Keys.Contains(nameof(UserInfo.HasChildren)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.HasChildren)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.HasChildren)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.HasChildren = null;
                            }
                            else
                            {
                                Enum.HasChildren hasChildren = 0;
                                if (Enum.HasChildren.TryParse(temp, out hasChildren))
                                {
                                    userinfo.HasChildren = hasChildren;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.ChildrenCount)) && FieldDic.Keys.Contains(nameof(UserInfo.ChildrenCount)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ChildrenCount)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenCount)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ChildrenCount = null;
                            }
                            else
                            {
                                int childrenCount = 0;
                                if (int.TryParse(temp, out childrenCount))
                                {
                                    userinfo.ChildrenCount = childrenCount;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.Income)) && FieldDic.Keys.Contains(nameof(UserInfo.Income)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Income)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.Income)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.Income = null;
                            }
                            else
                            {
                                Enum.Income income = 0;
                                if (Enum.Income.TryParse(temp, out income))
                                {
                                    userinfo.Income = income;
                                }
                            }
                        }

                        else if (field.Name == (nameof(UserInfo.Conveyance)) && FieldDic.Keys.Contains(nameof(UserInfo.Conveyance)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Conveyance)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.Conveyance)]];
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.Conveyance = null;
                            }
                            else
                            {
                                Enum.Conveyance conveyance = 0;
                                if (Enum.Conveyance.TryParse(temp, out conveyance))
                                {
                                    userinfo.Conveyance = conveyance;
                                }
                            }
                        }


                        else if (field.Name == (nameof(UserInfo.HobbyList)) && FieldDic.Keys.Contains(nameof(UserInfo.HobbyList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.HobbyList)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.HobbyList)]];
                            var hobbyList = new List<Enum.Hobby>();
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.HobbyList = hobbyList;
                            }
                            else
                            {
                                var arr = temp.Split(',').ToList();
                                if (arr != null && arr.Count > 0)
                                {
                                    foreach (var a in arr)
                                    {
                                        Enum.Hobby hobby = 0;
                                        if (Enum.Hobby.TryParse(a, out hobby))
                                        {
                                            hobbyList.Add(hobby);
                                        }
                                    }
                                    userinfo.HobbyList = hobbyList;
                                }
                            }
                        }


                        else if (field.Name == (nameof(UserInfo.IsPostal)) && FieldDic.Keys.Contains(nameof(UserInfo.IsPostal)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.IsPostal)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.IsPostal)]];

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.IsPostal = false;
                            }
                            else
                            {
                                if (temp == "1")
                                {
                                    userinfo.IsPostal = true;
                                }
                                else
                                {
                                    userinfo.IsPostal = false;
                                }

                            }
                        }

                        else if (field.Name == (nameof(UserInfo.FocusInfoList)) && FieldDic.Keys.Contains(nameof(UserInfo.FocusInfoList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.FocusInfoList)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.FocusInfoList)]];
                            var focusInfoList = new List<Enum.FocusInfo>();
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.FocusInfoList = focusInfoList;
                            }
                            else
                            {
                                var arr = temp.Split(',').ToList();
                                if (arr != null && arr.Count > 0)
                                {
                                    foreach (var a in arr)
                                    {
                                        Enum.FocusInfo focusInfo = 0;
                                        if (Enum.FocusInfo.TryParse(a, out focusInfo))
                                        {
                                            focusInfoList.Add(focusInfo);
                                        }
                                    }
                                    userinfo.FocusInfoList = focusInfoList;
                                }
                            }
                        }
                        //userinfo.AcceptInfoTypeList = mallcardcmodel.AcceptInfoTypeList;
                        else if (field.Name == (nameof(UserInfo.AcceptInfoTypeList)) && FieldDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.AcceptInfoTypeList)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.AcceptInfoTypeList)]];
                            var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                            }
                            else
                            {
                                var arr = temp.Split(',').ToList();
                                if (arr != null && arr.Count > 0)
                                {
                                    foreach (var a in arr)
                                    {
                                        Enum.AcceptInfoType acceptInfoType = 0;
                                        if (Enum.AcceptInfoType.TryParse(a, out acceptInfoType))
                                        {
                                            acceptInfoTypeList.Add(acceptInfoType);
                                        }
                                    }
                                    userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                                }
                            }
                        }
                        //userinfo.ShoppingInterestList = mallcardcmodel.ShoppingInterestList;
                        else if (field.Name == (nameof(UserInfo.ShoppingInterestList)) && FieldDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ShoppingInterestList)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ShoppingInterestList)]];
                            var shoppingInterestList = new List<Enum.ShoppingInterest>();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ShoppingInterestList = shoppingInterestList;
                            }
                            else
                            {
                                var arr = temp.Split(',').ToList();
                                if (arr != null && arr.Count > 0)
                                {
                                    foreach (var a in arr)
                                    {
                                        Enum.ShoppingInterest shoppingInterest = 0;
                                        if (Enum.ShoppingInterest.TryParse(a, out shoppingInterest))
                                        {
                                            shoppingInterestList.Add(shoppingInterest);
                                        }
                                    }
                                    userinfo.ShoppingInterestList = shoppingInterestList;
                                }
                            }
                        }
                        //userinfo.ActiveInterestList = mallcardcmodel.ActiveInterestList;
                        else if (field.Name == (nameof(UserInfo.ActiveInterestList)) && FieldDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ActiveInterestList)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ActiveInterestList)]];

                            var activeInterestList = new List<Enum.ActiveInterest>();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ActiveInterestList = activeInterestList;
                            }
                            else
                            {
                                var arr = temp.Split(',').ToList();
                                if (arr != null && arr.Count > 0)
                                {
                                    foreach (var a in arr)
                                    {
                                        Enum.ActiveInterest activeInterest = 0;
                                        if (Enum.ActiveInterest.TryParse(a, out activeInterest))
                                        {
                                            activeInterestList.Add(activeInterest);
                                        }
                                    }
                                    userinfo.ActiveInterestList = activeInterestList;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.CredentialsType)) && FieldDic.Keys.Contains(nameof(UserInfo.CredentialsType)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CredentialsType)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.CredentialsType)]].ToString();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.CredentialsType = CredentialsType.Nil;
                            }
                            else
                            {
                                CredentialsType cType = CredentialsType.Nil;
                                if (CredentialsType.TryParse(temp, out cType))
                                {
                                    userinfo.CredentialsType = cType;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.ChildrenBirthday1)) && FieldDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday1)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ChildrenBirthday1)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenBirthday1)]].ToString();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ChildrenBirthday1 = null;
                            }
                            else
                            {
                                DateTime cBirthday1;
                                if (DateTime.TryParse(temp, out cBirthday1))
                                {
                                    userinfo.ChildrenBirthday1 = cBirthday1;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.ChildrenBirthday2)) && FieldDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday2)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ChildrenBirthday2)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenBirthday2)]].ToString();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ChildrenBirthday2 = null;
                            }
                            else
                            {
                                DateTime cBirthday2;
                                if (DateTime.TryParse(temp, out cBirthday2))
                                {
                                    userinfo.ChildrenBirthday2 = cBirthday2;
                                }
                            }
                        }
                        else if (field.Name == (nameof(UserInfo.ChildrenBirthday3)) && FieldDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday3)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ChildrenBirthday3)]))
                        {
                            temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenBirthday3)]].ToString();

                            if (string.IsNullOrWhiteSpace(temp))
                            {
                                userinfo.ChildrenBirthday3 = null;
                            }
                            else
                            {
                                DateTime cBirthday3;
                                if (DateTime.TryParse(temp, out cBirthday3))
                                {
                                    userinfo.ChildrenBirthday3 = cBirthday3;
                                }
                            }
                        }

                        userinfo.Credentials = field.Name == (nameof(UserInfo.Credentials)) && FieldDic.Keys.Contains(nameof(UserInfo.Credentials)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Credentials)]) ? userinfoDic[FieldDic[nameof(UserInfo.Credentials)]].ToString() : userinfo.Credentials;
                        userinfo.CarNO = field.Name == (nameof(UserInfo.CarNO)) && FieldDic.Keys.Contains(nameof(UserInfo.CarNO)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CarNO)]) ? userinfoDic[FieldDic[nameof(UserInfo.CarNO)]] : userinfo.CarNO;
                        userinfo.Remark1 = field.Name == (nameof(UserInfo.Remark1)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark1)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark1)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark1)]] : userinfo.Remark1;
                        userinfo.Remark2 = field.Name == (nameof(UserInfo.Remark2)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark2)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark2)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark2)]] : userinfo.Remark2;
                        userinfo.Remark3 = field.Name == (nameof(UserInfo.Remark3)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark3)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark3)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark3)]] : userinfo.Remark3;
                        userinfo.Remark4 = field.Name == (nameof(UserInfo.Remark4)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark4)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark4)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark4)]] : userinfo.Remark4;
                        userinfo.Remark5 = field.Name == (nameof(UserInfo.Remark5)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark5)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark5)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark5)]] : userinfo.Remark5;
                        userinfo.Remark6 = field.Name == (nameof(UserInfo.Remark6)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark6)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark6)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark6)]] : userinfo.Remark6;
                        userinfo.Remark7 = field.Name == (nameof(UserInfo.Remark7)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark7)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark7)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark7)]] : userinfo.Remark7;
                        userinfo.Remark8 = field.Name == (nameof(UserInfo.Remark8)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark8)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark8)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark8)]] : userinfo.Remark8;
                        userinfo.Remark9 = field.Name == (nameof(UserInfo.Remark9)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark9)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark9)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark9)]] : userinfo.Remark9;
                        userinfo.Remark10 = field.Name == (nameof(UserInfo.Remark10)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark10)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark10)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark10)]] : userinfo.Remark10;
                        userinfo.Remark11 = field.Name == (nameof(UserInfo.Remark11)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark11)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark11)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark11)]] : userinfo.Remark11;
                        userinfo.Remark12 = field.Name == (nameof(UserInfo.Remark12)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark12)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark12)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark12)]] : userinfo.Remark12;
                        userinfo.Remark13 = field.Name == (nameof(UserInfo.Remark13)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark13)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark13)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark13)]] : userinfo.Remark13;
                        userinfo.Remark14 = field.Name == (nameof(UserInfo.Remark14)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark14)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark14)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark14)]] : userinfo.Remark14;
                        userinfo.Remark15 = field.Name == (nameof(UserInfo.Remark15)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark15)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark15)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark15)]] : userinfo.Remark15;
                        userinfo.Remark16 = field.Name == (nameof(UserInfo.Remark16)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark16)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark16)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark16)]] : userinfo.Remark16;
                        userinfo.Remark17 = field.Name == (nameof(UserInfo.Remark17)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark17)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark17)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark17)]] : userinfo.Remark17;
                        userinfo.Remark18 = field.Name == (nameof(UserInfo.Remark18)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark18)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark18)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark18)]] : userinfo.Remark18;
                        userinfo.Remark19 = field.Name == (nameof(UserInfo.Remark19)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark19)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark19)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark19)]] : userinfo.Remark19;
                        userinfo.Remark20 = field.Name == (nameof(UserInfo.Remark20)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark20)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark20)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark20)]] : userinfo.Remark20;


                        userinfo.Wechat = field.Name == (nameof(UserInfo.Wechat)) && FieldDic.Keys.Contains(nameof(UserInfo.Wechat)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Wechat)]) ? userinfoDic[FieldDic[nameof(UserInfo.Wechat)]] : userinfo.Wechat;
                        userinfo.Reference = field.Name == (nameof(UserInfo.Reference)) && FieldDic.Keys.Contains(nameof(UserInfo.Reference)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Reference)]) ? userinfoDic[FieldDic[nameof(UserInfo.Reference)]] : userinfo.Reference;
                        userinfo.InviteCode = field.Name == (nameof(UserInfo.InviteCode)) && FieldDic.Keys.Contains(nameof(UserInfo.InviteCode)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.InviteCode)]) ? userinfoDic[FieldDic[nameof(UserInfo.InviteCode)]] : userinfo.InviteCode;
                        userinfo.ThirdCardNo = field.Name == (nameof(UserInfo.ThirdCardNo)) && FieldDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ThirdCardNo)]) ? userinfoDic[FieldDic[nameof(UserInfo.ThirdCardNo)]] : userinfo.ThirdCardNo;
                        userinfo.Business = field.Name == (nameof(UserInfo.Business)) && FieldDic.Keys.Contains(nameof(UserInfo.Business)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Business)]) ? userinfoDic[FieldDic[nameof(UserInfo.Business)]] : userinfo.Business;


                    }

                }

            };
            Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo> mclist = new Dictionary<Mc.ClientUser.Entity.MallCard, UserInfo>();
            Dictionary<string, string> getdic = new Dictionary<string, string>();
            //List<MallCard> mclist = new List<MallCard>();
            MVip.Code.Enum.BusinessType? businessType = MVip.Code.Enum.BusinessType.OpenCard;
            if (userinfotemp != null && !string.IsNullOrEmpty(userinfostr))
            {
                getdic = Get3rdDic(userinfotemp, userinfostr);
                getdic.Add("Mobile", mobile);
            }
            if (!string.IsNullOrEmpty(openID))
            {
                if (!getdic.Keys.Contains("WeiXinOpenID"))
                {
                    getdic.Add("WeiXinOpenID", openID);
                }
            }
            if (string.IsNullOrEmpty(unionID))
            {
                if (!getdic.Keys.Contains("UnionID"))
                {
                    getdic.Add("UnionID", unionID);
                }
            }
            if (bindSearchType != null)
            {
                if (bindSearchType.Value == BindSearchType.BindCard)
                {
                    businessType = MVip.Code.Enum.BusinessType.OpenCard;
                }
                else
                {
                    businessType = MVip.Code.Enum.BusinessType.ChangeCard;
                }
            }
            //var res = MallCardHelper.MallCardOutSideHelper.QueryUsers(mallID, queryType: MallCardHelper.QueryType.Mobile, query: mobile);
            var res = MallCardHelper.MallCardOutSideHelper.QueryUsers(new MVip.Contract.Param.QueryMemberParam() { MallID = mallID, QueryType = MVip.Code.Enum.QueryType.Mobile, Query = mobile, BusinessType = businessType, Dic = getdic });
            if (res != null && res.Code == 1)
            {
                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                if (res.Data != null && res.Data.Count > 0)
                {
                    UserInfo userinfoOld = null;
                    if (uid != 0)
                    {
                        userinfoOld = await userinfoRepo.GetAsync(t => t.UID == uid);
                    }

                    var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID); //await userContext.GetMallCardSetting(mallcard.MallID);

                    foreach (var mmc in res.Data)
                    {
                        if (mmc.IsEnable == false)
                        {
                            break;
                        }

                        var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.VipGrade) : null;
                        UserInfo userinfo = new UserInfo();
                        if (userinfoOld != null)
                        {
                            userinfo = ModelConverter.ConvertObject<Mc.ClientUser.Entity.UserInfo, Mc.ClientUser.Entity.UserInfo>(userinfoOld);
                            //userinfo.Remark1 = mmc.CardNo;
                        }
                        //var userinfo = new UserInfo() { Address = mmc.Address, Birthday = mmc.Birthday, UserName = mmc.UserName, CarNO = mmc.CarNo, Gender = gendertype, IDNum = mmc.IDCard, Email = mmc.Email, Remark1 = mmc.CardNo };
                        if (mallcardsetting != null)
                        {
                            System.Reflection.PropertyInfo[] properties = mmc.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                            if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                            {
                                await UserInfoMapBusinese.UserinfoMap(mallcardsetting.RequiredFieldsList, userinfo, mmc, properties);
                                if (!string.IsNullOrEmpty(mmc.Address))
                                {
                                    userinfo.Address = mmc.Address;
                                }
                                if (mmc.Birthday.HasValue)
                                {
                                    userinfo.Birthday = mmc.Birthday;
                                }
                                if (!string.IsNullOrEmpty(mmc.IDCard))
                                {
                                    userinfo.IDNum = mmc.IDCard;
                                }
                                if (!string.IsNullOrEmpty(mmc.UserName))
                                {
                                    userinfo.UserName = mmc.UserName;
                                }
                                if (!string.IsNullOrEmpty(mmc.CarNo))
                                {
                                    userinfo.CarNO = mmc.CarNo;
                                }
                                userinfo.Gender = (GenderType)mmc.Gender;
                            }
                            //else
                            //{
                            //    isAllInfo = false;
                            //}
                            if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                            {
                                await UserInfoMapBusinese.UserinfoMap(mallcardsetting.ProfileFieldsList, userinfo, mmc, properties);
                                if (!string.IsNullOrEmpty(mmc.Address))
                                {
                                    userinfo.Address = mmc.Address;
                                }
                                if (mmc.Birthday.HasValue)
                                {
                                    userinfo.Birthday = mmc.Birthday;
                                }
                                if (!string.IsNullOrEmpty(mmc.IDCard))
                                {
                                    userinfo.IDNum = mmc.IDCard;
                                }
                                if (!string.IsNullOrEmpty(mmc.UserName))
                                {
                                    userinfo.UserName = mmc.UserName;
                                }
                                if (!string.IsNullOrEmpty(mmc.CarNo))
                                {
                                    userinfo.CarNO = mmc.CarNo;
                                }
                                userinfo.Gender = (GenderType)mmc.Gender;
                            }
                            mclist.Add(new Mc.ClientUser.Entity.MallCard()
                            {
                                Address = mmc.Address,
                                ApplyTime = mmc.ApplyTime.HasValue ? mmc.ApplyTime.Value : DateTime.Now,
                                Birthday = mmc.Birthday,
                                Mobile = mmc.Mobile,
                                UserName = mmc.UserName,
                                //CardLevel = memecc != null ? memecc.CardLevel : 0,
                                CardTypeID = memecc != null ? memecc.ID : 0,
                                CardTitle = memecc != null ? memecc.Title : "",
                                RefID = mmc.CardNo,
                                CardNo = mmc.DisplayCardNo,
                                Bonus = mmc.Bonus,
                                SourceMallID = mmc.MpMallID,

                            }, userinfo);
                        }
                    }

                }
            }
            return mclist;
        }

        public virtual async Task<BonusUpdateDModel> UpdateBonus(long mallid, long userid, double bonus, string password, BonusAction bonusAction, string reason = "", string refID = "", double cost = 0, string other = "", string shopName = "", int businessSourceID = 0, string businessSourceData = "", bool isAsynchronous = false, DateTime? BonusTime = null, long creatorID = 0, string creator = "", DateTime? bonusClearTime = null, string oriRefID_Revoke = "")
        {
            BonusUpdateDModel res = new BonusUpdateDModel();
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallid);
            if (mallCardSetting == null)
            {
                res.DStatus = CodeEnum.MallCardSettingIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (mallcard == null || mallcard.Status != Status.Normal)
            {
                res.DStatus = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            //if (bonus == 0)
            //{
            //    return res;
            //}
            var bac = (MVip.Code.Enum.BonusAction)ThirdCRMBonusAction(bonusAction);
            //修改第三方积分
            //var result = MallCardHelper.MallCardOutSideHelper.ModifyUserBonus(mallid, bonus, reason, cost, MallCardHelper.QueryType.CardNo, mallcard.RefID, userid, bonusAction: bac, TradeSerialNo: refID);
            var resCode = 1;
            var resBusCode = 1;
            var resMessage = "";
            long cardTypeID = 0;
            MVip.Contract.Model.ApiResult<ModifyBonusModel> result = new ApiResult<ModifyBonusModel>();
            try
            {
                result = MallCardHelper.MallCardOutSideHelper.ModifyMemberBonus(new MVip.Contract.Param.ModifyBonusParam()
                {
                    MallID = mallid,
                    Bonus = bonus,
                    Reason = reason,
                    Amount = cost,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile },
                    //QueryType = MVip.Code.Enum.QueryType.CardNo,
                    //Query = mallcard.RefID,
                    BonusAction = bac,
                    TradeSerialNo = refID,
                    OriRefID_Revoke = oriRefID_Revoke,
                    Other = other,
                    BusinessSourceID = businessSourceID,
                    BusinessSourceData = businessSourceData,
                    BonusTime = BonusTime,
                    BonusClearTime = bonusClearTime,
                    CreatorID = creatorID > 0 ? creatorID.ToString() : "",
                    Creator = creator
                });
            }
            catch (Exception ex)
            {
                //result.Code = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                //result.Message = ex.Message;
                resCode = Mc.Mall.Code.CodeEnum.TimeOut.GetValue();
                resMessage = ex.Message;
            }

            resCode = result.Code;
            resMessage = result.Message;

            if (result.Code == 1 && result.Data != null)
            {
                resBusCode = result.Data.BusCode;
                //获取返回的积分前会员等级
                if (!string.IsNullOrEmpty(result.Data.CardTypeID))
                {
                    var memecc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallid && t.Code == result.Data.CardTypeID && t.Status == Mall.Enum.Status.Normal);
                    if (memecc != null)
                    {
                        cardTypeID = memecc.ID;
                    }
                }
                res.CardTypeID = cardTypeID;
            }
            else if (result.Code == -1)
            {
                res.DStatus = CodeEnum.TimeOut.GetValue();
                res.Message = result.Message;
            }
            else
            {
                res.DStatus = result.Code;
                res.Message = !string.IsNullOrEmpty(result.Message) ? result.Message : "接口异常，Data为null";
            }

            //成功或者11(风控中心待审核)
            if (resCode == 1)
            {
                try
                {
                    if (isAsynchronous)
                    {
                        await mallCardUpdateTaskRepo.InsertAsync(new MallCardUpdateTask() { MallID = mallcard.MallID, UserID = mallcard.UID });
                        //mallcard.SyncTime = DateTime.Now;
                        var currentbonus = (double)((decimal)mallcard.Bonus + (decimal)bonus);
                        if (currentbonus < 0)
                        {
                            currentbonus = 0;
                        }
                        mallcard.Bonus = currentbonus;
                        mallcard.TotalBonus += bonus;
                    }
                    else
                    {
                        //查询实时积分
                        //var bonusresult = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID);
                        var bonusresult = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(new MVip.Contract.Param.QueryMemberParam()
                        {
                            MallID = mallid,
                            QueryType = MVip.Code.Enum.QueryType.CardNo,
                            Query = mallcard.RefID,
                            QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile }
                        });
                        if (bonusresult.Code == 1)
                        {
                            var currentbonus = bonusresult.Data;
                            Mc.ClientUser.Entity.MallCard curmallcard = null;
                            UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                            update = MallCardRepo.Update.Set(x => x.Bonus, currentbonus).Inc(x => x.TotalBonus, bonus).Set("UpdateTime", DateTime.Now);

                            var mallobj = await mallRepo.GetAsync(g => g.ID == mallid && g.Status == Status.Normal);
                            if (mallobj == null)
                            {
                                res.DStatus = CodeEnum.MallNotExistOrNormal.GetValue();
                                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                                return res;
                            }

                            //积分池
                            List<long> listMallIDBonus = new List<long>();
                            var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mallobj.GroupID && t.IDList.Contains(mallobj.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                            if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                            {
                                listMallIDBonus = userBusinessBonusPool.IDList;
                            }

                            //var malllist = await mallRepo.GetListAsync(g => g.SubGroupID == mallobj.SubGroupID && g.Status == Status.Normal, includeFieldExp: p => new { p.ID });
                            //List<long> listMallIdList = malllist.Select(s => s.ID).ToList();
                            //更新本地积分
                            if (listMallIDBonus.Count > 1)
                            {
                                await mallCardRepo.UpdateManyAsync(t => listMallIDBonus.Contains(t.MallID) && t.UID == mallcard.UID && t.IsBindUser == true && t.Status == Status.Normal, update);
                                curmallcard = mallcard;
                                curmallcard.Bonus = currentbonus;
                            }
                            else
                            {
                                curmallcard = await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallcard.ID, update);
                            }
                            if (curmallcard != null)
                            {
                                mallcard.Bonus = curmallcard.Bonus;
                            }
                            mallcard.Bonus = currentbonus;
                            mallcard.TotalBonus += bonus;
                        }
                    }

                    //成功发发布订阅&&模板推送
                    if (resCode == 1 && resBusCode != 11)
                    {
                        ///当获得积分大于或者小于0时触发积分推送
                        if (bonus != 0)
                        {
                            if (bonusAction == BonusAction.Cost)
                            {
                                #region 消息中心推送2.0
                                try
                                {
                                    //触发积分变更推送
                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    parameters.Add("curScore", (mallcard.Bonus).ToString());
                                    parameters.Add("changeScore", bonus.ToString());
                                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                    parameters.Add("money", cost.ToString());
                                    //parameters.Add("shop", shopName);
                                    parameters.Add("ShopName", shopName);
                                    parameters.Add("changeRemark", reason);
                                    parameters.Add("tradeTime", (BonusTime.HasValue ? BonusTime.Value.ToString("yyyy年MM月dd日 HH:mm:ss") : DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss")));
                                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                    {
                                        Module = "point",
                                        Event = "pointchange_consume",
                                        MallId = mallid,
                                        Parameters = parameters,
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userid }
                                    };
                                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                }
                                catch (Exception ex)
                                {

                                }
                                #endregion
                            }
                            else
                            {
                                #region 消息中心推送2.0
                                try
                                {
                                    //触发积分变更推送
                                    //消息推送参数
                                    Dictionary<string, string> parameters = new Dictionary<string, string>();
                                    parameters.Add("curScore", (mallcard.Bonus).ToString());
                                    parameters.Add("changeScore", bonus.ToString());
                                    parameters.Add("changeTime", DateTime.Now.ToString("yyyy年MM月dd日 HH:mm:ss"));
                                    parameters.Add("scoreType", bonusAction.GetDesc());
                                    parameters.Add("changeRemark", reason);
                                    MessageCenter2.Client.Std.contract.SendMessageRequest msgRequest = new MessageCenter2.Client.Std.contract.SendMessageRequest()
                                    {
                                        Module = "point",
                                        Event = "pointchange",
                                        MallId = mallid,
                                        Parameters = parameters,
                                        UserAuth = new MessageCenter2.Client.Std.contract.UserAuth() { UserId = userid }
                                    };
                                    await Mc.MessageCenter2.Client.Std.MessageService.Instance.SendMessage(msgRequest);
                                }
                                catch (Exception ex)
                                {

                                }
                                #endregion
                            }
                        }

                        #region 积分变更事件埋点
                        //积分变更事件埋点
                        try
                        {
                            ClientUser.MQ.Model.MQBonusChange mqBonusChange = new ClientUser.MQ.Model.MQBonusChange()
                            {
                                EventID = string.Format("{0}{1}{2}", mallcard.MallID, bonusAction, refID),
                                MallID = mallcard.MallID,
                                UserID = mallcard.UID,
                                CardNo = mallcard.CardNo,
                                GetBonus = bonus,
                                AfterBonus = mallcard.Bonus,
                                BonusAction = bonusAction,
                                Desc = reason,
                                RefID = refID,
                                CreateTime = DateTime.Now,
                                BusinessSourceID = businessSourceID,
                                BusinessSourceData = businessSourceData,
                                CardTypeID = cardTypeID
                            };

                            MQClient.Instance.mqclient.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "user.bonuschange", "user");
                            //增加按MallID路由exchange，给定制使用
                            MQClientTopic.Instance.mqClientTopic.Publish<string>(Newtonsoft.Json.JsonConvert.SerializeObject(mqBonusChange), "usertopic.bonuschange." + mqBonusChange.MallID, "usertopic");

                        }
                        catch (Exception ex)
                        {

                        }
                        #endregion

                    }
                    //风控11判断
                    else if (resBusCode == 11)
                    {
                        res.DStatus = 11;
                        res.Message = resMessage;

                    }
                    else
                    {
                        res.DStatus = resCode;
                        res.Message = resMessage;
                    }
                }
                catch (Exception ex)
                {

                }
            }
            else if (resCode == -1)
            {
                res.DStatus = CodeEnum.TimeOut.GetValue();
                res.Message = resMessage;
            }
            else
            {
                res.DStatus = resCode;
                res.Message = !string.IsNullOrEmpty(resMessage) ? resMessage : "接口异常，Data为null";
            }
            res.MallCard = mallcard;
            return res;
        }

        public async Task<Model.BaseModel> UpdateMallCard(long id, Mc.ClientUser.Entity.MallCard mallcard, string cardCode, string remark, int? gradeChangeType, string graderecordRemark, Status? status,
            bool isChangeMallCard = true, int businessType = 0, string businessName = "", string businessParameter = "")
        {
            Model.BaseModel basemodel = new Model.BaseModel();

            Dictionary<string, string> dic = new Dictionary<string, string>();
            if (!string.IsNullOrEmpty(cardCode))
            {
                dic.Add("VipGrade", cardCode);
                dic.Add("GradeChangeType", gradeChangeType?.ToString());
                dic.Add("GraderecordRemark", graderecordRemark);
                //dic.Add("businessType", businessType.ToString());
                dic.Add("businessName", businessName);
                dic.Add("businessParameter", businessParameter);
            }

            dic.Add("Remark", remark);

            dic.Add("UpdatorID", mallcard.UpdatorID.ToString());
            dic.Add("Updator", mallcard.Updator);
            if (status.HasValue)
            {
                dic.Add("Status", status.Value.GetValue().ToString());
            }
            dic.Add("businessType", businessType.ToString());

            Mc.MVip.Contract.Model.ApiResult res = new ApiResult();
            try
            {
                res = MallCardHelper.MallCardOutSideHelper.UpdateUser(new MVip.Contract.Param.UpdateMemberParam()
                {
                    MallID = mallcard.MallID,
                    UID = mallcard.UID,
                    Mobile = mallcard.Mobile,
                    CardNo = mallcard.RefID,
                    businessName = businessName,
                    businessParameter = businessParameter,
                    businessType = businessType,
                }, updateAction: MVip.Code.Enum.UpdateMemberAction.Update, dic: dic);
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = "系统异常：调用接口超时";
            }

            if (res.Code == 1)
            {
                if (isChangeMallCard)
                {
                    long? logicID = null;
                    if (mallcard.Status != Status.Normal)
                    {
                        logicID = id;
                    }

                    mallcard.LogicID = logicID;
                    await mallCardRepo.UpdateOneAsync(x => x.ID == id, mallcard);
                }
            }
            else
            {
                basemodel.DStatus = res.Code;
                basemodel.Message = res.Message;
            }

            return basemodel;
        }

        public async Task<Model.BaseModel> AddMallCard(Mc.ClientUser.Entity.MallCard mallcard, bool IsChangeCard = false, string cardCode = "", string unionID = "")
        {
            Model.BaseModel resBaseModel = new Model.BaseModel();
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

            //第三方CRM或者私有化CRM开卡时指定卡号在赋值
            if (await CRMType(mallcard.MallID) == 2 || !string.IsNullOrEmpty(addmember.CardNo))
            {
                thmallcard.DisplayCardNo = mallcard.CardNo;
            }

            thmallcard.CardNo = mallcard.RefID;
            thmallcard.DataSource = (int)addmember.DataSource;

            //thmallcard.

            if (string.IsNullOrEmpty(addmember.OauthID))
            {
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == addmember.MallID && t.UserID == addmember.UID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                if (usersnsinfo != null)
                {
                    addmember.OauthID = usersnsinfo.OauthID;
                }
            }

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
                //if (string.IsNullOrEmpty(mallcard.RefID))
                //{
                //    mallcard.RefID = res.FirstOrDefault().Key.RefID;
                //}

                var kvp = res.FirstOrDefault(t => t.Key.RefID == mallcard.RefID);

                if (kvp.Key == null)
                {
                    kvp = res.FirstOrDefault();
                }

                if (kvp.Key != null)
                {
                    //res.Keys.FirstOrDefault(t => t.CardNo == mallcard.RefID);
                    //if (bindmallcard != null)
                    //{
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
                    mallcard.SourceMallID = bindmallcard.SourceMallID == 0 ? mallcard.MallID : bindmallcard.SourceMallID;
                    //mallcard.IsBindCard = true;
                    await InsertMallCard(mallcard);
                    //await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);

                    //换卡同步集团下其他卡
                    await UpdateGroupMallCard(mallcard);


                    //Mc.MallCardHelper.Entity.MemberMallCard thmallcardbind = new Mc.MallCardHelper.Entity.MemberMallCard();
                    //thmallcardbind.Mobile = mallcard.Mobile;
                    //thmallcardbind.UID = mallcard.UID;
                    //thmallcardbind.CardNo = mallcard.RefID;

                    //回调绑卡接口
                    Dictionary<string, string> dic = Get3rdDic_AddMember(addmember);
                    //dic.Add("WeiXinOpenID", addmember.OauthID);
                    //MallCardHelper.MallCardOutSideHelper.UpdateUser(mallcard.MallID, member: thmallcardbind, mcSetting: "{}", updateAction: MallCardHelper.UpdateAction.SetBindCard, dic: dic);

                    MallCardHelper.MallCardOutSideHelper.UpdateUser(new MVip.Contract.Param.UpdateMemberParam()
                    {
                        MallID = mallcard.MallID,
                        UID = mallcard.UID,
                        Mobile = mallcard.Mobile,
                        CardNo = mallcard.RefID,
                        DisplayCardNo = mallcard.CardNo,
                    }, updateAction: MVip.Code.Enum.UpdateMemberAction.SetBindCard, dic: dic);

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
                    var refid = result.d;
                    mallcard.RefID = refid;
                    //开卡后查询一次
                    res = await GetThirdMallCardList(mallcard.MallID, mallcard.Mobile, mallcard.UID, openID: addmember.OauthID);//MallCardHelper.MallCardOutSideHelper.QueryUsers(mallcard.MallID, queryType: MallCardHelper.QueryType.Mobile, query: mallcard.Mobile).d;
                    if (res != null && res.Count > 0)
                    {
                        //var bindmallcard = res.FirstOrDefault(t => t.Key.CardNo == mallcard.RefID).Key;
                        var kvp = res.FirstOrDefault(t => t.Key.RefID == mallcard.RefID);
                        if (kvp.Key == null)
                        {
                            kvp = res.FirstOrDefault();
                        }
                        if (kvp.Key != null)
                        {
                            var bindmallcard = kvp.Key;
                            //    var bindmallcard = res.Keys.FirstOrDefault(t => t.CardNo == mallcard.RefID);
                            //if (bindmallcard != null)
                            //{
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
                            // mallcard.SourceMallID = bindmallcard.SourceMallID;
                            mallcard.SourceMallID = bindmallcard.SourceMallID == 0 ? mallcard.MallID : bindmallcard.SourceMallID;
                            await InsertMallCard(mallcard);
                            //await mallCardRepo.InsertAsync(mallcard, WriteConcern.Acknowledged);
                            //换卡同步集团下其他卡
                            await UpdateGroupMallCard(mallcard);
                            //更新userinfo
                            var binduserinfo = kvp.Value; //res.Values.FirstOrDefault(t => t.Remark1 == mallcard.RefID);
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
                        resBaseModel.DStatus = 0;
                        resBaseModel.Message = "开卡接口返回成功，查询接口未查到";
                    }
                }
                else
                {
                    resBaseModel.DStatus = result.m;
                    resBaseModel.Message = result._e;
                    try
                    {
                        Loger.GetInstance.LogBiz(mallcard.MallID, mallcard.UID, "注册开卡", $"CRM0开卡失败：第三方开卡接口返回失败，Code={result.m}，Message={result._e}", mallcard.Mobile);
                    }
                    catch { }
                }
            }

            return resBaseModel;
        }

        /// <summary>
        /// 添加积分历史
        /// </summary>
        /// <param name="bonusHistoryUser"></param>
        /// <returns></returns>
        public async Task<bool> AddBonusHistory(BonusHistoryUser bonusHistoryUser)
        {
            //var mallcardthird = await mallCardThirdRepo.GetAsync(t => t.MallID == bonusHistoryUser.MallID && t.MallCardID == bonusHistoryUser.MallCardID);
            //if (mallcardthird == null)
            //{
            //    mallcardthird = new MallCardThird() { UserID = bonusHistoryUser.UserID };
            //}
            //MallCardHelper.MallCardOutSideHelper.QueryBonusList(bonusHistoryUser.MallID,MallCardHelper.QueryType.CardNo,refID);

            return false;
        }

        /// <summary>
        /// 查询积分历史
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>   
        public async Task<BonusHistoryListDModel> GetBonusHistoryList(long mallid, long userid, DateTime? bonusStartTime, DateTime? bonusEndTime, int pageindex, int pagesize)
        {
            BonusHistoryListDModel res = new Model.BonusHistoryListDModel() { BonusHistoryList = new List<Model.BonusHistoryDModel>() };
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.UID == userid && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                return res;
            }
            //
            //var result = MallCardHelper.MallCardOutSideHelper.QueryBonusList(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID, PageIndex: pageindex, PageSize: pagesize);
            ApiResult<GetBonusListModel> result = new ApiResult<GetBonusListModel>();
            try
            {
                result = MallCardHelper.MallCardOutSideHelper.QueryBonusList(new MVip.Contract.Param.GetBonusListParam()
                {
                    MallID = mallid,
                    QueryType = MVip.Code.Enum.QueryType.CardNo,
                    Query = mallcard.RefID,
                    PageIndex = pageindex,
                    PageSize = pagesize,
                    StartTime = bonusStartTime,
                    EndTime = bonusEndTime
                });
            }
            catch (Exception ex)
            {
                return res;
            }
            if (result.Code == 1)
            {
                if (result.Data != null)
                {
                    res.Bonus = result.Data.Bonus;
                    res.ActiveBonus = result.Data.ActiveBonus;

                    //更新积分值
                    mallcard.Bonus = result.Data.Bonus;
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("Bonus", mallcard.Bonus));
                    if (result.Data.Details != null && result.Data.Details.Count > 0)
                    {
                        foreach (var t in result.Data.Details)
                        {
                            var shopname = (string.IsNullOrEmpty(t.ShopName) ? "" : t.ShopName);
                            var productname = (string.IsNullOrEmpty(t.ProductName) ? "" : (string.IsNullOrEmpty(shopname) ? t.ProductName : ("-" + t.ProductName)));
                            var bonusHistoryDModel = new BonusHistoryDModel()
                            {
                                MallName = t.MallName,
                                Bonus = t.Bonus,
                                BonusType = (t.Type == null ? "" : t.Type),
                                BonusTime = t.TransactionTime,
                                Desc = shopname + productname,
                                //BonusHistoryID = t.TransactionNo,
                                BonusHistoryID = t.BonusHistoryID,
                                Remark1 = t.TransactionNo,
                                Remark2 = t.ShopName,
                                Remark3 = t.Amount == 0 ? "" : t.Amount.ToString(),
                                Remark4 = (t.ConsumeTime.HasValue ? t.ConsumeTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : ""),// t.TransactionTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                                TotalAmount = t.TotalAmount,
                                PromotionAmount = t.PromotionAmount
                            };
                            if (t.ConsumeSku != null && t.ConsumeSku.Count > 0)
                            {
                                bonusHistoryDModel.ConsumeSkuList = new List<ConsumeSkuDModel>();
                                t.ConsumeSku.ForEach(x =>
                                {
                                    bonusHistoryDModel.ConsumeSkuList.Add(new ConsumeSkuDModel()
                                    {
                                        ShopName = x.ShopName,
                                        SkuNumber = x.SkuNumber,
                                        ShopType = x.ShopType,
                                        ShopNumber = x.ShopNumber,
                                        ShopTotalPrice = x.ShopTotalPrice,
                                        ShopUnitCost = x.ShopUnitCost,
                                        DealWithAmount = x.DealWithAmount,
                                        DiscountsAmount = x.DiscountsAmount,
                                        Remark = x.Remark
                                    });
                                });
                            }
                            res.BonusHistoryList.Add(bonusHistoryDModel);
                            //res.BonusHistoryList.Add(new BonusHistoryDModel()
                            //{
                            //    MallName = t.MallName,
                            //    Bonus = t.Bonus,
                            //    BonusType = (t.Type == null ? "" : t.Type),
                            //    BonusTime = t.TransactionTime,
                            //    Desc = shopname + productname,
                            //    BonusHistoryID = t.TransactionNo,
                            //    Remark1 = t.TransactionNo,
                            //    Remark2 = t.ShopName,
                            //    Remark3 = t.Amount.ToString(),
                            //    Remark4 = ""// t.TransactionTime.Value.ToString("yyyy-MM-dd HH:mm:ss")
                            //});
                        }
                    }
                    //更新积分值
                    mallcard.Bonus = result.Data.Bonus;
                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, MallCardRepo.Update.Set("Bonus", mallcard.Bonus));
                }
            }

            return res;
        }

        #region 查询用户真实积分
        public async Task<double> GetUserRealBonus(long mallid, long userid)
        {
            var mallcard = await mallCardRepo.GetAsync(t => t.UID == userid && t.MallID == mallid && t.Status == Status.Normal && t.IsBindUser == true);
            //查询实时积分
            //var bonusres = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(mallid, MallCardHelper.QueryType.CardNo, mallcard.RefID);
            //var bonusres = MallCardHelper.MallCardOutSideHelper.QueryUserBonus(new MVip.Contract.Param.QueryMemberParam()
            //{
            //    MallID = mallid,
            //    QueryType = MVip.Code.Enum.QueryType.CardNo,
            //    Query = mallcard.RefID
            //});
            //if (bonusres.m == 1)
            //{
            //    mallcard.Bonus = bonusres.d;
            //}
            //查询线下会员信息
            //var res = MallCardHelper.MallCardOutSideHelper.QueryUser(mallid, queryType: MallCardHelper.QueryType.CardNo, query: mallcard.RefID);
            var res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
            {
                MallID = mallid,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
                Query = mallcard.RefID
            });
            if (res.Code == 1 && res.Data != null)
            {
                var mmc = res.Data;
                var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallid && t.Status == Status.Normal);
                var memecc = membercardconfiglist != null ? membercardconfiglist.FirstOrDefault(t => t.Code == mmc.VipGrade) : null;
                mallcard.Address = mmc.Address;
                mallcard.Birthday = mmc.Birthday;
                mallcard.UserName = mmc.UserName;
                //mallcard.CardLevel = memecc != null ? memecc.CardLevel : 0;
                mallcard.CardTypeID = memecc != null ? memecc.ID : 0;
                mallcard.CardTitle = memecc != null ? memecc.Title : "";
                mallcard.RefID = mmc.CardNo;
                mallcard.CardNo = mmc.DisplayCardNo;
                mallcard.UpdateTime = DateTime.Now;
                mallcard.SyncTime = DateTime.Now;
                mallcard.Bonus = mmc.Bonus;
            }

            await mallCardRepo.UpdateOneAsync(t => t.ID == mallcard.ID, mallcard);
            return mallcard.Bonus;
        }
        #endregion

        #endregion

        #region 会员卡
        public async Task<MemberCardConfig> GetMemberCardConfig(long id)
        {
            var membercardconfig = await memberCardConfigRepo.GetAsync(x => x.ID == id);
            return membercardconfig;
        }
        public async Task<List<MemberCardConfig>> GetMemberCardConfigList(long? mallID)
        {
            var memberCardConfigList = await memberCardConfigRepo.GetList(mallID);
            return memberCardConfigList;
        }
        #endregion

        #region 积分

        //public async Task BonusRollback()
        //{
        //    Mc.MallCardHelper.MallCardOutSideHelper.BonusRollback(new MVip.Contract.Param.BonusDeductCashParam()
        //    {
        //        //  QueryType = MVip.
        //        //BonusAction

        //    });
        //}
        //public async Task BonusDeductCash()
        //{
        //    Mc.MallCardHelper.MallCardOutSideHelper.BonusDeductCash(new MVip.Contract.Param.BonusDeductCashParam()
        //    {
        //        //  QueryType = MVip.
        //        //BonusAction

        //    });
        //}
        #endregion

        #region 集团商场激活生成会员
        /// <summary>
        /// 集团商场激活生成会员
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <returns></returns>
        public new async Task<MallCard> ActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            var mallcard = await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
            if (mallcard != null)
            {
                //激活接口
                await MallCardHelper.MallCardOutSideHelper.CreateUserActiveAsync(new MVip.Contract.Param.UserActiveParam()
                {
                    MallID = mallid,
                    ActiveTime = DateTime.Now,
                    Query = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile }
                });

            }
            return mallcard;
        }
        #endregion


        /// <summary>
        /// 是否第三方CRM
        /// </summary>
        /// <returns></returns>
        public bool IsThirdCRM()
        {
            return true;
        }
        public async Task<CodeDModel> GetCode(long mallID, string cardNo, string mobile, string refID, long uid = 0)
        {
            CodeDModel model = new Model.CodeDModel();

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting == null)
            {
                return model;
            }
            //IsDisplayDefault 判断废弃
            //if (mallcardsetting.IsDisplayDefault)
            //{
            //    model = new Model.CodeDModel() { BarCode = cardNo, QrCode = cardNo };
            //}
            //新增 CodeDisplayMode 判断
            if (mallcardsetting.CodeDisplayMode == 0 || mallcardsetting.CodeDisplayMode == CodeDisplayMode.CardNo || mallcardsetting.CodeDisplayMode == CodeDisplayMode.DynamicMemberNo)
            {
                model = new Model.CodeDModel() { BarCode = cardNo, QrCode = cardNo };
            }
            else
            {
                string openid = "";
                var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == uid && t.Status == Status.Normal && t.SNSEnum == SNSType.WeiXin);
                if (usersnsinfo != null)
                {
                    openid = usersnsinfo.OauthID;
                }
                var res = Mc.MallCardHelper.MallCardOutSideHelper.AnyMallCard(mallID, "GetQrCode", new List<string> { mobile, refID, openid });
                if (res.m == 1)
                {
                    var jsonStr = res.d;
                    if (!string.IsNullOrEmpty(jsonStr))
                    {
                        try
                        {
                            model = Newtonsoft.Json.JsonConvert.DeserializeObject<CodeDModel>(jsonStr);
                        }
                        catch
                        { }
                    }
                }
            }

            return model;
        }
        public async Task<Model.BaseModel> UpdateUserInfo(UserInfo userinfo, long uid, long mallID, string userinfoStr = "", long updatorID = 0, string updator = "", int modifySource = 0)
        {
            Model.BaseModel bm = new Model.BaseModel();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == uid && t.Status == Status.Normal && t.IsBindUser == true, readPreference: ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                //修改第三方会员信息
                //var result = MallCardHelper.MallCardOutSideHelper.QueryUser(mallID, MallCardHelper.QueryType.CardNo, mallcard.RefID, mallcard.UID);
                //if (result.m == 1 && result.d != null)
                //{
                //    //获取需要同步的字段
                //    var thmallcard = result.d;
                //    thmallcard.Address = userinfo.Address;
                //    thmallcard.Birthday = userinfo.Birthday;
                //    thmallcard.UserName = userinfo.UserName;
                //    thmallcard.Gender = userinfo.Gender.HasValue ? (int)userinfo.Gender.GetValue() : (int)GenderType.Female;
                //    thmallcard.IDCard = userinfo.IDNum;
                //    thmallcard.CarNo = userinfo.CarNO;
                //    thmallcard.Email = userinfo.Email;
                //    //thmallcard.Password=mallcard.
                //    var upresult = UpdateUser_Trd(mallcard.MallID, thmallcard, userinfo);
                //    if (upresult.m != 1)
                //    {
                //        bm.DStatus = upresult.m;
                //        bm.Message = upresult._e;
                //    }
                //}
                var upresult = UpdateUser_Trd(mallcard.MallID, uid, mallcard.Mobile, mallcard.RefID, userinfo, userinfoStr, updatorID, updator, modifySource);
                if (upresult.Code != 1)
                {
                    bm.DStatus = upresult.Code;
                    bm.Message = upresult.Message;
                }
                else
                {
                    userinfo.UpdateTime = DateTime.Now;
                    if (userinfo.UID != 0)
                    {
                        await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                    }
                    else
                    {
                        userinfo.UID = uid;
                        await userInfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                    }
                }
            }
            else
            {
                userinfo.UpdateTime = DateTime.Now;
                if (userinfo.UID != 0)
                {
                    await userInfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, isUpsert: true, writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    userinfo.UID = uid;
                    await userInfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                }
            }
            return bm;
        }
        public async Task<BonusRollbackDModel> BonusRollback(long mallID, long UID, string TradeSerialNo, BonusAction BonusAction)
        {
            BonusRollbackDModel dmodel = new Model.BonusRollbackDModel();

            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == UID && t.IsBindUser == true && t.Status == Status.Normal);
            if (mallcard != null)
            {
                var res = MallCardHelper.MallCardOutSideHelper.BonusRollback(new MVip.Contract.Param.BonusDeductCashParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo },
                    //QueryType = MVip.Code.Enum.QueryType.CardNo,
                    //Query = mallcard.RefID,
                    TradeSerialNo = TradeSerialNo,
                    BonusAction = (MVip.Code.Enum.BonusAction)ThirdCRMBonusAction(BonusAction)
                });
                if (res.Code != 1)
                {
                    dmodel.DStatus = res.Code;
                    dmodel.Message = res.Message;
                }
                else
                {
                    //会员积分历史

                    var model = new BonusHistoryUser();
                    model.MallID = mallID;
                    model.UserID = UID;
                    model.RefID = TradeSerialNo;
                    model.BonusAction = BonusAction;
                    model.ActionName = BonusAction.GetDesc();
                    model.Bonus = res.Data.Bonus;
                    model.UsableBonus = res.Data.CurrentBonus;
                    model.RealBonus = res.Data.Bonus;
                    model.Desc = BonusAction.GetDesc();
                    model.MallCardID = mallcard.ID;
                    model.CardNo = mallcard.CardNo;
                    model.OpenCardNo = mallcard.RefID;
                    model.Mobile = mallcard.Mobile;
                    model.BonusTime = DateTime.Now;
                    model.UpdateTime = DateTime.Now;
                    //model.CreatorID = creatorID;
                    //model.Creator = Creator;
                    model.CalculateTime = DateTime.Now;
                    //model.AppchannelID = appchannelID;
                    //model.AppchannelName = appchannelName;
                    //model.Remark1 = remark1;
                    // model.Remark2 = remark2;
                    //model.Remark3 = remark3;
                    //model.Remark4 = remark4;
                    await bonushistoryuserrep.InsertAsync(model);
                    dmodel.Bonus = res.Data.Bonus;
                    dmodel.CurrentBonus = res.Data.CurrentBonus;
                }
            }
            else
            {
                dmodel.DStatus = 0;
                dmodel.Message = "会员不存在";
            }
            return dmodel;
        }

        /// <summary>
        /// 第三方生成用户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="membermallcard"></param>
        /// <param name="addmember"></param>
        /// <returns></returns>
        public MallCardHelper.Result<string> CreateUser_Trd(long mallID, Mc.MallCardHelper.Entity.MemberMallCard membermallcard, AddMember addmember)
        {
            string memeberJson = Newtonsoft.Json.JsonConvert.SerializeObject(membermallcard);
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic = Get3rdDic_AddMember(addmember);
            var result = MallCardHelper.MallCardOutSideHelper.CreateUser(mallID, memeberJson, dic);
            return result;
        }


        /// <summary>
        /// 第三方生成用户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="membermallcard"></param>
        /// <param name="userinfo"></param>
        /// <returns></returns>
        public MVip.Contract.Model.ApiResult UpdateUser_Trd(long mallID, long uid, string mobile, string refid, UserInfo userinfo, string userinfoStr, long updatorID = 0, string updator = "", int modifySource = 0)
        {
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();

            userinfoDic = Get3rdDic(userinfo, userinfoStr);
            userinfoDic.Add("UpdatorID", updatorID.ToString());
            userinfoDic.Add("Updator", updator);
            //var result = MallCardHelper.MallCardOutSideHelper.UpdateUser(mallID, membermallcard, "{}", MallCardHelper.UpdateAction.Update, dic);
            var result = MallCardHelper.MallCardOutSideHelper.UpdateUser(new MVip.Contract.Param.UpdateMemberParam() { MallID = mallID, UID = uid, Mobile = mobile, CardNo = refid, ModifySource = modifySource }, MVip.Code.Enum.UpdateMemberAction.Update, userinfoDic);
            return result;
        }

        public Dictionary<string, string> Get3rdDic(UserInfo userinfo, string userinfoStr)
        {
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(userinfoStr))
            {
                JToken jodetail = JToken.Parse(userinfoStr);

                foreach (JProperty jp in jodetail)
                {
                    var k = jp.Name;
                    var v = jp.Value.ToString();
                    if (!userinfoDic.Keys.Contains(k))
                    {
                        userinfoDic.Add(k, v);
                    }
                }
            }
            //string memeberJson = Newtonsoft.Json.JsonConvert.SerializeObject(membermallcard);
            Dictionary<string, string> dic = new Dictionary<string, string>();

            if (userinfoDic.Keys.Contains(nameof(UserInfo.CarNO)))
            {
                dic.Add("CarNo", userinfo.CarNO);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.IDNum)))
            {
                dic.Add("IDCard", userinfo.IDNum);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.UserName)))
            {
                dic.Add("UserName", userinfo.UserName);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Birthday)))
            {
                dic.Add("Birthday", userinfo.Birthday.HasValue ? userinfo.Birthday.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Address)))
            {
                dic.Add("Address", userinfo.Address);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Age)))
            {
                dic.Add("Age", userinfo.Age.HasValue ? userinfo.Age.Value.ToString() : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Business)))
            {
                dic.Add("Business", userinfo.Business);
            }

            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenCount)))
            {
                dic.Add("ChildrenCount", userinfo.ChildrenCount.HasValue ? userinfo.ChildrenCount.Value.ToString() : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Email)))
            {
                dic.Add("Email", userinfo.Email);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Gender)))
            {
                dic.Add("Gender", userinfo.Gender.HasValue ? userinfo.Gender.GetValue().ToString() : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.HasChildren)))
            {
                dic.Add("HasChildren", userinfo.HasChildren.HasValue ? userinfo.HasChildren.GetValue().ToString() : "");
            }

            if (userinfoDic.Keys.Contains(nameof(UserInfo.Income)))
            {
                dic.Add("Income", userinfo.Income.HasValue ? userinfo.Income.GetValue().ToString() : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.IsPostal)))
            {
                if (userinfo.IsPostal.HasValue)
                {
                    if (userinfo.IsPostal.Value == true)
                    {
                        dic.Add("IsAcceptZipcode", "1");
                    }
                    else
                    {
                        dic.Add("IsAcceptZipcode", "0");
                    }
                }
                else
                {
                    dic.Add("IsAcceptZipcode", "");
                }


            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Marital)))
            {
                dic.Add("Marriage", userinfo.Marital.HasValue ? userinfo.Marital.GetValue().ToString() : "");
            }

            if (userinfoDic.Keys.Contains(nameof(UserInfo.ProvincialAreas)))
            {
                if (!string.IsNullOrEmpty(userinfo.ProvincialAreas))
                {
                    try
                    {
                        JObject jodetail = JObject.Parse(userinfo.ProvincialAreas);
                        string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                        string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                        string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                        string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                        string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                        string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                        string pcaIDStr = provinceID + "|" + cityID + "|" + districtsID;
                        string pcaStr = province + "|" + city + "|" + districts;

                        //string pcaIDStr = jodetail["ProvinceID"].ToString() + "|" + jodetail["CityID"].ToString() + "|" + jodetail["DistrictsID"].ToString();
                        //string pcaStr = jodetail["Province"].ToString() + "|" + jodetail["City"].ToString() + "|" + jodetail["Districts"].ToString();
                        dic.Add("ProvinceCityArea", pcaIDStr);
                        dic.Add("ProvinceCityAreaStr", pcaStr);
                        dic.Add("ProvincialAreas", userinfo.ProvincialAreas);
                    }
                    catch { }
                }
                else
                {
                    dic.Add("ProvinceCityArea", "");
                    dic.Add("ProvinceCityAreaStr", "");
                    dic.Add("ProvincialAreas", "");
                }

            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Reference)))
            {
                dic.Add("Recommender", userinfo.Reference);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Wechat)))
            {
                dic.Add("WeixinNo", userinfo.Wechat);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.InviteCode)))
            {
                dic.Add("InviteCode", userinfo.InviteCode);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.CredentialsType)))
            {
                dic.Add("CredentialsType", userinfo.CredentialsType.GetValue().ToString());
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Credentials)))
            {
                dic.Add("Credentials", userinfo.Credentials);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday1)))
            {
                dic.Add("ChildrenBirthday1", userinfo.ChildrenBirthday1.HasValue ? userinfo.ChildrenBirthday1.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday2)))
            {
                dic.Add("ChildrenBirthday2", userinfo.ChildrenBirthday2.HasValue ? userinfo.ChildrenBirthday2.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday3)))
            {
                dic.Add("ChildrenBirthday3", userinfo.ChildrenBirthday3.HasValue ? userinfo.ChildrenBirthday3.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark1)))
            {
                dic.Add("Remark1", userinfo.Remark1);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark2)))
            {
                dic.Add("Remark2", userinfo.Remark2);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark3)))
            {
                dic.Add("Remark3", userinfo.Remark3);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark4)))
            {
                dic.Add("Remark4", userinfo.Remark4);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark5)))
            {
                dic.Add("Remark5", userinfo.Remark5);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark6)))
            {
                dic.Add("Remark6", userinfo.Remark6);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark7)))
            {
                dic.Add("Remark7", userinfo.Remark7);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark8)))
            {
                dic.Add("Remark8", userinfo.Remark8);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark9)))
            {
                dic.Add("Remark9", userinfo.Remark9);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark10)))
            {
                dic.Add("Remark10", userinfo.Remark10);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark11)))
            {
                dic.Add("Remark11", userinfo.Remark11);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark12)))
            {
                dic.Add("Remark12", userinfo.Remark12);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark13)))
            {
                dic.Add("Remark13", userinfo.Remark13);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark14)))
            {
                dic.Add("Remark14", userinfo.Remark14);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark15)))
            {
                dic.Add("Remark15", userinfo.Remark15);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark16)))
            {
                dic.Add("Remark16", userinfo.Remark16);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark17)))
            {
                dic.Add("Remark17", userinfo.Remark17);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark18)))
            {
                dic.Add("Remark18", userinfo.Remark18);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark19)))
            {
                dic.Add("Remark19", userinfo.Remark19);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Remark20)))
            {
                dic.Add("Remark20", userinfo.Remark20);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)))
            {
                dic.Add("ThirdCardNo", userinfo.ThirdCardNo);
            }
            //if (userinfoDic.Keys.Contains(nameof(UserInfo.CarNO)))
            //{
            //    dic.Add("CarNo", userinfo.CarNO);
            //}

            if (userinfoDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)) && userinfo.AcceptInfoTypeList != null)
            {
                var accepttypeStr = "";
                foreach (var ai in userinfo.AcceptInfoTypeList)
                {
                    if (string.IsNullOrEmpty(accepttypeStr))
                    {
                        accepttypeStr += ai.GetValue();
                    }
                    else
                    {
                        accepttypeStr += ("," + ai.GetValue());
                    }

                }
                dic.Add("AcceptType", accepttypeStr);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)) && userinfo.ActiveInterestList != null)
            {
                var activityPreferencesStr = "";
                foreach (var ai in userinfo.ActiveInterestList)
                {
                    if (string.IsNullOrEmpty(activityPreferencesStr))
                    {
                        activityPreferencesStr += ai.GetValue();
                    }
                    else
                    {
                        activityPreferencesStr += ("," + ai.GetValue());
                    }

                }
                dic.Add("ActivityPreferences", activityPreferencesStr);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.FocusInfoList)) && userinfo.FocusInfoList != null)
            {
                var careMessages = "";
                foreach (var ai in userinfo.FocusInfoList)
                {
                    if (string.IsNullOrEmpty(careMessages))
                    {
                        careMessages += ai.GetValue();
                    }
                    else
                    {
                        careMessages += ("," + ai.GetValue());
                    }
                }
                dic.Add("CareMessages", careMessages);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Education)))
            {
                dic.Add("Education", userinfo.Education.HasValue ? userinfo.Education.GetValue().ToString() : "");
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.HobbyList)) && userinfo.HobbyList != null)
            {
                var hobbies = "";
                foreach (var ai in userinfo.HobbyList)
                {
                    if (string.IsNullOrEmpty(hobbies))
                    {
                        hobbies += ai.GetValue();
                    }
                    else
                    {
                        hobbies += ("," + ai.GetValue());
                    }

                }
                dic.Add("Hobbies", hobbies);
            }

            if (userinfoDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)) && userinfo.ShoppingInterestList != null)
            {
                var shoppingPreferences = "";
                foreach (var ai in userinfo.ShoppingInterestList)
                {
                    if (string.IsNullOrEmpty(shoppingPreferences))
                    {
                        shoppingPreferences += ai.GetValue();
                    }
                    else
                    {
                        shoppingPreferences += ("," + ai.GetValue());
                    }

                }
                dic.Add("ShoppingPreferences", shoppingPreferences);
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Conveyance)))
            {
                dic.Add("Vehicle", userinfo.Conveyance.HasValue ? userinfo.Conveyance.GetValue().ToString() : "");
            }
            return dic;
        }
        public Dictionary<string, string> Get3rdDic_AddMember(AddMember addmember)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            if (addmember.Age.HasValue)
            {
                dic.Add("Age", addmember.Age.Value.ToString());
            }

            dic.Add("Business", addmember.Business);

            if (addmember.ChildrenCount.HasValue)
            {
                dic.Add("ChildrenCount", addmember.ChildrenCount.Value.ToString());
            }

            dic.Add("Email", addmember.Email);
            if (addmember.Gender.HasValue)
            {
                dic.Add("Gender", addmember.Gender.GetValue().ToString());
            }
            if (addmember.HasChildren.HasValue)
            {
                dic.Add("HasChildren", addmember.HasChildren.GetValue().ToString());
            }

            if (addmember.Income.HasValue)
            {
                dic.Add("Income", addmember.Income.GetValue().ToString());
            }
            if (addmember.IsPostal.HasValue)
            {
                if (addmember.IsPostal.Value == true)
                {
                    dic.Add("IsAcceptZipcode", "1");
                }
                else
                {
                    dic.Add("IsAcceptZipcode", "0");
                }

            }
            if (addmember.Marital.HasValue)
            {
                dic.Add("Marriage", addmember.Marital.GetValue().ToString());
            }
            if (!string.IsNullOrEmpty(addmember.ProvincialAreas))
            {
                try
                {
                    JObject jodetail = JObject.Parse(addmember.ProvincialAreas);
                    string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                    string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                    string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                    string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                    string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                    string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                    string pcaIDStr = provinceID + "|" + cityID + "|" + districtsID;
                    string pcaStr = province + "|" + city + "|" + districts;

                    //string pcaIDStr = jodetail["ProvinceID"].ToString() + "|" + jodetail["CityID"].ToString() + "|" + jodetail["DistrictsID"].ToString();
                    //string pcaStr = jodetail["Province"].ToString() + "|" + jodetail["City"].ToString() + "|" + jodetail["Districts"].ToString();
                    dic.Add("ProvinceCityArea", pcaIDStr);
                    dic.Add("ProvinceCityAreaStr", pcaStr);
                    dic.Add("ProvincialAreas", addmember.ProvincialAreas);
                }
                catch { }
            }


            dic.Add("ThirdCardNo", addmember.ThirdCardNo);
            dic.Add("Recommender", addmember.Reference);
            dic.Add("WeixinNo", addmember.Wechat);
            dic.Add("InviteCode", addmember.InviteCode);
            dic.Add("Remark1", addmember.Remark1);
            dic.Add("Remark2", addmember.Remark2);
            dic.Add("Remark3", addmember.Remark3);
            dic.Add("Remark4", addmember.Remark4);
            dic.Add("Remark5", addmember.Remark5);
            dic.Add("Remark6", addmember.Remark6);
            dic.Add("Remark7", addmember.Remark7);
            dic.Add("Remark8", addmember.Remark8);
            dic.Add("Remark9", addmember.Remark9);
            dic.Add("Remark10", addmember.Remark10);
            dic.Add("Remark11", addmember.Remark11);
            dic.Add("Remark12", addmember.Remark12);
            dic.Add("Remark13", addmember.Remark13);
            dic.Add("Remark14", addmember.Remark14);
            dic.Add("Remark15", addmember.Remark15);
            dic.Add("Remark16", addmember.Remark16);
            dic.Add("Remark17", addmember.Remark17);
            dic.Add("Remark18", addmember.Remark18);
            dic.Add("Remark19", addmember.Remark19);
            dic.Add("Remark20", addmember.Remark20);
            dic.Add("WeiXinOpenID", addmember.OauthID);
            dic.Add("MiniOpenID", addmember.MiniOpenID);
            dic.Add("CarNo", addmember.CarNO);
            dic.Add("UnionID", addmember.UnionID);
            dic.Add("BusinessSourceID", addmember.BusinessSourceID.ToString());
            dic.Add("BusinessSourceData", addmember.BusinessSourceData);
            dic.Add("OriginSystem", "1");

            if (addmember.AcceptInfoTypeList != null && addmember.AcceptInfoTypeList.Count > 0)
            {
                var accepttypeStr = "";
                foreach (var ai in addmember.AcceptInfoTypeList)
                {
                    if (string.IsNullOrEmpty(accepttypeStr))
                    {
                        accepttypeStr += ai.GetValue();
                    }
                    else
                    {
                        accepttypeStr += ("," + ai.GetValue());
                    }

                }
                dic.Add("AcceptType", accepttypeStr);
            }
            if (addmember.ActiveInterestList != null && addmember.ActiveInterestList.Count > 0)
            {
                var activityPreferencesStr = "";
                foreach (var ai in addmember.ActiveInterestList)
                {
                    if (string.IsNullOrEmpty(activityPreferencesStr))
                    {
                        activityPreferencesStr += ai.GetValue();
                    }
                    else
                    {
                        activityPreferencesStr += ("," + ai.GetValue());
                    }

                }
                dic.Add("ActivityPreferences", activityPreferencesStr);
            }
            if (addmember.FocusInfoList != null && addmember.FocusInfoList.Count > 0)
            {
                var careMessages = "";
                foreach (var ai in addmember.FocusInfoList)
                {
                    if (string.IsNullOrEmpty(careMessages))
                    {
                        careMessages += ai.GetValue();
                    }
                    else
                    {
                        careMessages += ("," + ai.GetValue());
                    }

                }
                dic.Add("CareMessages", careMessages);
            }
            if (addmember.Education.HasValue)
            {
                dic.Add("Education", addmember.Education.GetValue().ToString());
            }
            if (addmember.HobbyList != null && addmember.HobbyList.Count > 0)
            {
                var hobbies = "";
                foreach (var ai in addmember.HobbyList)
                {
                    if (string.IsNullOrEmpty(hobbies))
                    {
                        hobbies += ai.GetValue();
                    }
                    else
                    {
                        hobbies += ("," + ai.GetValue());
                    }

                }
                dic.Add("Hobbies", hobbies);
            }

            if (addmember.ShoppingInterestList != null && addmember.ShoppingInterestList.Count > 0)
            {
                var shoppingPreferences = "";
                foreach (var ai in addmember.ShoppingInterestList)
                {
                    if (string.IsNullOrEmpty(shoppingPreferences))
                    {
                        shoppingPreferences += ai.GetValue();
                    }
                    else
                    {
                        shoppingPreferences += ("," + ai.GetValue());
                    }

                }
                dic.Add("ShoppingPreferences", shoppingPreferences);
            }
            if (addmember.Conveyance.HasValue)
            {
                dic.Add("Vehicle", addmember.Conveyance.GetValue().ToString());
            }

            dic.Add("CredentialsType", addmember.CredentialsType.GetValue().ToString());
            dic.Add("Credentials", addmember.Credentials);
            if (addmember.ChildrenBirthday1.HasValue)
            {
                dic.Add("ChildrenBirthday1", addmember.ChildrenBirthday1.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            if (addmember.ChildrenBirthday2.HasValue)
            {
                dic.Add("ChildrenBirthday2", addmember.ChildrenBirthday2.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }
            if (addmember.ChildrenBirthday3.HasValue)
            {
                dic.Add("ChildrenBirthday3", addmember.ChildrenBirthday3.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            }

            return dic;
        }

        public static Dictionary<string, string> _fieldDic;
        /// <summary>
        ///用户信息拓展字段映射
        /// </summary>
        public static Dictionary<string, string> FieldDic
        {
            get
            {
                if (_fieldDic == null)
                {
                    _fieldDic = new Dictionary<string, string>();
                    //_fieldDic.Add(nameof(UserInfo.UserName),"");
                    //_fieldDic.Add(nameof(UserInfo.Gender), "Gender");
                    _fieldDic.Add(nameof(UserInfo.Age), "Age");
                    // _fieldDic.Add(nameof(UserInfo.Birthday), "Birthday");
                    //_fieldDic.Add(nameof(UserInfo.IDNum), "IDNum");
                    //_fieldDic.Add(nameof(UserInfo.Email), "Email");
                    _fieldDic.Add(nameof(UserInfo.Education), "Education");
                    _fieldDic.Add(nameof(UserInfo.Marital), "Marriage");
                    _fieldDic.Add(nameof(UserInfo.HasChildren), "HasChildren");
                    _fieldDic.Add(nameof(UserInfo.ChildrenCount), "ChildrenCount");
                    _fieldDic.Add(nameof(UserInfo.ProvincialAreas), "ProvincialAreas");
                    //_fieldDic.Add("ProvinceCityAreaStr", "ProvinceCityAreaStr");
                    //_fieldDic.Add(nameof(UserInfo.Address), "Address");
                    _fieldDic.Add(nameof(UserInfo.Business), "Business");
                    _fieldDic.Add(nameof(UserInfo.Income), "Income");
                    _fieldDic.Add(nameof(UserInfo.Conveyance), "Vehicle");
                    _fieldDic.Add(nameof(UserInfo.Wechat), "WeixinNo");
                    _fieldDic.Add(nameof(UserInfo.Reference), "Recommender");
                    _fieldDic.Add(nameof(UserInfo.InviteCode), "InviteCode");
                    _fieldDic.Add(nameof(UserInfo.HobbyList), "Hobbies");
                    _fieldDic.Add(nameof(UserInfo.ThirdCardNo), "ThirdCardNo");
                    _fieldDic.Add(nameof(UserInfo.IsPostal), "IsAcceptZipcode");
                    _fieldDic.Add(nameof(UserInfo.FocusInfoList), "CareMessages");
                    _fieldDic.Add(nameof(UserInfo.AcceptInfoTypeList), "AcceptType");
                    _fieldDic.Add(nameof(UserInfo.ShoppingInterestList), "ShoppingPreferences");
                    _fieldDic.Add(nameof(UserInfo.ActiveInterestList), "ActivityPreferences");
                    _fieldDic.Add(nameof(UserInfo.CarNO), "CarNo");
                    _fieldDic.Add(nameof(UserInfo.Remark1), "Remark1");
                    _fieldDic.Add(nameof(UserInfo.Remark2), "Remark2");
                    _fieldDic.Add(nameof(UserInfo.Remark3), "Remark3");
                    _fieldDic.Add(nameof(UserInfo.Remark4), "Remark4");
                    _fieldDic.Add(nameof(UserInfo.Remark5), "Remark5");
                    _fieldDic.Add(nameof(UserInfo.Remark6), "Remark6");
                    _fieldDic.Add(nameof(UserInfo.Remark7), "Remark7");
                    _fieldDic.Add(nameof(UserInfo.Remark8), "Remark8");
                    _fieldDic.Add(nameof(UserInfo.Remark9), "Remark9");
                    _fieldDic.Add(nameof(UserInfo.Remark10), "Remark10");
                    _fieldDic.Add(nameof(UserInfo.Remark11), "Remark11");
                    _fieldDic.Add(nameof(UserInfo.Remark12), "Remark12");
                    _fieldDic.Add(nameof(UserInfo.Remark13), "Remark13");
                    _fieldDic.Add(nameof(UserInfo.Remark14), "Remark14");
                    _fieldDic.Add(nameof(UserInfo.Remark15), "Remark15");
                    _fieldDic.Add(nameof(UserInfo.Remark16), "Remark16");
                    _fieldDic.Add(nameof(UserInfo.Remark17), "Remark17");
                    _fieldDic.Add(nameof(UserInfo.Remark18), "Remark18");
                    _fieldDic.Add(nameof(UserInfo.Remark19), "Remark19");
                    _fieldDic.Add(nameof(UserInfo.Remark20), "Remark20");
                    _fieldDic.Add(nameof(UserInfo.ThirdCardNo), "ThirdCardNo");
                    _fieldDic.Add(nameof(UserInfo.CredentialsType), "CredentialsType");
                    _fieldDic.Add(nameof(UserInfo.Credentials), "CredentialsType");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday1), "ChildrenBirthday1");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday2), "ChildrenBirthday2");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday3), "ChildrenBirthday3");

                }
                return _fieldDic;
            }
        }
        public async Task<BonusClearDModel> BonusClear(long mallID, long UID)
        {
            BonusClearDModel res = new BonusClearDModel();
            var mallCardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallCardSetting == null)
            {
                return res;
            }

            var mallcard = await mallCardRepo.GetAsync(x => x.MallID == mallID && x.UID == UID && x.Status == Status.Normal && x.IsBindUser == true);
            if (mallcard == null)
            {
                return res;
            }

            var result = MallCardHelper.MallCardOutSideHelper.QueryCleanupBonus(new MVip.Contract.Param.QueryCleanupBonusParam() { MallID = mallID, QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, DisplayCardNo = mallcard.CardNo, Mobile = mallcard.Mobile } });
            if (result.Code != 1)
            {
                res.DStatus = result.Code;
                res.Message = result.Message;
                return res;
            }

            if (result.Data == null)
            {
                return res;
            }

            res.ClearBonus = result.Data.Bonus;
            //3rd之前版本是时间类型更新版本后改为可null时间类型
            res.RealClearTime = res.ClearTime = result.Data.ExpireDate.HasValue ? result.Data.ExpireDate.Value : DateTime.MinValue;

            //2021-5-19 返回实际清零时间不做时间加减
            ////CRM类型不等于第三方CRM(等于本地MallCooCRM)时
            //if (mallCardSetting.CRMType != 2 && res.ClearTime > DateTime.MinValue)
            //{
            //    //显示清零时间减一天
            //    res.ClearTime = res.ClearTime.AddDays(-1);
            //}
            if (result.Data.ExpiredBounsDetails?.Count > 0)
            {
                res.ExpiredBounsDetails = new List<Model.ExpiredBounsDetail>();
                result.Data.ExpiredBounsDetails.ForEach(t => res.ExpiredBounsDetails.Add(new Model.ExpiredBounsDetail()
                {
                    ClearTime = t.ClearTime,
                    Bonus = t.Bonus
                }));
            }

            return res;
        }

        public async Task RegisterPotentialUser(long mallID, string openID)
        {
            Dictionary<string, string> dic = new Dictionary<string, string>();
            dic.Add("WeiXinOpenID", openID);
            try
            {
                //MallCardHelper.MallCardOutSideHelper.CreateUser(mallID, "", dic: dic);
                MallCardHelper.MallCardOutSideHelper.CreateUser(new MVip.Contract.Param.CreateMemberParam()
                {
                    MallID = mallID,
                    Other = "{\"WeiXinOpenID\":\"" + openID + "\"}"
                });
            }
            catch
            {

            }
        }

        public virtual async Task<GradeMarginConditionModelResponse> GetMallCardUpCondition(long mallID, long userID, string refID)
        {
            GradeMarginConditionModelResponse res = new GradeMarginConditionModelResponse();
            res.Data = new GradeMarginConditionModel();
            res.Data.GradeConditionList = new List<Service.ContractModel.GradeConditionModel>();
            try
            {
                var response = MallCardHelper.MallCardOutSideHelper.GetUpCondition(new MVip.Contract.Param.GetUpConditionParam() { MallID = mallID, CardNo = refID });
                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig positionMemberCardConfig = null;
                        if (response.Data.MemberCardID > 0)
                        {
                            positionMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.MemberCardID.ToString());
                        }
                        MemberCardConfig currentMemberCardConfig = null;
                        if (response.Data.CurrentMemberCardID > 0)
                        {
                            currentMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CurrentMemberCardID.ToString());
                        }

                        res.Data.MemberCardID = positionMemberCardConfig != null ? positionMemberCardConfig.ID : 0;
                        res.Data.MemberCardName = positionMemberCardConfig != null ? positionMemberCardConfig.Title : "";
                        res.Data.CurrentMemberCardID = currentMemberCardConfig != null ? currentMemberCardConfig.ID : 0;
                        res.Data.CurrentMemberCardName = currentMemberCardConfig != null ? currentMemberCardConfig.Title : "";

                        //res.Data.MemberCardID = response.Data.MemberCardID;
                        //res.Data.MemberCardName = response.Data.MemberCardName;
                        //res.Data.CurrentMemberCardID = response.Data.CurrentMemberCardID;
                        //res.Data.CurrentMemberCardName = response.Data.CurrentMemberCardName;

                        if (response.Data.GradeConditionList != null)
                        {
                            string srcDataString = Newtonsoft.Json.JsonConvert.SerializeObject(response.Data.GradeConditionList);
                            var objList = Newtonsoft.Json.JsonConvert.DeserializeObject<List<Service.ContractModel.GradeConditionModel>>(srcDataString);
                            res.Data.GradeConditionList = objList;
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        public virtual async Task<GradeChangeRuleV2CModelResponse> GetGradeChangeRuleV2List(long mallID, long userID)
        {
            GradeChangeRuleV2CModelResponse response = new GradeChangeRuleV2CModelResponse();
            response.Data = new List<GradeChangeRuleV2CModel>();
            response.Code = 0;
            response.Message = "不支持获取升降级规则列表";
            return response;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private static List<GradeCondition> GetGradeConditionData(List<GradeChangeRuleV2.GradeCondition> conditionList)
        {
            List<GradeCondition> gradeConditionList = new List<GradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                gradeConditionList.Add(new GradeCondition()
                {
                    DeGradeTimeCondition = t.DeGradeTimeCondition,
                    DeGradeCondition = t.DeGradeCondition,
                    UpGradeTimeCondition = t.UpGradeTimeCondition,
                    UpGradeCondition = t.UpGradeCondition,
                    ConditionValue = t.ConditionValue,
                    GradeTimeYearCondition = t.GradeTimeYearCondition
                });
            });

            return gradeConditionList;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        public static List<GradeCondition> GetGradeConditionData(List<GradeConditionV2Model> conditionList)
        {
            List<GradeCondition> gradeConditionList = new List<GradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                gradeConditionList.Add(new GradeCondition()
                {
                    DeGradeTimeCondition = (DeGradeTimeCondition)t.DeGradeTimeCondition,
                    DeGradeCondition = (DeGradeCondition)t.DeGradeCondition,
                    UpGradeTimeCondition = (UpGradeTimeCondition)t.UpGradeTimeCondition,
                    UpGradeCondition = (UpGradeCondition)t.UpGradeCondition,
                    ConditionValue = t.ConditionValue,
                    GradeTimeYearCondition = (GradeYearCondition)t.GradeTimeYearCondition
                });
            });

            return gradeConditionList;
        }

        /// <summary>
        /// 获取商场会员卡相关配置
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public virtual async Task<Mc.ClientUser.Service.ContractModel.MallCardSettingResponse> GetMallCardSettingAsync(long mallID)
        {
            Mc.ClientUser.Service.ContractModel.MallCardSettingResponse res = new MallCardSettingResponse();
            res.Data = new MallCardSettingCModel();

            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID, includeFieldExp: t => new { t.ID, t.MallID, t.HaveAppPassword, t.UseRegDesc, t.IsBingMallCard, t.IsThirdCRM, t.CRMType, t.IsCardAutoDegrade, t.IsCardAutoUpgrade, t.FiscalStartMonth, t.IsOpenCard, t.IsChangeMallCard, t.IsWXOpenCard, t.IsModifyFields, t.LoginType, t.IsRegisterOpenCard, t.IsDefaultUserAgreementContent, t.IsWXCreatUser, t.BindSearchType, t.CompleteMaterialDesc, t.IsUserAccountLogout, t.UserAgreementVersion, t.CodeDisplayMode, t.IsCodeRefresh, t.CodeActiveRefreshNumber, t.RequiredFieldsList, t.ProfileFieldsList, t.MustFieldsList }); //await userContext.GetMallCardSetting(request.MallID);
            if (mallcardsetting != null)
            {
                res.Data = new MallCardSettingCModel();
                res.Data.ID = mallcardsetting.ID;
                res.Data.MallID = mallcardsetting.MallID;
                res.Data.HaveAppPassword = mallcardsetting.HaveAppPassword;
                res.Data.UseRegDesc = mallcardsetting.UseRegDesc;
                //res.Data.CardUseDesc = mallcardsetting.CardUseDesc;
                res.Data.IsBingCard = mallcardsetting.IsBingMallCard;
                res.Data.IsThirdCRM = mallcardsetting.IsThirdCRM;
                res.Data.CRMType = mallcardsetting.CRMType;
                res.Data.IsCardAutoDegrade = mallcardsetting.IsCardAutoDegrade;
                res.Data.IsCardAutoUpgrade = mallcardsetting.IsCardAutoUpgrade;
                res.Data.FiscalStartMonth = mallcardsetting.FiscalStartMonth;

                res.Data.IsOpenCard = mallcardsetting.IsOpenCard;
                res.Data.IsChangeMallCard = mallcardsetting.IsChangeMallCard;
                res.Data.IsWXOpenCard = mallcardsetting.IsWXOpenCard;
                res.Data.IsModifyFields = mallcardsetting.IsModifyFields;
                res.Data.LoginType = mallcardsetting.LoginType;
                res.Data.IsRegisterOpenCard = mallcardsetting.IsRegisterOpenCard;
                res.Data.IsDefaultUserAgreementContent = mallcardsetting.IsDefaultUserAgreementContent;
                //res.Data.UserAgreementContent = mallcardsetting.UserAgreementContent;
                res.Data.IsWXCreatUser = mallcardsetting.IsWXCreatUser;
                res.Data.BindSearchType = mallcardsetting.BindSearchType;
                res.Data.CompleteMaterialDesc = mallcardsetting.CompleteMaterialDesc;
                res.Data.IsUserAccountLogout = mallcardsetting.IsUserAccountLogout;
                res.Data.MallCardOptionsList = new List<MallCardOptionsCModel>();
                res.Data.MustFieldsList = new List<MallCardFieldsSettingCModel>();
                res.Data.ProfileFieldsList = new List<MallCardFieldsSettingCModel>();
                res.Data.RequiredFieldsList = new List<MallCardFieldsSettingCModel>();
                //res.Data.RegisterSuccessTip = mallcardsetting.RegisterSuccessTip;
                //res.Data.OpenSuccsessTip = mallcardsetting.OpenSuccsessTip;
                res.Data.UserAgreementVersion = mallcardsetting.UserAgreementVersion;
                //res.Data.UserAgreementDiyDesc = mallcardsetting.UserAgreementDiyDesc;
                #region {条形二维码配置}
                res.Data.CodeDisplayMode = mallcardsetting.CodeDisplayMode;
                res.Data.IsCodeRefresh = mallcardsetting.IsCodeRefresh;
                res.Data.CodeActiveRefreshNumber = mallcardsetting.CodeActiveRefreshNumber;
                #endregion
            }
            else
            {
                res.Code = CodeEnum.MallCardSettingIsError.GetValue();
                res.Message = CodeEnum.MallCardSettingIsError.GetDesc();
            }

            return res;
        }

        public virtual async Task<int> CRMType(long mallID)
        {
            var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (mallcardsetting != null)
            {
                return mallcardsetting.CRMType;
            }
            else
            {
                return 2;
            }
        }

        public virtual async Task<bool> LoginOffMallCard(long mallid, long userid, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            //会员卡-正常绑定到用户
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallid && t.Status == Status.Normal && t.IsBindUser == true && t.UID == userid, readPreference: ReadPreference.PrimaryPreferred);
            if (mallcard != null)
            {
                //注销第三方crm会员
                var res = await MallCardHelper.MallCardOutSideHelper.DeleteUserAsync(new MVip.Contract.Param.DeleteMemberParam()
                {
                    MallID = mallcard.MallID,
                    CardNo = mallcard.RefID,
                    LoginOffType = (int)loginofftype,
                    LoginOffWays = (int)userLoginOffWays,
                    Remark = remarks
                });

                //crm返回特定code 5002时，同步禁止注销用户中心会员
                if (res.Code == 5002)
                {
                    return false;
                }
            }
            else
            {
                //获取用户商场下非删除的会员卡集合
                var mallCardList = await mallCardRepo.GetListAsync(t => t.MallID == mallid && t.UID == userid && t.Status != Status.Deleted);
                if (mallCardList?.Count > 0)
                {
                    foreach (var item in mallCardList)
                    {
                        //注销第三方crm会员
                        var res = await MallCardHelper.MallCardOutSideHelper.DeleteUserAsync(new MVip.Contract.Param.DeleteMemberParam()
                        {
                            MallID = mallid,
                            CardNo = item.RefID,
                            LoginOffType = (int)loginofftype,
                            LoginOffWays = (int)userLoginOffWays,
                            Remark = remarks
                        });

                        //crm返回特定code 5002时，同步禁止注销用户中心会员
                        if (res.Code == 5002)
                        {
                            return false;
                        }

                    }
                }
            }
            //注销本地会员
            return await LoginOffGroupMallCard(mallid, userid, loginofftype, userLoginOffWays, true, remarks, creatorID, creator);
        }

        public virtual async Task<ModifyVipBonusRevokeResponse> ModifyVipBonusRevoke(ModifyVipBonusRevokeRequest request)
        {
            ModifyVipBonusRevokeResponse res = new ModifyVipBonusRevokeResponse();

            var bhu = await bonushistoryuserrep.GetAsync(t => t.MallID == request.MallID && t.BonusAction == request.BonusAction && t.RefID == request.RefID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
            if (bhu == null)
            {
                res.Code = BonusCodeEnum.BonusRollBackNotExist.GetValue();
                res.Message = BonusCodeEnum.BonusRollBackNotExist.GetDesc();
                return res;
            }
            BonusAction? rollbcBonusAction = GetRollBackBonusAction(bhu.BonusAction);
            if (!rollbcBonusAction.HasValue)
            {
                res.Code = -1;
                res.Message = "当前积分类型不支持回滚";
                return res;
            }
            if (request.Bonus == 0)
            {
                //回滚积分未传值，则整单退
                request.Bonus = -bhu.RealBonus;
            }

            //更改积分
            var updatebonusresult = await UpdateBonus(request.MallID, request.UserID, request.Bonus, "", rollbcBonusAction.Value, rollbcBonusAction.Value.GetDesc(), refID: request.RollBackRefID, other: request.Other, businessSourceID: request.BusinessSourceID, businessSourceData: request.BusinessSourceData, oriRefID_Revoke: request.RefID);
            if (updatebonusresult.DStatus == 1)
            {
                res.Data = new ModifyVipBonusRevokeModel();
                res.Data.RollBackBonusAction = rollbcBonusAction;
                res.Data.Bonus = updatebonusresult.MallCard.Bonus;
                res.Data.GetBonus = request.Bonus;
                res.Data.MallCardID = updatebonusresult.MallCard.ID;
                res.Data.CardNo = updatebonusresult.MallCard.CardNo;
                res.Data.Mobile = updatebonusresult.MallCard.Mobile;
                res.Data.MallCardRefID = updatebonusresult.MallCard.RefID;
            }
            else
            {
                res.Code = updatebonusresult.DStatus;
                res.Message = updatebonusresult.Message;
            }
            return res;
        }
        #region 获取会员等级变更记录信息
        /// <summary>
        /// 获取会员等级变更记录信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetGradeRecordResponse> GetGradeRecord(long mallID, long userID)
        {
            Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse res = new Mc.ClientUser.Service.ContractModel.GetGradeRecordResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }

                var response = await Mc.MallCardHelper.MallCardOutSideHelper.MemberGradeRecordAsync(new MVip.Contract.Param.MemberGradeRecordParam()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null && response.Data.Count > 0)
                {
                    res.Data = new List<Service.ContractModel.GradeRecordCModel>();
                    foreach (var item in response.Data)
                    {
                        var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeBeforeID.ToString());
                        var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeAfterID.ToString());
                        res.Data.Add(new Service.ContractModel.GradeRecordCModel()
                        {
                            UserID = mallcard.UID,
                            CardNo = mallcard.CardNo,
                            MallCardID = mallcard.ID,
                            ConsumeBonusID = item.ConsumeBonusID,
                            Mobile = mallcard.Mobile,
                            GradeType = (Mc.ClientUser.Enum.GradeType)item.GradeType,
                            TitleAfter = afterMcc != null ? afterMcc.Title : "",
                            TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                            CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                            CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                            IsHandadjustment = item.IsHandadjustment,
                            Bonus = item.Bonus,
                            CreateTime = item.CreateTime.HasValue ? item.CreateTime.Value : DateTime.MinValue,
                            Remark = item.Remark,
                            GradeChangeRuleID = !string.IsNullOrEmpty(item.GradeChangeRuleID) ? Convert.ToInt64(item.GradeChangeRuleID) : 0,
                            GradeChangeType = (Mc.ClientUser.Enum.GradeChangeType)item.GradeChangeType
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }
        #endregion

        #region 获取待审核超上限积分
        /// <summary>
        /// 获取待审核超上限积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetWaitApproveBonusLimitResponse> GetWaitApproveBonusLimit(long mallID)
        {
            GetWaitApproveBonusLimitResponse res = new GetWaitApproveBonusLimitResponse();

            try
            {
                var response = await Mc.MallCardHelper.MallCardOutSideHelper.QueryBonusUpperLimitAsync(new MVip.Contract.Param.BonusUpperLimitParam()
                {
                    MallID = mallID
                });

                if (response.Code == 1)
                {
                    if (response.Data != null)
                    {
                        res.Data = new BonusLimitCModel();
                        res.Data = ModelConverter.ConvertObject<Mc.MVip.Contract.Model.BonusUpperLimitModel, Mc.ClientUser.Service.ContractModel.BonusLimitCModel>(response.Data);
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return res;
        }
        #endregion

        /// <summary>
        /// 新增异常用户（进入待审核列表-风控中心）
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>
        /// <returns></returns>
        public async Task<ResponseModel> CreateRiskUserAuditHistory(MallCard mallCard, MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence)
        {
            ResponseModel res = new ResponseModel();

            try
            {
                var riskRequest = new MVip.Contract.Param.CreateRiskUserAuditHistoryParam()
                {
                    MallID = sub_IMSRuleEngineSence.MallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallCard.RefID },
                    RiskTime = sub_IMSRuleEngineSence.MarDate.HasValue ? sub_IMSRuleEngineSence.MarDate.Value : DateTime.Now,
                    RiskReason = sub_IMSRuleEngineSence.PlanName,
                    RiskType = MVip.Code.Enum.RiskEnumType.IMS,
                };


                var riskConsumeType2 = 0;

                var riskConsumeType = MVip.Code.Enum.RiskConsumeEnumType.Bonus;
                //EventName=ConsumeBonus为消费积分，EventName=PointModify为积分变更
                if (sub_IMSRuleEngineSence.EventName == "ConsumeBonus")
                {
                    riskConsumeType2 = 1;
                    riskConsumeType = MVip.Code.Enum.RiskConsumeEnumType.Consume;
                }
                else if (sub_IMSRuleEngineSence.EventName == "PointModify")
                {
                    riskConsumeType2 = 2;
                    riskConsumeType = MVip.Code.Enum.RiskConsumeEnumType.Bonus;
                }

                if (sub_IMSRuleEngineSence.EventDetail?.Count > 0)
                {
                    riskRequest.RiskConsumeList = new List<MVip.Contract.Param.Entity.RiskConsumeDetail>();
                    foreach (var item in sub_IMSRuleEngineSence.EventDetail)
                    {
                        if (item.Data != null)
                        {
                            //if (riskConsumeType == MVip.Code.Enum.RiskConsumeEnumType.Consume)
                            //{
                            //    if (!item.Data.payment_amount.HasValue || !item.Data.shopID.HasValue)
                            //    {
                            //        continue;
                            //    }
                            //}
                            //else 
                            //{
                            //    if (!item.Data.getBonus.HasValue)
                            //    {
                            //        continue;
                            //    }
                            //}
                            if (riskConsumeType2 != 0)
                            {
                                riskRequest.RiskConsumeList.Add(new MVip.Contract.Param.Entity.RiskConsumeDetail()
                                {
                                    Amount = item.Data.payment_amount.HasValue ? item.Data.payment_amount.Value : 0,
                                    Bonus = item.Data.getBonus.HasValue ? item.Data.getBonus.Value : 0,
                                    ShopID = item.Data.shopID.HasValue ? item.Data.shopID.Value : 0,
                                    ShopCode = item.Data.shopCode,
                                    ShopName = item.Data.shopname,
                                    TradeTime = item.Data.consumptionDateFixed,
                                    RiskConsumeType = riskConsumeType
                                });
                            }
                        }
                    }
                }
                var response = await Mc.MallCardHelper.MallCardOutSideHelper.CreateRiskUserAuditHistoryAsync(riskRequest);
            }
            catch (Exception ex)
            {

            }
            return res;
        }

        /// <summary>
        /// 新增异常用户-风控中心
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <param name="operateType"></param>        
        /// <returns></returns>
        public async Task<ResponseModel> RiskuserInsert(MallCard mallCard, MQ.Model.SubModel.MQ_Sub_IMSRuleEngineSence sub_IMSRuleEngineSence, int operateType)
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            try
            {
                long userID;
                if (long.TryParse(mallCard.RefID, out userID))
                {
                    var request = new MVip.Contract.Param.RiskuserInsertRequest
                    {
                        MallID = sub_IMSRuleEngineSence.MallID,
                        mobile = mallCard.Mobile,
                        operateType = operateType,
                        operatorId = sub_IMSRuleEngineSence.PlanID ?? 0,
                        operatorName = "IMS规则引擎",
                        projectId = sub_IMSRuleEngineSence.MallID,
                        remark = sub_IMSRuleEngineSence.PlanName,
                        userId = userID,
                        userRefId = ""
                    };
                    var response = await Mc.MallCardHelper.MallCardOutSideHelper.RiskuserInsertAsync(request);
                }
            }
            catch (Exception ex)
            {

            }
            return res;
        }
        /// <summary>
        /// 按UserId查询用户简要信息
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="sub_IMSRuleEngineSence"></param>        
        /// <param name="operateType">操作类型，1：移入黑名单，2：移入白名单</param>        
        /// <returns></returns>
        public async Task<UserCRMDModel> GetbyUserId(long mallId, string userRefId)
        {
            try
            {
                long userID;
                if (long.TryParse(userRefId, out userID))
                {
                    var request = new MVip.Contract.Param.GetByUserIdRequest
                    {
                        userId = userID,
                        userRefId = "",
                        MallID = mallId,
                        projectId = mallId,
                    };
                    var response = await Mc.MallCardHelper.MallCardOutSideHelper.GetByUserIdAsync(request);
                    if (response.Code == 1)
                    {
                        if (response.Data != null)
                        {
                            if (response.Data.bizCode == 1 && response.Data.data != null)
                            {
                                return new UserCRMDModel
                                {
                                    BlackWhite = response.Data.data.blackWhite,
                                    Mobile = response.Data.data.mobile,
                                    UserName = response.Data.data.userName
                                };
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return null;
        }


        /// <summary>
        /// 获取用户积分清零明细
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<GetClearBonusDetailResponse> GetClearBonusDetail(long mallID, MallCard mallCard, int pageIndex = 1, int pageSize = 20)
        {
            GetClearBonusDetailResponse res = new GetClearBonusDetailResponse();

            try
            {
                var clearBonusRes = await Mc.MallCardHelper.MallCardOutSideHelper.QueryClearBonusDetailAsync(new MVip.Contract.Param.QueryCleanupBonusParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallCard.RefID },
                    PageIndex = pageIndex,
                    PageSize = pageSize
                });

                if (clearBonusRes.Code != 1)
                {
                    res.Code = clearBonusRes.Code;
                    res.Message = clearBonusRes.Message;
                    return res;
                }

                if (clearBonusRes.Data != null)
                {
                    res.Data = new ClearBonusDModel();
                    res.Data.TotalUsableBonus = clearBonusRes.Data.TotalUsableBonus;
                    res.Data.UserID = mallCard.UID;
                    if (clearBonusRes.Data.DetailList?.Count > 0)
                    {
                        res.Data.DetailList = new List<ClearBonusDetailDModel>();
                        clearBonusRes.Data.DetailList.ForEach(t => res.Data.DetailList.Add(new ClearBonusDetailDModel()
                        {
                            MallID = t.MallID,
                            MallName = t.MallName,
                            ClearBonus = t.ClearBonus,
                            ClearTime = t.ClearTime
                        }));
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public async Task<GetMallCardPreDeConditionResponse> GetMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();
            res.Data = new MallCardPreDeConditionModel();
            res.Data.MallCardPreDeDetailList = new List<Service.ContractModel.MallCardPreDeDetailModel>();
            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.QueryMemberDemotionConditionAsync(new MVip.Contract.Param.MemberDemotionConditionParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID }
                });
                if (response.Code == 1)
                {
                    if (response.Data != null && response.Data.UserID > 0)
                    {
                        //res.Data = ModelConverter.ConvertObject<MemberDemotionConditionModel, Service.ContractModel.MallCardPreDeConditionModel>(response.Data);
                        res.Data.UserID = userID;
                        res.Data.CardNo = response.Data.CardNo;
                        res.Data.Mobile = response.Data.Mobile;
                        long gradeChangeRuleID = 0;
                        if (long.TryParse(response.Data.GradeChangeRuleID, out gradeChangeRuleID))
                        {

                        }
                        res.Data.GradeChangeRuleID = gradeChangeRuleID;
                        res.Data.ConditionValue = response.Data.ConditionValue;
                        res.Data.MallCardConditionValue = response.Data.MallCardConditionValue;
                        res.Data.DeGradeCondition = (DeGradeCondition)response.Data.DeGradeCondition;
                        res.Data.StartTime = response.Data.StartTime.HasValue ? response.Data.StartTime.Value : DateTime.MinValue;
                        res.Data.EndTime = response.Data.EndTime.HasValue ? response.Data.EndTime.Value : DateTime.MinValue;
                        res.Data.RunTime = response.Data.RunTime.HasValue ? response.Data.RunTime.Value : DateTime.MinValue;
                        res.Data.IsDe = response.Data.IsDe;
                        res.Data.Remark = response.Data.Remark;
                        res.Data.GradingPlannedSpeed = response.Data.GradingPlannedSpeed;

                        var membercardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal);
                        MemberCardConfig afterMemberCardConfig = null;
                        if (!string.IsNullOrEmpty(response.Data.CardTypeAfterID))
                        {
                            afterMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeAfterID);
                        }
                        MemberCardConfig beforeMemberCardConfig = null;
                        if (!string.IsNullOrEmpty(response.Data.CardTypeBeforeID))
                        {
                            beforeMemberCardConfig = membercardconfiglist.FirstOrDefault(t => t.Code == response.Data.CardTypeBeforeID);
                        }


                        res.Data.CardTypeAfterID = afterMemberCardConfig != null ? afterMemberCardConfig.ID : 0;
                        res.Data.TitleAfter = afterMemberCardConfig != null ? afterMemberCardConfig.Title : "";
                        res.Data.CardTypeBeforeID = beforeMemberCardConfig != null ? beforeMemberCardConfig.ID : 0;
                        res.Data.TitleBefore = beforeMemberCardConfig != null ? beforeMemberCardConfig.Title : "";

                        if (response.Data.MallCardPreDeDetailList?.Count > 0)
                        {
                            //ModelConverter.ConvertObject<List<MVip.Contract.Model.MallCardPreDeDetailModel>, List<Service.ContractModel.MallCardPreDeDetailModel>>(response.Data.MallCardPreDeDetailList);
                            foreach (var deDetail in response.Data.MallCardPreDeDetailList)
                            {
                                Service.ContractModel.MallCardPreDeDetailModel deDetailModel = new Service.ContractModel.MallCardPreDeDetailModel();
                                deDetailModel.GradeChangeRuleID = deDetail.GradeChangeRuleID;
                                deDetailModel.ConditionValue = deDetail.ConditionValue;
                                deDetailModel.MallCardConditionValue = deDetail.MallCardConditionValue;
                                deDetailModel.DeGradeTimeCondition = (DeGradeTimeCondition)deDetail.DeGradeTimeCondition;
                                deDetailModel.DeGradeCondition = (DeGradeCondition)deDetail.DeGradeCondition;
                                deDetailModel.GradeTimeYearCondition = (GradeYearCondition)deDetail.GradeTimeYearCondition;
                                deDetailModel.StartTime = deDetail.StartTime.HasValue ? deDetail.StartTime.Value : DateTime.MinValue;
                                deDetailModel.EndTime = deDetail.EndTime.HasValue ? deDetail.EndTime.Value : DateTime.MinValue;
                                deDetailModel.RunTime = deDetail.RunTime.HasValue ? deDetail.RunTime.Value : DateTime.MinValue;
                                deDetailModel.IsDe = deDetail.IsDe;
                                deDetailModel.Remark = deDetail.Remark;
                                deDetailModel.GradingPlannedSpeed = deDetail.GradingPlannedSpeed;

                                MemberCardConfig afterMemberCardConfig1 = null;
                                if (!string.IsNullOrEmpty(deDetail.CardTypeAfterID))
                                {
                                    afterMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeAfterID);
                                }
                                MemberCardConfig beforeMemberCardConfig1 = null;
                                if (!string.IsNullOrEmpty(deDetail.CardTypeBeforeID))
                                {
                                    beforeMemberCardConfig1 = membercardconfiglist.FirstOrDefault(t => t.Code == deDetail.CardTypeBeforeID);
                                }

                                deDetailModel.CardTypeAfterID = afterMemberCardConfig1 != null ? afterMemberCardConfig1.ID : 0;
                                deDetailModel.TitleAfter = afterMemberCardConfig1 != null ? afterMemberCardConfig1.Title : "";
                                deDetailModel.CardTypeBeforeID = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.ID : 0;
                                deDetailModel.TitleBefore = beforeMemberCardConfig1 != null ? beforeMemberCardConfig1.Title : "";

                                res.Data.MallCardPreDeDetailList.Add(deDetailModel);
                            }
                        }
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 获取用户积分清零计划
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UserExpiredBounsPlanResponse> GetUserExpiredBounsPlan(long mallID, long userID, string refID, DateTime? clearTime, int? clearPlanType)
        {
            Service.ContractModel.UserExpiredBounsPlanResponse res = new Service.ContractModel.UserExpiredBounsPlanResponse();
            res.Data = new List<Service.ContractModel.UserExpiredBounsPlan>();

            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.QueryUserClearBounsPlanAsync(new MVip.Contract.Param.QueryUserClearBounsPlanParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID },
                    ClearTime = clearTime,
                    ClearPlanType = (MVip.Code.Enum.ClearPlanEnumType)clearPlanType

                });
                if (response.Code == 1)
                {
                    if (response.Data?.Count > 0)
                    {
                        response.Data.ForEach(t => res.Data.Add(new UserExpiredBounsPlan()
                        {
                            ClearPlanType = (int)t.ClearPlanType,
                            ClearTime = t.ClearTime.HasValue ? t.ClearTime.Value : DateTime.MinValue,
                            Bonus = t.ClearBonus
                        }));
                    }
                }
                else
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }

        /// <summary>
        /// 仅限注销删除会员
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="loginofftype"></param>
        /// <param name="userLoginOffWays"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public async Task<bool> LoginOffMallCardOnly(MallCard mallCard, long loginofftype, UserLoginOffWays userLoginOffWays, string remarks, long creatorID = 0, string creator = "")
        {
            if (mallCard != null)
            {
                //注销第三方crm会员
                var res = await MallCardHelper.MallCardOutSideHelper.DeleteUserAsync(new MVip.Contract.Param.DeleteMemberParam()
                {
                    MallID = mallCard.MallID,
                    CardNo = mallCard.RefID,
                    LoginOffType = (int)loginofftype,
                    LoginOffWays = (int)userLoginOffWays,
                    Remark = remarks
                });

                //crm返回特定code 5002时，同步禁止注销用户中心会员
                if (res.Code == 5002)
                {
                    return false;
                }

            }
            //注销本地会员
            return await LoginOffGroupMallCard(mallCard.MallID, mallCard.UID, loginofftype, userLoginOffWays, false, remarks, creatorID, creator);
        }
        public async Task<ResponseModel> AddProtectionRecord(long mallID, long userID, string refID)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                var response = await MallCardHelper.MallCardOutSideHelper.CreateGradeMarginConditionAsync(new MVip.Contract.Param.GradeMarginConditionParam()
                {
                    MallID = mallID,
                    QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = refID }
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }


        #region { 修复国际手机号 }

        /// <summary>
        /// 修复国际手机号（将无区号手机号更新为带国际区号的手机号）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="newMobile"></param>
        /// <param name="oldMobile"></param>
        /// <param name="remark"></param>
        /// <returns></returns>
        public async Task<Model.BaseModel> ChangeUserMobileWithoutNotificationAsync(long mallID, long userID, string newMobile, string oldMobile, string remark)
        {
            var now = DateTime.Now;
            var response = new Model.BaseModel();

            //更改mallcoo系统手机号
            await userRepo.UpdateOneAsync(t => t.ID == userID && t.Mobile == oldMobile, UserRepo.Update
                .Set(t => t.Mobile, newMobile)
                .Set(t => t.UpdateTime, now));
            var projectConfig = await projectConfigRepo.GetAsync(t => t.IDList.Contains(mallID));
            if (projectConfig != null)
            {
                // 修改会员上手机号时，需要修改这个用户下所以不等于删除状态的会员
                await mallCardRepo.UpdateManyAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted && t.Mobile == oldMobile, MallCardRepo.Update
                    .Set(t => t.Mobile, newMobile)
                    .Set(t => t.UpdateTime, now));

                // 查询会员(不等于删除状态)
                var existsNotDeleted = await mallCardRepo.ExistsAsync(t => t.UID == userID && t.ProjectType == projectConfig.ID && t.Status != Status.Deleted);
                if (existsNotDeleted)
                {
                    //不存在会员时，查询是否有失败的异步开卡并修改手机号
                    await addMemberRepo.UpdateManyAsync(t => projectConfig.IDList.Contains(t.MallID) && t.UID == userID && t.SyncState == SyncState.Fail && t.Mobile == oldMobile, AddMemberRepo.Update
                        .Set(t => t.Mobile, newMobile)
                        .Set(t => t.UpdateTime, now));
                }
            }

            // 记录修复国际手机号变更日志
            await _fixMobileCountryCodeHistoryRepo.CreateAsync(mallID, userID, newMobile, oldMobile, remark);

            var mallCard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Status.Normal,
                includeFieldExp: x => new { x.ID, x.RefID });
            if (mallCard == null)
            {
                return response;
            }
            try
            {
                var updateMemberParam = new MVip.Contract.Param.UpdateMemberParam()
                {
                    MallID = mallID,
                    UID = userID,
                    Mobile = oldMobile,
                    CardNo = mallCard.RefID
                };
                var dicPara = new Dictionary<string, string>
                {
                    { "NewMobile", newMobile }
                };
                MallCardHelper.MallCardOutSideHelper.UpdateUser(updateMemberParam, updateAction: MVip.Code.Enum.UpdateMemberAction.SetMobile, dic: dicPara);
            }
            catch (Exception ex)
            {
                response.DStatus = 1;
                response.Message = ex.Message;
            }

            return response;
        }

        #endregion

        /// <summary>
        /// 查询会员最近一次等级变更记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public async Task<GetLastGradeRecordResponse> GetLastGradeRecord(long mallID, long userID)
        {
            GetLastGradeRecordResponse res = new GetLastGradeRecordResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == mallID && t.UID == userID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            try
            {
                long myUID;
                if (!long.TryParse(mallcard.RefID, out myUID))
                {
                    myUID = 0;
                }

                var response = await Mc.MallCardHelper.MallCardOutSideHelper.MemberGradeRecordLastOneAsync(new MVip.Contract.Param.MemberGradeRecordParam()
                {
                    MallID = mallID,
                    UserID = myUID
                });

                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }

                if (response.Data != null)
                {
                    res.Data = new Service.ContractModel.GradeRecordCModel();
                    var item = response.Data;

                    var beforeMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeBeforeID.ToString());
                    var afterMcc = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal && t.Code == item.CardTypeAfterID.ToString());
                    res.Data = new Service.ContractModel.GradeRecordCModel()
                    {
                        UserID = mallcard.UID,
                        CardNo = mallcard.CardNo,
                        MallCardID = mallcard.ID,
                        ConsumeBonusID = item.ConsumeBonusID,
                        Mobile = mallcard.Mobile,
                        GradeType = (Mc.ClientUser.Enum.GradeType)item.GradeType,
                        TitleAfter = afterMcc != null ? afterMcc.Title : "",
                        TitleBefore = beforeMcc != null ? beforeMcc.Title : "",
                        CardTypeAfterID = afterMcc != null ? afterMcc.ID : 0,
                        CardTypeBeforeID = beforeMcc != null ? beforeMcc.ID : 0,
                        IsHandadjustment = item.IsHandadjustment,
                        Bonus = item.Bonus,
                        CreateTime = item.CreateTime.HasValue ? item.CreateTime.Value : DateTime.MinValue,
                        Remark = item.Remark,
                        GradeChangeRuleID = !string.IsNullOrEmpty(item.GradeChangeRuleID) ? Convert.ToInt64(item.GradeChangeRuleID) : 0,
                        GradeChangeType = (Mc.ClientUser.Enum.GradeChangeType)item.GradeChangeType,
                        EndTime = item.EndTime,
                    };

                }
            }
            catch (Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }

            return res;
        }
        public virtual async Task<ResponseModel> MergeMember(long mallID, string mobile, User user, MallCard mallCard, Dictionary<string, string> fileDataDict, UserInfo userInfo, string userInfoStr = "")
        {
            ResponseModel res = new ResponseModel();
            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }
            var mall = await mallRepo.GetAsync(g => g.ID == mallID && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            long sourceMallID = 0;
            if (fileDataDict.ContainsKey("SourceMallID")
                && fileDataDict["SourceMallID"] != null
                && fileDataDict["SourceMallID"].ToString().Trim() != "")
            {
                if (long.TryParse(fileDataDict["SourceMallID"].ToString().Trim(), out sourceMallID))
                {
                    if (sourceMallID <= 0)
                    {
                        res.Code = CodeEnum.Fail.GetValue();
                        res.Message = "“SourceMallID”必须填写正确有效的大于0的数值;";
                        return res;
                    }
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“SourceMallID”必须填写正确有效的大于0的数值;";
                    return res;
                }
            }

            DateTime? createTimed = null;
            if (fileDataDict.ContainsKey("CreateTime") && fileDataDict["CreateTime"] != null)
            {
                int createTime;
                DateTime createTimedOut;
                if (int.TryParse(fileDataDict["CreateTime"].ToString().Trim(), out createTime))
                {
                    var createtimeDate = DateTime.FromOADate(Convert.ToInt32(createTime));
                    createTimed = createtimeDate;
                }
                else if (DateTime.TryParse(fileDataDict["CreateTime"].ToString().Trim(), out createTimedOut))
                {
                    createTimed = createTimedOut;
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“CreateTime”必须填写正确的文本格式的日期;";
                    return res;
                }
            }

            DateTime? applyTimed = null;
            if (fileDataDict.ContainsKey("ApplyTime") && fileDataDict["ApplyTime"] != null)
            {
                int applytime;
                DateTime applyTimedOut;
                if (int.TryParse(fileDataDict["ApplyTime"].ToString().Trim(), out applytime))
                {
                    var applytimeDate = DateTime.FromOADate(Convert.ToInt32(applytime));
                    applyTimed = applytimeDate;
                }
                else if (DateTime.TryParse(fileDataDict["ApplyTime"].ToString().Trim(), out applyTimedOut))
                {
                    applyTimed = applyTimedOut;
                }
                else
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "“ApplyTime”必须填写正确的文本格式的日期;";
                    return res;
                }
            }

            MemberCardConfig memberCardConfig = null;
            if (mallCard == null)
            {
                memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.IsDefault && t.Status == Status.Normal);
                if (memberCardConfig == null)
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "商场基础配置未完成—membercardcofig不存在";
                    return res;
                }

                if (!fileDataDict.ContainsKey("CardNO")
                   || (fileDataDict.ContainsKey("CardNO") && string.IsNullOrWhiteSpace(fileDataDict["CardNO"])))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "新增会员时“CardNO”必须填写;";
                    return res;
                }
                if (!fileDataDict.ContainsKey("CardId")
                   || (fileDataDict.ContainsKey("CardId") && string.IsNullOrWhiteSpace(fileDataDict["CardId"])))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "新增会员时“CardId”必须填写;";
                    return res;
                }
            }

            if (user == null)
            {
                //用户处理   
                user = new Mall.Entity.User()
                {
                    ID = await userRepo.CreateIncIDAsync(),
                    MallID = mallID,
                    MobileVerStatus = string.IsNullOrWhiteSpace(mobile) ? Mall.Enum.MobileVerStatus.UnAuthenticate : Mall.Enum.MobileVerStatus.Authenticated,
                    NickName = fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null ? fileDataDict["NickName"] : ("Mallcoo" + Guid.NewGuid().ToString().Replace("-", "").Substring(8, 5)),
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    Pwd = fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null ? Common.StrToMd5(fileDataDict["Password"]) : "",
                    BusinessSourceID = 203,
                };

                await userRepo.InsertAsync(user);
            }
            else
            {
                if (fileDataDict.ContainsKey("NickName") && fileDataDict["NickName"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.NickName, fileDataDict["NickName"]).Set(t => t.UpdateTime, DateTime.Now));
                }
                if (fileDataDict.ContainsKey("Password") && fileDataDict["Password"] != null)
                {
                    await userRepo.FindOneAndUpdateAsync(t => t.ID == user.ID, UserRepo.Update.Set(t => t.Pwd, Common.StrToMd5(fileDataDict["Password"])).Set(t => t.UpdateTime, DateTime.Now));
                }
            }
            if (userInfo.ID == 0)
            {
                userInfo.MallID = mallID;
                userInfo.ProjectType = user.ProjectType;
                userInfo.UID = user.ID;
            }

            if (userInfo.ID > 0)
            {
                userInfo.UpdateTime = DateTime.Now;
                await userInfoRepo.UpdateOneAsync(t => t.ID == userInfo.ID, userInfo);
            }
            else
            {
                await userInfoRepo.InsertAsync(userInfo);
            }

            if (fileDataDict.ContainsKey("OpenID") && !string.IsNullOrWhiteSpace(fileDataDict["OpenID"]))
            {
                var openID = fileDataDict["OpenID"];
                var userSnsInfoHas = await userSNSInfoRepo.GetAsync(t => t.UserID == user.ID && t.MallID == mallID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                if (userSnsInfoHas == null)
                {
                    UserSNSInfo userSnsInfo = new UserSNSInfo()
                    {
                        MallID = mallID,
                        OauthID = openID,
                        ProjectType = projectConfig.ID,
                        SNSEnum = SNSType.WeiXin,
                        UserID = user.ID,
                        UserID_Bac = user.ID,
                    };

                    await userSNSInfoRepo.InsertAsync(userSnsInfo);
                }
                else
                {
                    userSnsInfoHas.OauthID = openID;
                    userSnsInfoHas.UpdateTime = DateTime.Now;
                    //await userSNSInfoRepo.UpdateManyAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal, UserSNSInfoRepo.Update.Set("Status", Status.Deleted).Set(t => t.UpdateTime, DateTime.Now));
                    var userSNSInfoList = await userSNSInfoRepo.GetListAsync(t => t.MallID == mallID && t.OauthID == openID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
                    if (userSNSInfoList?.Count > 0)
                    {
                        foreach (var userSNSInfoItem in userSNSInfoList)
                        {
                            await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSNSInfoItem.ID,
                                UserSNSInfoRepo.Update.Set(t => t.Status, Status.Deleted)
                                .Set(t => t.LogicID, userSNSInfoItem.ID)
                                .Set(t => t.UpdateTime, DateTime.Now));
                        }
                    }
                    await userSNSInfoRepo.UpdateOneAsync(t => t.ID == userSnsInfoHas.ID, userSnsInfoHas);

                }
            }


            //是否修改状态-状态为冻结时
            bool isChangeStatus = false;
            if (fileDataDict.ContainsKey("Status") && fileDataDict["Status"] != null)
            {
                int statusValue = 0;
                if (int.TryParse(fileDataDict["Status"].ToString().Trim(), out statusValue))
                {
                    //只能冻结
                    if (statusValue == 0)
                    {
                        isChangeStatus = true;
                    }
                }
            }

            if (mallCard == null)
            {
                Entity.MallCard mallcard = new Entity.MallCard()
                {
                    Address = userInfo.Address,
                    Birthday = userInfo.Birthday,
                    //Bonus = um.Bonus.HasValue ? um.Bonus.Value : 0,
                    //TotalBonus = um.TotalBonus,
                    Gender = userInfo.Gender,
                    IDNum = userInfo.IDNum,
                    ProjectType = projectConfig.ID,
                    Mobile = mobile,
                    RefID = fileDataDict.ContainsKey("CardId") && !string.IsNullOrWhiteSpace(fileDataDict["CardId"]) ? fileDataDict["CardId"] : "",
                    MallID = mallID,
                    UserName = userInfo.UserName,
                    UID = user.ID,
                    CardNo = fileDataDict.ContainsKey("CardNO") && !string.IsNullOrWhiteSpace(fileDataDict["CardNO"]) ? fileDataDict["CardNO"] : "",
                    CardTitle = memberCardConfig.Title,
                    CardTypeID = memberCardConfig.ID,
                    IsBindUser = true,
                    IsBindCard = true,
                    CreateTime = createTimed.HasValue ? createTimed.Value : DateTime.Now,
                    ApplyTime = applyTimed.HasValue ? applyTimed.Value : DateTime.Now,
                    SourceMallID = sourceMallID > 0 ? sourceMallID : mallID,
                    BusinessSourceID = 203,
                    //BusinessSourceData = ebTask.ID.ToString()
                    //DataSource = smc.DataSource
                };

                if (fileDataDict.ContainsKey("Bonus") && !string.IsNullOrWhiteSpace(fileDataDict["Bonus"]))
                {
                    double bonus = 0;
                    if (double.TryParse(fileDataDict["Bonus"], out bonus))
                    {
                        mallcard.Bonus = bonus;
                        mallcard.CacheBonus = bonus;
                    }
                }

                //首次开卡生成卡等级记录
                GradeRecord gradeRecord = new GradeRecord()
                {
                    CardNo = mallcard.CardNo,
                    GradeType = GradeType.Upgrade,
                    MallCardID = mallcard.ID,
                    MallID = mallcard.MallID,
                    Mobile = mallcard.Mobile,
                    TitleAfter = mallcard.CardTitle,
                    CardTypeAfterID = mallcard.CardTypeID.Value,
                    UserID = mallcard.UID,
                    IsCreatCard = true,
                    CreateTime = mallcard.CreateTime,

                };

                await mallCardRepo.InsertAsync(mallcard, writeConcern: WriteConcern.Acknowledged);
                await gradeRecordRepo.InsertAsync(gradeRecord, writeConcern: WriteConcern.Acknowledged);


            }
            else
            {
                if (fileDataDict.ContainsKey("CardNO"))
                {
                    mallCard.CardNo = fileDataDict["CardNO"];
                }
                if (fileDataDict.ContainsKey("CardId"))
                {
                    mallCard.RefID = fileDataDict["CardId"];
                }
                if (fileDataDict.ContainsKey("CreateTime"))
                {
                    if (createTimed.HasValue)
                    {
                        mallCard.CreateTime = createTimed.Value;
                    }
                }
                if (fileDataDict.ContainsKey("ApplyTime"))
                {
                    if (applyTimed.HasValue)
                    {
                        mallCard.ApplyTime = applyTimed.Value;
                    }
                }
                if (fileDataDict.ContainsKey("Bonus") && !string.IsNullOrWhiteSpace(fileDataDict["Bonus"]))
                {
                    double bonus = 0;
                    if (double.TryParse(fileDataDict["Bonus"], out bonus))
                    {
                        mallCard.Bonus = bonus;
                        mallCard.CacheBonus = bonus;
                    }
                }
                if (fileDataDict.ContainsKey("Gender"))
                {
                    mallCard.Gender = userInfo.Gender;
                }
                //只能冻结
                if (isChangeStatus)
                {
                    mallCard.Status = Status.Freezed;
                }
                if (fileDataDict.ContainsKey("SourceMallID") && sourceMallID > 0)
                {
                    mallCard.SourceMallID = sourceMallID;
                }

                List<MallCard> mallCardList = new List<MallCard>();
                mallCard.Address = userInfo.Address;
                mallCard.Birthday = userInfo.Birthday;
                mallCard.UserName = userInfo.UserName;
                mallCard.UpdateTime = DateTime.Now;
                mallCard.SyncTime = DateTime.Now;

                //积分池
                List<long> listMallIDBonus = new List<long>();
                var userBusinessBonusPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.BonusPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessBonusPool != null && userBusinessBonusPool.IDList != null && userBusinessBonusPool.IDList.Count > 0)
                {
                    listMallIDBonus = userBusinessBonusPool.IDList;
                }
                //会员池
                var userBusinessPool = await userBusinessPoolRepo.GetAsync(t => t.GroupID == mall.GroupID && t.IDList.Contains(mall.ID) && (t.BusinessType == Enum.BusinessType.MemberPool || t.BusinessType == Enum.BusinessType.MemberBonusPool) && t.Status == Status.Normal);
                if (userBusinessPool == null || userBusinessPool.IDList == null || userBusinessPool.IDList.Count == 0)
                {
                    mallCardList.Add(mallCard);
                }
                else
                {
                    mallCardList = await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.MallID, t.UID });
                }

                if (mallCardList == null || mallCardList.Count == 0)
                {
                    return res;
                }

                foreach (var mallCardItem in mallCardList)
                {
                    long? logicID = null;
                    if (mallCard.Status != Status.Normal)
                    {
                        logicID = mallCardItem.ID;
                    }

                    UpdateDefinition<Mc.ClientUser.Entity.MallCard> update = null;
                    update = MallCardRepo.Update.Set(x => x.Address, mallCard.Address)
                        .Set(t => t.Birthday, mallCard.Birthday)
                        .Set(t => t.UserName, mallCard.UserName)
                        .Set(t => t.CardNo, mallCard.CardNo)
                        .Set(t => t.RefID, mallCard.RefID)
                        .Set(t => t.UpdateTime, mallCard.UpdateTime)
                        .Set(t => t.CreateTime, mallCard.CreateTime)
                        .Set(t => t.ApplyTime, mallCard.ApplyTime)
                        .Set(t => t.Status, mallCard.Status)
                        .Set(t => t.LogicID, logicID)
                        .Set(t => t.SourceMallID, mallCard.SourceMallID)
                        .Set(t => t.SyncTime, mallCard.SyncTime);

                    if (listMallIDBonus.Count > 0 && listMallIDBonus.Contains(mallCardItem.MallID))
                    {
                        update = update.Set(t => t.Bonus, mallCard.Bonus)
                        .Set(t => t.CacheBonus, mallCard.CacheBonus);
                    }

                    await mallCardRepo.FindOneAndUpdateAsync(t => t.ID == mallCardItem.ID, update);
                    if (isChangeStatus && mallCard.Status == Status.Freezed)
                    {
                        await changeUserStatusHistoryRepo.InsertAsync(new ChangeUserStatusHistory
                        {
                            Remark = "会员工具冻结",
                            TableKeyID = mallCardItem.ID,
                            MallID = mallCardItem.MallID,
                            CreateTime = DateTime.Now,
                            UpdateStatus = Status.Freezed,
                            UserUpdateStatusType = Mc.Mall.Enum.UserUpdateStatusType.MallCard,
                            Desc = ""
                        });
                    }
                }
            }

            return res;
        }

        /// <summary>
        /// 调整等级-会员工具使用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallCard"></param>
        /// <param name="CardCode">会员卡Code</param>
        /// <param name="adjustmentWay">调整方式（0:不限制；1:只升级；2:只降级；）</param>
        /// <returns></returns>
        public virtual async Task<ResponseModel> UpdateMemberLevel(long mallID, MallCard mallCard, string cardCode, int adjustmentWay, long updatorID, string updator)
        {
            ResponseModel res = new ResponseModel();
            if (mallCard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }

            var projectConfig = await projectConfigRepo.GetAsync(x => x.IDList.Contains(mallID));
            if (projectConfig == null)
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "商场基础配置未完成—projectConfig不存在";
                return res;
            }

            var mall = await mallRepo.GetAsync(t => t.ID == mallID && t.Status == Status.Normal);
            if (mall == null)
            {
                res.Code = CodeEnum.MallNotExistOrNormal.GetValue();
                res.Message = CodeEnum.MallNotExistOrNormal.GetDesc();
                return res;
            }

            var memberCardConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == cardCode && t.Status == Mall.Enum.Status.Normal);
            if (memberCardConfig == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            var curMemberCard = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.ID == mallCard.CardTypeID.Value && t.Status == Mall.Enum.Status.Normal);
            if (curMemberCard == null)
            {
                res.Code = CodeEnum.MemberCardConfigIsNull.GetValue();
                res.Message = CodeEnum.MemberCardConfigIsNull.GetDesc();
                return res;
            }

            await base.UpdateGroupMallCardLevel(mallCard, memberCardConfig, curMemberCard, isCreateGradeRecord: true);

            return res;
        }

        /// <param name="uid"></param>
        /// <param name="mobile"></param>
        /// <param name="cardno"></param>
        /// <param name="refid"></param>
        /// <returns></returns>
        public async Task<MallCard> MemberToolsActiveMallCard(long mallid, long uid, string mobile, string cardno, string refid)
        {
            return await base.ActiveMallCard(mallid, uid, mobile, cardno, refid);
        }

        #region 获取升降级规则列表(新版)
        /// <summary>
        /// 获取升降级规则列表(新版)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <returns></returns>
        public virtual async Task<NewGradeChangeRuleResponse> GetNewGradeChangeRuleList(long mallID, long userID)
        {
            NewGradeChangeRuleResponse res = new NewGradeChangeRuleResponse();
            res.Data = new List<NewGradeChangeRuleCModel>();

            var cardconfiglist = await memberCardConfigRepo.GetListAsync(t => t.MallID == mallID && t.Status == Status.Normal, t => new { t.ID, t.Title, t.CardLevel, t.Code });

            var rulelist = await gradeChangeRuleV2Repo.GetListAsync(t => t.MallID == mallID && t.Status == Mall.Enum.Status.Normal);
            if (rulelist != null && rulelist.Count > 0)
            {
                rulelist.ForEach((t) =>
                {
                    var cardcurr = cardconfiglist.Where(s => s.ID == t.CurrentMemberCardConfigID).FirstOrDefault();
                    var cardposi = cardconfiglist.Where(s => s.ID == t.PositionMemberCardConfigID).FirstOrDefault();
                    res.Data.Add(new NewGradeChangeRuleCModel()
                    {
                        CurrentMemberCardConfigID = t.CurrentMemberCardConfigID,
                        GradeType = t.GradeType,
                        MallID = t.MallID,
                        PositionMemberCardConfigID = t.PositionMemberCardConfigID,
                        CurrentMemberCardConfigTitle = cardcurr != null ? cardcurr.Title : "",
                        PositionMemberCardConfigTitle = cardposi != null ? cardposi.Title : "",
                        PositionCardLevel = cardposi != null ? cardposi.CardLevel : 0,
                        GradeConditionList = GetNewGradeConditionData(t.GradeConditionList, t.GradeType),

                    });
                });
            }

            return res;
        }

        /// <summary>
        /// 升降级条件转换
        /// </summary>
        /// <param name="conditionList"></param>
        /// <returns></returns>
        private static List<NewGradeCondition> GetNewGradeConditionData(List<GradeChangeRuleV2.GradeCondition> conditionList, GradeType gradeType)
        {
            List<NewGradeCondition> gradeConditionList = new List<NewGradeCondition>();
            if (conditionList == null || conditionList.Count == 0)
            {
                return gradeConditionList;
            }

            conditionList.ForEach((t) =>
            {
                if (gradeType == GradeType.Degrade && t.DeGradeTimeCondition == DeGradeTimeCondition.CurrentTotalYear)
                {
                    var myGradeTimeYearCondition = t.GradeTimeYearCondition;
                    var myCustomNumber = 0;
                    switch (t.GradeTimeYearCondition)
                    {
                        case GradeYearCondition.OneYear:
                        case GradeYearCondition.TwoYear:
                        case GradeYearCondition.ThreeYear:
                        case GradeYearCondition.FourYear:
                        case GradeYearCondition.FiveYear:
                            myCustomNumber = (int)t.GradeTimeYearCondition;
                            myGradeTimeYearCondition = t.GradeTimeYearCondition;
                            break;
                        case GradeYearCondition.ThreeMonth:
                            myCustomNumber = 3;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.SixMonth:
                            myCustomNumber = 6;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                        case GradeYearCondition.NineMonth:
                            myCustomNumber = 9;
                            myGradeTimeYearCondition = GradeYearCondition.CustomMonth;
                            break;
                    }

                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = t.DeGradeTimeCondition,
                        DeGradeCondition = t.DeGradeCondition,
                        UpGradeTimeCondition = t.UpGradeTimeCondition,
                        UpGradeCondition = t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = myGradeTimeYearCondition,
                        CustomNumber = myCustomNumber
                    });
                }
                else
                {
                    gradeConditionList.Add(new NewGradeCondition()
                    {
                        DeGradeTimeCondition = t.DeGradeTimeCondition,
                        DeGradeCondition = t.DeGradeCondition,
                        UpGradeTimeCondition = t.UpGradeTimeCondition,
                        UpGradeCondition = t.UpGradeCondition,
                        ConditionValue = t.ConditionValue,
                        GradeTimeYearCondition = t.GradeTimeYearCondition
                    });
                }
            });

            return gradeConditionList;
        }
        #endregion

        /// <summary>
        /// 获取会员预降级记录
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        public virtual async Task<GetMallCardPreDeConditionResponse> GetNewMallCardPreDeCondition(long mallID, long userID, string refID)
        {
            GetMallCardPreDeConditionResponse res = new GetMallCardPreDeConditionResponse();

            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetUserInfoChangeHistoryResponse> GetUserInfoChangeHistory(long mallID, long userID, string refID, int modifySource, DateTime? createTimeStart, DateTime? createTimeEnd, int pageIndex, int pageSize)
        {
            Service.ContractModel.GetUserInfoChangeHistoryResponse res = new Service.ContractModel.GetUserInfoChangeHistoryResponse();
            return res;
        }

        /// <summary>
        /// 查询用户资料修改记录明细
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetUserInfoChangeItemsResponse> GetUserInfoChangeItems(long mallID, long userID, string refID, long historyID, int pageIndex, int pageSize)
        {
            Service.ContractModel.GetUserInfoChangeItemsResponse res = new Service.ContractModel.GetUserInfoChangeItemsResponse();
            return res;
        }

        /// <summary>
        /// 获取升降级备注配置
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetGradeCommentConfigResponse> GetGradeCommentConfig(long mallID)
        {
            Service.ContractModel.GetGradeCommentConfigResponse res = new Service.ContractModel.GetGradeCommentConfigResponse();
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetConsBonusSumResponse> GetConsBonusSum(long mallID, long UID)
        {
            Service.ContractModel.GetConsBonusSumResponse res = new Service.ContractModel.GetConsBonusSumResponse();
            return res;
        }

        /// <summary>
        /// 查询消费积分汇总(批量)
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UIDList"></param>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetConsBonusSumBatchResponse> GetConsBonusSumBatch(long mallID, List<long> UIDList)
        {
            Service.ContractModel.GetConsBonusSumBatchResponse res = new Service.ContractModel.GetConsBonusSumBatchResponse();
            return res;
        }

        /// <summary>
        /// 获取用户消费金额总和
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="UID"></param>
        /// <returns></returns>
        public virtual async Task<GetConsumeAmonutSumResponse> GetConsumeAmonutSum(long mallID, long UID, int? year)
        {
            GetConsumeAmonutSumResponse res = new GetConsumeAmonutSumResponse();
            return res;
        }

        /// <summary>
        /// 消费积分作废
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="consBonusHistory"></param>
        /// <param name="updateID"></param>
        /// <param name="updator"></param>
        /// <param name="remarks"></param>
        /// <returns></returns>
        public virtual async Task<ResponseModel> ConsumeDiscard(long mallID, long userID, SerialNumberStrong serialNumberStrong, SerialNumberWeak serialNumberWeak, long updateID, string updator, string remarks = "")
        {
            Service.ContractModel.ResponseModel res = new Service.ContractModel.ResponseModel();
            return res;
        }

        #region 招商定制接口
        /// <summary>
        /// 查询荟豆历史
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <param name="pageindex"></param>
        /// <param name="pagesize"></param>
        /// <returns></returns>
        public virtual async Task<GetZsskHuiDouListResponse> ZsskGetHuiDouList(long mallid, long userid, DateTime? startTime, DateTime? endTime, int pageindex, int pagesize)
        {
            GetZsskHuiDouListResponse res = new Service.ContractModel.GetZsskHuiDouListResponse();
            return res;
        }

        /// <summary>
        /// 查询荟豆详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <param name="transId"></param>
        /// <param name="transType"></param>
        /// <returns></returns>
        public virtual async Task<GetZsskHuiDouDetailResponse> ZsskGetHuiDouDetail(long mallid, long userid, string transId, int transType)
        {
            Service.ContractModel.GetZsskHuiDouDetailResponse res = new Service.ContractModel.GetZsskHuiDouDetailResponse();
            return res;
        }

        /// <summary>
        /// 切换成社商银行的时候，crm中用户积分拆解详情
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="userid"></param>
        /// <returns></returns>
        public virtual async Task<GetCrmUserBonusDetailListResponse> GetCrmUserBonusDetailList(long mallid, long userid)
        {
            Service.ContractModel.GetCrmUserBonusDetailListResponse res = new Service.ContractModel.GetCrmUserBonusDetailListResponse();
            return res;
        }
        #endregion

        /// <summary>
        /// 查询用户命中消费积分规则
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetConsumeBoostRuleResponse> GetConsumeBoostRule(long mallID, long userID, long shopID, string shopCode, long commercialTypeId)
        {
            Service.ContractModel.GetConsumeBoostRuleResponse res = new Service.ContractModel.GetConsumeBoostRuleResponse();
            return res;
        }

        /// <summary>
        /// 批量查询用户命中消费积分规则
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetConsumeBoostRuleBatchResponse> GetConsumeBoostRuleBatch(long mallID, long userID, List<long> shopIDList)
        {
            Service.ContractModel.GetConsumeBoostRuleBatchResponse res = new Service.ContractModel.GetConsumeBoostRuleBatchResponse();
            return res;
        }

        /// <summary>
        /// 商户消费积分规则查询
        /// </summary>
        /// <returns></returns>
        public virtual async Task<Service.ContractModel.GetShopConsumeBoostRuleResponse> GetShopConsumeBoostRule(long mallID, List<long> shopIDList)
        {
            Service.ContractModel.GetShopConsumeBoostRuleResponse res = new Service.ContractModel.GetShopConsumeBoostRuleResponse();
            return res;
        }
        /// 消费判重检查，判断当前项目下有无积分成功的记录
        /// </summary>
        public virtual async Task<Service.ContractModel.GetConsumeHistoryCheckResponse> GetConsumeHistoryCheck(Service.ContractModel.GetConsumeHistoryCheckRequest request)
        {
            Service.ContractModel.GetConsumeHistoryCheckResponse res = new Service.ContractModel.GetConsumeHistoryCheckResponse();
            var mallcard = await mallCardRepo.GetAsync(t => t.MallID == request.MallID && t.UID == request.UserID && t.IsBindUser == true && t.Status == Mall.Enum.Status.Normal);
            if (mallcard == null)
            {
                res.Code = CodeEnum.MallCardIsNull.GetValue();
                res.Message = CodeEnum.MallCardIsNull.GetDesc();
                return res;
            }
            long crmUserId;
            if (!long.TryParse(mallcard.RefID, out crmUserId))
            {
                res.Code = CodeEnum.Fail.GetValue();
                res.Message = "用户RefID转long错误";
                return res;
            }
            try
            {

                var response = await MallCardHelper.MallCardOutSideHelper.GetConsumeHistoryCheckAsync(new MVip.Contract.Param.GetConsumeHistoryCheckParam
                {
                    Amount = (decimal?)request.Amount,
                    UserId = crmUserId,
                    AppChannelID = request.AppChannelID,
                    ConsBonusOrigin = (int)request.ConsBonusOrigin,
                    DeviceID = request.DeviceID,
                    MallID = request.MallID,
                    RefID = request.RefID,
                    ShopCode = request.ShopCode,
                    ShopID = request.ShopID,
                    TradeNO = request.TradeNO,
                    TradeSerialNo = request.TradeSerialNo,
                    TradeTime = request.TradeTime,
                });

                if (response.Data != null)
                {
                    var d = response.Data;


                    res.Data = new Service.ContractModel.ConsumeHistoryCheckModel()
                    {
                        MallID = d.ProjectID,
                        ShopID = d.ShopID,
                        Bonus = (double)d.Bonus,
                        Remark = d.Remark,
                        CreateTime = d.CreateTime ?? DateTime.Now,
                        TradeID = d.TradeID,
                        Amount = (double)d.Amount,
                        RealAmount = (double)d.RealAmount,
                        ReturnAmount = (double)d.ReturnAmount,
                        ReturnBonus = (double)d.ReturnBonus,
                        TradeNo = d.TradeNo,
                        TradeSerialNo = d.TradeSerialNo,
                        TradeTime = d.TradeTime ?? request.TradeTime,
                        RealBonus = (double)d.RealBonus,
                        UserID = d.UserId,
                        Mobile = d.Mobile,
                        UserRefId = d.UserRefId,
                        CardNo = d.CardNo
                    };

                    if (response.Code == 2104)
                    {
                        MallCard mallCard_res = null;
                        mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.RefID == d.UserId.ToString() && g.IsBindUser == true && g.Status != Mc.Mall.Enum.Status.Deleted);
                        if (mallCard_res == null)
                        {
                            if (!string.IsNullOrWhiteSpace(d.CardNo))
                            {
                                mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.CardNo == d.CardNo && g.IsBindUser == true && g.Status != Mc.Mall.Enum.Status.Deleted);
                            }
                        }
                        if (mallCard_res == null)
                        {
                            if (!string.IsNullOrWhiteSpace(d.Mobile))
                            {
                                mallCard_res = await mallCardRepo.GetAsync(g => g.MallID == request.MallID && g.Mobile == d.Mobile && g.IsBindUser == true && g.Status != Mc.Mall.Enum.Status.Deleted);
                            }
                        }
                        res.Data.UserID = mallCard_res?.UID ?? 0;
                    }
                    else
                    {
                        res.Data.UserID = mallcard.UID;
                    }
                }


                if (response.Code != 1)
                {
                    res.Code = response.Code;
                    res.Message = response.Message;
                    return res;
                }
            }
            catch (Exception)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }
            return res;
        }


        /// <summary>
        /// 集团商场激活生成会员-会员工具使用
        /// </summary>
        /// <param name="mallid"></param>
        /// <summary>
        /// 只升级会员等级并写入降级白名单（默认不支持）
        /// </summary>
        public virtual async Task<ResponseModel> UpgradeMemberLevelWithWhite(long mallID, MallCard mallCard, long positionMemberCardConfigId, DateTime? startTime, DateTime? endTime, long operateId, string @operator, string remark)
        {
            ResponseModel res = new ResponseModel();

            try
            {
                long crmUserId;
                if (!long.TryParse(mallCard.RefID, out crmUserId))
                {
                    res.Code = CodeEnum.Fail.GetValue();
                    res.Message = "MallCard RefID转换错误";
                    return res;
                }
                var response = await Mc.MallCardHelper.MallCardOutSideHelper.UpgradeMemberLevelWithWhiteAsync(new MVip.Contract.Param.UpgradeMemberLevelWithWhiteParam()
                {
                   CardNo = mallCard.CardNo,
                   MallID=mallID,
                   EndTime = endTime,
                   StartTime = startTime,
                   Mobile= mallCard.Mobile,
                   OperateId=operateId,
                   Operator= @operator,
                   Remark=remark,
                   PositionMemberCardConfigId=positionMemberCardConfigId,
                   UserId= crmUserId,
                   UserRefId=mallCard.RefID,                   
                });
                res.Code = response.Code;
                res.Message = response.Message;
                return res;
            }
            catch(Exception ex)
            {
                res.Code = CodeEnum.TimeOut.GetValue();
                res.Message = CodeEnum.TimeOut.GetDesc();
            }
            return res;
        }
    }
}
