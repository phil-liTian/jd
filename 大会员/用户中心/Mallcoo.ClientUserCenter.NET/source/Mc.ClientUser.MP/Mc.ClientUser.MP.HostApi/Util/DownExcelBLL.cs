using Mc.ClientUser.Entity;
using Mc.ClientUser.Entity.Consumes;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.Enum;
using Mc.ClientUser.MP.Business.DataDict;
using Mc.ClientUser.ViewModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.MPUserIdentity.Code;
using Newtonsoft.Json;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Entity.OutSourcing;
using Mc.ClientUser.MP.HostApi.Extensions;
using OcrShopTemplate = Mc.ClientUser.Entity.OCRTemplate.OcrShopTemplate;
using Mc.ClientUser.MP.HostApi.Models;

namespace Mc.ClientUser.MP.HostApi.Util
{
    /// <summary>
    /// excel文件下载
    /// </summary>
    public class DownExcelBLL
    {
        /// <summary>
        /// 导出商场会员信息
        /// </summary>
        /// <param name="mallMemberList"></param>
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
                            dt.Columns.Add("证件类型", typeof(string));
                            dt.Columns.Add("证件号码", typeof(string));
                        }
                        else
                        {
                            dt.Columns.Add(item.Desc, typeof(string));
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

                        var openSourceName = Mc.ClientUser.MP.Business.DataDict.DataDict.OpenMamberCardSourceDict.FirstOrDefault(t => t.Key == member.DataSource).Value;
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
                                                var vmodel = Newtonsoft.Json.JsonConvert.DeserializeObject<Mc.ClientUser.ViewModel.ProvinceCityAreaViewModel>(string.IsNullOrEmpty(value) ? "" : value);
                                                var provincecityareaviewmodel = vmodel == null ? new Mc.ClientUser.ViewModel.ProvinceCityAreaViewModel() : vmodel;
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

                                        #region 废弃
                                        //if (item.Type == Mall.Enum.MallCardFieldsType.Text)
                                        //{
                                        //    var value = "";
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.UserName)
                                        //    {
                                        //        value = userinfo.UserName;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.IDNum)
                                        //    {
                                        //        value = userinfo.IDNum;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Address)
                                        //    {
                                        //        value = userinfo.Address;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Business)
                                        //    {
                                        //        value = userinfo.Business;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Email)
                                        //    {
                                        //        value = userinfo.Email;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Wechat)
                                        //    {
                                        //        value = userinfo.Wechat;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Reference)
                                        //    {
                                        //        value = userinfo.Reference;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.InviteCode)
                                        //    {
                                        //        value = userinfo.InviteCode;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.ThirdCardNo)
                                        //    {
                                        //        value = userinfo.ThirdCardNo;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.CarNO)
                                        //    {
                                        //        value = userinfo.CarNO;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Remark1)
                                        //    {
                                        //        value = userinfo.Remark1;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Remark2)
                                        //    {
                                        //        value = userinfo.Remark2;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Remark3)
                                        //    {
                                        //        value = userinfo.Remark3;
                                        //    }
                                        //    dr[item.Desc] = value;
                                        //}
                                        //else if (item.Type == Mall.Enum.MallCardFieldsType.Dropdownbox)
                                        //{
                                        //    var value = "";
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Gender)
                                        //    {
                                        //        if (!userinfo.Gender.HasValue)
                                        //        {
                                        //            userinfo.Gender = Mall.Enum.GenderType.Unknown;
                                        //        }
                                        //        value = DataDict.GenderTypeDicts.ContainsKey(userinfo.Gender.Value) ? DataDict.GenderTypeDicts[userinfo.Gender.Value] : "";
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Education)
                                        //    {
                                        //        value = userinfo.Education.HasValue && DataDict.EducationDicts.ContainsKey(userinfo.Education.Value) ? DataDict.EducationDicts[userinfo.Education.Value] : null;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Marital)
                                        //    {
                                        //        value = userinfo.Marital.HasValue && DataDict.MaritalDicts.ContainsKey(userinfo.Marital.Value) ? DataDict.MaritalDicts[userinfo.Marital.Value] : null;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.HasChildren)
                                        //    {
                                        //        value = userinfo.HasChildren.HasValue && DataDict.HasChildrenDicts.ContainsKey(userinfo.HasChildren.Value) ? DataDict.HasChildrenDicts[userinfo.HasChildren.Value] : null;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Income)
                                        //    {
                                        //        value = userinfo.Income.HasValue && DataDict.IncomeDicts.ContainsKey(userinfo.Income.Value) ? DataDict.IncomeDicts[userinfo.Income.Value] : null;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Conveyance)
                                        //    {
                                        //        value = userinfo.Conveyance.HasValue && DataDict.ConveyanceDicts.ContainsKey(userinfo.Conveyance.Value) ? DataDict.ConveyanceDicts[userinfo.Conveyance.Value] : null;
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.IsPostal)
                                        //    {
                                        //        value = userinfo.IsPostal.HasValue && DataDict.IsPostalDicts.ContainsKey(userinfo.IsPostal.Value) ? DataDict.IsPostalDicts[userinfo.IsPostal.Value] : "";
                                        //    }
                                        //    dr[item.Desc] = value;
                                        //}
                                        //else if (item.Type == Mall.Enum.MallCardFieldsType.Datepicker)
                                        //{
                                        //    var value = "";
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Birthday)
                                        //    {
                                        //        value = userinfo.Birthday.HasValue ? userinfo.Birthday.Value.ToLocalTime().ToString("yyyy-MM-dd") : "";
                                        //    }
                                        //    dr[item.Desc] = value;
                                        //}
                                        //else if (item.Type == Mall.Enum.MallCardFieldsType.Number)
                                        //{
                                        //    var value = "";
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.ChildrenCount)
                                        //    {
                                        //        value = userinfo.ChildrenCount.ToString();
                                        //    }
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Age)
                                        //    {
                                        //        value = userinfo.Age.ToString();
                                        //    }
                                        //    dr[item.Desc] = value;
                                        //}
                                        //else if (item.Type == Mall.Enum.MallCardFieldsType.Checkbox)
                                        //{
                                        //    List<string> checkboxs = new List<string>();

                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Hobby)
                                        //    {
                                        //        foreach (var dict in DataDict.HobbyDicts)
                                        //        {
                                        //            bool b = userinfo.HobbyList != null && userinfo.HobbyList.Contains(dict.Key);
                                        //            if (b)
                                        //            {
                                        //                checkboxs.Add(dict.Value);
                                        //            }
                                        //        }
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.FocusInfo)
                                        //    {
                                        //        foreach (var dict in DataDict.FocusInfoDicts)
                                        //        {
                                        //            bool b = userinfo.FocusInfoList != null && userinfo.FocusInfoList.Contains(dict.Key);
                                        //            if (b)
                                        //            {
                                        //                checkboxs.Add(dict.Value);
                                        //            }
                                        //        }
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.AcceptInfoType)
                                        //    {
                                        //        foreach (var dict in DataDict.AcceptInfoTypeDicts)
                                        //        {
                                        //            bool b = userinfo.AcceptInfoTypeList != null && userinfo.AcceptInfoTypeList.Contains(dict.Key);
                                        //            if (b)
                                        //            {
                                        //                checkboxs.Add(dict.Value);
                                        //            }
                                        //        }
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.ShoppingInterest)
                                        //    {
                                        //        foreach (var dict in DataDict.ShoppingInterestDicts)
                                        //        {
                                        //            bool b = userinfo.ShoppingInterestList != null && userinfo.ShoppingInterestList.Contains(dict.Key);
                                        //            if (b)
                                        //            {
                                        //                checkboxs.Add(dict.Value);
                                        //            }
                                        //        }
                                        //    }
                                        //    else if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.ActiveInterest)
                                        //    {
                                        //        foreach (var dict in DataDict.ActiveInterestDicts)
                                        //        {
                                        //            bool b = userinfo.ActiveInterestList != null && userinfo.ActiveInterestList.Contains(dict.Key);
                                        //            if (b)
                                        //            {
                                        //                checkboxs.Add(dict.Value);
                                        //            }
                                        //        }
                                        //    }
                                        //    dr[item.Desc] = string.Join("，", checkboxs);
                                        //}
                                        //else if (item.Type == Mall.Enum.MallCardFieldsType.Linkeddropdownbox)
                                        //{
                                        //    var value = "";
                                        //    if (item.OpenMallCardField == Mc.ClientUser.Enum.OpenMallCardField.Province)
                                        //    {
                                        //        value = string.IsNullOrEmpty(userinfo.Province) ? "" : userinfo.Province;
                                        //        value += string.IsNullOrEmpty(userinfo.City) ? "" : userinfo.City;
                                        //        value += string.IsNullOrEmpty(userinfo.Districts) ? "" : userinfo.Districts;
                                        //    }
                                        //    dr[item.Desc] = value;
                                        //}
                                        //else
                                        //{
                                        //    dr[item.Desc] = "";
                                        //}
                                        #endregion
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
        /// 字符串指定位置替换成*
        /// </summary>
        /// <param name="value"></param>
        /// <param name="startLen"></param>
        /// <param name="endLen"></param>
        /// <param name="specialChar"></param>
        /// <returns></returns>
        private static string ReplaceWithSpecialChar(string value, int startLen = 4, int endLen = 4, char specialChar = '*', bool isReplace = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(value) || !isReplace)
                {
                    return value;
                }
                int lenth = value.Length - startLen - endLen;
                if (lenth <= 0)
                {
                    return value;
                }
                string replaceStr = value.Substring(startLen, lenth);
                string specialStr = string.Empty;
                for (int i = 0; i < replaceStr.Length; i++)
                {
                    specialStr += specialChar;
                }
                value = value.Substring(0, startLen) + specialStr + value.Substring(startLen + lenth, endLen);
            }
            catch (Exception)
            {
                throw;
            }
            return value;
        }
        public static DataTable GetIntegralRecordExcelDataTable(IList<ConsBonusHistory> BonusList, List<Mall.Entity.Shop> shoplist, List<ConsumePay> consumePayList = null, List<ConsumePromotion> consumePromotionList = null, List<Mc.ClientUser.Entity.Consumes.Consume> consumeList = null, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser = null, List<MemberCardConfig> memberCardConfigList = null, bool isHidePhotoUrlExport = false)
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
                    dr["消费时间"] = item.TradeTime.ToString();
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
                                            var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", WebConfig.SiteDomain_Current_ExportPhoto, consume.ID, consume.MallID, consPhoto);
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
                    dr["创建时间"] = item.CreateTime.ToString();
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
            var consumePays = consumePayList.Where(x => x.TradeID == tradeId).Select(x => new ConsumePayViewModel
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
            var consumePromotions = consumePromotionList.Where(x => x.TradeID == tradeId).Select(x => new ConsumePromotionViewModel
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
        /// 导出会员升降级记录
        /// </summary>
        /// <param name="gradeRecordList"></param>
        /// <returns></returns>
        public static DataTable GetGradeRecordExcelDataTable(IEnumerable<GradeRecord> gradeRecordList, IEnumerable<MemberCardConfig> memcardconfiglist, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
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

            DataTable dt = new DataTable();
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机", typeof(string));
            dt.Columns.Add("升降时间", typeof(string));
            dt.Columns.Add("升降类型", typeof(string));
            dt.Columns.Add("操作人", typeof(string));
            dt.Columns.Add("调整前", typeof(string));
            dt.Columns.Add("调整后", typeof(string));
            dt.Columns.Add("变更类型", typeof(string));
            dt.Columns.Add("备注", typeof(string));
            dt.Columns.Add("调整前卡等级ID", typeof(long));
            dt.Columns.Add("调整后卡等级ID", typeof(long));
            if (gradeRecordList != null)
            {
                foreach (var member in gradeRecordList)
                {
                    DataRow dr = dt.NewRow();
                    dr["会员卡号"] = member.CardNo;
                    var mobile = member.Mobile;
                    if (isSMobile)
                    {
                        mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(member.Mobile, 3, 4, isReplace: true);
                    }
                    dr["手机"] = mobile;
                    dr["升降时间"] = member.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    switch (member.GradeType)
                    {
                        case GradeType.Upgrade:
                            dr["升降类型"] = "自动升级";
                            break;
                        case GradeType.Degrade:
                            dr["升降类型"] = "自动降级";
                            break;
                        //case GradeType.ManualAdjust:
                        //    dr["升降类型"] = "手工调整";
                        //break;
                        default:
                            dr["升降类型"] = "";
                            break;
                    }
                    dr["操作人"] = member.Creator;
                    dr["调整前卡等级ID"] = member.CardTypeBeforeID > 0 ? member.CardTypeBeforeID : 0;
                    var cardlel = memcardconfiglist.Where(x => x.ID == member.CardTypeBeforeID).Select(x => x.CardLevel).FirstOrDefault();
                    if ((int)cardlel != 0)
                    {
                        dr["调整前"] = DataDict.CardLevelDict[cardlel] + "-" + member.TitleBefore;
                    }
                    else
                    {
                        dr["调整前"] = member.TitleBefore;
                    }
                    dr["调整后卡等级ID"] = member.CardTypeAfterID > 0 ? member.CardTypeAfterID : 0;
                    var cardlel_after = memcardconfiglist.Where(x => x.ID == member.CardTypeAfterID).Select(x => x.CardLevel).FirstOrDefault();
                    if ((int)cardlel_after != 0)
                    {
                        dr["调整后"] = DataDict.CardLevelDict[cardlel_after] + "-" + member.TitleAfter;
                    }
                    else
                    {
                        dr["调整后"] = member.TitleAfter;
                    }

                    if (member.GradeChangeType == GradeChangeType.AutoGrade)
                    {
                        dr["变更类型"] = "自动升降级";
                    }
                    else if (member.GradeChangeType == GradeChangeType.ManualAdjust)
                    {
                        dr["变更类型"] = "手动调整";
                    }
                    else
                    {
                        dr["变更类型"] = "";
                    }

                    dr["备注"] = member.Remark;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 导出会员积分历史信息
        /// </summary>
        /// <param name="list"></param>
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
            table.Columns.Add("外部编号", typeof(string));//外部编号（第三方会员系统的会员编号）
            table.Columns.Add("手机", typeof(string));
            table.Columns.Add("积分时间", typeof(string));
            table.Columns.Add("积分类型", typeof(string));
            table.Columns.Add("增减积分", typeof(double));
            //table.Columns.Add("外部单据号", typeof(string));
            table.Columns.Add("操作人账号", typeof(string));
            table.Columns.Add("创建时间", typeof(string));
            table.Columns.Add("备注", typeof(string));
            table.Columns.Add("业务来源ID", typeof(string));
            table.Columns.Add("业务来源自定义数据", typeof(string));
            table.Columns.Add("积分状态", typeof(string));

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
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 导出会员积分清除历史信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetBonusClearHistoryDataTable(List<BonusClearHistory> list)
        {
            var table = new DataTable();
            table.Columns.Add("批次号", typeof(string));
            table.Columns.Add("清除时间", typeof(string));
            table.Columns.Add("清除总积分", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["批次号"] = gc.BatchID;
                row["清除时间"] = gc.ClearTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["清除总积分"] = gc.TotalBonus.ToString("F2"); ;
                //添加行 
                table.Rows.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 导出用户信息
        /// </summary>
        /// <param name="userList"></param>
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
                    dr["用户昵称"] = user.NickName;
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
        /// 导出验证码短信历史信息
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetSMSVcodeHistoryDataTable(List<SMSVCode> list)
        {
            var table = new DataTable();
            table.Columns.Add("编号", typeof(string));
            table.Columns.Add("手机号码", typeof(string));
            table.Columns.Add("短信内容", typeof(string));
            table.Columns.Add("发送结果", typeof(string));
            table.Columns.Add("短信类型", typeof(string));
            table.Columns.Add("验证码", typeof(string));
            table.Columns.Add("发送时间", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["编号"] = gc.ID;
                row["手机号码"] = gc.Mobile;
                row["短信内容"] = gc.Content;
                row["发送结果"] = gc.SendResult;
                row["短信类型"] = gc.SMSType.Description();
                row["验证码"] = gc.VCode;
                row["发送时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                //添加行 
                table.Rows.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 导出退积分历史记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetReturnBonusHistoryDataTable(List<ReturnBonusHistory> list, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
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
            DataTable dt = new DataTable();
            dt.Columns.Add("退积分编号", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("消费时间", typeof(string));
            dt.Columns.Add("消费单号", typeof(string));
            dt.Columns.Add("消费金额", typeof(double));
            dt.Columns.Add("交易流水号", typeof(string));
            dt.Columns.Add("外部退货单号", typeof(string));
            dt.Columns.Add("Mallcoo单号", typeof(string));
            dt.Columns.Add("业态", typeof(string));
            dt.Columns.Add("商户ID", typeof(string));
            dt.Columns.Add("商户", typeof(string));
            dt.Columns.Add("退积分时间", typeof(string));
            dt.Columns.Add("退货金额", typeof(double));
            dt.Columns.Add("应退积分值", typeof(double));
            dt.Columns.Add("实退积分值", typeof(double));
            dt.Columns.Add("积分差价", typeof(double));
            dt.Columns.Add("操作人", typeof(string));
            dt.Columns.Add("退款渠道", typeof(string));
            dt.Columns.Add("补差提交", typeof(string));
            dt.Columns.Add("异步处理状态", typeof(string));
            dt.Columns.Add("异常提示", typeof(string));
            dt.Columns.Add("状态", typeof(string));

            if (list == null || list.Count == 0)
                return dt;

            foreach (var item in list)
            {
                DataRow dr = dt.NewRow();
                dr["退积分编号"] = item.ID.ToString();
                dr["会员卡号"] = item.CardNo;
                var mobile = item.Mobile;
                if (isSMobile)
                {
                    mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: true);
                }
                dr["手机号"] = mobile;
                dr["消费时间"] = item.TradeTime.HasValue ? item.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                dr["消费单号"] = item.TradeSerialNo;
                dr["消费金额"] = item.ConsumeAmount;
                dr["交易流水号"] = item.TradeSerialNo;
                dr["外部退货单号"] = item.ReturnSerialNo;
                dr["Mallcoo单号"] = item.TradeID;
                dr["业态"] = item.CommercialTypeName;
                dr["商户ID"] = item.ShopID.HasValue ? item.ShopID.Value.ToString() : "";
                dr["商户"] = item.ShopName;
                dr["退积分时间"] = item.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                dr["退货金额"] = item.ReturnAmount;
                dr["应退积分值"] = item.ComsumeBonus;
                dr["实退积分值"] = item.RealBonus;
                dr["积分差价"] = item.BonusAmountDifference;
                dr["操作人"] = item.Creator;
                dr["退款渠道"] = item.Channel.Description();
                dr["补差提交"] = item.IsBonusNeedDifference ? "待处理" : "已处理";
                dr["异步处理状态"] = item.BonusSyncState.Description();
                dr["异常提示"] = item.BonusSyncState == SyncState.Fail ? item.BonusErrMsg : "";
                dr["状态"] = Mc.ClientUser.MP.Business.DataDict.DataDict.StatusDictAll[item.Status];

                dt.Rows.Add(dr);
            }
            return dt;
        }
        /// 导出签到记录信息
        /// </summary>
        /// <param name="checkinrecordlist"></param>
        /// <returns></returns>
        public static DataTable GetCheckinRecordExcelDataTable(IEnumerable<CheckInRecord> checkinrecordlist, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser)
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
            dt.Columns.Add("签到时间", typeof(string));
            dt.Columns.Add("会员卡号", typeof(string));
            dt.Columns.Add("用户昵称", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("连续签到天数", typeof(string));
            dt.Columns.Add("设置奖励", typeof(string));
            dt.Columns.Add("奖励领取情况", typeof(string));
            dt.Columns.Add("奖励发放情况", typeof(string));

            if (checkinrecordlist != null)
            {
                foreach (var item in checkinrecordlist)
                {
                    DataRow dr = dt.NewRow();
                    dr["签到时间"] = item.CheckinTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    dr["会员卡号"] = item.CardNo;
                    var nickName = item.NickName;
                    if (isSNickName)
                    {
                        nickName = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(item.NickName, 1, 0, isReplace: true);
                    }
                    dr["用户昵称"] = nickName;
                    var mobile = item.Mobile;
                    if (isSMobile)
                    {
                        mobile = Mc.ClientUser.Util.Common.ReplaceWithSpecialChars(item.Mobile, 3, 4, isReplace: true);
                    }
                    dr["手机号"] = mobile;
                    dr["连续签到天数"] = item.ContinuousDayCount;
                    var reward = "";
                    if (item.RewardType.HasValue)
                    {
                        if (item.RewardType == RewardType.Bonus)
                        {
                            reward = "积分（" + item.Points + "）";
                        }
                        else if (item.RewardType == RewardType.CardVoucher)
                        {
                            reward = item.CouponRewardTitle + "（" + item.CouponCount + "张）";
                        }
                        else if (item.RewardType == RewardType.Lottery)
                        {
                            reward = item.LotteryName + "（" + item.LotteryCount + "次）";
                        }
                    }
                    dr["设置奖励"] = reward;
                    var getstatus = "";
                    if (item.GetStatus == 1)
                    {
                        getstatus = "已领取";
                    }
                    else if (item.GetStatus == 2)
                    {
                        getstatus = "未领取";
                    }
                    dr["奖励领取情况"] = getstatus;
                    var givestatus = "";
                    if (item.GiveStatus == 1)
                    {
                        givestatus = "发放成功";
                    }
                    else if (item.GiveStatus == 2)
                    {
                        givestatus = "发放失败";
                    }
                    dr["奖励发放情况"] = givestatus;
                    dt.Rows.Add(dr);
                }
            }
            return dt;
        }

        /// <summary>
        /// 导出用户信息Temp
        /// </summary>
        /// <param name="userList"></param>
        /// <returns></returns>
        public static DataTable GetUserExcelDataTableTemp(IEnumerable<Mall.Entity.User> userList, IEnumerable<UserSNSInfo> userSNSInfoList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("昵称", typeof(string));
            dt.Columns.Add("手机号码", typeof(string));
            dt.Columns.Add("注册时间", typeof(string));
            dt.Columns.Add("注册渠道", typeof(string));
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("OpenID", typeof(string));
            dt.Columns.Add("用户密码", typeof(string));

            if (userList != null)
            {
                foreach (var user in userList)
                {
                    DataRow dr = dt.NewRow();
                    dr["昵称"] = user.NickName;
                    dr["手机号码"] = user.Mobile;
                    dr["注册时间"] = user.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                    string qudao = "";
                    if (user.DataSource.HasValue)
                    {
                        switch (user.DataSource)
                        {
                            case DataSource.Android:
                                qudao = "安卓";
                                break;
                            case DataSource.IOS:
                                qudao = "苹果";
                                break;
                            case DataSource.Web:
                                qudao = "网站";
                                break;
                            case DataSource.ShopDevice:
                                qudao = "商家设备";
                                break;
                            case DataSource.Weixin:
                                qudao = "微信接口";
                                break;
                            case DataSource.Portal:
                                qudao = "Portal";
                                break;
                        }
                    }
                    dr["注册渠道"] = qudao;
                    dr["用户ID"] = user.ID;
                    if (userSNSInfoList != null && userSNSInfoList.Count() > 0)
                    {
                        dr["OpenID"] = userSNSInfoList.Where(x => x.UserID == user.ID).Select(x => x.OauthID).FirstOrDefault();
                    }
                    dr["用户密码"] = user.Pwd;

                    dt.Rows.Add(dr);
                }
            }
            return dt;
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
                            var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", WebConfig.SiteDomain_Current_ExportPhoto, gc.ID, gc.MallID, item);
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
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出自研AI识别详细信息
        /// </summary>
        /// <returns></returns>
        public static DataTable GetMcPosTicketSelfDevAIDataTable(List<OcrBasic> list)
        {
            var maxlength = 31000;
            var table = new DataTable();
            table.Columns.Add("商场编号", typeof(string));
            table.Columns.Add("识别流水号", typeof(string));
            table.Columns.Add("识别图片地址", typeof(string));
            table.Columns.Add("格式化文本", typeof(string));
            table.Columns.Add("识别原数据", typeof(string));
            table.Columns.Add("识别结果", typeof(string));
            table.Columns.Add("识别日期", typeof(string));
            table.Columns.Add("耗时（毫秒）", typeof(string));
            table.Columns.Add("耗时", typeof(string));
            table.Columns.Add("识别来源", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["商场编号"] = gc.MallID;
                row["识别流水号"] = gc.TraceID;
                row["识别图片地址"] = gc.ImageUrl;
                row["格式化文本"] = getMaxString(gc.OcrRecognize, maxlength);
                row["识别原数据"] = getMaxString(JsonConvert.SerializeObject(gc.OcrEvaluationOrigin), maxlength);
                row["识别结果"] = getMaxString(JsonConvert.SerializeObject(gc.OcrEvaluationResult), maxlength);
                row["识别日期"] = gc.CreatedOn.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["耗时（毫秒）"] = gc.Duration.ToString();
                row["耗时"] = gc.DurationHuman;
                row["识别来源"] = gc.DataSource.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出抽样复审信息
        /// </summary>
        /// <returns></returns>
        public static DataTable GetMcPosTicketReVerifyDataTable(List<MallReceiptSampleReVerifyRecord> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("关联ID", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("消费金额", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户Code", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("设备ID", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("回复原因(驳回)", typeof(string));
            table.Columns.Add("拍照积分状态", typeof(string));
            table.Columns.Add("拍照积分提交时间", typeof(string));
            table.Columns.Add("与复审消费时间是否相等", typeof(string));
            table.Columns.Add("与复审金额是否相等", typeof(string));
            table.Columns.Add("与复审商户是否相等", typeof(string));
            table.Columns.Add("与复审交易流水号是否相等", typeof(string));
            table.Columns.Add("与复审设备ID是否相等", typeof(string));
            table.Columns.Add("与复审回复原因(驳回)是否相等", typeof(string));
            table.Columns.Add("与复审小票审核状态是否相等", typeof(string));
            table.Columns.Add("复审消费时间", typeof(string));
            table.Columns.Add("复审消费金额", typeof(string));
            table.Columns.Add("复审商家ID", typeof(string));
            table.Columns.Add("复审商家名称", typeof(string));
            table.Columns.Add("复审交易流水号", typeof(string));
            table.Columns.Add("复审设备ID", typeof(string));
            table.Columns.Add("复审回复原因(驳回)", typeof(string));
            table.Columns.Add("复审拍照积分状态", typeof(string));
            table.Columns.Add("审核人", typeof(string));
            table.Columns.Add("审核时间", typeof(string));
            table.Columns.Add("抽样复审状态", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["商场ID"] = gc.MallID.ToString();
                row["关联ID"] = gc.RefID.ToString();
                row["消费时间"] = gc.TradeTime.HasValue ? gc.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["消费金额"] = gc.Amount.ToString();
                row["商户ID"] = gc.ShopID;
                row["商户Code"] = gc.ShopCode;
                row["商户名称"] = gc.ShopName;
                row["设备ID"] = gc.DeviceID;
                row["交易流水号"] = gc.SerialNo;
                row["回复原因(驳回)"] = gc.RVReplyReason;
                row["拍照积分状态"] = gc.PosTicketBonusStatus.GetDesc();
                row["拍照积分提交时间"] = gc.PosTicketBonusCreateTime > DateTime.MinValue ? gc.PosTicketBonusCreateTime.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["与复审消费时间是否相等"] = gc.TradeTimeIsEqual ? "是" : "否";
                row["与复审金额是否相等"] = gc.AmountIsEqual ? "是" : "否";
                row["与复审商户是否相等"] = gc.ShopIsEqual ? "是" : "否";
                row["与复审交易流水号是否相等"] = gc.SerialNoIsEqual ? "是" : "否";
                row["与复审设备ID是否相等"] = gc.DeviceIDIsEqual ? "是" : "否";
                row["与复审回复原因(驳回)是否相等"] = gc.RVReplyReasonIsEqual ? "是" : "否";
                row["与复审小票审核状态是否相等"] = gc.PosTicketBonusStatusIsEqual ? "是" : "否";
                row["复审消费时间"] = gc.AuditTradeTime.HasValue ? gc.AuditTradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["复审消费金额"] = gc.AuditAmount;
                row["复审商家ID"] = gc.AuditShopID;
                row["复审商家名称"] = gc.AuditShopName;
                row["复审交易流水号"] = gc.AuditSerialNo;
                row["复审设备ID"] = gc.AuditDeviceID;
                row["复审回复原因(驳回)"] = gc.AuditRVReplyReason;
                row["复审拍照积分状态"] = gc.AuditPosTicketBonusStatus.GetDesc();

                row["审核人"] = gc.Approver;
                row["审核时间"] = gc.ApproverTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["抽样复审状态"] = gc.ReceiptSampleReVerifyStatus.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        private static string getMaxString(string text, int maxlength)
        {
            if (!string.IsNullOrEmpty(text) && text.Length > maxlength)
                return text.Substring(0, maxlength);
            return text;
        }
        /// <summary>
        /// 导出客服台积分列表
        /// </summary>
        /// <returns></returns>
        public static DataTable GetCsTicketBonusDataTable(List<CsTicketBonus> list, List<Mall.Entity.Shop> shoplist, Mc.MPUserIdentity.ContractModel.CMSUserSModel cmsUser, bool isHidePhotoUrlExport,bool isOpenCsTicketBonusReceiptDiscern)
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
                                var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", WebConfig.SiteDomain_Current_ExportPhoto, gc.ID, gc.MallID, item);
                                photoValue += string.IsNullOrEmpty(src) ? "" : src + "\r\n";
                            }
                        }
                    }
                    if (string.IsNullOrWhiteSpace(photoValue) && !string.IsNullOrWhiteSpace(gc.CsTicketPhoto))
                    {
                        //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(gc.CsTicketPhoto, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", WebConfig.SiteDomain_Current_ExportPhoto, gc.ID, gc.MallID, gc.CsTicketPhoto);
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
                if (isOpenCsTicketBonusReceiptDiscern)
                {
                    row["是否为AI小票识别"] = gc.IsReceiptDiscern ? "是" : "否";
                }
                
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出商户规则
        /// </summary>
        /// <returns></returns>
        public static DataTable GetRVShopRuleDataTable(List<RVShopRuleConfig> list, List<Mc.Mall.Entity.Shop> shopList)
        {
            var table = new DataTable();
            table.Columns.Add("商场id", typeof(long));
            table.Columns.Add("商户id", typeof(long));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("商户状态", typeof(string));
            table.Columns.Add("商户积分类型", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("金额限制（不超过）", typeof(double));
            table.Columns.Add("金额限制（不超过）-类型", typeof(string));
            table.Columns.Add("金额限制（不超过）-规则描述", typeof(string));
            table.Columns.Add("金额限制（超过）", typeof(double));
            table.Columns.Add("金额限制（超过）-类型", typeof(string));
            table.Columns.Add("金额限制（超过）-规则描述", typeof(string));
            table.Columns.Add("流水号去重", typeof(string));
            table.Columns.Add("流水号位数限制", typeof(int));
            table.Columns.Add("积分规则指引（用户侧）", typeof(string));
            table.Columns.Add("（不）可积分票类型定义", typeof(string));
            table.Columns.Add("（不）计入积分金额类型定义", typeof(string));
            table.Columns.Add("消费金额取值", typeof(string));
            table.Columns.Add("消费时间取值", typeof(string));
            table.Columns.Add("流水号取值", typeof(string));
            for (int i = 1; i < 6; i++)
            {
                table.Columns.Add("可积分小票图片" + i, typeof(string));
                table.Columns.Add("可积分小票" + i + "模版编号", typeof(string));
            }
            for (int i = 1; i < 6; i++)
            {
                table.Columns.Add("不可积分小票图片" + i, typeof(string));
                table.Columns.Add("不可积分小票" + i + "模版编号", typeof(string));
            }
            for (int i = 1; i < 6; i++)
            {
                table.Columns.Add("商户小票指引(用户侧)" + i, typeof(string));
                table.Columns.Add("商户小票指引(用户侧)" + i + "备注", typeof(string));
            }
            foreach (var gc in list)
            {
                try
                {
                    DataRow row = table.NewRow();
                    row["商场id"] = gc.MallID;
                    row["商户id"] = gc.ShopID;
                    if (shopList?.Count > 0)
                    {
                        var shop = shopList.FirstOrDefault(t => t.ID == gc.ShopID);
                        if (shop != null)
                        {
                            row["商户名称"] = shop.Name;
                            row["商户状态"] = shop.Status.Description();
                        }
                    }

                    row["商户积分类型"] = gc.ShopBonusType == 0 ? ShopBonusType.AutoBonus.GetDesc() : gc.ShopBonusType.GetDesc();
                    row["状态"] = gc.IsEnable ? "启用" : "禁用";
                    row["金额限制（不超过）"] = gc.NoMoreLimitAmonut;
                    row["金额限制（不超过）-类型"] = gc.NoMoreShopBonusType == 0 ? ShopBonusRuleType.NotInvoiceBonus.GetDesc() : gc.NoMoreShopBonusType.GetDesc();
                    row["金额限制（不超过）-规则描述"] = gc.NoMoreLimitAmonutDesc;
                    row["金额限制（超过）"] = gc.MoreLimitAmonut;
                    row["金额限制（超过）-类型"] = gc.MoreShopBonusType == 0 ? ShopBonusRuleType.NotInvoiceBonus.GetDesc() : gc.MoreShopBonusType.GetDesc();
                    row["金额限制（超过）-规则描述"] = gc.MoreLimitAmonutDesc;
                    row["流水号去重"] = gc.IsSerialNumRemoveDuplicate ? "开启" : "关闭";
                    row["积分规则指引（用户侧）"] = string.IsNullOrEmpty(gc.BonusRuleGuideDefinition) ? "" : gc.BonusRuleGuideDefinition.Replace("\r\n", "\n");
                    row["（不）可积分票类型定义"] = string.IsNullOrEmpty(gc.BonusTicketTypeDefinition) ? "" : gc.BonusTicketTypeDefinition.Replace("\r\n", "\n");
                    row["（不）计入积分金额类型定义"] = string.IsNullOrEmpty(gc.IncludedBonusAmountTypeDefinition) ? "" : gc.IncludedBonusAmountTypeDefinition.Replace("\r\n", "\n");
                    row["消费金额取值"] = string.IsNullOrEmpty(gc.ConsumeAmountDefinition) ? "" : gc.ConsumeAmountDefinition.Replace("\r\n", "\n");
                    row["消费时间取值"] = string.IsNullOrEmpty(gc.ConsumeTimeDefinition) ? "" : gc.ConsumeTimeDefinition.Replace("\r\n", "\n");
                    row["流水号取值"] = string.IsNullOrEmpty(gc.SerialNumberDefinition) ? "" : gc.SerialNumberDefinition.Replace("\r\n", "\n");
                    row["流水号位数限制"] = gc.SerialNumLimit;
                    if (gc.ShopCanBonusReceiptList != null && gc.ShopCanBonusReceiptList.Count > 0)
                    {
                        var canTempList = gc.ShopCanBonusReceiptList.OrderBy(x => x.ID).ToList();
                        for (int i = 1; i <= canTempList.Count; i++)
                        {
                            var photoUrl = canTempList[i - 1].Thumbnail;
                            if (!string.IsNullOrEmpty(photoUrl))
                            {
                                var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photoUrl, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                row["可积分小票图片" + i] = src;
                            }
                            row["可积分小票" + i + "模版编号"] = canTempList[i - 1].TemplateNumber;
                        }
                    }
                    if (gc.ShopNoBonusReceiptList != null && gc.ShopNoBonusReceiptList.Count > 0)
                    {
                        var noTempList = gc.ShopNoBonusReceiptList.OrderBy(x => x.ID).ToList();
                        for (int i = 1; i <= noTempList.Count; i++)
                        {
                            var photoUrl = noTempList[i - 1].Thumbnail;
                            if (!string.IsNullOrEmpty(photoUrl))
                            {
                                var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photoUrl, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                row["不可积分小票图片" + i] = src;
                            }
                            row["不可积分小票" + i + "模版编号"] = noTempList[i - 1].TemplateNumber;
                        }
                    }
                    if (gc.ShopTicketGuideList != null && gc.ShopTicketGuideList.Count > 0)
                    {
                        var noTempList = gc.ShopTicketGuideList.OrderBy(x => x.ID).ToList();
                        for (int i = 1; i <= noTempList.Count; i++)
                        {
                            var photoUrl = noTempList[i - 1].Thumbnail;
                            if (!string.IsNullOrEmpty(photoUrl))
                            {
                                var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photoUrl, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                row["商户小票指引(用户侧)" + i] = src;
                            }
                            row["商户小票指引(用户侧)" + i + "备注"] = noTempList[i - 1].ShopTicketGuideRemark;
                        }
                    }
                    //添加行 
                    table.Rows.Add(row);
                }
                catch (Exception ex)
                {
                    continue;
                }
            }

            return table;
        }
        /// <summary>
        /// 猫酷众包-导出拍照积分列表
        /// </summary>
        /// <returns></returns>
        public static DataTable GetMcPosTicketBonusDataTable(List<PosTicketBonus> list, List<ReceiptDiscernResult> rdList)
        {
            var table = new DataTable();
            table.Columns.Add("拍照积分单ID", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("消费金额", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("获得积分", typeof(string));
            table.Columns.Add("申请提交时间", typeof(string));
            table.Columns.Add("审核状态", typeof(string));
            table.Columns.Add("审批时间", typeof(string));
            table.Columns.Add("处理时间", typeof(string));
            table.Columns.Add("失败原因", typeof(string));
            table.Columns.Add("驳回类型", typeof(string));
            table.Columns.Add("驳回原因", typeof(string));
            table.Columns.Add("驳回描述", typeof(string));
            table.Columns.Add("Pos机号", typeof(string));
            table.Columns.Add("Pos小票图片", typeof(string));
            table.Columns.Add("整体置信度", typeof(string));
            table.Columns.Add("模板编号", typeof(string));
            table.Columns.Add("模板置信度", typeof(string));
            table.Columns.Add("AI消费时间", typeof(string));
            table.Columns.Add("时间置信度", typeof(string));
            table.Columns.Add("AI消费金额", typeof(string));
            table.Columns.Add("金额置信度", typeof(string));
            table.Columns.Add("AI商户名称", typeof(string));
            table.Columns.Add("商户编号", typeof(string));
            table.Columns.Add("商户置信度", typeof(string));
            table.Columns.Add("AI交易流水号", typeof(string));
            table.Columns.Add("交易流水号置信度", typeof(string));
            table.Columns.Add("审核方式", typeof(string));
            table.Columns.Add("票据类型", typeof(string));
            table.Columns.Add("识别异常类型", typeof(string));
            table.Columns.Add("图片评分", typeof(string));
            table.Columns.Add("是否本商场小票", typeof(string));
            table.Columns.Add("不可积分类型", typeof(string));
            table.Columns.Add("AI商户ID", typeof(string));
            table.Columns.Add("指派介入", typeof(string));
            table.Columns.Add("小票识别流水号", typeof(string));
            table.Columns.Add("数据来源", typeof(string));

            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["拍照积分单ID"] = gc.ID;
                row["商场名称"] = gc.MallName;
                row["商场ID"] = gc.MallID;
                row["消费时间"] = gc.TradeTime.HasValue ? gc.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["消费金额"] = gc.Amount;
                row["商户ID"] = gc.ShopID.HasValue ? gc.ShopID.Value.ToString() : "";
                row["商户名称"] = gc.ShopName;
                row["交易流水号"] = gc.SerialNo;
                row["获得积分"] = gc.Bonus;
                row["申请提交时间"] = gc.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["指派介入"] = gc.RVApprovedActionRole.Description();
                row["审核状态"] = DataDict.PosTicketBonusStatusDict[gc.Status];
                row["审批时间"] = gc.ApprovedTime.HasValue ? gc.ApprovedTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["处理时间"] = gc.VerifyTime.HasValue ? gc.VerifyTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["失败原因"] = gc.VerifyMsg;
                row["驳回类型"] = gc.RVReplyMaxType.Description();
                row["驳回原因"] = gc.RVReplyReason;
                row["驳回描述"] = gc.Reason;
                row["Pos机号"] = gc.DeviceID;
                string photoValue = "";
                if (gc.PosTicketPhotoList != null && gc.PosTicketPhotoList.Count > 0)
                {
                    foreach (var item in gc.PosTicketPhotoList)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            //var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(Mc.ClientUser.MP.WebSite.WebConfig.img_folder + "/" + item, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                            var src = string.Format("{0}Pos/GetImage/{1}?mallID={2}&photo={3}&photoWidth=0&photoHeight=0", WebConfig.SiteDomain_Current_ExportPhoto, gc.ID, gc.MallID, item);
                            photoValue += string.IsNullOrEmpty(src) ? "" : src + "\r\n";
                        }
                    }
                }
                row["Pos小票图片"] = photoValue;
                var rdResult = rdList.FirstOrDefault(t => t.RefID == gc.ID);
                if (rdResult != null)
                {
                    row["整体置信度"] = rdResult.WholeConfidence;
                    row["模板编号"] = rdResult.TemplateNumber;
                    row["模板置信度"] = rdResult.ReceiptTemplateConfidence;

                    row["票据类型"] = rdResult.TemplateType;
                    row["识别异常类型"] = rdResult.Reason;
                    row["图片评分"] = rdResult.PicScore != 0 ? rdResult.PicScore.ToString() : "";
                    row["是否本商场小票"] = rdResult.HasMall;
                    row["不可积分类型"] = rdResult.StopType;

                    if (rdResult.OcrDataList != null && rdResult.OcrDataList.Count > 0)
                    {
                        foreach (var orc in rdResult.OcrDataList)
                        {
                            if (orc.Key == "date")
                            {
                                row["AI消费时间"] = orc.Value;
                                row["时间置信度"] = orc.Confidence;
                            }
                            if (orc.Key == "money")
                            {
                                row["AI消费金额"] = orc.Value;
                                row["金额置信度"] = orc.Confidence;
                            }
                            if (orc.Key == "shop")
                            {
                                row["AI商户ID"] = orc.RefID;
                                row["AI商户名称"] = orc.Value;
                                row["商户编号"] = orc.Code;
                                row["商户置信度"] = orc.Confidence;
                            }
                            if (orc.Key == "no")
                            {
                                row["AI交易流水号"] = orc.Value;
                                row["交易流水号置信度"] = orc.Confidence;
                            }
                        }
                    }
                    else
                    {
                        row["AI消费时间"] = "";
                        row["时间置信度"] = "";
                        row["AI消费金额"] = "";
                        row["金额置信度"] = "";
                        row["AI商户ID"] = "";
                        row["AI商户名称"] = "";
                        row["商户编号"] = "";
                        row["商户置信度"] = "";
                        row["AI交易流水号"] = "";
                    }
                }
                else
                {
                    row["整体置信度"] = "";
                    row["模板编号"] = "";
                    row["模板置信度"] = "";
                    row["AI消费时间"] = "";
                    row["时间置信度"] = "";
                    row["AI消费金额"] = "";
                    row["金额置信度"] = "";
                    row["AI商户ID"] = "";
                    row["AI商户名称"] = "";
                    row["商户编号"] = "";
                    row["商户置信度"] = "";
                    row["AI交易流水号"] = "";
                    row["交易流水号置信度"] = "";
                    row["票据类型"] = "";
                    row["识别异常类型"] = "";
                    row["图片评分"] = "";
                    row["是否本商场小票"] = "";
                    row["不可积分类型"] = "";
                }
                row["审核方式"] = gc.IsInvoiceAutomaticPass ? "自动" : "手动";
                row["小票识别流水号"] = gc.ReceiptSerialNo;
                row["数据来源"] = gc.DataSource.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }
            return table;
        }

        /// <summary>
        /// 定制导出用户信息
        /// </summary>
        /// <param name="userList"></param>
        /// <returns></returns>
        public static DataTable GetUserProjectExcelDataTable(IEnumerable<ClientUser.Entity.MallCard> mallCardList, IEnumerable<Mall.Entity.User> userList, IEnumerable<UserSNSInfo> userSNSInfoList)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("用户ID", typeof(string));
            dt.Columns.Add("用户昵称", typeof(string));
            dt.Columns.Add("OpenID", typeof(string));
            dt.Columns.Add("手机号", typeof(string));
            dt.Columns.Add("注册日期", typeof(string));
            dt.Columns.Add("最后修改", typeof(string));
            dt.Columns.Add("状态", typeof(string));
            dt.Columns.Add("绑定时间", typeof(string));

            if (mallCardList != null && userList != null)
            {
                foreach (var mallcard in mallCardList)
                {
                    var user = userList.FirstOrDefault(t => t.ID == mallcard.UID);
                    if (user != null)
                    {
                        DataRow dr = dt.NewRow();
                        dr["用户ID"] = user.ID;
                        dr["用户昵称"] = user.NickName;
                        if (userSNSInfoList != null && userSNSInfoList.Count() > 0)
                        {
                            dr["OpenID"] = userSNSInfoList.Where(x => x.UserID == user.ID).Select(x => x.OauthID).FirstOrDefault();
                        }
                        dr["手机号"] = user.Mobile;
                        dr["注册日期"] = user.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["最后修改"] = user.UpdateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dr["状态"] = user.Status.Description();
                        dr["绑定时间"] = mallcard.CreateTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                        dt.Rows.Add(dr);
                    }
                }
            }
            return dt;
        }

        /// <summary>
        /// 猫酷众包-导出拍照积分列表
        /// </summary>
        /// <returns></returns>
        public static DataTable GetMcReceiptVerifyRecordDataTable(List<ReceiptVerifyRecord> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("拍照积分单ID", typeof(string));
            table.Columns.Add("小票上传时间", typeof(string));
            table.Columns.Add("审核开始时间", typeof(string));
            table.Columns.Add("审核完成/关闭时间", typeof(string));
            table.Columns.Add("审核类型", typeof(string));
            table.Columns.Add("耗时", typeof(string));
            table.Columns.Add("状态", typeof(string));
            table.Columns.Add("驳回原因", typeof(string));
            table.Columns.Add("处理后状态", typeof(string));
            table.Columns.Add("处理后驳回原因", typeof(string));
            table.Columns.Add("审核人", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("消费金额", typeof(string));
            table.Columns.Add("消费商户名称", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户自定义编号", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("Pos机编号", typeof(string));
            table.Columns.Add("驳回描述", typeof(string));
            foreach (var gc in list)
            {
                DataRow row = table.NewRow();
                row["商场名称"] = gc.MallName;
                row["商场ID"] = gc.MallID;
                row["拍照积分单ID"] = gc.PosTicketBonusID;
                row["小票上传时间"] = gc.PosTicketBonusUploadTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["审核开始时间"] = gc.ApprovedStartTime.HasValue ? gc.ApprovedStartTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["审核完成/关闭时间"] = gc.ApprovedEndTime.HasValue ? gc.ApprovedEndTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["审核类型"] = gc.ReceiptVerifyType.Description();

                DateTime currentTime = DateTime.Now;
                string timeStr = "";
                if (gc.ApprovedStartTime.HasValue)
                {
                    TimeSpan time;
                    if (gc.ApprovedEndTime.HasValue)
                    {
                        time = gc.ApprovedEndTime.Value.Subtract(gc.ApprovedStartTime.Value);
                    }
                    else
                    {
                        time = currentTime.Subtract(gc.ApprovedStartTime.Value);
                    }

                    if (time.Days > 0)
                    {
                        timeStr += string.Format("{0}天", time.Days);
                    }
                    if (time.Hours > 0)
                    {
                        timeStr += string.Format("{0}小时", time.Hours);
                    }
                    if (time.Minutes > 0)
                    {
                        timeStr += string.Format("{0}分钟", time.Minutes);
                    }
                    if (time.Seconds > 0)
                    {
                        timeStr += string.Format("{0}秒", time.Seconds);
                    }

                }

                row["耗时"] = timeStr;
                row["状态"] = gc.ReceiptVerifyStatus.Description();
                row["驳回原因"] = gc.RVReplyReason;
                row["处理后状态"] = gc.FinalReceiptVerifyStatus.Description();
                row["处理后驳回原因"] = gc.FinalRVReplyReason;
                row["审核人"] = gc.Creator;
                row["消费时间"] = gc.TradeTime.HasValue ? gc.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["消费金额"] = gc.Amount;
                row["消费商户名称"] = gc.ShopName;
                row["商户ID"] = gc.ShopID.HasValue ? gc.ShopID.Value.ToString() : "";
                row["商户自定义编号"] = "";
                row["交易流水号"] = gc.SerialNo;
                row["Pos机编号"] = gc.DeviceID;
                row["驳回描述"] = gc.RejectReason;

                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }


        /// <summary>
        /// 导出消费积分审计记录列表
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetConsBonusAuditRecordDataTable(List<ConsumeBonusAuditRecord> list)
        {
            var table = new DataTable();
            table.Columns.Add("消费积分记录ID", typeof(string));
            table.Columns.Add("消费审计任务ID", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("用户ID", typeof(string));
            table.Columns.Add("手机号", typeof(string));
            table.Columns.Add("积分时间", typeof(string));
            table.Columns.Add("积分渠道", typeof(string));
            table.Columns.Add("获得积分", typeof(string));
            table.Columns.Add("审计结果", typeof(string));
            table.Columns.Add("商户", typeof(string));
            table.Columns.Add("ShopCode", typeof(string));
            table.Columns.Add("ShopID", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("消费小票图片", typeof(string));
            table.Columns.Add("金额", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("审计商户", typeof(string));
            table.Columns.Add("审计商户ID", typeof(string));
            table.Columns.Add("审计交易流水号", typeof(string));
            table.Columns.Add("审计金额", typeof(string));
            table.Columns.Add("审计消费时间", typeof(string));
            table.Columns.Add("补充错误", typeof(string));
            table.Columns.Add("审计人", typeof(string));
            table.Columns.Add("审计时间", typeof(string));

            foreach (var cons in list)
            {
                DataRow row = table.NewRow();
                row["消费积分记录ID"] = cons.ConsBonusHistoryID;
                row["消费审计任务ID"] = cons.TaskID;
                row["商场ID"] = cons.MallID;
                row["用户ID"] = cons.UserID;
                row["手机号"] = cons.Mobile;
                row["积分时间"] = cons.BonusTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                row["积分渠道"] = cons.ConsBonusOrigin.Description();
                row["商户"] = cons.ShopName;
                row["ShopCode"] = cons.ShopCode;
                row["ShopID"] = cons.ShopID.HasValue ? cons.ShopID.Value.ToString() : ""; ;
                row["获得积分"] = cons.Bonus > 0 ? cons.Bonus.ToString() : "";
                row["审计结果"] = cons.AuditResult.Description();
                row["交易流水号"] = cons.TradeSerialNo;

                string photoValue = "";
                if (cons.ConsumePhotoList?.Count > 0)
                {
                    foreach (var item in cons.ConsumePhotoList)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            var src = "";
                            if (item.StartsWith("http://") || item.StartsWith("https://") || item.StartsWith("//"))
                            {
                                src = item;
                            }
                            else
                            {
                                src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item, 540, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                            }
                            src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                            photoValue += string.IsNullOrEmpty(src) ? "" : "\r\n" + src;
                        }
                    }
                }
                row["消费小票图片"] = photoValue;
                row["金额"] = cons.Amount > 0 ? cons.Amount.ToString() : "";
                row["消费时间"] = cons.TradeTime.HasValue ? cons.TradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["审计商户"] = cons.AuditShopName;
                row["审计商户ID"] = cons.AuditShopID;
                row["审计消费时间"] = cons.AuditTradeTime.HasValue ? cons.AuditTradeTime.Value.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["审计交易流水号"] = cons.AuditTradeSerialNo;
                row["审计金额"] = cons.AuditAmount > 0 ? cons.AuditAmount.ToString() : "";
                row["补充错误"] = cons.AuditErrorTypeNameList?.Count > 0 ? string.Join(",", cons.AuditErrorTypeNameList.ToArray()) : "";
                row["审计人"] = cons.Auditor;
                row["审计时间"] = cons.AuditTime.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }

        /// <summary>
        /// 导出商户识别模版
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOCRShopTemplateDataTable(List<Entity.OCRTemplate.OcrShopTemplateRecord> list)
        {
            var table = new DataTable();
            table.Columns.Add("out_merchant_name", typeof(string));
            table.Columns.Add("out_merchant_code", typeof(double));
            table.Columns.Add("template_code", typeof(string));
            table.Columns.Add("market_code", typeof(double));
            table.Columns.Add("out_merchant_alias", typeof(string));
            table.Columns.Add("out_merchant_alias2", typeof(string));
            table.Columns.Add("template_divide", typeof(string));
            table.Columns.Add("invoice_alias", typeof(string));
            table.Columns.Add("independent_template", typeof(double));
            table.Columns.Add("trade_no_out", typeof(double));
            table.Columns.Add("trade_no_prefix", typeof(string));
            table.Columns.Add("trade_no_type", typeof(double));
            table.Columns.Add("trade_no_advcomp", typeof(string));
            table.Columns.Add("trade_no_start", typeof(double));
            table.Columns.Add("trade_no_base_len", typeof(double));
            table.Columns.Add("trade_no_min_len", typeof(double));
            table.Columns.Add("trade_amount_prefix", typeof(string));
            table.Columns.Add("trade_amount_max", typeof(decimal));
            table.Columns.Add("trade_amount_min", typeof(decimal));
            table.Columns.Add("trade_amount_num_type", typeof(double));
            table.Columns.Add("trade_date_prefix", typeof(string));
            table.Columns.Add("trade_time_prefix", typeof(string));
            table.Columns.Add("trade_date_tpl", typeof(string));
            table.Columns.Add("trade_time_tpl", typeof(string));
            table.Columns.Add("trade_time_reverse", typeof(double));
            table.Columns.Add("trade_date_reverse", typeof(double));
            table.Columns.Add("trade_time_zero", typeof(double));
            table.Columns.Add("trade_time_zero_default", typeof(string));
            table.Columns.Add("market_alias", typeof(string));
            table.Columns.Add("risk_alias", typeof(string));
            table.Columns.Add("invalid_alias", typeof(string));
            table.Columns.Add("status_text", typeof(string));

            foreach (var item in list)
            {
                var cons = item.ToSpec();
                var row = table.NewRow();
                row["out_merchant_name"] = cons.ShopName;
                row["out_merchant_code"] = cons.ShopID;
                row["template_code"] = cons.TemplateCode;
                row["market_code"] = cons.MallID;
                row["out_merchant_alias"] = cons.ShopAlias;
                row["out_merchant_alias2"] = cons.ShopAlias2;
                row["template_divide"] = cons.TemplateDivide;
                row["invoice_alias"] = cons.InvoiceAlias;
                row["independent_template"] = cons.TemplateIndependent;
                row["trade_no_out"] = cons.TradeNoOut;
                row["trade_no_prefix"] = cons.TradeNoPrefix;
                row["trade_no_type"] = cons.TradeNoType;
                row["trade_no_advcomp"] = cons.TradeNoAdvcomp;
                row["trade_no_start"] = cons.TradeNoStart;
                row["trade_no_base_len"] = cons.TradeNoBaseLen;
                row["trade_no_min_len"] = cons.TradeNoMinLen;
                row["trade_amount_prefix"] = cons.TradeAmountPrefix;
                row["trade_amount_max"] = cons.TradeAmountMax;
                row["trade_amount_min"] = cons.TradeAmountMin;
                row["trade_amount_num_type"] = cons.TradeAmountNumType;
                row["trade_date_prefix"] = cons.TradeDatePrefix;
                row["trade_time_prefix"] = cons.TradeTimePrefix;
                row["trade_date_tpl"] = cons.TradeDateTpl;
                row["trade_time_tpl"] = cons.TradeTimeTpl;
                row["trade_time_reverse"] = cons.TradeTimeReverse;
                row["trade_date_reverse"] = cons.TradeDateReverse;
                row["trade_time_zero"] = cons.TradeTimeZero;
                row["trade_time_zero_default"] = cons.TradeTimeZeroDefault;
                row["market_alias"] = cons.MallAlias;
                row["risk_alias"] = cons.RiskAlias;
                row["invalid_alias"] = cons.InvalidAlias;
                row["status_text"] = cons.Status.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出AI识别明细记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOCRDiscernResultDataTable(List<Entity.OCRTemplate.OcrDiscernResultDetail> list, List<OcrBasic> ocrBasicList)
        {
            var table = new DataTable();
            table.Columns.Add("拍照积分单ID", typeof(string));
            table.Columns.Add("小票识别流水号", typeof(string));
            table.Columns.Add("申请提交时间", typeof(string));
            table.Columns.Add("商场名称", typeof(string));
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("消费时间", typeof(string));
            table.Columns.Add("消费金额", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("交易流水号", typeof(string));
            table.Columns.Add("审核方式", typeof(string));
            table.Columns.Add("审核状态", typeof(string));
            table.Columns.Add("驳回类型", typeof(string));
            table.Columns.Add("驳回原因", typeof(string));
            table.Columns.Add("Pos小票图片", typeof(string));
            table.Columns.Add("整体置信度", typeof(double));
            table.Columns.Add("AI商户名称", typeof(string));
            table.Columns.Add("AI商户ID", typeof(string));
            table.Columns.Add("商户detail", typeof(string));
            table.Columns.Add("商户输出有效性", typeof(string));
            table.Columns.Add("商户输出正确性", typeof(string));
            table.Columns.Add("AI票据类型", typeof(string));
            table.Columns.Add("AI模板编号", typeof(string));
            table.Columns.Add("AI消费时间", typeof(string));
            table.Columns.Add("时间日期detail", typeof(string));
            table.Columns.Add("消费日期输出有效性", typeof(string));
            table.Columns.Add("消费日期输出正确性", typeof(string));
            table.Columns.Add("消费时间输出有效性", typeof(string));
            table.Columns.Add("消费时间输出正确性", typeof(string));
            table.Columns.Add("AI消费金额", typeof(string));
            table.Columns.Add("金额detail", typeof(string));
            table.Columns.Add("消费金额输出有效性", typeof(string));
            table.Columns.Add("消费金额输出正确性", typeof(string));
            table.Columns.Add("AI交易流水号", typeof(string));
            table.Columns.Add("流水号detail", typeof(string));
            table.Columns.Add("交易流水号输出有效性", typeof(string));
            table.Columns.Add("交易流水号输出正确性", typeof(string));
            table.Columns.Add("是否本商场小票", typeof(double));
            table.Columns.Add("识别本商场小票结果正确性", typeof(string));
            table.Columns.Add("stoptype", typeof(string));
            table.Columns.Add("识别驳回结果正确性", typeof(string));
            table.Columns.Add("抽样复审结果", typeof(string));
            table.Columns.Add("数据来源", typeof(string));

            foreach (var item in list)
            {
                var ocrDetail = GetOcrEvaluationOrigin(item.TraceID, ocrBasicList);
                var row = table.NewRow();
                row["拍照积分单ID"] = item.PosTicketBonusID.ToString();
                row["小票识别流水号"] = item.TraceID;
                row["申请提交时间"] = item.ApplyTime.ToString("yyyy-MM-dd HH:mm:ss");
                row["商场名称"] = item.MallName;
                row["商场ID"] = item.MallID.ToString();
                row["消费时间"] = item.TradeTime.HasValue ? item.TradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : string.Empty;
                row["消费金额"] = item.Amount;
                row["商户ID"] = item.ShopID.HasValue ? item.ShopID.Value.ToString() : "";
                row["商户名称"] = item.ShopName;
                row["交易流水号"] = item.SerialNo;
                row["审核方式"] = item.AuditType == 1 ? "手动" : "自动";
                row["审核状态"] = item.AuditStatus.GetDesc();
                // TODO: 因驳回类型赋值时无默认值设置，导出时需要判断审核状态为通过时不显示驳回类型
                row["驳回类型"] = item.AuditStatus == PosTicketBonusStatus.Approved || item.RVReplyMaxType == 0 ? "" : item.RVReplyMaxType.GetDesc();
                row["驳回原因"] = item.RVReplyReason;
                if (item.PosTicketPhoto.StartsWith("http://") || item.PosTicketPhoto.StartsWith("https://") || item.PosTicketPhoto.StartsWith("//"))
                {
                    row["Pos小票图片"] = item.PosTicketPhoto;
                }
                else
                {
                    var photo = WebConfig.img_folder + "/" + item.PosTicketPhoto;
                    row["Pos小票图片"] = Mc.Web.Util.ImageUtility.GetPhotoByUrl(photo, 1080, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                }
                row["整体置信度"] = item.WholeConfidence;
                row["AI商户名称"] = item.OcrShopName;
                row["AI商户ID"] = item.OcrShopID;
                row["商户detail"] = ocrDetail == null ? "" : ocrDetail.MMInfo;
                row["商户输出有效性"] = item.OcrShopOutputType.GetDesc();
                row["商户输出正确性"] = item.OcrShopResultType.GetDesc();
                row["AI票据类型"] = item.OcrTicketType;
                row["AI模板编号"] = item.OcrTemplateCode;
                row["AI消费时间"] = item.OcrTradeTime.HasValue ? item.OcrTradeTime.Value.ToString("yyyy-MM-dd HH:mm:ss") : "";
                row["时间日期detail"] = ocrDetail == null ? "" : JsonConvert.SerializeObject(ocrDetail.TimeDate);
                row["消费日期输出有效性"] = item.OcrTradeDateOutputType.GetDesc();
                row["消费日期输出正确性"] = item.OcrTradeDateResultType.GetDesc();
                row["消费时间输出有效性"] = item.OcrTradeTimeOutputType.GetDesc();
                row["消费时间输出正确性"] = item.OcrTradeTimeResultType.GetDesc();
                row["AI消费金额"] = item.OcrAmount;
                row["消费金额输出有效性"] = item.OcrAmountOutputType.GetDesc();
                row["消费金额输出正确性"] = item.OcrAmountResultType.GetDesc();
                row["金额detail"] = ocrDetail == null ? "" : JsonConvert.SerializeObject(ocrDetail.TradeAmount);
                row["AI交易流水号"] = item.OcrSerialNo;
                row["流水号detail"] = ocrDetail == null ? "" : JsonConvert.SerializeObject(ocrDetail.TradeNo);
                row["交易流水号输出有效性"] = item.OcrSerialNoOutputType.GetDesc();
                row["交易流水号输出正确性"] = item.OcrSerialNoResultType.GetDesc();
                row["是否本商场小票"] = item.OcrHasMall;
                row["识别本商场小票结果正确性"] = item.OcrHasMallResultType == 0 ? "" : item.OcrHasMallResultType.GetDesc();
                row["stoptype"] = item.StopTypes == null ? "" : string.Join(",", item.StopTypes);
                row["识别驳回结果正确性"] = item.OcrReplyResultType == 0 ? "" : item.OcrReplyResultType.GetDesc();
                row["抽样复审结果"] = item.ReVerifyStatus.GetDesc();
                row["数据来源"] = item.DataSource.GetDesc();
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出自动运维商户识别符
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOCRShopAutomationAliasTable(List<Entity.OCRTemplate.OcrShopAutomationAliasTemp> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("任务时间", typeof(string));
            table.Columns.Add("商户一级识别符", typeof(string));
            table.Columns.Add("商户二级识别符", typeof(string));
            table.Columns.Add("创建时间", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["任务时间"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["商户一级识别符"] = item.ShopAlias;
                row["商户二级识别符"] = item.ShopAlias2;
                row["创建时间"] = item.CreatedOn.ToString("yyyy-MM-dd HH:mm:ss");
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        public static DataTable GetOCRShopAmountResultTable(List<Entity.OCRTemplate.OcrShopAutomationAmountResult> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("任务时间", typeof(string));
            table.Columns.Add("模板等级", typeof(string));
            table.Columns.Add("模板编号", typeof(string));
            table.Columns.Add("待更替的金额最大值", typeof(string));
            table.Columns.Add("待更替的金额最小值", typeof(string));
            table.Columns.Add("样本统计金额最大值", typeof(string));
            table.Columns.Add("样本统计金额最小值", typeof(string));
            table.Columns.Add("金额类型", typeof(string));
            table.Columns.Add("金额类型占比", typeof(string));
            table.Columns.Add("金额前置词", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["任务时间"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["模板等级"] = item.TemplateLevel;
                row["模板编号"] = item.TemplateCode;
                row["待更替的金额最大值"] = item.NewMax;
                row["待更替的金额最小值"] = item.NewMin;
                row["样本统计金额最大值"] = item.AmountMax;
                row["样本统计金额最小值"] = item.AmountMin;
                row["金额类型"] = item.AmountType;
                row["金额类型占比"] = item.AmountTypeRate;
                row["金额前置词"] = string.Join(";", item.AmountPrefix);
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        public static DataTable GetOCRShopDateResultTable(List<Entity.OCRTemplate.OcrShopAutomationDateResult> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("任务时间", typeof(string));
            table.Columns.Add("模板等级", typeof(string));
            table.Columns.Add("模板编号", typeof(string));
            table.Columns.Add("样本交易日期逆序", typeof(string));
            table.Columns.Add("样本交易日期模式", typeof(string));
            table.Columns.Add("样本交易日期前置词", typeof(string));
            table.Columns.Add("日期类型占比", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["任务时间"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["模板等级"] = item.TemplateLevel;
                row["模板编号"] = item.TemplateCode;
                row["样本交易日期逆序"] = item.DateReverse;
                row["样本交易日期模式"] = string.Join(";", item.DateMode);
                row["样本交易日期前置词"] = string.Join(";", item.DatePrefix);
                row["日期类型占比"] = item.DatePrefixRate;
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        public static DataTable GetOCRShopTimeResultTable(List<Entity.OCRTemplate.OcrShopAutomationTimeResult> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("任务时间", typeof(string));
            table.Columns.Add("模板等级", typeof(string));
            table.Columns.Add("模板编号", typeof(string));
            table.Columns.Add("样本交易时间逆序", typeof(string));
            table.Columns.Add("样本交易时间模式", typeof(string));
            table.Columns.Add("样本交易时间前置词", typeof(string));
            table.Columns.Add("时间类型占比", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["任务时间"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["模板等级"] = item.TemplateLevel;
                row["模板编号"] = item.TemplateCode;
                row["样本交易时间逆序"] = item.TimeReverse;
                row["样本交易时间模式"] = string.Join(";", item.TimeMode);
                row["样本交易时间前置词"] = string.Join(";", item.TimePrefix);
                row["时间类型占比"] = item.TimePrefixRate;
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        public static DataTable GetOCRShopTradeNoResultTable(List<Entity.OCRTemplate.OcrShopAutomationTradeNoResult> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("任务时间", typeof(string));
            table.Columns.Add("模板等级", typeof(string));
            table.Columns.Add("模板编号", typeof(string));
            table.Columns.Add("待更替的流水号类型", typeof(string));
            table.Columns.Add("待更替的流水号最小长度", typeof(string));
            table.Columns.Add("待更替的流水号前置词", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["任务时间"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["模板等级"] = item.TemplateLevel;
                row["模板编号"] = item.TemplateCode;
                row["待更替的流水号类型"] = item.NoType;
                row["待更替的流水号最小长度"] = item.NoMinLen;
                row["待更替的流水号前置词"] = string.Join(";", item.NoPrefixes);
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出AI识别明细记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOcrAutomationStatisticsTable(List<ExportOcrShopAutomationStatistics> list, int exportType = 0)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("统计日期", typeof(string));
            table.Columns.Add("是否是选中待运维", typeof(string));
            table.Columns.Add("是否是选中待更新", typeof(string));
            table.Columns.Add("识别明细数据总数", typeof(string));
            table.Columns.Add("识别率", typeof(string));
            table.Columns.Add("识别率（分子）", typeof(string));
            table.Columns.Add("识别率（分母）", typeof(string));
            table.Columns.Add("AI识别率", typeof(string));
            table.Columns.Add("AI识别率（分子）", typeof(string));
            table.Columns.Add("AI识别率（分母）", typeof(string));
            table.Columns.Add("错误率", typeof(string));
            table.Columns.Add("错误率（分子）", typeof(string));
            table.Columns.Add("错误率（分母）", typeof(string));
            table.Columns.Add("AI错误率", typeof(string));
            table.Columns.Add("AI错误率（分子）", typeof(string));
            table.Columns.Add("AI错误率（分母）", typeof(string));
            if (exportType == 3)
                table.Columns.Add("日期模式", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["统计日期"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["是否是选中待运维"] = item.IsSelected;
                row["是否是选中待更新"] = item.AIIsSelected;
                row["识别明细数据总数"] = item.Count;
                row["识别率"] = item.AccuracyRate;
                row["识别率（分子）"] = item.AccuracyNumerator;
                row["识别率（分母）"] = item.AccuracyDenominator;
                row["AI识别率"] = item.AIAccuracyRate;
                row["AI识别率（分子）"] = item.AIAccuracyNumerator;
                row["AI识别率（分母）"] = item.AIAccuracyDenominator;
                row["错误率"] = item.ErrorRate;
                row["错误率（分子）"] = item.ErrorNumerator;
                row["错误率（分母）"] = item.ErrorDenominator;
                row["AI错误率"] = item.AIErrorRate;
                row["AI错误率（分子）"] = item.AIErrorNumerator;
                row["AI错误率（分母）"] = item.AIErrorDenominator;
                //添加行 
                if (exportType == 3)
                    row["日期模式"] = JsonConvert.SerializeObject(item.DateModesRate, Formatting.Indented);

                table.Rows.Add(row);
            }

            return table;
        }
        /// <summary>
        /// 导出AI识别明细记录
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        public static DataTable GetOcrShopAliasStatisticsTable(List<Entity.OCRTemplate.OcrShopAliasStatistics> list)
        {
            var table = new DataTable();
            table.Columns.Add("商场ID", typeof(string));
            table.Columns.Add("商户ID", typeof(string));
            table.Columns.Add("商户名称", typeof(string));
            table.Columns.Add("任务ID", typeof(string));
            table.Columns.Add("统计日期", typeof(string));
            table.Columns.Add("是否是选中待运维", typeof(string));
            table.Columns.Add("是否是选中待更新", typeof(string));
            table.Columns.Add("识别明细数据总数", typeof(string));
            table.Columns.Add("识别率", typeof(string));
            table.Columns.Add("识别率（分子）", typeof(string));
            table.Columns.Add("识别率（分母）", typeof(string));
            table.Columns.Add("未识别率", typeof(string));
            table.Columns.Add("未识别率（分子）", typeof(string));
            table.Columns.Add("未识别率（分母）", typeof(string));
            table.Columns.Add("误识别率", typeof(string));
            table.Columns.Add("误识别率（分子）", typeof(string));
            table.Columns.Add("误识别率（分母）", typeof(string));
            table.Columns.Add("AI识别率", typeof(string));
            table.Columns.Add("AI识别率（分子）", typeof(string));
            table.Columns.Add("AI识别率（分母）", typeof(string));
            table.Columns.Add("AI未识别率", typeof(string));
            table.Columns.Add("AI未识别率（分子）", typeof(string));
            table.Columns.Add("AI未识别率（分母）", typeof(string));
            table.Columns.Add("AI误识别率", typeof(string));
            table.Columns.Add("AI误识别率（分子）", typeof(string));
            table.Columns.Add("AI误识别率（分母）", typeof(string));

            foreach (var item in list)
            {
                var row = table.NewRow();
                row["商场ID"] = item.MallID.ToString();
                row["商户ID"] = item.ShopID;
                row["商户名称"] = item.ShopName;
                row["任务ID"] = item.MallTaskID;
                row["统计日期"] = item.StatisticDate.ToString("yyyy-MM-dd HH:mm:ss");
                row["是否是选中待运维"] = item.IsSelected;
                row["是否是选中待更新"] = item.AIIsSelected;
                row["识别明细数据总数"] = item.Count;
                row["识别率"] = item.RecognitionRate;
                row["识别率（分子）"] = item.RecognitionNumerator;
                row["识别率（分母）"] = item.RecognitionDenominator;
                row["未识别率"] = item.UnrecognizedRate;
                row["未识别率（分子）"] = item.UnrecognizedNumerator;
                row["未识别率（分母）"] = item.UnrecognizedDenominator;
                row["误识别率"] = item.FalseRecognitionRate;
                row["误识别率（分子）"] = item.FalseRecognitionNumerator;
                row["误识别率（分母）"] = item.FalseRecognitionDenominator;
                row["AI识别率"] = item.AIRecognitionRate;
                row["AI识别率（分子）"] = item.AIUnrecognizedNumerator;
                row["AI识别率（分母）"] = item.AIRecognitionDenominator;
                row["AI未识别率"] = item.AIUnrecognizedRate;
                row["AI未识别率（分子）"] = item.AIUnrecognizedDenominator;
                row["AI未识别率（分母）"] = item.AIRecognitionDenominator;
                row["AI误识别率"] = item.AIFalseRecognitionRate;
                row["AI误识别率（分子）"] = item.AIFalseRecognitionNumerator;
                row["AI误识别率（分母）"] = item.AIFalseRecognitionDenominator;
                //添加行 
                table.Rows.Add(row);
            }

            return table;
        }
        private static OcrEvaluationOrigin GetOcrEvaluationOrigin(string tradeId, List<OcrBasic> ocrBasicList)
        {
            var ocrBasic = ocrBasicList.FirstOrDefault(x => x.TraceID == tradeId);
            if (ocrBasic == null)
                return null;
            try
            {
                var ocrEvaluationOrigin = JsonConvert.SerializeObject(ocrBasic.OcrEvaluationOrigin);
                return JsonConvert.DeserializeObject<OcrEvaluationOrigin>(ocrEvaluationOrigin);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
