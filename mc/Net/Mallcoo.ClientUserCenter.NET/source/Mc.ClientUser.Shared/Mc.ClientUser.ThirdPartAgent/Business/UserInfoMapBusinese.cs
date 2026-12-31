using Mc.ClientUser.Entity;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Repository.MallBase;
using Mc.ClientUser.ThirdPartAgent.Model;
using Mc.Mall.Enum;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ThirdPartAgent.Business
{
    public static class UserInfoMapBusinese
    {
        private static UserInfoRepo userinfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static RegionRepo regionRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RegionRepo>();
            }
        }
        private static MemberCardConfigRepo memberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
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
        private static UserRepo userRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserRepo>();
            }
        }
        private static UserSNSInfoRepo userSNSInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserSNSInfoRepo>();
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
        private static MallCardFieldsSettingRepo mallCardFieldsSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardFieldsSettingRepo>();
            }
        }

        private static Dictionary<string, string> _fieldDic;
        /// <summary>
        ///用户信息拓展字段映射
        /// </summary>
        private static Dictionary<string, string> FieldDic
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
                    _fieldDic.Add(nameof(UserInfo.CredentialsType), "CredentialsType");
                    _fieldDic.Add(nameof(UserInfo.Credentials), "Credentials");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday1), "ChildrenBirthday1");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday2), "ChildrenBirthday2");
                    _fieldDic.Add(nameof(UserInfo.ChildrenBirthday3), "ChildrenBirthday3");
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


                }
                return _fieldDic;
            }
        }

        public static async Task UserinfoMap(List<Mc.ClientUser.Entity.MallCardFieldsSetting> requiredFieldsList, UserInfo userinfo, MVip.Contract.Model.MemberInfoModel mmc, System.Reflection.PropertyInfo[] properties)
        {
            Dictionary<string, JToken> userinfoDic = new Dictionary<string, JToken>();
            if (!string.IsNullOrWhiteSpace(mmc.Other))
            {
                JToken jodetail = JToken.Parse(mmc.Other);

                foreach (JProperty jp in jodetail)
                {
                    var k = jp.Name;
                    var v = jp.Value;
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
                { }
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
                else if (field.Name == nameof(UserInfo.IDNum))
                {
                    userinfo.IDNum = mmc.IDCard;
                }

                string temp = "";
                if (field.Name == (nameof(UserInfo.Age)) && FieldDic.Keys.Contains(nameof(UserInfo.Age)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Age)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Age)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Education)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Marital)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.HasChildren)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenCount)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Income)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Conveyance)]].ToString();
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


                else if (field.Name == (nameof(UserInfo.HobbyList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.HobbyList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.HobbyList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.HobbyList)]];
                    var hobbyList = new List<Enum.Hobby>();
                    if (jt == null)
                    {
                        userinfo.HobbyList = hobbyList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.Hobby hobby = 0;
                            if (Enum.Hobby.TryParse(j.ToString(), out hobby))
                            {
                                hobbyList.Add(hobby);
                            }
                        }
                        userinfo.HobbyList = hobbyList;
                    }
                }


                else if (field.Name == (nameof(UserInfo.IsPostal)) && FieldDic.Keys.Contains(nameof(UserInfo.IsPostal)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.IsPostal)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.IsPostal)]].ToString();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.IsPostal = null;
                    }
                    else
                    {
                        bool isp = false;
                        if (temp == "1")
                        {
                            isp = true;
                        }
                        userinfo.IsPostal = isp;
                    }
                }

                else if (field.Name == (nameof(UserInfo.FocusInfoList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.FocusInfoList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.FocusInfoList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.FocusInfoList)]];
                    var focusInfoList = new List<Enum.FocusInfo>();
                    if (jt == null)
                    {
                        userinfo.FocusInfoList = focusInfoList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.FocusInfo focusInfo = 0;
                            if (Enum.FocusInfo.TryParse(j.ToString(), out focusInfo))
                            {
                                focusInfoList.Add(focusInfo);
                            }
                        }
                        userinfo.FocusInfoList = focusInfoList;

                    }
                }
                //userinfo.AcceptInfoTypeList = mallcardcmodel.AcceptInfoTypeList;
                else if (field.Name == (nameof(UserInfo.AcceptInfoTypeList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.AcceptInfoTypeList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.AcceptInfoTypeList)]];
                    var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                    if (jt == null)
                    {
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.AcceptInfoType acceptInfoType = 0;
                            if (Enum.AcceptInfoType.TryParse(j.ToString(), out acceptInfoType))
                            {
                                acceptInfoTypeList.Add(acceptInfoType);
                            }
                        }
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;

                    }
                }
                //userinfo.ShoppingInterestList = mallcardcmodel.ShoppingInterestList;
                else if (field.Name == (nameof(UserInfo.ShoppingInterestList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ShoppingInterestList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.ShoppingInterestList)]];
                    var shoppingInterestList = new List<Enum.ShoppingInterest>();

                    if (jt == null)
                    {
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.ShoppingInterest shoppingInterest = 0;
                            if (Enum.ShoppingInterest.TryParse(j.ToString(), out shoppingInterest))
                            {
                                shoppingInterestList.Add(shoppingInterest);
                            }
                        }
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                }
                //userinfo.ActiveInterestList = mallcardcmodel.ActiveInterestList;
                else if (field.Name == (nameof(UserInfo.ActiveInterestList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ActiveInterestList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.ActiveInterestList)]];

                    var activeInterestList = new List<Enum.ActiveInterest>();

                    if (jt == null)
                    {
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.ActiveInterest activeInterest = 0;
                            if (Enum.ActiveInterest.TryParse(j.ToString(), out activeInterest))
                            {
                                activeInterestList.Add(activeInterest);
                            }
                        }
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                }
                else if (field.Name == (nameof(UserInfo.ProvincialAreas)) && FieldDic.Keys.Contains(nameof(UserInfo.ProvincialAreas)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ProvincialAreas)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.ProvincialAreas)]].ToString();
                    if (string.IsNullOrEmpty(temp))
                    {
                        userinfo.ProvincialAreas = "";
                    }
                    else
                    {
                        try
                        {
                            JObject jodetail = JObject.Parse(temp);

                            string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                            string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                            string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                            string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                            string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                            string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                            if (!string.IsNullOrEmpty(provinceID))
                            {
                                long pid = 0;
                                if (long.TryParse(provinceID, out pid))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == pid);
                                    if (region != null)
                                    {
                                        province = region.Name;
                                    }

                                }
                            }
                            if (!string.IsNullOrEmpty(cityID))
                            {
                                long cid = 0;
                                if (long.TryParse(cityID, out cid))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == cid);
                                    if (region != null)
                                    {
                                        city = region.Name;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(districtsID))
                            {
                                long did = 0;
                                if (long.TryParse(districtsID, out did))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == did);
                                    if (region != null)
                                    {
                                        districts = region.Name;
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(provinceID))
                            {
                                if (!string.IsNullOrEmpty(province))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == province);
                                    if (region != null)
                                    {
                                        provinceID = region.ID.ToString();
                                    }

                                }
                                if (!string.IsNullOrEmpty(city))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == city);
                                    if (region != null)
                                    {
                                        cityID = region.ID.ToString();
                                    }

                                }
                                if (!string.IsNullOrEmpty(districts))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == districts);
                                    if (region != null)
                                    {
                                        districtsID = region.ID.ToString();
                                    }
                                }
                            }

                            if (string.IsNullOrEmpty(provinceID) || string.IsNullOrEmpty(cityID))
                            {
                                userinfo.ProvincialAreas = "";
                            }
                            else
                            {
                                if (string.IsNullOrEmpty(districtsID))
                                {
                                    districtsID = null;
                                }

                                var provinceCityAreaModel = new Model.ProvinceCityAreaModel();
                                provinceCityAreaModel.ProvinceID = provinceID;
                                provinceCityAreaModel.Province = province;
                                provinceCityAreaModel.CityID = cityID;
                                provinceCityAreaModel.City = city;
                                provinceCityAreaModel.DistrictsID = districtsID;
                                provinceCityAreaModel.Districts = districts;
                                userinfo.ProvincialAreas = JsonConvert.SerializeObject(provinceCityAreaModel);// "{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
                            }
                        }
                        catch (Exception ex) { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Credentials)) && FieldDic.Keys.Contains(nameof(UserInfo.CredentialsType)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CredentialsType)]))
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
                userinfo.CarNO = field.Name == (nameof(UserInfo.CarNO)) && FieldDic.Keys.Contains(nameof(UserInfo.CarNO)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CarNO)]) ? userinfoDic[FieldDic[nameof(UserInfo.CarNO)]].ToString() : userinfo.CarNO;
                userinfo.Remark1 = field.Name == (nameof(UserInfo.Remark1)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark1)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark1)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark1)]].ToString() : userinfo.Remark1;
                userinfo.Remark2 = field.Name == (nameof(UserInfo.Remark2)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark2)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark2)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark2)]].ToString() : userinfo.Remark2;
                userinfo.Remark3 = field.Name == (nameof(UserInfo.Remark3)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark3)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark3)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark3)]].ToString() : userinfo.Remark3;
                userinfo.Remark4 = field.Name == (nameof(UserInfo.Remark4)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark4)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark4)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark4)]].ToString() : userinfo.Remark4;
                userinfo.Remark5 = field.Name == (nameof(UserInfo.Remark5)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark5)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark5)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark5)]].ToString() : userinfo.Remark5;
                userinfo.Remark6 = field.Name == (nameof(UserInfo.Remark6)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark6)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark6)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark6)]].ToString() : userinfo.Remark6;
                userinfo.Remark7 = field.Name == (nameof(UserInfo.Remark7)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark7)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark7)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark7)]].ToString() : userinfo.Remark7;
                userinfo.Remark8 = field.Name == (nameof(UserInfo.Remark8)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark8)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark8)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark8)]].ToString() : userinfo.Remark8;
                userinfo.Remark9 = field.Name == (nameof(UserInfo.Remark9)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark9)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark9)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark9)]].ToString() : userinfo.Remark9;
                userinfo.Remark10 = field.Name == (nameof(UserInfo.Remark10)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark10)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark10)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark10)]].ToString() : userinfo.Remark10;
                userinfo.Remark11 = field.Name == (nameof(UserInfo.Remark11)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark11)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark11)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark11)]].ToString() : userinfo.Remark11;
                userinfo.Remark12 = field.Name == (nameof(UserInfo.Remark12)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark12)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark12)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark12)]].ToString() : userinfo.Remark12;
                userinfo.Remark13 = field.Name == (nameof(UserInfo.Remark13)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark13)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark13)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark13)]].ToString() : userinfo.Remark13;
                userinfo.Remark14 = field.Name == (nameof(UserInfo.Remark14)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark14)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark14)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark14)]].ToString() : userinfo.Remark14;
                userinfo.Remark15 = field.Name == (nameof(UserInfo.Remark15)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark15)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark15)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark15)]].ToString() : userinfo.Remark15;
                userinfo.Remark16 = field.Name == (nameof(UserInfo.Remark16)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark16)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark16)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark16)]].ToString() : userinfo.Remark16;
                userinfo.Remark17 = field.Name == (nameof(UserInfo.Remark17)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark17)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark17)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark17)]].ToString() : userinfo.Remark17;
                userinfo.Remark18 = field.Name == (nameof(UserInfo.Remark18)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark18)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark18)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark18)]].ToString() : userinfo.Remark18;
                userinfo.Remark19 = field.Name == (nameof(UserInfo.Remark19)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark19)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark19)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark19)]].ToString() : userinfo.Remark19;
                userinfo.Remark20 = field.Name == (nameof(UserInfo.Remark20)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark20)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark20)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark20)]].ToString() : userinfo.Remark20;


                userinfo.Wechat = field.Name == (nameof(UserInfo.Wechat)) && FieldDic.Keys.Contains(nameof(UserInfo.Wechat)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Wechat)]) ? userinfoDic[FieldDic[nameof(UserInfo.Wechat)]].ToString() : userinfo.Wechat;
                userinfo.Reference = field.Name == (nameof(UserInfo.Reference)) && FieldDic.Keys.Contains(nameof(UserInfo.Reference)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Reference)]) ? userinfoDic[FieldDic[nameof(UserInfo.Reference)]].ToString() : userinfo.Reference;
                userinfo.InviteCode = field.Name == (nameof(UserInfo.InviteCode)) && FieldDic.Keys.Contains(nameof(UserInfo.InviteCode)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.InviteCode)]) ? userinfoDic[FieldDic[nameof(UserInfo.InviteCode)]].ToString() : userinfo.InviteCode;
                userinfo.ThirdCardNo = field.Name == (nameof(UserInfo.ThirdCardNo)) && FieldDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ThirdCardNo)]) ? userinfoDic[FieldDic[nameof(UserInfo.ThirdCardNo)]].ToString() : userinfo.ThirdCardNo;
                userinfo.Business = field.Name == (nameof(UserInfo.Business)) && FieldDic.Keys.Contains(nameof(UserInfo.Business)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Business)]) ? userinfoDic[FieldDic[nameof(UserInfo.Business)]].ToString() : userinfo.Business;

                //计算出生年份字段
                if (userinfo.Birthday.HasValue)
                {
                    //获取生日中的年份赋值到出生年份字段
                    userinfo.BirthorYear = Convert.ToInt32(userinfo.Birthday.Value.ToString("yyyy"));
                }
                else if (userinfo.Age.HasValue)
                {
                    //根据年龄计算出出生年份
                    var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                    userinfo.BirthorYear = curYear - userinfo.Age;
                }
            }
        }

        public static async Task UserinfoMapCRM2(List<Mc.ClientUser.Entity.MallCardFieldsSetting> requiredFieldsList, UserInfo userinfo, Mc.CRM.Service.ContractModel.MemberModel mmc)
        {
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(mmc.UserInfo))
            {
                JToken jodetail = JToken.Parse(mmc.UserInfo);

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

                string temp = "";

                if (field.Name == (nameof(UserInfo.Gender)) && userinfoDic.Keys.Contains(nameof(UserInfo.Gender)))
                {
                    temp = userinfoDic[nameof(UserInfo.Gender)];
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Gender = null;
                    }
                    else
                    {
                        if (temp == "0")
                        {
                            userinfo.Gender = GenderType.Unknown;
                        }
                        else if (temp == "1")
                        {
                            userinfo.Gender = GenderType.Male;
                        }
                        else if (temp == "2")
                        {
                            userinfo.Gender = GenderType.Female;
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Birthday)) && userinfoDic.Keys.Contains(nameof(UserInfo.Birthday)))
                {
                    temp = userinfoDic[nameof(UserInfo.Birthday)];
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Birthday = null;
                    }
                    else
                    {
                        DateTime dtBirthday;
                        if (DateTime.TryParse(temp, out dtBirthday))
                        {
                            userinfo.Birthday = dtBirthday;
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Age)) && userinfoDic.Keys.Contains(nameof(UserInfo.Age)))
                {
                    temp = userinfoDic[nameof(UserInfo.Age)];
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
                else if (field.Name == (nameof(UserInfo.Education)) && userinfoDic.Keys.Contains(nameof(UserInfo.Education)))
                {
                    temp = userinfoDic[nameof(UserInfo.Education)];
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
                else if (field.Name == (nameof(UserInfo.Marital)) && userinfoDic.Keys.Contains(nameof(UserInfo.Marital)))
                {
                    temp = userinfoDic[nameof(UserInfo.Marital)];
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
                else if (field.Name == (nameof(UserInfo.HasChildren)) && userinfoDic.Keys.Contains(nameof(UserInfo.HasChildren)))
                {
                    temp = userinfoDic[nameof(UserInfo.HasChildren)];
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
                else if (field.Name == (nameof(UserInfo.ChildrenCount)) && userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenCount)))
                {
                    temp = userinfoDic[nameof(UserInfo.ChildrenCount)];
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
                else if (field.Name == (nameof(UserInfo.Income)) && userinfoDic.Keys.Contains(nameof(UserInfo.Income)))
                {
                    temp = userinfoDic[nameof(UserInfo.Income)];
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
                else if (field.Name == (nameof(UserInfo.Conveyance)) && userinfoDic.Keys.Contains(nameof(UserInfo.Conveyance)))
                {
                    temp = userinfoDic[nameof(UserInfo.Conveyance)];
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
                else if (field.Name == (nameof(UserInfo.HobbyList)).Replace("List", "") && userinfoDic.Keys.Contains(nameof(UserInfo.HobbyList)))
                {
                    temp = userinfoDic[nameof(UserInfo.HobbyList)];
                    var hobbyList = new List<Enum.Hobby>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.HobbyList = hobbyList;
                    }
                    else
                    {
                        try
                        {
                            userinfo.HobbyList = JsonConvert.DeserializeObject<List<Enum.Hobby>>(temp);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.IsPostal)) && userinfoDic.Keys.Contains(nameof(UserInfo.IsPostal)))
                {
                    temp = userinfoDic[nameof(UserInfo.IsPostal)];

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.IsPostal = null;
                    }
                    else
                    {
                        if (temp.ToLower() == "true")
                        {
                            userinfo.IsPostal = true;
                        }
                        else if (temp.ToLower() == "false")
                        {
                            userinfo.IsPostal = false;
                        }
                        else
                        {
                            userinfo.IsPostal = null;
                        }

                    }
                }
                else if (field.Name == (nameof(UserInfo.FocusInfoList)).Replace("List", "") && userinfoDic.Keys.Contains(nameof(UserInfo.FocusInfoList)))
                {
                    temp = userinfoDic[nameof(UserInfo.FocusInfoList)];
                    var focusInfoList = new List<Enum.FocusInfo>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.FocusInfoList = focusInfoList;
                    }
                    else
                    {
                        try
                        {
                            userinfo.FocusInfoList = JsonConvert.DeserializeObject<List<Enum.FocusInfo>>(temp);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.AcceptInfoTypeList)).Replace("List", "") && userinfoDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)))
                {
                    temp = userinfoDic[nameof(UserInfo.AcceptInfoTypeList)];
                    var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                    }
                    else
                    {
                        try
                        {
                            userinfo.AcceptInfoTypeList = JsonConvert.DeserializeObject<List<Enum.AcceptInfoType>>(temp);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ShoppingInterestList)).Replace("List", "") && userinfoDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)))
                {
                    temp = userinfoDic[nameof(UserInfo.ShoppingInterestList)];
                    var shoppingInterestList = new List<Enum.ShoppingInterest>();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                    else
                    {
                        try
                        {
                            userinfo.ShoppingInterestList = JsonConvert.DeserializeObject<List<Enum.ShoppingInterest>>(temp);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ActiveInterestList)).Replace("List", "") && userinfoDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)))
                {
                    temp = userinfoDic[nameof(UserInfo.ActiveInterestList)];

                    var activeInterestList = new List<Enum.ActiveInterest>();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                    else
                    {
                        try
                        {
                            userinfo.ActiveInterestList = JsonConvert.DeserializeObject<List<Enum.ActiveInterest>>(temp);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ProvincialAreas)) && userinfoDic.Keys.Contains(nameof(UserInfo.ProvincialAreas)))
                {
                    temp = userinfoDic[nameof(UserInfo.ProvincialAreas)];
                    try
                    {
                        JObject jodetail = JObject.Parse(temp);

                        string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                        string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                        string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                        string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                        string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                        string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                        if (!string.IsNullOrEmpty(provinceID))
                        {
                            long pid = 0;
                            if (long.TryParse(provinceID, out pid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == pid);
                                if (region != null)
                                {
                                    province = region.Name;
                                }

                            }
                        }
                        if (!string.IsNullOrEmpty(cityID))
                        {
                            long cid = 0;
                            if (long.TryParse(cityID, out cid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == cid);
                                if (region != null)
                                {
                                    city = region.Name;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(districtsID))
                        {
                            long did = 0;
                            if (long.TryParse(districtsID, out did))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == did);
                                if (region != null)
                                {
                                    districts = region.Name;
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(provinceID))
                        {
                            if (!string.IsNullOrEmpty(province))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == province);
                                if (region != null)
                                {
                                    provinceID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(city))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == city);
                                if (region != null)
                                {
                                    cityID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(districts))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == districts);
                                if (region != null)
                                {
                                    districtsID = region.ID.ToString();
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(provinceID) || string.IsNullOrEmpty(cityID))
                        {
                            userinfo.ProvincialAreas = "";
                        }
                        else
                        {
                            var provinceCityAreaModel = new Model.ProvinceCityAreaModel();
                            provinceCityAreaModel.ProvinceID = provinceID;
                            provinceCityAreaModel.Province = province;
                            provinceCityAreaModel.CityID = cityID;
                            provinceCityAreaModel.City = city;
                            provinceCityAreaModel.DistrictsID = districtsID;
                            provinceCityAreaModel.Districts = districts;
                            userinfo.ProvincialAreas = JsonConvert.SerializeObject(provinceCityAreaModel);//"{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
                        }
                    }
                    catch { }
                }
                else if (field.Name == (nameof(UserInfo.Credentials)) && FieldDic.Keys.Contains(nameof(UserInfo.CredentialsType)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CredentialsType)]))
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
                userinfo.Address = field.Name == (nameof(UserInfo.Address)) && userinfoDic.Keys.Contains(nameof(UserInfo.Address)) ? userinfoDic[nameof(UserInfo.Address)] : userinfo.Address;
                userinfo.UserName = field.Name == (nameof(UserInfo.UserName)) && userinfoDic.Keys.Contains(nameof(UserInfo.UserName)) ? userinfoDic[nameof(UserInfo.UserName)] : userinfo.UserName;
                userinfo.Email = field.Name == (nameof(UserInfo.Email)) && userinfoDic.Keys.Contains(nameof(UserInfo.Email)) ? userinfoDic[nameof(UserInfo.Email)] : userinfo.Email;
                userinfo.CarNO = field.Name == (nameof(UserInfo.CarNO)) && userinfoDic.Keys.Contains(nameof(UserInfo.CarNO)) ? userinfoDic[nameof(UserInfo.CarNO)] : userinfo.CarNO;
                userinfo.Remark1 = field.Name == (nameof(UserInfo.Remark1)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark1)) ? userinfoDic[nameof(UserInfo.Remark1)] : userinfo.Remark1;
                userinfo.Remark2 = field.Name == (nameof(UserInfo.Remark2)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark2)) ? userinfoDic[nameof(UserInfo.Remark2)] : userinfo.Remark2;
                userinfo.Remark3 = field.Name == (nameof(UserInfo.Remark3)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark3)) ? userinfoDic[nameof(UserInfo.Remark3)] : userinfo.Remark3;
                userinfo.Remark4 = field.Name == (nameof(UserInfo.Remark4)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark4)) ? userinfoDic[nameof(UserInfo.Remark4)] : userinfo.Remark4;
                userinfo.Remark5 = field.Name == (nameof(UserInfo.Remark5)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark5)) ? userinfoDic[nameof(UserInfo.Remark5)] : userinfo.Remark5;
                userinfo.Remark6 = field.Name == (nameof(UserInfo.Remark6)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark6)) ? userinfoDic[nameof(UserInfo.Remark6)] : userinfo.Remark6;
                userinfo.Remark7 = field.Name == (nameof(UserInfo.Remark7)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark7)) ? userinfoDic[nameof(UserInfo.Remark7)] : userinfo.Remark7;
                userinfo.Remark8 = field.Name == (nameof(UserInfo.Remark8)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark8)) ? userinfoDic[nameof(UserInfo.Remark8)] : userinfo.Remark8;
                userinfo.Remark9 = field.Name == (nameof(UserInfo.Remark9)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark9)) ? userinfoDic[nameof(UserInfo.Remark9)] : userinfo.Remark9;
                userinfo.Remark10 = field.Name == (nameof(UserInfo.Remark10)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark10)) ? userinfoDic[nameof(UserInfo.Remark10)] : userinfo.Remark10;
                userinfo.Remark11 = field.Name == (nameof(UserInfo.Remark11)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark11)) ? userinfoDic[nameof(UserInfo.Remark11)] : userinfo.Remark11;
                userinfo.Remark12 = field.Name == (nameof(UserInfo.Remark12)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark12)) ? userinfoDic[nameof(UserInfo.Remark12)] : userinfo.Remark12;
                userinfo.Remark13 = field.Name == (nameof(UserInfo.Remark13)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark13)) ? userinfoDic[nameof(UserInfo.Remark13)] : userinfo.Remark13;
                userinfo.Remark14 = field.Name == (nameof(UserInfo.Remark14)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark14)) ? userinfoDic[nameof(UserInfo.Remark14)] : userinfo.Remark14;
                userinfo.Remark15 = field.Name == (nameof(UserInfo.Remark15)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark15)) ? userinfoDic[nameof(UserInfo.Remark15)] : userinfo.Remark15;
                userinfo.Remark16 = field.Name == (nameof(UserInfo.Remark16)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark16)) ? userinfoDic[nameof(UserInfo.Remark16)] : userinfo.Remark16;
                userinfo.Remark17 = field.Name == (nameof(UserInfo.Remark17)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark17)) ? userinfoDic[nameof(UserInfo.Remark17)] : userinfo.Remark17;
                userinfo.Remark18 = field.Name == (nameof(UserInfo.Remark18)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark18)) ? userinfoDic[nameof(UserInfo.Remark18)] : userinfo.Remark18;
                userinfo.Remark19 = field.Name == (nameof(UserInfo.Remark19)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark19)) ? userinfoDic[nameof(UserInfo.Remark19)] : userinfo.Remark19;
                userinfo.Remark20 = field.Name == (nameof(UserInfo.Remark20)) && userinfoDic.Keys.Contains(nameof(UserInfo.Remark20)) ? userinfoDic[nameof(UserInfo.Remark20)] : userinfo.Remark20;
                userinfo.Wechat = field.Name == (nameof(UserInfo.Wechat)) && userinfoDic.Keys.Contains(nameof(UserInfo.Wechat)) ? userinfoDic[nameof(UserInfo.Wechat)] : userinfo.Wechat;
                userinfo.Reference = field.Name == (nameof(UserInfo.Reference)) && userinfoDic.Keys.Contains(nameof(UserInfo.Reference)) ? userinfoDic[nameof(UserInfo.Reference)] : userinfo.Reference;
                userinfo.InviteCode = field.Name == (nameof(UserInfo.InviteCode)) && userinfoDic.Keys.Contains(nameof(UserInfo.InviteCode)) ? userinfoDic[nameof(UserInfo.InviteCode)] : userinfo.InviteCode;
                userinfo.ThirdCardNo = field.Name == (nameof(UserInfo.ThirdCardNo)) && userinfoDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)) ? userinfoDic[nameof(UserInfo.ThirdCardNo)] : userinfo.ThirdCardNo;
                userinfo.Business = field.Name == (nameof(UserInfo.Business)) && userinfoDic.Keys.Contains(nameof(UserInfo.Business)) ? userinfoDic[nameof(UserInfo.Business)] : userinfo.Business;

            }
        }

        public static async Task UserinfoMapCRM3(List<Mc.ClientUser.Entity.MallCardFieldsSetting> requiredFieldsList, UserInfo userinfo, Mc.CRM.Service.ContractModel.MemberModel mmc)
        {
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            if (!string.IsNullOrWhiteSpace(mmc.UserInfo))
            {
                JToken jodetail = JToken.Parse(mmc.UserInfo);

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

                string temp = "";

                if (field.Name == (nameof(UserInfo.Gender)) && userinfoDic.Keys.Contains("gender"))
                {
                    temp = userinfoDic["gender"];
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Gender = null;
                    }
                    else
                    {
                        if (temp == "0")
                        {
                            userinfo.Gender = GenderType.Unknown;
                        }
                        else if (temp == "1")
                        {
                            userinfo.Gender = GenderType.Male;
                        }
                        else if (temp == "2")
                        {
                            userinfo.Gender = GenderType.Female;
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Birthday)) && userinfoDic.Keys.Contains("birthday"))
                {
                    temp = userinfoDic["birthday"];
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Birthday = null;
                    }
                    else
                    {
                        DateTime dtBirthday;
                        if (DateTime.TryParse(temp, out dtBirthday))
                        {
                            userinfo.Birthday = dtBirthday;
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Age)) && userinfoDic.Keys.Contains("age"))
                {
                    temp = userinfoDic["age"];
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
                else if (field.Name == (nameof(UserInfo.Education)) && userinfoDic.Keys.Contains("education"))
                {
                    temp = userinfoDic["education"];
                    if (string.IsNullOrWhiteSpace(temp) || temp == "0")
                    {
                        userinfo.Education = null;
                    }
                    else
                    {
                        int inttemp = 0;
                        if (int.TryParse(temp, out inttemp))
                        {
                            userinfo.Education = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Education>(inttemp);
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Marital)) && userinfoDic.Keys.Contains("marital"))
                {
                    temp = userinfoDic["marital"];
                    if (string.IsNullOrWhiteSpace(temp) || temp=="0")
                    {
                        userinfo.Marital = null;
                    }
                    else
                    {
                        int inttemp = 0;
                        if (int.TryParse(temp, out inttemp))
                        {
                            userinfo.Marital = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Marital>(inttemp);
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.HasChildren)) && userinfoDic.Keys.Contains("hasChildren"))
                {
                    temp = userinfoDic["hasChildren"];
                    if (string.IsNullOrWhiteSpace(temp) || temp == "0")
                    {
                        userinfo.HasChildren = null;
                    }
                    else
                    {
                        int inttemp = 0;
                        if (int.TryParse(temp, out inttemp))
                        {
                            userinfo.HasChildren = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.HasChildren>(inttemp);
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ChildrenCount)) && userinfoDic.Keys.Contains("childrenCount"))
                {
                    temp = userinfoDic["childrenCount"];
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
                else if (field.Name == (nameof(UserInfo.Income)) && userinfoDic.Keys.Contains("income"))
                {
                    temp = userinfoDic["income"];
                    if (string.IsNullOrWhiteSpace(temp) || temp == "0")
                    {
                        userinfo.Income = null;
                    }
                    else
                    {
                        int inttemp = 0;
                        if (int.TryParse(temp, out inttemp))
                        {
                            userinfo.Income = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Income>(inttemp);
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Conveyance)) && userinfoDic.Keys.Contains("conveyance"))
                {
                    temp = userinfoDic["conveyance"];
                    if (string.IsNullOrWhiteSpace(temp) || temp == "0")
                    {
                        userinfo.Conveyance = null;
                    }
                    else
                    {
                        int inttemp = 0;
                        if (int.TryParse(temp, out inttemp))
                        {
                            userinfo.Conveyance = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Conveyance>(inttemp);
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.HobbyList)).Replace("List", "") && userinfoDic.Keys.Contains("hobbyList"))
                {
                    temp = userinfoDic["hobbyList"];
                    var hobbyList = new List<Enum.Hobby>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.HobbyList = hobbyList;
                    }
                    else
                    {
                        try
                        {
                            var intHobbyList = JsonConvert.DeserializeObject<List<int>>(temp);
                            userinfo.HobbyList = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.Hobby>(intHobbyList);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.IsPostal)) && userinfoDic.Keys.Contains("isPostal"))
                {
                    temp = userinfoDic["isPostal"];

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.IsPostal = null;
                    }
                    else
                    {
                        if (temp == "1")
                        {
                            userinfo.IsPostal = false;
                        }
                        else if (temp == "2")
                        {
                            userinfo.IsPostal = true;
                        }
                        else
                        {
                            userinfo.IsPostal = null;
                        }

                    }
                }
                else if (field.Name == (nameof(UserInfo.FocusInfoList)).Replace("List", "") && userinfoDic.Keys.Contains("focusInfoList"))
                {
                    temp = userinfoDic["focusInfoList"];
                    var focusInfoList = new List<Enum.FocusInfo>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.FocusInfoList = focusInfoList;
                    }
                    else
                    {
                        try
                        {
                            var intFocusInfoList = JsonConvert.DeserializeObject<List<int>>(temp);
                            userinfo.FocusInfoList = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.FocusInfo>(intFocusInfoList);
                        }
                        catch { }
                    }
                }

                else if (field.Name == (nameof(UserInfo.AcceptInfoTypeList)).Replace("List", "") && userinfoDic.Keys.Contains("acceptInfoTypeList"))
                {
                    temp = userinfoDic["acceptInfoTypeList"];
                    var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                    }
                    else
                    {
                        try
                        {
                            var intAcceptInfoTypeList = JsonConvert.DeserializeObject<List<int>>(temp);
                            userinfo.AcceptInfoTypeList = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.AcceptInfoType>(intAcceptInfoTypeList);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ShoppingInterestList)).Replace("List", "") && userinfoDic.Keys.Contains("shoppingInterestList"))
                {
                    temp = userinfoDic["shoppingInterestList"];
                    var shoppingInterestList = new List<Enum.ShoppingInterest>();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                    else
                    {
                        try
                        {
                            var intShoppingInterestList = JsonConvert.DeserializeObject<List<int>>(temp);
                            userinfo.ShoppingInterestList = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ShoppingInterest>(intShoppingInterestList);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ActiveInterestList)).Replace("List", "") && userinfoDic.Keys.Contains("activeInterestList"))
                {
                    temp = userinfoDic["activeInterestList"];

                    var activeInterestList = new List<Enum.ActiveInterest>();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                    else
                    {
                        try
                        {
                            var intActiveInterestList = JsonConvert.DeserializeObject<List<int>>(temp);
                            userinfo.ActiveInterestList = CRM3MapperBusiness.CRM3Enum2MpMap<Enum.ActiveInterest>(intActiveInterestList);
                        }
                        catch { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ProvincialAreas)) && userinfoDic.Keys.Contains("provinceId"))
                {
                    try
                    {
                        string provinceID = userinfoDic["provinceId"] != null ? userinfoDic["provinceId"].ToString() : "";
                        string cityID = userinfoDic["cityId"] != null ? userinfoDic["cityId"].ToString() : "";
                        string districtsID = userinfoDic["districtsId"] != null ? userinfoDic["districtsId"].ToString() : "";
                        string province = userinfoDic["province"] != null ? userinfoDic["province"].ToString() : "";
                        string city = userinfoDic["city"] != null ? userinfoDic["city"].ToString() : "";
                        string districts = userinfoDic["districts"] != null ? userinfoDic["districts"].ToString() : "";

                        if (!string.IsNullOrEmpty(provinceID))
                        {
                            long pid = 0;
                            if (long.TryParse(provinceID, out pid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == pid);
                                if (region != null)
                                {
                                    province = region.Name;
                                }

                            }
                        }
                        if (!string.IsNullOrEmpty(cityID))
                        {
                            long cid = 0;
                            if (long.TryParse(cityID, out cid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == cid);
                                if (region != null)
                                {
                                    city = region.Name;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(districtsID))
                        {
                            long did = 0;
                            if (long.TryParse(districtsID, out did))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == did);
                                if (region != null)
                                {
                                    districts = region.Name;
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(provinceID))
                        {
                            if (!string.IsNullOrEmpty(province))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == province);
                                if (region != null)
                                {
                                    provinceID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(city))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == city);
                                if (region != null)
                                {
                                    cityID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(districts))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == districts);
                                if (region != null)
                                {
                                    districtsID = region.ID.ToString();
                                }
                            }
                        }

                        if (string.IsNullOrEmpty(provinceID) || string.IsNullOrEmpty(cityID))
                        {
                            userinfo.ProvincialAreas = "";
                        }
                        else
                        {
                            var provinceCityAreaModel = new Model.ProvinceCityAreaModel();
                            provinceCityAreaModel.ProvinceID = provinceID;
                            provinceCityAreaModel.Province = province;
                            provinceCityAreaModel.CityID = cityID;
                            provinceCityAreaModel.City = city;
                            provinceCityAreaModel.DistrictsID = districtsID;
                            provinceCityAreaModel.Districts = districts;
                            userinfo.ProvincialAreas = JsonConvert.SerializeObject(provinceCityAreaModel);//"{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
                        }
                    }
                    catch (Exception)
                    {

                    }
                }

                else if (field.Name == (nameof(UserInfo.Credentials)) && userinfoDic.Keys.Contains("credentialsType"))
                {
                    temp = userinfoDic["credentialsType"];

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.CredentialsType = CredentialsType.Nil;
                        userinfo.IDNum = "";
                    }
                    else
                    {
                        CredentialsType cType = CredentialsType.Nil;
                        if (CredentialsType.TryParse(temp, out cType))
                        {
                            userinfo.CredentialsType = cType;
                            var iDNumStr = "";
                            if (cType == CredentialsType.IDCard && userinfoDic.Keys.Contains("credentials"))
                            {
                                iDNumStr = userinfoDic["credentials"];
                            }

                            userinfo.IDNum = iDNumStr;
                        }
                    }
                }
                else if (field.Name == (nameof(UserInfo.ChildrenBirthday1)) && userinfoDic.Keys.Contains("childBirthday1"))
                {
                    temp = userinfoDic["childBirthday1"].ToString();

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
                else if (field.Name == (nameof(UserInfo.ChildrenBirthday2)) && userinfoDic.Keys.Contains("childBirthday2"))
                {
                    temp = userinfoDic["childBirthday2"];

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
                else if (field.Name == (nameof(UserInfo.ChildrenBirthday3)) && userinfoDic.Keys.Contains("childBirthday3"))
                {
                    temp = userinfoDic["childBirthday3"];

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
                userinfo.Credentials = field.Name == (nameof(UserInfo.Credentials)) && userinfoDic.Keys.Contains("credentials") ? userinfoDic["credentials"] : userinfo.Credentials;
                userinfo.Address = field.Name == (nameof(UserInfo.Address)) && userinfoDic.Keys.Contains("address") ? userinfoDic["address"] : userinfo.Address;
                userinfo.UserName = field.Name == (nameof(UserInfo.UserName)) && userinfoDic.Keys.Contains("userName") ? userinfoDic["userName"] : userinfo.UserName;
                userinfo.Email = field.Name == (nameof(UserInfo.Email)) && userinfoDic.Keys.Contains("email") ? userinfoDic["email"] : userinfo.Email;
                userinfo.CarNO = field.Name == (nameof(UserInfo.CarNO)) && userinfoDic.Keys.Contains("carNo") ? userinfoDic["carNo"] : userinfo.CarNO;
                userinfo.Remark1 = field.Name == (nameof(UserInfo.Remark1)) && userinfoDic.Keys.Contains("remark1") ? userinfoDic["remark1"] : userinfo.Remark1;
                userinfo.Remark2 = field.Name == (nameof(UserInfo.Remark2)) && userinfoDic.Keys.Contains("remark2") ? userinfoDic["remark2"] : userinfo.Remark2;
                userinfo.Remark3 = field.Name == (nameof(UserInfo.Remark3)) && userinfoDic.Keys.Contains("remark3") ? userinfoDic["remark3"] : userinfo.Remark3;
                userinfo.Remark4 = field.Name == (nameof(UserInfo.Remark4)) && userinfoDic.Keys.Contains("remark4") ? userinfoDic["remark4"] : userinfo.Remark4;
                userinfo.Remark5 = field.Name == (nameof(UserInfo.Remark5)) && userinfoDic.Keys.Contains("remark5") ? userinfoDic["remark5"] : userinfo.Remark5;
                userinfo.Remark6 = field.Name == (nameof(UserInfo.Remark6)) && userinfoDic.Keys.Contains("remark6") ? userinfoDic["remark6"] : userinfo.Remark6;
                userinfo.Remark7 = field.Name == (nameof(UserInfo.Remark7)) && userinfoDic.Keys.Contains("remark7") ? userinfoDic["remark7"] : userinfo.Remark7;
                userinfo.Remark8 = field.Name == (nameof(UserInfo.Remark8)) && userinfoDic.Keys.Contains("remark8") ? userinfoDic["remark8"] : userinfo.Remark8;
                userinfo.Remark9 = field.Name == (nameof(UserInfo.Remark9)) && userinfoDic.Keys.Contains("remark9") ? userinfoDic["remark9"] : userinfo.Remark9;
                userinfo.Remark10 = field.Name == (nameof(UserInfo.Remark10)) && userinfoDic.Keys.Contains("remark10") ? userinfoDic["remark10"] : userinfo.Remark10;
                userinfo.Remark11 = field.Name == (nameof(UserInfo.Remark11)) && userinfoDic.Keys.Contains("remark11") ? userinfoDic["remark11"] : userinfo.Remark11;
                userinfo.Remark12 = field.Name == (nameof(UserInfo.Remark12)) && userinfoDic.Keys.Contains("remark12") ? userinfoDic["remark12"] : userinfo.Remark12;
                userinfo.Remark13 = field.Name == (nameof(UserInfo.Remark13)) && userinfoDic.Keys.Contains("remark13") ? userinfoDic["remark13"] : userinfo.Remark13;
                userinfo.Remark14 = field.Name == (nameof(UserInfo.Remark14)) && userinfoDic.Keys.Contains("remark14") ? userinfoDic["remark14"] : userinfo.Remark14;
                userinfo.Remark15 = field.Name == (nameof(UserInfo.Remark15)) && userinfoDic.Keys.Contains("remark15") ? userinfoDic["remark15"] : userinfo.Remark15;
                userinfo.Remark16 = field.Name == (nameof(UserInfo.Remark16)) && userinfoDic.Keys.Contains("remark16") ? userinfoDic["remark16"] : userinfo.Remark16;
                userinfo.Remark17 = field.Name == (nameof(UserInfo.Remark17)) && userinfoDic.Keys.Contains("remark17") ? userinfoDic["remark17"] : userinfo.Remark17;
                userinfo.Remark18 = field.Name == (nameof(UserInfo.Remark18)) && userinfoDic.Keys.Contains("remark18") ? userinfoDic["remark18"] : userinfo.Remark18;
                userinfo.Remark19 = field.Name == (nameof(UserInfo.Remark19)) && userinfoDic.Keys.Contains("remark19") ? userinfoDic["remark19"] : userinfo.Remark19;
                userinfo.Remark20 = field.Name == (nameof(UserInfo.Remark20)) && userinfoDic.Keys.Contains("remark20") ? userinfoDic["remark20"] : userinfo.Remark20;
                userinfo.Wechat = field.Name == (nameof(UserInfo.Wechat)) && userinfoDic.Keys.Contains("wechat") ? userinfoDic["wechat"] : userinfo.Wechat;
                userinfo.Reference = field.Name == (nameof(UserInfo.Reference)) && userinfoDic.Keys.Contains("reference") ? userinfoDic["reference"] : userinfo.Reference;
                userinfo.InviteCode = field.Name == (nameof(UserInfo.InviteCode)) && userinfoDic.Keys.Contains("inviteCode") ? userinfoDic["inviteCode"] : userinfo.InviteCode;
                userinfo.ThirdCardNo = field.Name == (nameof(UserInfo.ThirdCardNo)) && userinfoDic.Keys.Contains("thirdCardNo") ? userinfoDic["thirdCardNo"] : userinfo.ThirdCardNo;
                userinfo.Business = field.Name == (nameof(UserInfo.Business)) && userinfoDic.Keys.Contains("business") ? userinfoDic["business"] : userinfo.Business;

            }
        }

        public static async Task<string> UserinfoMP2CRM3(UserInfo userinfoStr)
        {
            //Dictionary<string, string> userinfoDic = new Dictionary<string, string>();

            Dictionary<string, object> userinfoCRM3Dic = new Dictionary<string, object>();

            if (userinfoStr != null)
            {

                userinfoCRM3Dic.Add("gender", (userinfoStr.Gender.HasValue ? (int)userinfoStr.Gender.Value : 0));
                userinfoCRM3Dic.Add("birthday", userinfoStr.Birthday.HasValue ? userinfoStr.Birthday.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");

                //需要判断age大于0，否则会导致传给crm3的年龄为0时，crm3会自动计算出生年
                if (userinfoStr.Age.HasValue && userinfoStr.Age>0)
                {
                    userinfoCRM3Dic.Add("age", userinfoStr.Age.Value);
                }

                userinfoCRM3Dic.Add("education", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.Education));
                userinfoCRM3Dic.Add("marital", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.Marital));
                userinfoCRM3Dic.Add("hasChildren", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.HasChildren));
                userinfoCRM3Dic.Add("childrenCount", (userinfoStr.ChildrenCount.HasValue ? userinfoStr.ChildrenCount.Value : 0));
                userinfoCRM3Dic.Add("income", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.Income));
                userinfoCRM3Dic.Add("conveyance", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.Conveyance));
                userinfoCRM3Dic.Add("hobbyList", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.HobbyList));
                //CRM3.0 是否接受邮递(0:未配置|1:否|2:是)
                userinfoCRM3Dic.Add("isPostal", (userinfoStr.IsPostal.HasValue ? (userinfoStr.IsPostal.Value == true ? 2 : 1) : 0));
                userinfoCRM3Dic.Add("focusInfoList", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.FocusInfoList));
                userinfoCRM3Dic.Add("acceptInfoTypeList", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.AcceptInfoTypeList));
                userinfoCRM3Dic.Add("shoppingInterestList", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.ShoppingInterestList));
                userinfoCRM3Dic.Add("activeInterestList", CRM3MapperBusiness.MpEnum2CRM3Map(userinfoStr.ActiveInterestList));
                userinfoCRM3Dic.Add("credentialsType", (int)userinfoStr.CredentialsType);
                userinfoCRM3Dic.Add("childBirthday1", userinfoStr.ChildrenBirthday1.HasValue ? userinfoStr.ChildrenBirthday1.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                userinfoCRM3Dic.Add("childBirthday2", userinfoStr.ChildrenBirthday2.HasValue ? userinfoStr.ChildrenBirthday2.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");
                userinfoCRM3Dic.Add("childBirthday3", userinfoStr.ChildrenBirthday3.HasValue ? userinfoStr.ChildrenBirthday3.Value.ToString("yyyy-MM-dd HH:mm:ss") : "");

                userinfoCRM3Dic.Add("userName", userinfoStr.UserName);
                userinfoCRM3Dic.Add("address", userinfoStr.Address);
                userinfoCRM3Dic.Add("email", userinfoStr.Email);
                userinfoCRM3Dic.Add("carNo", userinfoStr.CarNO);
                userinfoCRM3Dic.Add("wechat", userinfoStr.Wechat);
                userinfoCRM3Dic.Add("reference", userinfoStr.Reference);
                userinfoCRM3Dic.Add("inviteCode", userinfoStr.InviteCode);
                userinfoCRM3Dic.Add("thirdCardNo", userinfoStr.ThirdCardNo);
                userinfoCRM3Dic.Add("business", userinfoStr.Business);
                userinfoCRM3Dic.Add("idNum", userinfoStr.IDNum);
                if (!string.IsNullOrEmpty(userinfoStr.IDNum) && userinfoStr.CredentialsType == CredentialsType.Nil)
                {
                    userinfoCRM3Dic.Add("credentials", userinfoStr.IDNum);
                    userinfoCRM3Dic["credentialsType"] = (int)CredentialsType.IDCard;
                }
                else
                {
                    userinfoCRM3Dic.Add("credentials", userinfoStr.Credentials);
                }
                userinfoCRM3Dic.Add("remark1", userinfoStr.Remark1);
                userinfoCRM3Dic.Add("remark2", userinfoStr.Remark2);
                userinfoCRM3Dic.Add("remark3", userinfoStr.Remark3);
                userinfoCRM3Dic.Add("remark4", userinfoStr.Remark4);
                userinfoCRM3Dic.Add("remark5", userinfoStr.Remark5);
                userinfoCRM3Dic.Add("remark6", userinfoStr.Remark6);
                userinfoCRM3Dic.Add("remark7", userinfoStr.Remark7);
                userinfoCRM3Dic.Add("remark8", userinfoStr.Remark8);
                userinfoCRM3Dic.Add("remark9", userinfoStr.Remark9);
                userinfoCRM3Dic.Add("remark10", userinfoStr.Remark10);
                userinfoCRM3Dic.Add("remark11", userinfoStr.Remark11);
                userinfoCRM3Dic.Add("remark12", userinfoStr.Remark12);
                userinfoCRM3Dic.Add("remark13", userinfoStr.Remark13);
                userinfoCRM3Dic.Add("remark14", userinfoStr.Remark14);
                userinfoCRM3Dic.Add("remark15", userinfoStr.Remark15);
                userinfoCRM3Dic.Add("remark16", userinfoStr.Remark16);
                userinfoCRM3Dic.Add("remark17", userinfoStr.Remark17);
                userinfoCRM3Dic.Add("remark18", userinfoStr.Remark18);
                userinfoCRM3Dic.Add("remark19", userinfoStr.Remark19);
                userinfoCRM3Dic.Add("remark20", userinfoStr.Remark20);

                if (!string.IsNullOrEmpty(userinfoStr.ProvincialAreas))
                {
                    try
                    {
                        JObject jodetail = JObject.Parse(userinfoStr.ProvincialAreas);

                        string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                        string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                        string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                        string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                        string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                        string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                        if (!string.IsNullOrEmpty(provinceID))
                        {
                            long pid = 0;
                            if (long.TryParse(provinceID, out pid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == pid);
                                if (region != null)
                                {
                                    province = region.Name;
                                }

                            }
                        }
                        if (!string.IsNullOrEmpty(cityID))
                        {
                            long cid = 0;
                            if (long.TryParse(cityID, out cid))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == cid);
                                if (region != null)
                                {
                                    city = region.Name;
                                }
                            }
                        }
                        if (!string.IsNullOrEmpty(districtsID))
                        {
                            long did = 0;
                            if (long.TryParse(districtsID, out did))
                            {
                                var region = await regionRepo.GetAsync(t => t.ID == did);
                                if (region != null)
                                {
                                    districts = region.Name;
                                }
                            }
                        }
                        if (string.IsNullOrEmpty(provinceID))
                        {
                            if (!string.IsNullOrEmpty(province))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == province);
                                if (region != null)
                                {
                                    provinceID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(city))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == city);
                                if (region != null)
                                {
                                    cityID = region.ID.ToString();
                                }

                            }
                            if (!string.IsNullOrEmpty(districts))
                            {
                                var region = await regionRepo.GetAsync(t => t.Name == districts);
                                if (region != null)
                                {
                                    districtsID = region.ID.ToString();
                                }
                            }
                        }
                        userinfoCRM3Dic.Add("provinceId", !string.IsNullOrEmpty(provinceID) ? provinceID : "0");
                        userinfoCRM3Dic.Add("province", province);
                        userinfoCRM3Dic.Add("cityId", !string.IsNullOrEmpty(cityID) ? cityID : "0");
                        userinfoCRM3Dic.Add("city", city);
                        userinfoCRM3Dic.Add("districtsId", !string.IsNullOrEmpty(districtsID) ? districtsID : "0");
                        userinfoCRM3Dic.Add("districts", districts);
                    }
                    catch { }
                }
            }
            return JsonConvert.SerializeObject(userinfoCRM3Dic);
        }

        public static Mc.CRM.Service.ContractModel.MemberModel mapFromMemberModel(Mc.CRM3OpenApi.Model.CRM3.DTO.MemberWithUserInfoDTO memberWithUserInfoDTO)
        {
            int businessSourceId = 0;
            int.TryParse(memberWithUserInfoDTO.businessSourceId, out businessSourceId);

            return new Mc.CRM.Service.ContractModel.MemberModel()
            {
                UserID = memberWithUserInfoDTO.userId,
                MallID = memberWithUserInfoDTO.projectId,
                GroupID = memberWithUserInfoDTO.groupId,
                //businessPoolId = memberWithUserInfoDTO.businessPoolId,
                Mobile = memberWithUserInfoDTO.mobile,
                NickName = memberWithUserInfoDTO.nickName,
                CardTitle = memberWithUserInfoDTO.cardTitle,
                CardLevel = memberWithUserInfoDTO.cardLevel,
                CardNO = memberWithUserInfoDTO.cardNo,
                MemberCardTypeID = memberWithUserInfoDTO.memberCardConfigId,
                Code = memberWithUserInfoDTO.code,
                UserInfo = memberWithUserInfoDTO.userInfo,
                Bonus = memberWithUserInfoDTO.bonus,
                ApplyTime = memberWithUserInfoDTO.applyTime,
                Status = CRM3MapperBusiness.CRM3Status2CRM2Map(memberWithUserInfoDTO.status),
                BusinessSourceID = businessSourceId,
                BusinessSourceData = memberWithUserInfoDTO.businessSourceData,
                //dataSource = memberWithUserInfoDTO.datasource, 
            };
        }

        /// <summary>
        /// 同步会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public static async Task<MallCardDModel> SyncMallCard(long mallID, MallCard mallcard)
        {
            MallCardDModel mallcarddmodel = new MallCardDModel();
            mallcarddmodel.MallCard = mallcard;
            mallcard.SyncTime = DateTime.Now;

            Dictionary<string, string> getdic = new Dictionary<string, string>();

            string openID = "";
            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == mallcard.UID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
            if (usersnsinfo != null)
            {
                openID = usersnsinfo.OauthID;
            }
            if (!string.IsNullOrEmpty(openID))
            {
                if (!getdic.Keys.Contains("WeiXinOpenID"))
                {
                    getdic.Add("WeiXinOpenID", openID);
                }
            }
            //查询线下会员信息
            var res = MallCardHelper.MallCardOutSideHelper.QueryUser(new MVip.Contract.Param.QueryMemberParam()
            {
                MallID = mallID,
                QueryType = MVip.Code.Enum.QueryType.CardNo,
                Query = mallcard.RefID,
                QueryMode = new MVip.Contract.Param.QueryMode() { CardNo = mallcard.RefID, Mobile = mallcard.Mobile },
                Dic = getdic
            });
            //var res = MallCardHelper.MallCardOutSideHelper.QueryUser(mallID, queryType: MallCardHelper.QueryType.CardNo, query: mallcard.RefID);
            if (res.Code == 1 && res.Data != null)
            {
                var mmc = res.Data;

                mallcard.Address = mmc.Address;
                mallcard.Birthday = mmc.Birthday;
                mallcard.UserName = mmc.UserName;
                mallcard.CardNo = mmc.DisplayCardNo;
                mallcard.UpdateTime = DateTime.Now;
                mallcard.Bonus = mmc.Bonus;
                mallcard.CacheBonus = mmc.Bonus;
                mallcard.ApplyTime = mmc.ApplyTime.HasValue ? mmc.ApplyTime.Value : mallcard.ApplyTime;
                mallcard.SourceMallID = mmc.MpMallID == 0 ? mallcard.MallID : mmc.MpMallID;
                if (mmc.IsEnable == false)
                {
                    mallcard.Status = Status.Freezed;
                }
                else
                {
                    mallcard.Status = Status.Normal;
                }
                //更新userinfo
                var userinfo = await userinfoRepo.GetAsync(t => t.UID == mallcard.UID && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                if (userinfo == null)
                {
                    userinfo = new UserInfo();
                    userinfo.UID = mallcard.UID;
                }

                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID, includeFieldExp: t => new { t.RequiredFieldsList, t.ProfileFieldsList });
                if (mallcardsetting != null)
                {
                    System.Reflection.PropertyInfo[] properties = mmc.GetType().GetProperties(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public);
                    if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                    {
                        await UserinfoMap(mallcardsetting.RequiredFieldsList, userinfo, mmc, properties);
                    }
                    //else
                    //{
                    //    isAllInfo = false;
                    //}
                    if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                    {
                        await UserinfoMap(mallcardsetting.ProfileFieldsList, userinfo, mmc, properties);
                    }
                }
                //userinfo.Address = mmc.Address;
                //userinfo.Birthday = mmc.Birthday;
                //userinfo.IDNum = mmc.IDCard;
                //userinfo.UserName = mmc.UserName;
                //if (!string.IsNullOrEmpty(mmc.Address))
                //{
                //    userinfo.Address = mmc.Address;
                //}
                //if (mmc.Birthday.HasValue)
                //{
                //    userinfo.Birthday = mmc.Birthday;
                //}
                //if (!string.IsNullOrEmpty(mmc.IDCard))
                //{
                //    userinfo.IDNum = mmc.IDCard;
                //}
                //if (!string.IsNullOrEmpty(mmc.UserName))
                //{
                //    userinfo.UserName = mmc.UserName;
                //}

                userinfo.Gender = (GenderType)mmc.Gender;

                if (userinfo.ID != 0)
                {
                    userinfo.UpdateTime = DateTime.Now;
                    await userinfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    await userinfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                }

                //同步会员信息
                await SyncMallCardInfo(mallID, mallcard, mmc.VipGrade);
            }
            else
            {
                mallcarddmodel.DStatus = res.Code;
                mallcarddmodel.Message = res.Message;
                mallcard.Bonus = 0;
            }
            return mallcarddmodel;
        }

        /// <summary>
        /// 同步会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="mallcard"></param>
        /// <returns></returns>
        public static async Task<MallCardDModel> SyncMallCardGroup(long mallID, MallCard mallcard)
        {
            MallCardDModel mallcarddmodel = new MallCardDModel();
            mallcarddmodel.MallCard = mallcard;
            mallcard.SyncTime = DateTime.Now;

            Dictionary<string, string> getdic = new Dictionary<string, string>();

            string openID = "";
            var usersnsinfo = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == mallcard.UID && t.SNSEnum == SNSType.WeiXin && t.Status == Status.Normal);
            if (usersnsinfo != null)
            {
                openID = usersnsinfo.OauthID;
            }
            if (!string.IsNullOrEmpty(openID))
            {
                if (!getdic.Keys.Contains("WeiXinOpenID"))
                {
                    getdic.Add("WeiXinOpenID", openID);
                }
            }

            var res = await Mc.CRM.Service.Client.APIClient.GetInstance.GetMemberAsync(new CRM.Service.ContractModel.GetMemberRequest
            {
                MallID = mallID,
                Mobile = mallcard.Mobile
            });

            //var res = MallCardHelper.MallCardOutSideHelper.QueryUser(mallID, queryType: MallCardHelper.QueryType.CardNo, query: mallcard.RefID);
            if (res.Code == 1 && res.Data != null)
            {
                var mmc = res.Data;

                Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
                if (!string.IsNullOrWhiteSpace(mmc.UserInfo))
                {
                    JToken jodetail = JToken.Parse(mmc.UserInfo);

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

                DateTime? dtBirthday = null;

                if (userinfoDic.ContainsKey("Birthday"))
                {
                    DateTime dtBirthday1;
                    if (DateTime.TryParse(userinfoDic["Birthday"], out dtBirthday1))
                    {
                        dtBirthday = dtBirthday1;
                    }


                }


                mallcard.Address = userinfoDic.ContainsKey("Address") ? userinfoDic["Address"] : "";
                mallcard.Birthday = dtBirthday;
                mallcard.UserName = userinfoDic.ContainsKey("UserName") ? userinfoDic["UserName"] : "";
                mallcard.CardNo = mmc.CardNO;
                mallcard.UpdateTime = DateTime.Now;
                mallcard.Bonus = mmc.Bonus;
                mallcard.CacheBonus = mmc.Bonus;
                mallcard.ApplyTime = mmc.ApplyTime;
                if (mmc.Status == Mc.CRM.Enum.Status.Freezed)
                {
                    mallcard.Status = Status.Freezed;
                }
                else if (mmc.Status == Mc.CRM.Enum.Status.Normal)
                {
                    mallcard.Status = Status.Normal;
                }
                //更新userinfo
                var userinfo = await userinfoRepo.GetAsync(t => t.UID == mallcard.UID, readPreference: ReadPreference.PrimaryPreferred);
                if (userinfo == null)
                {
                    userinfo = new UserInfo();
                    userinfo.UID = mallcard.UID;
                }
                var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
                if (mallcardsetting != null)
                {

                    if (mallcardsetting.RequiredFieldsList != null && mallcardsetting.RequiredFieldsList.Count > 0)
                    {
                        await UserinfoMapCRM2(mallcardsetting.RequiredFieldsList, userinfo, mmc);
                    }
                    if (mallcardsetting.ProfileFieldsList != null && mallcardsetting.ProfileFieldsList.Count > 0)
                    {
                        await UserinfoMapCRM2(mallcardsetting.ProfileFieldsList, userinfo, mmc);
                    }
                }
                if (userinfo.ID != 0)
                {
                    await userinfoRepo.UpdateOneAsync(t => t.UID == userinfo.UID, userinfo, writeConcern: WriteConcern.Acknowledged);
                }
                else
                {
                    await userinfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                }

                //同步会员信息
                await SyncMallCardInfo(mallID, mallcard, mmc.MemberCardTypeID.ToString());
            }
            else
            {
                mallcarddmodel.DStatus = res.Code;
                mallcarddmodel.Message = res.Message;
                mallcard.Bonus = 0;
            }
            return mallcarddmodel;
        }

        /// <summary>
        /// 会员工具-合并会员用户资料匹配
        /// </summary>
        /// <param name="userinfo"></param>
        /// <param name="userInfoStr"></param>
        /// <returns></returns>
        public static async Task MergeMemberUserinfoMap(UserInfo userinfo, string userInfoStr)
        {
            var mallCardFieldsSettingList = await mallCardFieldsSettingRepo.GetListAsync();
            if (mallCardFieldsSettingList == null || mallCardFieldsSettingList.Count == 0)
            {
                return;
            }

            Dictionary<string, JToken> userinfoDic = new Dictionary<string, JToken>();
            if (!string.IsNullOrWhiteSpace(userInfoStr))
            {
                JToken jodetail = JToken.Parse(userInfoStr);

                foreach (JProperty jp in jodetail)
                {
                    var k = jp.Name;
                    var v = jp.Value;
                    if (!userinfoDic.Keys.Contains(k))
                    {
                        userinfoDic.Add(k, v);
                    }
                }
            }
            string temp = string.Empty;
            foreach (var field in mallCardFieldsSettingList)
            {
                temp = string.Empty;
                if (field.Name == nameof(UserInfo.Birthday) && userinfoDic.Keys.Contains(nameof(UserInfo.Birthday)))
                {
                    temp = userinfoDic[nameof(UserInfo.Birthday)].ToString();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Birthday = null;
                    }
                    else
                    {
                        DateTime birthday;
                        if (DateTime.TryParse(temp, out birthday))
                        {
                            userinfo.Birthday = birthday;
                        }
                    }
                }
                else if (field.Name == nameof(UserInfo.Gender) && userinfoDic.Keys.Contains(nameof(UserInfo.Gender)))
                {
                    temp = userinfoDic[nameof(UserInfo.Gender)].ToString();
                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.Gender = null;
                    }
                    else
                    {
                        int gender = 0;
                        if (int.TryParse(temp, out gender))
                        {
                            if (gender == 0)
                            {
                                userinfo.Gender = GenderType.Unknown;
                            }
                            else if (gender == 1)
                            {
                                userinfo.Gender = GenderType.Male;
                            }
                            else if (gender == 2)
                            {
                                userinfo.Gender = GenderType.Female;
                            }
                        }
                    }
                }
                else if (field.Name == nameof(UserInfo.Address) && userinfoDic.Keys.Contains(nameof(UserInfo.Address)))
                {
                    userinfo.Address = userinfoDic[nameof(UserInfo.Address)].ToString();
                }
                else if (field.Name == nameof(UserInfo.UserName) && userinfoDic.Keys.Contains(nameof(UserInfo.UserName)))
                {
                    userinfo.UserName = userinfoDic[nameof(UserInfo.UserName)].ToString();
                }
                else if (field.Name == nameof(UserInfo.CarNO) && userinfoDic.Keys.Contains(nameof(UserInfo.CarNO)))
                {
                    userinfo.CarNO = userinfoDic[nameof(UserInfo.CarNO)].ToString();
                }
                else if (field.Name == nameof(UserInfo.Email) && userinfoDic.Keys.Contains(nameof(UserInfo.Email)))
                {
                    userinfo.Email = userinfoDic[nameof(UserInfo.Email)].ToString();
                }
                else if (field.Name == nameof(UserInfo.IDNum) && userinfoDic.Keys.Contains(nameof(UserInfo.IDNum)))
                {
                    userinfo.IDNum = userinfoDic[nameof(UserInfo.IDNum)].ToString();
                }

                if (field.Name == (nameof(UserInfo.Age)) && FieldDic.Keys.Contains(nameof(UserInfo.Age)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Age)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Age)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Education)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Marital)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.HasChildren)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.ChildrenCount)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Income)]].ToString();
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
                    temp = userinfoDic[FieldDic[nameof(UserInfo.Conveyance)]].ToString();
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


                else if (field.Name == (nameof(UserInfo.HobbyList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.HobbyList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.HobbyList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.HobbyList)]];
                    var hobbyList = new List<Enum.Hobby>();
                    if (jt == null)
                    {
                        userinfo.HobbyList = hobbyList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.Hobby hobby = 0;
                            if (Enum.Hobby.TryParse(j.ToString(), out hobby))
                            {
                                hobbyList.Add(hobby);
                            }
                        }
                        userinfo.HobbyList = hobbyList;
                    }
                }


                else if (field.Name == (nameof(UserInfo.IsPostal)) && FieldDic.Keys.Contains(nameof(UserInfo.IsPostal)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.IsPostal)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.IsPostal)]].ToString();

                    if (string.IsNullOrWhiteSpace(temp))
                    {
                        userinfo.IsPostal = null;
                    }
                    else
                    {
                        bool isp = false;
                        if (temp == "1")
                        {
                            isp = true;
                        }
                        userinfo.IsPostal = isp;
                    }
                }

                else if (field.Name == (nameof(UserInfo.FocusInfoList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.FocusInfoList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.FocusInfoList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.FocusInfoList)]];
                    var focusInfoList = new List<Enum.FocusInfo>();
                    if (jt == null)
                    {
                        userinfo.FocusInfoList = focusInfoList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.FocusInfo focusInfo = 0;
                            if (Enum.FocusInfo.TryParse(j.ToString(), out focusInfo))
                            {
                                focusInfoList.Add(focusInfo);
                            }
                        }
                        userinfo.FocusInfoList = focusInfoList;

                    }
                }
                //userinfo.AcceptInfoTypeList = mallcardcmodel.AcceptInfoTypeList;
                else if (field.Name == (nameof(UserInfo.AcceptInfoTypeList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.AcceptInfoTypeList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.AcceptInfoTypeList)]];
                    var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                    if (jt == null)
                    {
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.AcceptInfoType acceptInfoType = 0;
                            if (Enum.AcceptInfoType.TryParse(j.ToString(), out acceptInfoType))
                            {
                                acceptInfoTypeList.Add(acceptInfoType);
                            }
                        }
                        userinfo.AcceptInfoTypeList = acceptInfoTypeList;

                    }
                }
                //userinfo.ShoppingInterestList = mallcardcmodel.ShoppingInterestList;
                else if (field.Name == (nameof(UserInfo.ShoppingInterestList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ShoppingInterestList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.ShoppingInterestList)]];
                    var shoppingInterestList = new List<Enum.ShoppingInterest>();

                    if (jt == null)
                    {
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.ShoppingInterest shoppingInterest = 0;
                            if (Enum.ShoppingInterest.TryParse(j.ToString(), out shoppingInterest))
                            {
                                shoppingInterestList.Add(shoppingInterest);
                            }
                        }
                        userinfo.ShoppingInterestList = shoppingInterestList;
                    }
                }
                //userinfo.ActiveInterestList = mallcardcmodel.ActiveInterestList;
                else if (field.Name == (nameof(UserInfo.ActiveInterestList)).Replace("List", "") && FieldDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ActiveInterestList)]))
                {
                    var jt = userinfoDic[FieldDic[nameof(UserInfo.ActiveInterestList)]];

                    var activeInterestList = new List<Enum.ActiveInterest>();

                    if (jt == null)
                    {
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                    else
                    {
                        foreach (var j in jt)
                        {
                            Enum.ActiveInterest activeInterest = 0;
                            if (Enum.ActiveInterest.TryParse(j.ToString(), out activeInterest))
                            {
                                activeInterestList.Add(activeInterest);
                            }
                        }
                        userinfo.ActiveInterestList = activeInterestList;
                    }
                }
                else if (field.Name == (nameof(UserInfo.ProvincialAreas)) && FieldDic.Keys.Contains(nameof(UserInfo.ProvincialAreas)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ProvincialAreas)]))
                {
                    temp = userinfoDic[FieldDic[nameof(UserInfo.ProvincialAreas)]].ToString();
                    if (string.IsNullOrEmpty(temp))
                    {
                        userinfo.ProvincialAreas = "";
                    }
                    else
                    {
                        try
                        {
                            JObject jodetail = JObject.Parse(temp);

                            string provinceID = jodetail["ProvinceID"] != null ? jodetail["ProvinceID"].ToString() : "";
                            string cityID = jodetail["CityID"] != null ? jodetail["CityID"].ToString() : "";
                            string districtsID = jodetail["DistrictsID"] != null ? jodetail["DistrictsID"].ToString() : "";
                            string province = jodetail["Province"] != null ? jodetail["Province"].ToString() : "";
                            string city = jodetail["City"] != null ? jodetail["City"].ToString() : "";
                            string districts = jodetail["Districts"] != null ? jodetail["Districts"].ToString() : "";
                            if (!string.IsNullOrEmpty(provinceID))
                            {
                                long pid = 0;
                                if (long.TryParse(provinceID, out pid))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == pid);
                                    if (region != null)
                                    {
                                        province = region.Name;
                                    }

                                }
                            }
                            if (!string.IsNullOrEmpty(cityID))
                            {
                                long cid = 0;
                                if (long.TryParse(cityID, out cid))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == cid);
                                    if (region != null)
                                    {
                                        city = region.Name;
                                    }
                                }
                            }
                            if (!string.IsNullOrEmpty(districtsID))
                            {
                                long did = 0;
                                if (long.TryParse(districtsID, out did))
                                {
                                    var region = await regionRepo.GetAsync(t => t.ID == did);
                                    if (region != null)
                                    {
                                        districts = region.Name;
                                    }
                                }
                            }
                            if (string.IsNullOrEmpty(provinceID))
                            {
                                if (!string.IsNullOrEmpty(province))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == province);
                                    if (region != null)
                                    {
                                        provinceID = region.ID.ToString();
                                    }

                                }
                                if (!string.IsNullOrEmpty(city))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == city);
                                    if (region != null)
                                    {
                                        cityID = region.ID.ToString();
                                    }

                                }
                                if (!string.IsNullOrEmpty(districts))
                                {
                                    var region = await regionRepo.GetAsync(t => t.Name == districts);
                                    if (region != null)
                                    {
                                        districtsID = region.ID.ToString();
                                    }
                                }
                            }

                            if (string.IsNullOrEmpty(provinceID) || string.IsNullOrEmpty(cityID) || string.IsNullOrEmpty(districtsID))
                            {
                                userinfo.ProvincialAreas = "";
                            }
                            else
                            {
                                userinfo.ProvincialAreas = "{" + string.Format("\"ProvinceID\":{0},\"CityID\":{1},\"DistrictsID\":{2},\"Province\":\"{3}\",\"City\":\"{4}\",\"Districts\":\"{5}\"", provinceID, cityID, districtsID, province, city, districts) + "}";
                            }
                        }
                        catch (Exception ex) { }
                    }
                }
                else if (field.Name == (nameof(UserInfo.Credentials)) && FieldDic.Keys.Contains(nameof(UserInfo.CredentialsType)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CredentialsType)]))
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
                userinfo.CarNO = field.Name == (nameof(UserInfo.CarNO)) && FieldDic.Keys.Contains(nameof(UserInfo.CarNO)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.CarNO)]) ? userinfoDic[FieldDic[nameof(UserInfo.CarNO)]].ToString() : userinfo.CarNO;
                userinfo.Remark1 = field.Name == (nameof(UserInfo.Remark1)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark1)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark1)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark1)]].ToString() : userinfo.Remark1;
                userinfo.Remark2 = field.Name == (nameof(UserInfo.Remark2)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark2)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark2)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark2)]].ToString() : userinfo.Remark2;
                userinfo.Remark3 = field.Name == (nameof(UserInfo.Remark3)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark3)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark3)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark3)]].ToString() : userinfo.Remark3;
                userinfo.Remark4 = field.Name == (nameof(UserInfo.Remark4)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark4)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark4)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark4)]].ToString() : userinfo.Remark4;
                userinfo.Remark5 = field.Name == (nameof(UserInfo.Remark5)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark5)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark5)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark5)]].ToString() : userinfo.Remark5;
                userinfo.Remark6 = field.Name == (nameof(UserInfo.Remark6)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark6)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark6)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark6)]].ToString() : userinfo.Remark6;
                userinfo.Remark7 = field.Name == (nameof(UserInfo.Remark7)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark7)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark7)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark7)]].ToString() : userinfo.Remark7;
                userinfo.Remark8 = field.Name == (nameof(UserInfo.Remark8)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark8)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark8)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark8)]].ToString() : userinfo.Remark8;
                userinfo.Remark9 = field.Name == (nameof(UserInfo.Remark9)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark9)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark9)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark9)]].ToString() : userinfo.Remark9;
                userinfo.Remark10 = field.Name == (nameof(UserInfo.Remark10)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark10)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark10)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark10)]].ToString() : userinfo.Remark10;
                userinfo.Remark11 = field.Name == (nameof(UserInfo.Remark11)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark11)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark11)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark11)]].ToString() : userinfo.Remark11;
                userinfo.Remark12 = field.Name == (nameof(UserInfo.Remark12)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark12)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark12)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark12)]].ToString() : userinfo.Remark12;
                userinfo.Remark13 = field.Name == (nameof(UserInfo.Remark13)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark13)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark13)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark13)]].ToString() : userinfo.Remark13;
                userinfo.Remark14 = field.Name == (nameof(UserInfo.Remark14)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark14)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark14)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark14)]].ToString() : userinfo.Remark14;
                userinfo.Remark15 = field.Name == (nameof(UserInfo.Remark15)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark15)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark15)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark15)]].ToString() : userinfo.Remark15;
                userinfo.Remark16 = field.Name == (nameof(UserInfo.Remark16)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark16)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark16)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark16)]].ToString() : userinfo.Remark16;
                userinfo.Remark17 = field.Name == (nameof(UserInfo.Remark17)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark17)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark17)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark17)]].ToString() : userinfo.Remark17;
                userinfo.Remark18 = field.Name == (nameof(UserInfo.Remark18)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark18)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark18)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark18)]].ToString() : userinfo.Remark18;
                userinfo.Remark19 = field.Name == (nameof(UserInfo.Remark19)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark19)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark19)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark19)]].ToString() : userinfo.Remark19;
                userinfo.Remark20 = field.Name == (nameof(UserInfo.Remark20)) && FieldDic.Keys.Contains(nameof(UserInfo.Remark20)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Remark20)]) ? userinfoDic[FieldDic[nameof(UserInfo.Remark20)]].ToString() : userinfo.Remark20;


                userinfo.Wechat = field.Name == (nameof(UserInfo.Wechat)) && FieldDic.Keys.Contains(nameof(UserInfo.Wechat)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Wechat)]) ? userinfoDic[FieldDic[nameof(UserInfo.Wechat)]].ToString() : userinfo.Wechat;
                userinfo.Reference = field.Name == (nameof(UserInfo.Reference)) && FieldDic.Keys.Contains(nameof(UserInfo.Reference)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Reference)]) ? userinfoDic[FieldDic[nameof(UserInfo.Reference)]].ToString() : userinfo.Reference;
                userinfo.InviteCode = field.Name == (nameof(UserInfo.InviteCode)) && FieldDic.Keys.Contains(nameof(UserInfo.InviteCode)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.InviteCode)]) ? userinfoDic[FieldDic[nameof(UserInfo.InviteCode)]].ToString() : userinfo.InviteCode;
                userinfo.ThirdCardNo = field.Name == (nameof(UserInfo.ThirdCardNo)) && FieldDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.ThirdCardNo)]) ? userinfoDic[FieldDic[nameof(UserInfo.ThirdCardNo)]].ToString() : userinfo.ThirdCardNo;
                userinfo.Business = field.Name == (nameof(UserInfo.Business)) && FieldDic.Keys.Contains(nameof(UserInfo.Business)) && userinfoDic.Keys.Contains(FieldDic[nameof(UserInfo.Business)]) ? userinfoDic[FieldDic[nameof(UserInfo.Business)]].ToString() : userinfo.Business;

                //计算出生年份字段
                if (userinfo.Birthday.HasValue)
                {
                    //获取生日中的年份赋值到出生年份字段
                    userinfo.BirthorYear = Convert.ToInt32(userinfo.Birthday.Value.ToString("yyyy"));
                }
                else if (userinfo.Age.HasValue)
                {
                    //根据年龄计算出出生年份
                    var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                    userinfo.BirthorYear = curYear - userinfo.Age;
                }
            }
        }

        /// <summary>
        /// 同步会员信息
        /// </summary>
        /// <param name="mallCard"></param>
        /// <param name="cardCode">卡代码</param>
        /// <returns></returns>
        public static async Task SyncMallCardInfo(long mallID, MallCard mallCard, string cardCode)
        {
            if (mallCard == null)
            {
                return;
            }

            var mall = await mallRepo.GetAsync(g => g.ID == mallCard.MallID && g.Status == Status.Normal, includeFieldExp: t => new { t.ID, t.GroupID });
            if (mall == null)
            {
                return;
            }

            var mallcardMemberConfig = await memberCardConfigRepo.GetAsync(t => t.MallID == mallID && t.Code == cardCode && t.Status == Status.Normal);
            var mallCardCardLevel = (mallcardMemberConfig?.CardLevel ?? Mc.ClientUser.Enum.CardLevel.Level0);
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
                if (mallcardMemberConfig != null)
                {
                    mallCard.CardTypeID = mallcardMemberConfig.ID;
                    mallCard.CardTitle = mallcardMemberConfig.Title;
                }

                long? logicID = null;
                if (mallCard.Status != Status.Normal)
                {
                    logicID = mallCard.ID;
                }

                mallCard.LogicID = logicID;
                await mallCardRepo.UpdateOneAsync(t => t.ID == mallCard.ID, mallCard);
            }
            else
            {
                //同步会员池会员属性
                var listMallID = (await mallCardRepo.GetListAsync(t => userBusinessPool.IDList.Contains(t.MallID) && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Status.Normal, includeFieldExp: t => new { t.MallID })).Select(t => t.MallID);

                var mcclist = await memberCardConfigRepo.GetListAsync(t => listMallID.Contains(t.MallID.Value) && t.CardLevel == mallCardCardLevel && t.Status == Status.Normal);
                foreach (var mid in listMallID)
                {
                    var membercardConfig = mcclist != null ? mcclist.Where(t => t.MallID == mid && t.CardLevel == mallCardCardLevel).FirstOrDefault() : null;
                    if (membercardConfig == null)
                    {
                        //fix20250708:存在一种场景，会员池下不同商场配置会员卡等级时，相同code的CardLevel却配置了不同的cardLevel，这时候
                        membercardConfig = mcclist != null ? mcclist.Where(t => t.MallID == mid && t.Code == cardCode).FirstOrDefault() : null;
                        if (membercardConfig == null)
                        {
                            continue;
                        }
                    }

                    mallCard.CardTypeID = mallcardMemberConfig.ID;
                    mallCard.CardTitle = mallcardMemberConfig.Title;

                    var mallCardItem = await mallCardRepo.GetAsync(t => t.MallID == mid && t.UID == mallCard.UID && t.IsBindUser == true && t.Status == Status.Normal, readPreference: ReadPreference.PrimaryPreferred);
                    if (mallCardItem == null)
                    {
                        continue;
                    }

                    long? logicID = null;
                    if (mallCard.Status != Status.Normal)
                    {
                        logicID = mallCardItem.ID;
                    }

                    mallCardItem.Address = mallCard.Address;
                    mallCardItem.Birthday = mallCard.Birthday;
                    mallCardItem.UserName = mallCard.UserName;
                    mallCardItem.CardTypeID = membercardConfig.ID;
                    mallCardItem.CardTitle = membercardConfig.Title;
                    mallCardItem.CardNo = mallCard.CardNo;
                    mallCardItem.UpdateTime = mallCard.UpdateTime;
                    mallCardItem.ApplyTime = mallCard.ApplyTime;
                    mallCardItem.Status = mallCard.Status;
                    mallCardItem.LogicID = logicID;
                    mallCardItem.SyncTime = mallCard.SyncTime;
                    if (listMallIDBonus?.Count > 0 && listMallIDBonus.Contains(mid))
                    {
                        mallCardItem.Bonus = mallCard.Bonus;
                        mallCardItem.CacheBonus = mallCard.CacheBonus;
                    }

                    await mallCardRepo.UpdateOneAsync(t => t.ID == mallCardItem.ID, mallCardItem);
                }
            }
        }
    }
}
