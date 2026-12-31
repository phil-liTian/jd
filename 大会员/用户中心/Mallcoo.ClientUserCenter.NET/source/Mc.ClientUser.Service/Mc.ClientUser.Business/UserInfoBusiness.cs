using Mc.ClientUser.Business.Model;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.CRMSync;
using Mc.ClientUser.Repository;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.ThirdPartAgent;
using MongoDB.Driver;
using MongoDB.Repository;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business
{
    public static class UserInfoBusiness
    {

        private static UserInfoRepo userInfoRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserInfoRepo>();
            }
        }
        private static MallCardSettingRepo mallCardSettingRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCardSettingRepo>();
            }
        }
        public static void MergeAddMember(AddMember addmember, UserInfo userinfo)
        {
            if (addmember != null && userinfo != null)
            {
                addmember.AcceptInfoTypeList = userinfo.AcceptInfoTypeList;
                addmember.ActiveInterestList = userinfo.ActiveInterestList;
                addmember.Address = userinfo.Address;
                addmember.Age = userinfo.Age;
                addmember.DistrictsID = userinfo.DistrictsID;
                addmember.Districts = userinfo.Districts;
                addmember.Birthday = userinfo.Birthday;
                addmember.Business = userinfo.Business;
                addmember.CarNO = userinfo.CarNO;
                addmember.ChildrenCount = userinfo.ChildrenCount;
                addmember.CityID = userinfo.CityID;
                addmember.City = userinfo.City;
                addmember.Conveyance = userinfo.Conveyance;
                addmember.Education = userinfo.Education;
                addmember.Email = userinfo.Email;
                addmember.FocusInfoList = userinfo.FocusInfoList;
                addmember.Gender = userinfo.Gender;
                addmember.HasChildren = userinfo.HasChildren;
                addmember.HobbyList = userinfo.HobbyList;
                addmember.IDNum = userinfo.IDNum;
                addmember.Income = userinfo.Income;
                addmember.InviteCode = userinfo.InviteCode;
                addmember.IsPostal = userinfo.IsPostal;
                addmember.Marital = userinfo.Marital;
                addmember.ProvinceID = userinfo.ProvinceID;
                addmember.Province = userinfo.Province;
                addmember.ProvincialAreas = userinfo.ProvincialAreas;
                addmember.CredentialsType = userinfo.CredentialsType;
                addmember.Credentials = userinfo.Credentials;
                addmember.ChildrenBirthday1 = userinfo.ChildrenBirthday1;
                addmember.ChildrenBirthday2 = userinfo.ChildrenBirthday2;
                addmember.ChildrenBirthday3 = userinfo.ChildrenBirthday3;
                addmember.Remark1 = userinfo.Remark1;
                addmember.Remark2 = userinfo.Remark2;
                addmember.Remark3 = userinfo.Remark3;
                addmember.Remark4 = userinfo.Remark4;
                addmember.Remark5 = userinfo.Remark5;
                addmember.Remark6 = userinfo.Remark6;
                addmember.Remark7 = userinfo.Remark7;
                addmember.Remark8 = userinfo.Remark8;
                addmember.Remark9 = userinfo.Remark9;
                addmember.Remark10 = userinfo.Remark10;
                addmember.Remark11 = userinfo.Remark11;
                addmember.Remark12 = userinfo.Remark12;
                addmember.Remark13 = userinfo.Remark13;
                addmember.Remark14 = userinfo.Remark14;
                addmember.Remark15 = userinfo.Remark15;
                addmember.Remark16 = userinfo.Remark16;
                addmember.Remark17 = userinfo.Remark17;
                addmember.Remark18 = userinfo.Remark18;
                addmember.Remark19 = userinfo.Remark19;
                addmember.Remark20 = userinfo.Remark20;
                addmember.ShoppingInterestList = userinfo.ShoppingInterestList;
                addmember.ThirdCardNo = userinfo.ThirdCardNo;
                addmember.UserName = userinfo.UserName;
                addmember.Wechat = userinfo.Wechat;
                addmember.Reference = userinfo.Reference;
            }
        }
        public static async Task MergeUserInfo(long mallID, UserInfo userinfo, string userinfoStr)
        {
            //var mallcardsetting = await mallCardSettingRepo.GetAsync(t => t.MallID == mallID);
            if (userinfo == null)
            {
                userinfo = new UserInfo();
            }
            Dictionary<string, string> userinfoDic = new Dictionary<string, string>();
            //List<string> userinfolist = new List<string>();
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
            //if (userinfolist != null && userinfolist.Count > 0)
            //{
            //    foreach (var uinfo in userinfolist)
            //    {
            //        string k = "";
            //        string v = "";
            //        var kv = uinfo.Split(':');
            //        if (kv != null && kv.Length == 2)
            //        {

            //            k = kv[0].Substring(1, kv[0].Length - 2);
            //            v = kv[1].Substring(1, kv[1].Length - 2);
            //            if (!userinfoDic.Keys.Contains(k))
            //            {
            //                userinfoDic.Add(k, v);
            //            }
            //        }
            //    }
            //}

            string temp = "";

            userinfo.UserName = userinfoDic.Keys.Contains(nameof(UserInfo.UserName)) ? userinfoDic[nameof(UserInfo.UserName)] : userinfo.UserName;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Age)))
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
                        //根据年龄计算出出生年份
                        var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                        userinfo.BirthorYear = curYear - age;
                    }
                }
            }

            // userinfo.Gender = mallcardcmodel.Gender;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Gender)))
            {
                temp = userinfoDic[nameof(UserInfo.Gender)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Gender = null;
                }
                else
                {
                    Mall.Enum.GenderType gender = 0;
                    if (Mall.Enum.GenderType.TryParse(temp, out gender))
                    {
                        userinfo.Gender = gender;
                    }
                }
            }
            //userinfoDic.Keys.Contains(nameof(UserInfo.Age)) ? userinfoDic[nameof(UserInfo.Age)] : userinfo.Age;
            //userinfo.Birthday = mallcardcmodel.Birthday;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Birthday)))
            {
                temp = userinfoDic[nameof(UserInfo.Birthday)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Birthday = null;
                }
                else
                {
                    DateTime birthdayUtc;
                    if (DateTime.TryParse(temp, out birthdayUtc))
                    {
                        string birthdayUtcStr = birthdayUtc.ToString("yyyy-MM-dd HH:mm:ss.fffZ");
                        DateTime birthday;
                        if (DateTime.TryParse(birthdayUtcStr, out birthday))
                        {
                            userinfo.Birthday = birthday;
                            //生日填写过的以生日为准计算年龄
                            var nowNum = 0;
                            var birNum = 0;
                            if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                                int.TryParse(birthday.ToString("yyyyMMdd"), out birNum))
                            {
                                userinfo.Age = (nowNum - birNum) / 10000;
                            }

                            //获取生日中的年份赋值到出生年份字段
                            userinfo.BirthorYear = Convert.ToInt32(birthday.ToString("yyyy"));
                        }
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday1)))
            {
                temp = userinfoDic[nameof(UserInfo.ChildrenBirthday1)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday1 = null;
                }
                else
                {
                    DateTime birthdayUtc;
                    if (DateTime.TryParse(temp, out birthdayUtc))
                    {
                        string birthdayUtcStr = birthdayUtc.ToString("yyyy-MM-dd HH:mm:ss.fffZ");
                        DateTime birthday;
                        if (DateTime.TryParse(birthdayUtcStr, out birthday))
                        {
                            userinfo.ChildrenBirthday1 = birthday;
                        }
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday2)))
            {
                temp = userinfoDic[nameof(UserInfo.ChildrenBirthday2)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday2 = null;
                }
                else
                {
                    DateTime birthdayUtc;
                    if (DateTime.TryParse(temp, out birthdayUtc))
                    {
                        string birthdayUtcStr = birthdayUtc.ToString("yyyy-MM-dd HH:mm:ss.fffZ");
                        DateTime birthday;
                        if (DateTime.TryParse(birthdayUtcStr, out birthday))
                        {
                            userinfo.ChildrenBirthday2 = birthday;
                        }
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenBirthday3)))
            {
                temp = userinfoDic[nameof(UserInfo.ChildrenBirthday3)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ChildrenBirthday3 = null;
                }
                else
                {
                    DateTime birthday;
                    if (DateTime.TryParse(temp, out birthday))
                    {
                        userinfo.ChildrenBirthday3 = birthday;
                    }
                }
            }
            if (userinfoDic.Keys.Contains(nameof(UserInfo.CredentialsType)))
            {
                temp = userinfoDic[nameof(UserInfo.CredentialsType)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.CredentialsType = Mc.Mall.Enum.CredentialsType.Nil;
                }
                else
                {
                    Mc.Mall.Enum.CredentialsType credentialsType = Mc.Mall.Enum.CredentialsType.Nil;
                    if (Mc.Mall.Enum.CredentialsType.TryParse(temp, out credentialsType))
                    {
                        userinfo.CredentialsType = credentialsType;
                    }
                }
            }

            userinfo.Credentials = userinfoDic.Keys.Contains(nameof(UserInfo.Credentials)) ? userinfoDic[nameof(UserInfo.Credentials)] : userinfo.Credentials;
            userinfo.IDNum = userinfoDic.Keys.Contains(nameof(UserInfo.IDNum)) ? userinfoDic[nameof(UserInfo.IDNum)] : userinfo.IDNum;
            userinfo.Email = userinfoDic.Keys.Contains(nameof(UserInfo.Email)) ? userinfoDic[nameof(UserInfo.Email)] : userinfo.Email;
            //userinfo.Education = mallcardcmodel.Education;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Education)))
            {
                temp = userinfoDic[nameof(UserInfo.Education)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Education = null;
                }
                else
                {
                    Enum.Education education = Enum.Education.Secret;
                    if (Enum.Education.TryParse(temp, out education))
                    {
                        userinfo.Education = education;
                    }
                }
            }
            //userinfo.Marital = mallcardcmodel.Marital;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Marital)))
            {
                temp = userinfoDic[nameof(UserInfo.Marital)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.Marital = null;
                }
                else
                {
                    Enum.Marital marital = Enum.Marital.Secret;
                    if (Enum.Marital.TryParse(temp, out marital))
                    {
                        userinfo.Marital = marital;
                    }
                }
            }
            //userinfo.HasChildren = mallcardcmodel.HasChildren;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.HasChildren)))
            {
                temp = userinfoDic[nameof(UserInfo.HasChildren)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.HasChildren = null;
                }
                else
                {
                    Enum.HasChildren hasChildren = Enum.HasChildren.Secret;
                    if (Enum.HasChildren.TryParse(temp, out hasChildren))
                    {
                        userinfo.HasChildren = hasChildren;
                    }
                }
            }
            //userinfo.ChildrenCount = userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenCount)) ? userinfoDic[nameof(UserInfo.ChildrenCount)] : userinfo.ChildrenCount;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ChildrenCount)))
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
            //userinfo.ProvinceID = userinfoDic.Keys.Contains(nameof(UserInfo.ProvinceID)) ? userinfoDic[nameof(UserInfo.ProvinceID)] : userinfo.ProvinceID;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ProvinceID)))
            {
                temp = userinfoDic[nameof(UserInfo.ProvinceID)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.ProvinceID = 0;
                }
                else
                {
                    int provinceID = 0;
                    if (int.TryParse(temp, out provinceID))
                    {
                        userinfo.ProvinceID = provinceID;
                    }
                }
            }
            userinfo.Province = userinfoDic.Keys.Contains(nameof(UserInfo.Province)) ? userinfoDic[nameof(UserInfo.Province)] : userinfo.Province;
            // userinfo.CityID = userinfoDic.Keys.Contains(nameof(UserInfo.CityID)) ? userinfoDic[nameof(UserInfo.CityID)] : userinfo.CityID;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.CityID)))
            {
                temp = userinfoDic[nameof(UserInfo.CityID)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.CityID = 0;
                }
                else
                {
                    int cityID = 0;
                    if (int.TryParse(temp, out cityID))
                    {
                        userinfo.CityID = cityID;
                    }
                }
            }
            userinfo.City = userinfoDic.Keys.Contains(nameof(UserInfo.City)) ? userinfoDic[nameof(UserInfo.City)] : userinfo.City;
            // userinfo.DistrictsID = userinfoDic.Keys.Contains(nameof(UserInfo.DistrictsID)) ? userinfoDic[nameof(UserInfo.DistrictsID)] : userinfo.DistrictsID;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.DistrictsID)))
            {
                temp = userinfoDic[nameof(UserInfo.DistrictsID)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.DistrictsID = 0;
                }
                else
                {
                    int districtsID = 0;
                    if (int.TryParse(temp, out districtsID))
                    {
                        userinfo.DistrictsID = districtsID;
                    }
                }
            }
            userinfo.Districts = userinfoDic.Keys.Contains(nameof(UserInfo.Districts)) ? userinfoDic[nameof(UserInfo.Districts)] : userinfo.Districts;
            try
            {
                var provincialAreas = userinfoDic.Keys.Contains(nameof(UserInfo.ProvincialAreas)) ? userinfoDic[nameof(UserInfo.ProvincialAreas)] : userinfo.ProvincialAreas;
                userinfo.ProvincialAreas = provincialAreas;
            }
            catch { }

            userinfo.Address = userinfoDic.Keys.Contains(nameof(UserInfo.Address)) ? userinfoDic[nameof(UserInfo.Address)] : userinfo.Address;
            userinfo.Business = userinfoDic.Keys.Contains(nameof(UserInfo.Business)) ? userinfoDic[nameof(UserInfo.Business)] : userinfo.Business;
            //userinfo.Income = userinfoDic.Keys.Contains(nameof(UserInfo.Income)) ? userinfoDic[nameof(UserInfo.Income)] : userinfo.Income;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.Income)))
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
            //userinfo.Conveyance = mallcardcmodel.Conveyance;

            if (userinfoDic.Keys.Contains(nameof(UserInfo.Conveyance)))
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
            userinfo.Wechat = userinfoDic.Keys.Contains(nameof(UserInfo.Wechat)) ? userinfoDic[nameof(UserInfo.Wechat)] : userinfo.Wechat;
            userinfo.Reference = userinfoDic.Keys.Contains(nameof(UserInfo.Reference)) ? userinfoDic[nameof(UserInfo.Reference)] : userinfo.Reference;
            userinfo.InviteCode = userinfoDic.Keys.Contains(nameof(UserInfo.InviteCode)) ? userinfoDic[nameof(UserInfo.InviteCode)] : userinfo.InviteCode;
            //userinfo.HobbyList = mallcardcmodel.HobbyList;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.HobbyList)))
            {
                var hobbyList = new List<Enum.Hobby>();
                temp = userinfoDic[nameof(UserInfo.HobbyList)];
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

            userinfo.ThirdCardNo = userinfoDic.Keys.Contains(nameof(UserInfo.ThirdCardNo)) ? userinfoDic[nameof(UserInfo.ThirdCardNo)] : userinfo.ThirdCardNo;
            // userinfo.IsPostal = mallcardcmodel.IsPostal;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.IsPostal)))
            {
                temp = userinfoDic[nameof(UserInfo.IsPostal)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.IsPostal = null;
                }
                else
                {
                    if (temp == "1")
                    {
                        userinfo.IsPostal = true;
                    }
                    else if (temp == "0")
                    {
                        userinfo.IsPostal = false;
                    }
                }
            }
            //userinfo.FocusInfoList = mallcardcmodel.FocusInfoList;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.FocusInfoList)))
            {
                var focusInfoList = new List<Enum.FocusInfo>();
                temp = userinfoDic[nameof(UserInfo.FocusInfoList)];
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
            if (userinfoDic.Keys.Contains(nameof(UserInfo.AcceptInfoTypeList)))
            {
                var acceptInfoTypeList = new List<Enum.AcceptInfoType>();
                temp = userinfoDic[nameof(UserInfo.AcceptInfoTypeList)];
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
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ShoppingInterestList)))
            {
                var shoppingInterestList = new List<Enum.ShoppingInterest>();
                temp = userinfoDic[nameof(UserInfo.ShoppingInterestList)];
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
            if (userinfoDic.Keys.Contains(nameof(UserInfo.MemberTagIDList)))
            {
                var memberTagIDList = new List<long>();
                temp = userinfoDic[nameof(UserInfo.MemberTagIDList)];
                if (string.IsNullOrWhiteSpace(temp))
                {
                    userinfo.MemberTagIDList = memberTagIDList;
                }
                else
                {
                    var arr = temp.Split(',').ToList();
                    if (arr != null && arr.Count > 0)
                    {
                        foreach (var a in arr)
                        {
                            long tag = 0;
                            if (long.TryParse(a, out tag))
                            {
                                memberTagIDList.Add(tag);
                            }
                        }
                        userinfo.MemberTagIDList = memberTagIDList;
                    }
                }
            }


            //userinfo.ActiveInterestList = mallcardcmodel.ActiveInterestList;
            if (userinfoDic.Keys.Contains(nameof(UserInfo.ActiveInterestList)))
            {
                var activeInterestList = new List<Enum.ActiveInterest>();
                temp = userinfoDic[nameof(UserInfo.ActiveInterestList)];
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
            userinfo.CarNO = userinfoDic.Keys.Contains("CarNO") ? userinfoDic["CarNO"] : userinfo.CarNO;

            userinfo.Remark1 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark1)) ? userinfoDic[nameof(UserInfo.Remark1)] : userinfo.Remark1;
            userinfo.Remark2 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark2)) ? userinfoDic[nameof(UserInfo.Remark2)] : userinfo.Remark2;
            userinfo.Remark3 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark3)) ? userinfoDic[nameof(UserInfo.Remark3)] : userinfo.Remark3;
            userinfo.Remark4 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark4)) ? userinfoDic[nameof(UserInfo.Remark4)] : userinfo.Remark4;
            userinfo.Remark5 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark5)) ? userinfoDic[nameof(UserInfo.Remark5)] : userinfo.Remark5;
            userinfo.Remark6 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark6)) ? userinfoDic[nameof(UserInfo.Remark6)] : userinfo.Remark6;
            userinfo.Remark7 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark7)) ? userinfoDic[nameof(UserInfo.Remark7)] : userinfo.Remark7;
            userinfo.Remark8 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark8)) ? userinfoDic[nameof(UserInfo.Remark8)] : userinfo.Remark8;
            userinfo.Remark9 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark9)) ? userinfoDic[nameof(UserInfo.Remark9)] : userinfo.Remark9;
            userinfo.Remark10 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark10)) ? userinfoDic[nameof(UserInfo.Remark10)] : userinfo.Remark10;
            userinfo.Remark11 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark11)) ? userinfoDic[nameof(UserInfo.Remark11)] : userinfo.Remark11;
            userinfo.Remark12 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark12)) ? userinfoDic[nameof(UserInfo.Remark12)] : userinfo.Remark12;
            userinfo.Remark13 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark13)) ? userinfoDic[nameof(UserInfo.Remark13)] : userinfo.Remark13;
            userinfo.Remark14 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark14)) ? userinfoDic[nameof(UserInfo.Remark14)] : userinfo.Remark14;
            userinfo.Remark15 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark15)) ? userinfoDic[nameof(UserInfo.Remark15)] : userinfo.Remark15;
            userinfo.Remark16 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark16)) ? userinfoDic[nameof(UserInfo.Remark16)] : userinfo.Remark16;
            userinfo.Remark17 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark17)) ? userinfoDic[nameof(UserInfo.Remark17)] : userinfo.Remark17;
            userinfo.Remark18 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark18)) ? userinfoDic[nameof(UserInfo.Remark18)] : userinfo.Remark18;
            userinfo.Remark19 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark19)) ? userinfoDic[nameof(UserInfo.Remark19)] : userinfo.Remark19;
            userinfo.Remark20 = userinfoDic.Keys.Contains(nameof(UserInfo.Remark20)) ? userinfoDic[nameof(UserInfo.Remark20)] : userinfo.Remark20;
        }

        public static void MergeUserInfo(UserInfo userinfo, UserCModel usercmodel)
        {
            if (userinfo == null)
            {
                userinfo = new UserInfo();
            }
            userinfo.UserName = usercmodel.UserName;
            userinfo.Gender = usercmodel.Gender;
            userinfo.Age = usercmodel.Age;
            userinfo.Birthday = usercmodel.Birthday;
            userinfo.IDNum = usercmodel.IDNum;
            userinfo.Email = usercmodel.Email;
            userinfo.Education = usercmodel.Education;
            userinfo.Marital = usercmodel.Marital;
            userinfo.HasChildren = usercmodel.HasChildren;
            userinfo.ChildrenCount = usercmodel.ChildrenCount;
            userinfo.ProvinceID = usercmodel.ProvinceID;
            userinfo.Province = usercmodel.Province;
            userinfo.CityID = usercmodel.CityID;
            userinfo.City = usercmodel.City;
            userinfo.DistrictsID = usercmodel.DistrictsID;
            userinfo.Districts = usercmodel.Districts;
            userinfo.Address = usercmodel.Address;
            userinfo.Business = usercmodel.Business;
            userinfo.Income = usercmodel.Income;
            userinfo.Conveyance = usercmodel.Conveyance;
            userinfo.Wechat = usercmodel.Wechat;
            userinfo.Reference = usercmodel.Reference;
            userinfo.InviteCode = usercmodel.InviteCode;
            userinfo.HobbyList = usercmodel.HobbyList;
            userinfo.ThirdCardNo = usercmodel.ThirdCardNo;
            userinfo.IsPostal = usercmodel.IsPostal;
            userinfo.FocusInfoList = usercmodel.FocusInfoList;
            userinfo.AcceptInfoTypeList = usercmodel.AcceptInfoTypeList;
            userinfo.ShoppingInterestList = usercmodel.ShoppingInterestList;
            userinfo.ActiveInterestList = usercmodel.ActiveInterestList;
            userinfo.CarNO = usercmodel.CarNO;
            userinfo.CredentialsType = usercmodel.CredentialsType;
            userinfo.Credentials = usercmodel.Credentials;
            userinfo.ChildrenBirthday1 = usercmodel.ChildrenBirthday1;
            userinfo.ChildrenBirthday2 = usercmodel.ChildrenBirthday2;
            userinfo.ChildrenBirthday3 = usercmodel.ChildrenBirthday3;
            userinfo.Remark1 = usercmodel.Remark1;
            userinfo.Remark2 = usercmodel.Remark2;
            userinfo.Remark3 = usercmodel.Remark3;
            userinfo.Remark4 = usercmodel.Remark4;
            userinfo.Remark5 = usercmodel.Remark5;
            userinfo.Remark6 = usercmodel.Remark6;
            userinfo.Remark7 = usercmodel.Remark7;
            userinfo.Remark8 = usercmodel.Remark8;
            userinfo.Remark9 = usercmodel.Remark9;
            userinfo.Remark10 = usercmodel.Remark10;
            userinfo.Remark11 = usercmodel.Remark11;
            userinfo.Remark12 = usercmodel.Remark12;
            userinfo.Remark13 = usercmodel.Remark13;
            userinfo.Remark14 = usercmodel.Remark14;
            userinfo.Remark15 = usercmodel.Remark15;
            userinfo.Remark16 = usercmodel.Remark16;
            userinfo.Remark17 = usercmodel.Remark17;
            userinfo.Remark18 = usercmodel.Remark18;
            userinfo.Remark19 = usercmodel.Remark19;
            userinfo.Remark20 = usercmodel.Remark20;

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="userinfoStr"></param>
        /// <param name="isBonus"></param>
        /// <param name="isUpdataUserInfo"></param>
        /// <param name="isOpenCard">是否来自开卡动作(注册用户也包含其中)暂用于开卡字段验证</param>
        /// <param name="isSendMQPerfectUserInfo">是否发送完善会员资料事件(默认发送)</param>
        /// <returns></returns>
        public static async Task<UserInfoDModel> UpdateUserInfo(long projectType, long mallid, long uid, string userinfoStr, bool isBonus = true, bool isUpdataUserInfo = true, bool isOpenCard = false, bool isSendMQPerfectUserInfo = true, long updatorID = 0, string updator = "",int modifySource=0)
        {
            UserInfoDModel userinfodmodel = new Model.UserInfoDModel();
            //更新会员信息
            var userinfo = await userInfoRepo.GetAsync(t => t.UID == uid);
            if (userinfo == null)
            {
                userinfo = new UserInfo();
                userinfo.MallID = mallid;
                userinfo.ProjectType = projectType;
                userinfo.UID = uid;
            }
            await UserInfoBusiness.MergeUserInfo(mallid, userinfo, userinfoStr);
            if (isUpdataUserInfo)
            {
                var userContext = await ThirdPartContext.GetUserHelper(mallid);
                //更新userinfo
                var updm = await userContext.UpdateUserInfo(userinfo, uid, mallid, userinfoStr, updatorID, updator,modifySource);
                if (updm.DStatus != 1)
                {
                    userinfodmodel.DStatus = updm.DStatus;
                    userinfodmodel.Message = updm.Message;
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
                    userinfo.MallID = mallid;
                    userinfo.ProjectType = projectType;
                    await userInfoRepo.InsertAsync(userinfo, writeConcern: WriteConcern.Acknowledged);
                }
            }
            //触发完善送积分(2021-7-5 修改资料成功后再触发完善送积分)
            if (isBonus && userinfodmodel.DStatus == 1)
            {
                await UserBusniess.PerfectUserInfoBonus(mallid, userinfo, isOpenCard: isOpenCard, isSendMQPerfectUserInfo: isSendMQPerfectUserInfo);
            }

            userinfodmodel.UserInfo = userinfo;
            return userinfodmodel;
        }
    }
}
