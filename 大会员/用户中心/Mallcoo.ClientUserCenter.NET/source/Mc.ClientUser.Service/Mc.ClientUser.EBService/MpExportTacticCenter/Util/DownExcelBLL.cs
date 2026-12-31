using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.Util
{
    /// <summary>
    /// excel文件下载
    /// </summary>
    public class DownExcelBLL
    {
        static string userMPUrl = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_UserMP"];
        static string siteDomain_Current_ExportPhoto = System.Configuration.ConfigurationManager.AppSettings["SiteDomain_Current_ExportPhoto"];
        /// <summary>
        /// 导出用户信息
        /// </summary>
        /// <param name="userList"></param>
        /// <param name="userSNSInfoList"></param>
        /// <param name="mallList"></param>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public static DataTable GetUserExcelDataTable(IEnumerable<Mall.Entity.User> userList, IEnumerable<UserSNSInfo> userSNSInfoList, List<Mc.Mall.Entity.Mall> mallList, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            bool isSNickName = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldList?.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(1))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(2))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(3))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(4))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(5))
                {
                    isSCarNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(6))
                {
                    isSEmail = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(7))
                {
                    isSNickName = true;
                }
            }
            #endregion

            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(long));
            dt.Columns.Add("用户昵称", typeof(string));
            dt.Columns.Add("OpenID", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("注册日期", typeof(string));
            dt.Columns.Add("注册商场", typeof(string));
            dt.Columns.Add("最后修改", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("来源业务", typeof(string));
            dt.Columns.Add("业务自定义参数", typeof(string));

            if (userList != null)
            {
                foreach (var user in userList)
                {
                    DataRow dr = dt.NewRow();
                    dr["用户ID"] = user.ID;
                    var nickName = user.NickName;
                    if (isSNickName)
                    {
                        nickName = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(user.NickName, 1, 0, isReplace: true);
                    }
                    dr["用户昵称"] = nickName;
                    if (userSNSInfoList != null && userSNSInfoList.Count() > 0)
                    {
                        dr["OpenID"] = userSNSInfoList.Where(x => x.UserID == user.ID).Select(x => x.OauthID).FirstOrDefault();
                    }
                    var mobile = user.Mobile;
                    if (isSMobile)
                    {
                        mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(user.Mobile, 3, 4, isReplace: true);
                    }
                    dr["手机号"] = mobile;
                    dr["注册日期"] = user.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    var sourceMallName = "";
                    if (mallList?.Count > 0)
                    {
                        sourceMallName = mallList.FirstOrDefault(t => t.ID == user.MallID)?.Name;
                    }
                    dr["注册商场"] = sourceMallName;
                    dr["最后修改"] = user.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    dr["状态"] = user.Status.Description();
                    dr["来源业务"] = user.BusinessSourceID > 0 ? user.BusinessSourceID.ToString() : "";
                    dr["业务自定义参数"] = user.BusinessSourceData;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 导出商场会员信息
        /// </summary>
        /// <param name="mallMemberList"></param>
        /// <param name="mallCardSetting"></param>
        /// <param name="memcardconfiglist"></param>
        /// <param name="userinfolist"></param>
        /// <param name="membertaglist"></param>
        /// <param name="mallList"></param>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public static DataTable GetMallMemberExcelDataTable(IEnumerable<MallCard> mallMemberList, MallCardSetting mallCardSetting, IEnumerable<MemberCardConfig> memcardconfiglist, List<UserInfo> userinfolist, List<MemberTag> membertaglist, List<Mall.Entity.Mall> mallList, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldList?.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(1))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(2))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(3))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(4))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(5))
                {
                    isSCarNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(6))
                {
                    isSEmail = true;
                }
            }
            #endregion

            DataTable dt = new DataTable();
            dt.Columns.Add("用户id", typeof(long));
            dt.Columns.Add("卡号", typeof(string));
            dt.Columns.Add("外部编号", typeof(string));
            dt.Columns.Add("手机", typeof(string));
            dt.Columns.Add("会员等级", typeof(string));
            dt.Columns.Add("开卡时间", typeof(string));
            dt.Columns.Add("绑定时间", typeof(string));
            dt.Columns.Add("激活时间", typeof(string));
            dt.Columns.Add("当前积分", typeof(double));
            dt.Columns.Add("开卡商场", typeof(string));
            dt.Columns.Add("开卡来源", typeof(string));
            dt.Columns.Add("标签", typeof(string));
            List<MallCardFieldsSetting> mallcardfieldssettinglist = new List<MallCardFieldsSetting>();
            if (mallCardSetting.RequiredFieldsList != null && mallCardSetting.RequiredFieldsList.Count > 0)
            {
                mallcardfieldssettinglist.AddRange(mallCardSetting.RequiredFieldsList);
            }
            if (mallCardSetting.ProfileFieldsList != null && mallCardSetting.ProfileFieldsList.Count > 0)
            {
                mallcardfieldssettinglist.AddRange(mallCardSetting.ProfileFieldsList);
            }

            if (mallcardfieldssettinglist.Count > 0)
            {
                foreach (var item in mallcardfieldssettinglist)
                {
                    if (item.Type != MallCardFieldsType.Password)
                    {
                        if (item.Type == MallCardFieldsType.Credentials)
                        {
                            if (dt.Columns.Contains("证件类型"))
                            {
                                dt.Columns.Add("证件类型(" + item.Name + ")", typeof(string));
                            }
                            else
                            {
                                dt.Columns.Add("证件类型", typeof(string));
                            }

                            if (dt.Columns.Contains("证件号码"))
                            {
                                dt.Columns.Add("证件号码(" + item.Name + ")", typeof(string));
                            }
                            else
                            {
                                dt.Columns.Add("证件号码", typeof(string));
                            }
                        }
                        else
                        {
                            if (dt.Columns.Contains(item.Desc))
                            {
                                dt.Columns.Add(item.Desc+"("+item.Name+")", typeof(string));
                            }
                            else
                            {
                                dt.Columns.Add(item.Desc, typeof(string));
                            }
                        }
                    }
                }
            }
            dt.Columns.Add("是否绑定", typeof(string));
            dt.Columns.Add("最后修改", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("来源业务", typeof(string));
            dt.Columns.Add("业务自定义参数", typeof(string));
            try
            {
                if (mallMemberList != null && mallMemberList.Count() > 0)
                {
                    foreach (var member in mallMemberList)
                    {
                        DataRow dr = dt.NewRow();
                        dr["用户id"] = member.UID;
                        dr["卡号"] = member.CardNo;
                        dr["外部编号"] = member.RefID;
                        var mobile = member.Mobile;
                        if (isSMobile)
                        {
                            mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(member.Mobile, 3, 4, isReplace: true);
                        }
                        dr["手机"] = mobile;
                        var mc = memcardconfiglist.Where(x => x.ID == member.CardTypeID).FirstOrDefault();
                        dr["会员等级"] = mc == null ? "" : mc.Title;
                        dr["开卡时间"] = member.ApplyTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["绑定时间"] = member.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["激活时间"] = member.BISyncTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["当前积分"] = member.Bonus;

                        var sourceMallName = "";
                        if (mallList?.Count > 0)
                        {
                            sourceMallName = mallList.FirstOrDefault(t => t.ID == member.SourceMallID)?.Name;
                        }
                        dr["开卡商场"] = sourceMallName;

                        var openSourceName = DataDict.OpenMamberCardSourceDict.FirstOrDefault(t => t.Key == member.DataSource).Value;
                        dr["开卡来源"] = member.DataSource == DataSource.ManagementBackstage && !string.IsNullOrEmpty(member.Creator)
                            ? $"{openSourceName}-{member.Creator}"
                            : openSourceName;
                        var tags = "";
                        UserInfo userinfo = userinfolist != null ? (userinfolist.Where(x => x.UID == member.UID).FirstOrDefault()) : null;
                        if (userinfo != null && membertaglist.Count > 0 && userinfo.MemberTagIDList != null && userinfo.MemberTagIDList.Count > 0)
                        {
                            var taglist = membertaglist.Where(x => userinfo.MemberTagIDList.Contains(x.ID)).Select(x => x.TagName);
                            tags = string.Join(",", taglist);
                        }
                        dr["标签"] = tags;
                        if (mallcardfieldssettinglist.Count > 0)
                        {
                            foreach (var item in mallcardfieldssettinglist)
                            {
                                if (item.Type != MallCardFieldsType.Password)
                                {
                                    if (userinfo != null)
                                    {
                                        var credentialsType = "";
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
                                        else if (item.OpenMallCardField == OpenMallCardField.Gender)
                                        {
                                            if (!userinfo.Gender.HasValue)
                                            {
                                                userinfo.Gender = GenderType.Unknown;
                                            }
                                            value = DataDict.GenderTypeDicts.ContainsKey(userinfo.Gender.Value) ? DataDict.GenderTypeDicts[userinfo.Gender.Value] : "";
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Education)
                                        {
                                            value = userinfo.Education.HasValue && DataDict.EducationDicts.ContainsKey(userinfo.Education.Value) ? DataDict.EducationDicts[userinfo.Education.Value] : null;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Marital)
                                        {
                                            value = userinfo.Marital.HasValue && DataDict.MaritalDicts.ContainsKey(userinfo.Marital.Value) ? DataDict.MaritalDicts[userinfo.Marital.Value] : null;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.HasChildren)
                                        {
                                            value = userinfo.HasChildren.HasValue && DataDict.HasChildrenDicts.ContainsKey(userinfo.HasChildren.Value) ? DataDict.HasChildrenDicts[userinfo.HasChildren.Value] : null;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Income)
                                        {
                                            value = userinfo.Income.HasValue && DataDict.IncomeDicts.ContainsKey(userinfo.Income.Value) ? DataDict.IncomeDicts[userinfo.Income.Value] : null;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Conveyance)
                                        {
                                            value = userinfo.Conveyance.HasValue && DataDict.ConveyanceDicts.ContainsKey(userinfo.Conveyance.Value) ? DataDict.ConveyanceDicts[userinfo.Conveyance.Value] : null;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.IsPostal)
                                        {
                                            value = userinfo.IsPostal.HasValue && DataDict.IsPostalDicts.ContainsKey(userinfo.IsPostal.Value) ? DataDict.IsPostalDicts[userinfo.IsPostal.Value] : "";
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Birthday)
                                        {
                                            value = userinfo.Birthday.HasValue ? userinfo.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.ChildrenCount)
                                        {
                                            value = userinfo.ChildrenCount.ToString();
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Age)
                                        {
                                            value = userinfo.Age.ToString();
                                            if (userinfo.Birthday.HasValue)
                                            {
                                                //生日填写过的以生日为准计算年龄
                                                var nowNum = 0;
                                                var birNum = 0;
                                                if (int.TryParse(DateTime.Now.ToString("yyyyMMdd"), out nowNum) &&
                                                    int.TryParse(userinfo.Birthday.Value.ToString("yyyyMMdd"), out birNum))
                                                {
                                                    value = ((nowNum - birNum) / 10000).ToString();
                                                }
                                            }
                                            //出生年份有值的以出生年份为准计算年龄
                                            if (userinfo.BirthorYear.HasValue && userinfo.BirthorYear.Value > 0)
                                            {
                                                var curYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
                                                value = (curYear - userinfo.BirthorYear.Value) > 0 ? (curYear - userinfo.BirthorYear.Value).ToString() : "0";
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Hobby)
                                        {
                                            List<string> checkboxs = new List<string>();
                                            foreach (var dict in DataDict.HobbyDicts)
                                            {
                                                bool b = userinfo.HobbyList != null && userinfo.HobbyList.Contains(dict.Key);
                                                if (b)
                                                {
                                                    checkboxs.Add(dict.Value);
                                                }
                                            }
                                            value = string.Join(",", checkboxs);
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.FocusInfo)
                                        {
                                            List<string> checkboxs = new List<string>();
                                            foreach (var dict in DataDict.FocusInfoDicts)
                                            {
                                                bool b = userinfo.FocusInfoList != null && userinfo.FocusInfoList.Contains(dict.Key);
                                                if (b)
                                                {
                                                    checkboxs.Add(dict.Value);
                                                }
                                            }
                                            value = string.Join(",", checkboxs);
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.AcceptInfoType)
                                        {
                                            List<string> checkboxs = new List<string>();
                                            foreach (var dict in DataDict.AcceptInfoTypeDicts)
                                            {
                                                bool b = userinfo.AcceptInfoTypeList != null && userinfo.AcceptInfoTypeList.Contains(dict.Key);
                                                if (b)
                                                {
                                                    checkboxs.Add(dict.Value);
                                                }
                                            }
                                            value = string.Join(",", checkboxs);
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.ShoppingInterest)
                                        {
                                            List<string> checkboxs = new List<string>();
                                            foreach (var dict in DataDict.ShoppingInterestDicts)
                                            {
                                                bool b = userinfo.ShoppingInterestList != null && userinfo.ShoppingInterestList.Contains(dict.Key);
                                                if (b)
                                                {
                                                    checkboxs.Add(dict.Value);
                                                }
                                            }
                                            value = string.Join(",", checkboxs);
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.ActiveInterest)
                                        {
                                            List<string> checkboxs = new List<string>();
                                            foreach (var dict in DataDict.ActiveInterestDicts)
                                            {
                                                bool b = userinfo.ActiveInterestList != null && userinfo.ActiveInterestList.Contains(dict.Key);
                                                if (b)
                                                {
                                                    checkboxs.Add(dict.Value);
                                                }
                                            }
                                            value = string.Join(",", checkboxs);
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Province)
                                        {
                                            value = userinfo.ProvincialAreas;
                                            //value = string.IsNullOrEmpty(userinfo.Province) ? "" : userinfo.Province;
                                            //value += string.IsNullOrEmpty(userinfo.City) ? "" : userinfo.City;
                                            //value += string.IsNullOrEmpty(userinfo.Districts) ? "" : userinfo.Districts;
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Credentials)
                                        {
                                            //isCredentials = true;
                                            credentialsType = userinfo.CredentialsType != CredentialsType.Nil ? userinfo.CredentialsType.Description() : "";
                                            value = userinfo.Credentials;
                                            if (userinfo.CredentialsType == CredentialsType.IDCard && isSIdCardNumber && !string.IsNullOrEmpty(value))
                                            {
                                                value = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(value, 3, 4, isReplace: true);
                                            }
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
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark1)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark1))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark1, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }


                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark1;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark2)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark2))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark2, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark2;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark3)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark3))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark3, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark3;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark4)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark4))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark4, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark4;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark5)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark5))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark5, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark5;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark6)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark6))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark6, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark6;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark7)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark7))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark7, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark7;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark8)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark8))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark8, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark8;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark9)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark9))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark9, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark9;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark10)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark10))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark10, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark10;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark11)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark11))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark11, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark11;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark12)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark12))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark12, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark12;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark13)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark13))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark13, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark13;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark14)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark14))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark14, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark14;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark15)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark15))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark15, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark15;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark16)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark16))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark16, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark16;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark17)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark17))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark17, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark17;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark18)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark18))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark18, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark18;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark19)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark19))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark19, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark19;
                                            }
                                        }
                                        else if (item.OpenMallCardField == OpenMallCardField.Remark20)
                                        {
                                            if (item.Type == MallCardFieldsType.Photo)
                                            {
                                                if (!string.IsNullOrEmpty(userinfo.Remark20))
                                                {
                                                    try
                                                    {
                                                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(userinfo.Remark20, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                                        value = string.IsNullOrEmpty(src) ? "" : src;
                                                    }
                                                    catch
                                                    {
                                                        value = "";
                                                    }
                                                }
                                            }
                                            else
                                            {
                                                value = userinfo.Remark20;
                                            }
                                        }
                                        if (item.Type == MallCardFieldsType.ProCityArea)
                                        {
                                            try
                                            {
                                                var vmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<ViewModel.ProvinceCityAreaViewModel>(string.IsNullOrEmpty(value) ? "" : value);
                                                var provincecityareaviewmodel = vmodel == null ? new ViewModel.ProvinceCityAreaViewModel() : vmodel;
                                                value = provincecityareaviewmodel.Province + provincecityareaviewmodel.City + provincecityareaviewmodel.Districts;
                                            }
                                            catch
                                            {
                                                value = "";
                                            }
                                        }

                                        if (item.Type == MallCardFieldsType.Credentials)
                                        {
                                            dr["证件类型"] = credentialsType;
                                            dr["证件号码"] = value;
                                        }
                                        else
                                        {
                                            dr[item.Desc] = value;
                                        }
                                    }
                                }
                            }
                        }
                        dr["是否绑定"] = member.IsBindUser ? "是" : "否";
                        dr["最后修改"] = member.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["状态"] = DataDict.StatusDictSimple[member.Status];
                        dr["来源业务"] = member.BusinessSourceID > 0 ? member.BusinessSourceID.ToString() : "";
                        dr["业务自定义参数"] = member.BusinessSourceData;
                        dt.Rows.Add(dr);
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return dt;
        }

        /// <summary>
        /// 导出会员积分历史信息
        /// </summary>
        /// <param name="list"></param>
        /// <param name="cmsUser"></param>
        /// <returns></returns>
        public static DataTable GetBonusHistoryUserDataTable(IEnumerable<BonusHistoryUser> list, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldList?.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(1))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(2))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(3))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(4))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(5))
                {
                    isSCarNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(6))
                {
                    isSEmail = true;
                }
            }
            #endregion
            var table = new DataTable();

            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("外部编号", typeof(string));//外部编号（第三方会员系统的会员编号）
            table.Columns.Add("手机", typeof(string));
            table.Columns.Add("积分时间", typeof(string));
            table.Columns.Add("积分类型", typeof(string));
            table.Columns.Add("增减积分", typeof(double));
            //table.Columns.Add("外部单据号", typeof(string));
            table.Columns.Add("操作人账号", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("备注", typeof(string));
            table.Columns.Add("客服备注", typeof(string));
            table.Columns.Add("业务来源ID", typeof(string));
            table.Columns.Add("业务来源自定义数据", typeof(string));
            table.Columns.Add("积分状态", typeof(string));
            table.Columns.Add("异步处理状态", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["会员卡号"] = gc.CardNo;
                row["外部编号"] = gc.OpenCardNo;
                var mobile = gc.Mobile;
                if (isSMobile)
                {
                    mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(gc.Mobile, 3, 4, isReplace: true);
                }
                row["手机"] = mobile;
                row["积分时间"] = gc.BonusTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["积分类型"] = gc.BonusAction != Enum.BonusAction.BonusSum ? gc.BonusAction.Description() : "--";
                row["增减积分"] = gc.Bonus;
                //row["外部单据号"] = gc.RefID;
                row["操作人账号"] = gc.Creator;
                row["创建时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["备注"] = gc.Desc;
                row["客服备注"] = gc.KfDesc;
                row["业务来源ID"] = gc.BusinessSourceID > 0 ? gc.BusinessSourceID.ToString() : "";
                row["业务来源自定义数据"] = gc.BusinessSourceData;
                var bvStatus = "";
                if (gc.AuditStatus.HasValue && (gc.AuditStatus == BonusVerifyStatus.Normal || gc.AuditStatus == BonusVerifyStatus.Verified) && gc.DataStatus == DataStatus.Invalid)
                {
                    bvStatus = "已作废";
                }
                else if (gc.AuditStatus.HasValue)
                {
                    bvStatus = gc.AuditStatus.Description();
                }
                else
                {
                    bvStatus = Mc.ClientUser.Enum.BonusVerifyStatus.Normal.Description();
                }
                row["积分状态"] = bvStatus;
                row["异步处理状态"] = gc.BonusAsyncStatus.HasValue? gc.BonusAsyncStatus.Value.Description() : "--";
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        public static DataTable GetConsBonusHistoryExcelDataTable(IList<ConsBonusHistory> BonusList, List<Mall.Entity.Shop> shoplist, List<ConsumePay> consumePayList = null, List<ConsumePromotion> consumePromotionList = null, List<Mc.ClientUser.Entity.Consumes.Consume> consumeList = null, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser = null, List<MemberCardConfig> memberCardConfigList = null, bool isHidePhotoUrlExport = false)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldList?.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(1))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(2))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(3))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(4))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(5))
                {
                    isSCarNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldList.Contains(6))
                {
                    isSEmail = true;
                }
            }
            #endregion

            DataTable dt = new DataTable();
            dt.Columns.Add("Mallcoo单号", typeof(string));
            dt.Columns.Add("交易流水号", typeof(string));
            dt.Columns.Add("POS机号", typeof(string));
            dt.Columns.Add("业态", typeof(string));
            dt.Columns.Add("商户", typeof(string));
            dt.Columns.Add("ShopCode", typeof(string));
            dt.Columns.Add("Shopid", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("会员等级", typeof(string));
            dt.Columns.Add("消费时间", typeof(string));

            if (!isHidePhotoUrlExport)
            {
                dt.Columns.Add("Pos小票图片", typeof(string));
            }
            dt.Columns.Add("订单总金额", typeof(string));
            dt.Columns.Add("优惠总金额", typeof(string));
            dt.Columns.Add("支付明细", typeof(string));
            dt.Columns.Add("优惠明细", typeof(string));
            dt.Columns.Add("积分渠道", typeof(string));
            dt.Columns.Add("消费金额", typeof(double));
            dt.Columns.Add("支付方式", typeof(string));
            dt.Columns.Add("获得积分", typeof(double));
            dt.Columns.Add("创建时间", typeof(string));
            dt.Columns.Add("剩余可退金额", typeof(double));
            dt.Columns.Add("剩余可退积分", typeof(double));
            dt.Columns.Add("操作人帐号", typeof(string));
            dt.Columns.Add("备注", typeof(string));
            dt.Columns.Add("业务来源ID", typeof(string));
            dt.Columns.Add("业务来源自定义数据", typeof(string));
            dt.Columns.Add("积分状态", typeof(string));

            if (BonusList != null && BonusList.Count > 0)
            {
                foreach (var item in BonusList)
                {
                    DataRow dr = dt.NewRow();
                    dr["Mallcoo单号"] = item.TradeID;
                    dr["交易流水号"] = item.TradeSerialNo;
                    dr["POS机号"] = item.DeviceID;
                    dr["业态"] = item.CommercialTypeName;
                    dr["商户"] = item.ShopName;
                    dr["ShopCode"] = item.ShopID.HasValue ? shoplist.Where(x => x.ID == item.ShopID.Value).Select(x => x.ShopCode).FirstOrDefault() : "";
                    dr["Shopid"] = item.ShopID.HasValue ? item.ShopID.Value.ToString() : "";
                    dr["会员卡号"] = item.CardNo;
                    var mobile = item.Mobile;
                    if (isSMobile)
                    {
                        mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: true);
                    }
                    dr["手机号"] = mobile;
                    dr["会员等级"] = memberCardConfigList?.Count > 0 ? memberCardConfigList.Where(t => t.ID == item.CardTypeID).Select(t => t.Title).FirstOrDefault() : "";
                    dr["消费时间"] = item.TradeTime.HasValue?item.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss"):"";
                    string photoValue = "";
                    if (consumeList != null)
                    {
                        var consume = consumeList.FirstOrDefault(t => t.TradeID == item.TradeID);
                        if (consume != null)
                        {
                            if (!isHidePhotoUrlExport)
                            {
                                if (consume.ConsumePhotoList?.Count > 0)
                                {
                                    foreach (var consPhoto in consume.ConsumePhotoList)
                                    {
                                        if (!string.IsNullOrEmpty(consPhoto))
                                        {
                                            //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(consPhoto, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                            var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", userMPUrl, consume.ID, consume.MallID, consPhoto);
                                            photoValue += string.IsNullOrEmpty(src) ? "" : src + "\r\n";
                                        }
                                    }
                                }
                                dr["Pos小票图片"] = photoValue;
                            }

                            dr["订单总金额"] = consume.TotalAmount;
                            dr["优惠总金额"] = consume.PromotionAmount;
                        }
                    }
                    dr["支付明细"] = GetConsumePay(item.TradeID, consumePayList);
                    dr["优惠明细"] = GetConsumePromotion(item.TradeID, consumePromotionList);
                    dr["积分渠道"] = item.ConsBonusOrigin.Description();
                    dr["消费金额"] = item.Amount;
                    dr["支付方式"] = item.PayType.Description();
                    dr["获得积分"] = item.Bonus;
                    dr["创建时间"] = item.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    dr["剩余可退金额"] = item.RealAmount;
                    dr["剩余可退积分"] = item.RealBonus;
                    dr["操作人帐号"] = item.Updator;
                    dr["备注"] = item.Desc;
                    dr["业务来源ID"] = item.BusinessSourceID > 0 ? item.BusinessSourceID.ToString() : "";
                    dr["业务来源自定义数据"] = item.BusinessSourceData;

                    var bvStatus = "";
                    if (item.AuditStatus.HasValue && (item.AuditStatus == BonusVerifyStatus.Normal || item.AuditStatus == BonusVerifyStatus.Verified) && item.DataStatus == DataStatus.Invalid)
                    {
                        bvStatus = "已作废";
                    }
                    else if (item.AuditStatus.HasValue)
                    {
                        bvStatus = item.AuditStatus.Description();
                    }
                    else
                    {
                        bvStatus = Mc.ClientUser.Enum.BonusVerifyStatus.Normal.Description();
                    }
                    dr["积分状态"] = bvStatus;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        private static string GetConsumePay(string tradeId, List<ConsumePay> consumePayList)
        {
            var result = string.Empty;
            if (consumePayList == null)
                return result;
            var consumePays = consumePayList.Where(x => x.TradeID == tradeId).Select(x => new ViewModel.ConsumePayViewModel
            {
                PayNo = x.PayNo,
                Amount = x.Amount,
                PayType = x.PayType.Description()
            });
            if (!consumePays.Any())
                return result;
            result = JsonConvert.SerializeObject(consumePays);
            return result;
        }
        private static string GetConsumePromotion(string tradeId, List<ConsumePromotion> consumePromotionList)
        {
            var result = string.Empty;
            if (consumePromotionList == null)
                return result;
            var consumePromotions = consumePromotionList.Where(x => x.TradeID == tradeId).Select(x => new ViewModel.ConsumePromotionViewModel
            {
                No = x.No,
                RuleNo = x.RuleNo,
                Amount = x.Amount,
                PromotionType = x.PromotionType.Description(),
                Desc = x.Desc
            });
            if (!consumePromotions.Any())
                return result;
            result = JsonConvert.SerializeObject(consumePromotions);
            return result;
        }

        /// <summary>
        /// 导出拍照积分列表
        /// </summary>
        /// <returns></returns>
        public static DataTable GetPosTicketBonusDataTable(List<PosTicketBonus> list, List<Mall.Entity.Shop> shoplist, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser, bool isHidePosTicketBonusUrlExport)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                {
                    isSEmail = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                {
                    isSCarNumber = true;
                }
            }
            #endregion

            var table = new DataTable();
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机", typeof(string));
            table.Columns.Add("提交时间", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("消费金额", typeof(double));
            table.Columns.Add("获得积分", typeof(double));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("商户", typeof(string));
            table.Columns.Add("ShopCode", typeof(string));
            table.Columns.Add("Shopid", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("Pos机号", typeof(string));
            //table.Columns.Add("支付明细", typeof(string));
            //table.Columns.Add("优惠明细", typeof(string));
            if (!isHidePosTicketBonusUrlExport)
            {
                table.Columns.Add("Pos小票图片", typeof(string));
            }
            table.Columns.Add("订单总金额", typeof(string));
            table.Columns.Add("优惠总金额", typeof(string));
            table.Columns.Add("支付明细", typeof(string));
            table.Columns.Add("优惠明细", typeof(string));
            table.Columns.Add("审核状态", typeof(string));
            table.Columns.Add("审批时间", typeof(string));
            table.Columns.Add("审批人帐号", typeof(string));
            table.Columns.Add("失败原因", typeof(string));
            table.Columns.Add("驳回理由", typeof(string));
            table.Columns.Add("备注", typeof(string));
            table.Columns.Add("操作备注", typeof(string));
            table.Columns.Add("指派介入", typeof(string));


            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["会员卡号"] = gc.CardNo;
                var mobile = gc.Mobile;
                if (isSMobile)
                {
                    mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(gc.Mobile, 3, 4, isReplace: true);
                }
                row["手机"] = mobile;
                row["提交时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["消费时间"] = gc.TradeTime.HasValue ? gc.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["支付方式"] = gc.PayType.Description();
                row["消费金额"] = gc.Amount;
                row["获得积分"] = gc.Bonus;
                row["处理时间"] = gc.VerifyTime.HasValue ? gc.VerifyTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["商户"] = gc.ShopName;
                row["ShopCode"] = gc.ShopID.HasValue ? shoplist.Where(x => x.ID == gc.ShopID.Value).Select(x => x.ShopCode).FirstOrDefault() : "";
                row["Shopid"] = gc.ShopID.HasValue ? gc.ShopID.Value.ToString() : "";
                row["交易流水号"] = gc.SerialNo;
                row["Pos机号"] = gc.DeviceID;
                //row["支付明细"] = gc.DeviceID;
                //row["优惠明细"] = gc.DeviceID;
                string photoValue = "";
                if (gc.PosTicketPhotoList != null && gc.PosTicketPhotoList.Count > 0)
                {
                    foreach (var item in gc.PosTicketPhotoList)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(Mc.ClientUser.MP.WebSite.WebConfig.img_folder + "/" + item, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                            var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", siteDomain_Current_ExportPhoto, gc.ID, gc.MallID, item);
                            photoValue += string.IsNullOrEmpty(src) ? "" : src + "\r\n";
                        }
                    }
                }
                if (!isHidePosTicketBonusUrlExport)
                {
                    row["Pos小票图片"] = photoValue;
                }

                row["订单总金额"] = gc.OrderTotalAmount;
                row["优惠总金额"] = gc.PromotionTotalAmount;
                string consumePayStr = "";
                if (gc.ConsumePayList?.Count > 0)
                {
                    foreach (var item in gc.ConsumePayList)
                    {
                        consumePayStr += string.Format("{0},{1},{2};", item.PayType.Description(), item.PayNo, item.Amount) + "\r\n";
                    }
                }
                row["支付明细"] = consumePayStr;
                string consumePromotionStr = "";
                if (gc.ConsumePromotionList?.Count > 0)
                {
                    foreach (var item in gc.ConsumePromotionList)
                    {
                        consumePromotionStr += string.Format("{0},{1},{2};", item.PromotionType.Description(), item.Desc, item.Amount) + "\r\n";
                    }
                }
                row["优惠明细"] = consumePromotionStr;
                row["指派介入"] = gc.RVApprovedActionRole.Description();
                row["审核状态"] = DataDict.PosTicketBonusStatusDict[gc.Status];
                row["审批时间"] = gc.ApprovedTime.HasValue ? gc.ApprovedTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["审批人帐号"] = gc.Approver;
                row["失败原因"] = gc.VerifyMsg;
                row["驳回理由"] = gc.Reason;
                row["备注"] = gc.Desc;
                row["操作备注"] = gc.OpDesc;
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出客服台积分列表
        /// </summary>
        /// <returns></returns>
        public static DataTable GetCsTicketBonusDataTable(List<CsTicketBonus> list, List<Mall.Entity.Shop> shoplist, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser, bool isHidePhotoUrlExport, bool isOpenCsTicketBonusReceiptDiscern)
        {
            #region CMSUser处理
            bool isSName = false;
            bool isSIdCardNumber = false;
            bool isSMobile = false;
            bool isSHomeAddress = false;
            bool isSEmail = false;
            bool isSCarNumber = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldNameList != null && cmsUser.DataPermission.SensitiveFieldNameList.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Name"))
                {
                    isSName = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("IdCardNumber"))
                {
                    isSIdCardNumber = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                {
                    isSMobile = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("HomeAddress"))
                {
                    isSHomeAddress = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Email"))
                {
                    isSEmail = true;
                }
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("CarNumber"))
                {
                    isSCarNumber = true;
                }
            }
            #endregion
            var table = new DataTable();
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机", typeof(string));
            table.Columns.Add("提交时间", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("支付方式", typeof(string));
            table.Columns.Add("消费金额", typeof(double));
            table.Columns.Add("获得积分", typeof(double));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("商户", typeof(string));
            table.Columns.Add("ShopCode", typeof(string));
            table.Columns.Add("Shopid", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("Pos机号", typeof(string));
            if (!isHidePhotoUrlExport)
            {
                table.Columns.Add("Pos小票图片", typeof(string));
            }
            table.Columns.Add("订单总金额", typeof(string));
            table.Columns.Add("优惠总金额", typeof(string));
            table.Columns.Add("支付明细", typeof(string));
            table.Columns.Add("优惠明细", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("失败原因", typeof(string));
            table.Columns.Add("来源", typeof(string));
            table.Columns.Add("录入人", typeof(string));
            table.Columns.Add("录入时间", typeof(string));
            table.Columns.Add("备注", typeof(string));
            table.Columns.Add("操作备注", typeof(string));
            if (isOpenCsTicketBonusReceiptDiscern)
            {
                table.Columns.Add("是否为AI小票识别", typeof(string));
            }

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["会员卡号"] = gc.CardNo;
                var mobile = gc.Mobile;
                if (isSMobile)
                {
                    mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(gc.Mobile, 3, 4, isReplace: true);
                }
                row["手机"] = mobile;
                row["提交时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["消费时间"] = gc.TradeTime.HasValue ? gc.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["支付方式"] = gc.PayType.Description();
                row["消费金额"] = gc.Amount;
                row["获得积分"] = gc.Bonus;
                row["处理时间"] = gc.VerifyTime.HasValue ? gc.VerifyTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["商户"] = gc.ShopName;
                row["ShopCode"] = gc.ShopID.HasValue ? shoplist.Where(x => x.ID == gc.ShopID.Value).Select(x => x.ShopCode).FirstOrDefault() : "";
                row["Shopid"] = gc.ShopID.HasValue ? gc.ShopID.Value.ToString() : "";
                row["交易流水号"] = gc.SerialNo;
                row["Pos机号"] = gc.DeviceID;
                if (!isHidePhotoUrlExport)
                {
                    string photoValue = "";
                    if (gc.CsTicketPhotoList != null && gc.CsTicketPhotoList.Count > 0)
                    {
                        foreach (var item in gc.CsTicketPhotoList)
                        {
                            if (!string.IsNullOrEmpty(item))
                            {
                                //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", siteDomain_Current_ExportPhoto, gc.ID, gc.MallID, item);
                                photoValue += string.IsNullOrEmpty(src) ? "" : src + "\r\n";
                            }
                        }
                    }
                    if (string.IsNullOrWhiteSpace(photoValue) && !string.IsNullOrWhiteSpace(gc.CsTicketPhoto))
                    {
                        //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(gc.CsTicketPhoto, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", siteDomain_Current_ExportPhoto, gc.ID, gc.MallID, gc.CsTicketPhoto);
                        photoValue += string.IsNullOrEmpty(src) ? "" : src;
                    }
                    row["Pos小票图片"] = photoValue;
                }

                row["订单总金额"] = gc.OrderTotalAmount;
                row["优惠总金额"] = gc.PromotionTotalAmount;
                string consumePayStr = "";
                if (gc.ConsumePayList?.Count > 0)
                {
                    foreach (var item in gc.ConsumePayList)
                    {
                        consumePayStr += string.Format("{0},{1},{2};", item.PayType.Description(), item.PayNo, item.Amount) + "\r\n";
                    }
                }
                row["支付明细"] = consumePayStr;
                string consumePromotionStr = "";
                if (gc.ConsumePromotionList?.Count > 0)
                {
                    foreach (var item in gc.ConsumePromotionList)
                    {
                        consumePromotionStr += string.Format("{0},{1},{2};", item.PromotionType.Description(), item.Desc, item.Amount) + "\r\n";
                    }
                }
                row["优惠明细"] = consumePromotionStr;
                row["失败原因"] = gc.VerifyMsg;
                row["状态"] = DataDict.PosTicketBonusStatusDict[gc.Status];
                row["来源"] = gc.CsTicketBonusSource.Description();
                row["录入人"] = gc.Approver;
                row["录入时间"] = gc.CreateTime;
                row["备注"] = gc.Desc;
                row["操作备注"] = gc.OpDesc;
                if (isOpenCsTicketBonusReceiptDiscern)
                {
                    row["是否为AI小票识别"] = gc.IsReceiptDiscern ? "是" : "否";
                }

                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }


        public static DataTable GetConsumeBonusCheckDataTable(IList<Mc.ClientUser.Entity.Consumes.ConsumeBonusCheckRecord> list, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
        {
            #region CMSUser处理
            bool isSMobile = false;
            if (cmsUser != null
                && cmsUser.ID > 0
                && cmsUser.DataPermission != null
                && cmsUser.DataPermission.IsSensitiveFieldControl
                && cmsUser.DataPermission.IsSensitiveFieldExport
                && cmsUser.DataPermission.SensitiveFieldNameList?.Count > 0)
            {
                if (cmsUser.DataPermission.SensitiveFieldNameList.Contains("Mobile"))
                {
                    isSMobile = true;
                }
            }
            #endregion

            var table = new DataTable();
            table.Columns.Add("记录ID", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("会员卡号", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("店铺", typeof(string));
            table.Columns.Add("消费金额", typeof(double));
            table.Columns.Add("积分", typeof(double));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("来源", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("补录时间", typeof(string));
            table.Columns.Add("补录人员", typeof(string));
            table.Columns.Add("核查状态", typeof(string));
            table.Columns.Add("处理方式", typeof(string));
            table.Columns.Add("作废原因", typeof(string));
            table.Columns.Add("核查人", typeof(string));
            table.Columns.Add("核查时间", typeof(string));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("创建时间", typeof(string));

            if (list != null && list.Count > 0)
            {
                foreach (var item in list)
                {
                    DataRow row = table.NewRow();
                    row["记录ID"] = item.ID.ToString();
                    row["商场ID"] = item.MallID.ToString();
                    row["用户ID"] = item.UserID.ToString();
                    row["会员卡号"] = item.CardNo;
                    var mobile = item.Mobile;
                    if (isSMobile)
                    {
                        mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: true);
                    }
                    row["手机号"] = mobile;
                    row["店铺"] = item.ShopName;
                    row["消费金额"] = item.Amount;
                    row["积分"] = item.Bonus;
                    row["交易流水号"] = item.TradeSerialNo;
                    row["来源"] = item.ConsBonusOrigin.Description();
                    row["消费时间"] = item.TradeTime.HasValue ? item.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["补录时间"] = item.RecordCreateTime.HasValue ? item.RecordCreateTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["补录人员"] = string.IsNullOrEmpty(item.RecordUser) ? "-" : item.RecordUser;
                    row["核查状态"] = item.CheckStatus.Description();
                    row["处理方式"] = item.HandleType.Description();
                    row["作废原因"] = item.DiscardReasonName;
                    row["核查人"] = item.CheckUserName;
                    row["核查时间"] = item.CheckTime.HasValue ? item.CheckTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["处理时间"] = item.HandleTime.HasValue ? item.HandleTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                    row["创建时间"] = item.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    table.Rows.Add(row);
                }
            }

            return table;
        }

    }
}
