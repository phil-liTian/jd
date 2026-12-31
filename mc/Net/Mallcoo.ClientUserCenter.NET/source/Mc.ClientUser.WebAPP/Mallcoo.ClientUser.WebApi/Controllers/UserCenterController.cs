using System.Text;
using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Entity;
using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using Mc.ClientUser.Util;
using Mc.Mobile.API.Util.Filters;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ApiCModel = Mc.ClientUser.API.ContractModel;
using MallCoo.Framework.MongoDB;


namespace Mc.ClientUser.API.HostCore.Controllers
{
    /// <summary>
    /// 个人中心
    /// </summary>
    public class UserCenterController : BaseApiController
    {
        private static UserCenterSettingRepo ucsRepo
        {
            get
            {
                return RepositoryContainer.Resolve<UserCenterSettingRepo>();
            }
        }

        private static CustomPageItemRepo cpiRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CustomPageItemRepo>();
            }
        }

        private static RowHtmlRepo rowHtmlRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RowHtmlRepo>();
            }
        }

        private static MallConfigRepo mcRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallConfigRepo>();
            }
        }

        private static UserRepo userRepo => RepositoryContainer.Resolve<UserRepo>();
        private static UserInfoRepo userInfoRepo => RepositoryContainer.Resolve<UserInfoRepo>();
        private static UserSNSInfoRepo userSNSInfoRepo => RepositoryContainer.Resolve<UserSNSInfoRepo>();
        private static WXOpenidAndMimiRepo wxOpenidAndMimiRepo => RepositoryContainer.Resolve<WXOpenidAndMimiRepo>();
        private static MallRepo mallRepo => RepositoryContainer.Resolve<MallRepo>();
        private static MallCardSettingRepo mallCardSettingRepo => RepositoryContainer.Resolve<MallCardSettingRepo>();

        /// <summary>
        /// 会员中心配置
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ApiCModel.UserCenterSettingGetResponse> Get(ApiCModel.UserCenterSettingGetRequest request)
        {
            ApiCModel.UserCenterSettingGetResponse result = new ContractModel.UserCenterSettingGetResponse();
            result.Data = new ApiCModel.UserCenterSettingCModel();

            Mall.Entity.UserCenterSetting entityUCS = await ucsRepo.GetAsync(x => x.MallID == request.MallID);
            if (entityUCS != null)
            {
                result.Data = ModelConverter.ConvertObject<UserCenterSetting, ApiCModel.UserCenterSettingCModel>(entityUCS);
                var eList = entityUCS.FunctionList;
                var resList = new List<ApiCModel.FunctionModuleCModel>();
                if (eList != null && eList.Count > 0)
                {
                    foreach (var item in eList)
                    {
                        resList.Add(ModelConverter.ConvertObject<Mall.Entity.FunctionModule, ApiCModel.FunctionModuleCModel>(item));
                    }

                    result.Code = 1;
                    result.Data.FunctionList = resList;
                }

                var cList = entityUCS.CustomList;
                var resCusList = new List<ApiCModel.UCCustomPageItemCModel>();
                if (cList != null && cList.Count > 0)
                {
                    foreach (var item in cList)
                    {
                        resCusList.Add(ModelConverter.ConvertObject<UCCustomPageItem, ApiCModel.UCCustomPageItemCModel>(item));
                    }
                    result.Data.CustomList = resCusList;
                }

                //图文模板
                if (entityUCS.PageItemList != null && entityUCS.PageItemList.Count > 0)
                {
                    List<UCBasePageItem> pageItemList = entityUCS.PageItemList;
                    var resRowHtmlList = new List<string>();

                    foreach (var pageItem in pageItemList)
                    {
                        if (pageItem.PageAsse == PageAsse.Row)
                        {
                            var rowHtmlList = await rowHtmlRepo.GetListAsync(t => t.MallID == request.MallID && t.Status == Status.Normal && t.rowID == pageItem.PageAsseID);
                            var rowHtmlCodeList = rowHtmlList.Select(t => t.HtmlCode).ToList();
                            if (rowHtmlList != null && rowHtmlCodeList.Count > 0)
                            {
                                foreach (var item in rowHtmlCodeList)
                                {
                                    resRowHtmlList.Add(item);
                                }
                            }
                        }
                    }
                    result.Data.RowHtmlCodeList = resRowHtmlList;
                }
            }
            else
            {
                result.Code = CodeEnum.Fail.GetValue();
                result.Message = CodeEnum.Fail.GetDesc();
                return result;
            }
            await SetHtmlValue(result.Data);
            return result;
        }

        private static async Task SetHtmlValue(ApiCModel.UserCenterSettingCModel ucsModel)
        {
            if (ucsModel.CustomList == null)
            {
                return;
            }

            var idList = ucsModel.CustomList.Select(t => t.ID).ToList();
            var htmlList = await cpiRepo.GetListAsync(t => t.MallID == ucsModel.MallID && (t.UsedForType == 0 || t.UsedForType == 2) && idList.Contains(t.ID) && t.Status != Status.Deleted);
            var htmlDic = htmlList.ToDictionary(t => t.ID);

            foreach (var item in ucsModel.CustomList)
            {
                if (item.ID > 0 && htmlDic.ContainsKey(item.ID))
                {
                    var html = htmlDic[item.ID];
                    item.Html = html.Html;
                    item.Js = html.Js;
                    item.Css = html.Css;
                }
            }
        }
        /*
        public async Task<ApiCModel.UserCenterSettingGetResponse> Get1(ApiCModel.UserCenterSettingGetRequest request)
        {
            ApiCModel.UserCenterSettingGetResponse result = new ApiCModel.UserCenterSettingGetResponse();
            result.Data = new ApiCModel.UserCenterSettingCModel();

            //cache
            var cache = Mc.Mall.Cache.UserCenterSettingCache.Instance.Get(request.MallID);
            if (cache != null)
            {
                var ipString = Newtonsoft.Json.JsonConvert.SerializeObject(cache);
                result.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<ApiCModel.UserCenterSettingCModel>(ipString);
            }
            else//从库里读取
            {
                Mall.Entity.UserCenterSetting entityUCS = await ucsRepo.GetAsync(x => x.MallID == request.MallID);
                if (entityUCS != null)
                {
                    var eList = entityUCS.FunctionList;
                    var resList = new List<ApiCModel.FunctionModuleCModel>();
                    if (eList != null && eList.Count > 0)
                    {
                        foreach (var item in eList)
                        {
                            resList.Add(ModelConverter.ConvertObject<Mall.Entity.FunctionModule, ApiCModel.FunctionModuleCModel>(item));
                        }

                        result.Code = 1;
                        result.Data.FunctionList = resList;
                    }
                }
                else
                {
                    result.Code = CodeEnum.Fail.GetValue();
                    result.Message = CodeEnum.Fail.GetDesc();
                    return result;
                }
                if (result.Code == 1 && result.Data != null && result.Data.FunctionList != null)
                {
                    //取值
                    var list = result.Data.FunctionList;
                    var eList = new List<Mc.CacheEntity.FunctionModule>();
                    foreach (var item in list)
                    {
                        eList.Add(ModelConverter.ConvertObject<ApiCModel.FunctionModuleCModel, Mc.CacheEntity.FunctionModule>(item));
                    }
                    //并且将值存入cache中
                    Mc.Mall.Cache.UserCenterSettingCache.Instance.Set(new Mc.CacheEntity.UserCenterSetting_CE
                    {
                        MallID = request.MallID,
                        FunctionList = eList
                    });
                }
            }

            //处理展示及URL
            result.Data.MyList = new List<object>();
            var myList = result.Data.MyList;
            List<long> urlIDList = new List<long>();
            //功能菜单
            //List<ApiCModel.FunctionModuleCModel> functionList = result.Data.FunctionList;
            //foreach(var item in result.Data.PageItemList)
            //{
            //    var funModel = functionList.FirstOrDefault(x => x.PageItemType == item.PageItemType);
            //    if (funModel != null && funModel.FuncItemList.Count>0)
            //    {
            //        foreach(var fun in funModel.FuncItemList)
            //        {
            //            urlIDList.Add(fun.ID);//TODO
            //        }
            //    }
            //}


            #region 获取所有功能按钮URL
            GetSysfunctionUrlListResponse resUrl = new GetSysfunctionUrlListResponse();
            if (urlIDList != null && urlIDList.Count > 0)
            {
                var reqSideBar = new Mc.Mall.Service.ContractModel.GetSysfunctionUrlListRequest()
                {
                    MallID = request.MallID,
                    SysfunctionResIDList = urlIDList
                };
                resUrl = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(reqSideBar);
                if (resUrl.Code != CodeEnum.Success.GetValue())
                {
                    result.Code = resUrl.Code;
                    result.Message = resUrl.Message;
                    return result;
                }
            }
            #endregion

            //用户信息
            //会员卡信息
            //功能菜单

            return result;
        }
        */
        /// <summary>
        /// 根据系统功能设置个人中心url
        /// </summary>
        /// <param name="ucSetting"></param>
        private string SetUcSettingUrl(ApiCModel.UserCenterSettingCModel ucSetting)
        {
            string err = "";
            string url = "";
            if (ucSetting.FunctionList != null)
            {
                //获取系统功能url
                foreach (var t in ucSetting.FunctionList)
                {
                    if (t.FunctionStyle == FunctionStyle.TwoLevel_LeftRight || t.FunctionStyle == FunctionStyle.TwoLevel_UpDown)
                    {
                        if (t.CmsType == "sysfunc")
                        {
                            url = t.FuntionURL = SysfuncBusiness.GetSysFuncURL(ucSetting.MallID, (ActivityType)t.ActivityType.Value);
                            if (string.IsNullOrWhiteSpace(t.FuntionURL))
                            {
                                err = "获取系统功能url失败！";
                            }
                        }
                    }

                    //列表项
                    foreach (var subt in t.FuncItemList)
                    {
                        if (subt.CmsType == "sysfunc")
                        {
                            url = subt.FuntionURL = SysfuncBusiness.GetSysFuncURL(ucSetting.MallID, (ActivityType)subt.ActivityType.Value);
                            if (string.IsNullOrWhiteSpace(subt.FuntionURL))
                            {
                                err = "获取系统功能url失败！";
                            }
                        }
                    }
                }
            }
            return url;
        }

        #region 个人资料导出

        /// <summary>
        /// 导出个人资料
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<IActionResult> ExportPersonalData(ApiCModel.ExportPersonalDataRequest request)
        {
            if (request.MallID <= 0)
                return new JsonResult(Errors(CodeEnum.ParamsError.GetDesc()));

            var resMC = await mcRepo.GetAsync(x => x.MallID == request.MallID);
            if (resMC == null || !resMC.CanExportPersonalData)
                return new JsonResult(Errors("当前商场未开启个人资料导出功能"));

            var user = await userRepo.GetAsync(x => x.ID == UID && x.Status != Status.Deleted);
            if (user == null)
                return new JsonResult(Errors("获取用户信息失败"));

            var userInfo = await userInfoRepo.GetAsync(x => x.UID == UID);

            if (resMC.EnableExportSmsCheck)
            {
                if (string.IsNullOrWhiteSpace(request.VCode))
                    return new JsonResult(Errors("请输入短信验证码"));

                // ponytail: 10008压测专用，与_CheckCode保持一致
                if (!(request.MallID == 10008 && request.VCode == "123456"))
                {
                    var verRes = await Service.Client.APIClient.GetInstance.VerSMSCodeAsync(new VerSMSCodeRequest
                    {
                        MallID = request.MallID,
                        Mobile = user.Mobile,
                        VCode = request.VCode,
                        SMSType = SMSType.IdentifyVerification
                    });
                    if (verRes.Code != CodeEnum.Success.GetValue())
                    {
                        //Loger.GetInstance.LogBiz(request.MallID, UID, "ExportPersonalData", "短信验证失败", user.Mobile);
                        return new JsonResult(Errors("短信验证码错误"));
                    }
                }
            }

            var mall = await mallRepo.GetAsync(t => t.ID == request.MallID && t.Status == Status.Normal);
            string mallName = mall?.Name ?? "";

            string wxOpenID = await GetSNSOauthID(request.MallID, UID, SNSType.WeiXin);
            string wxMiniOpenID = await GetWxMiniOpenID(request.MallID, wxOpenID);
            string aliPayUID = await GetSNSOauthID(request.MallID, UID, SNSType.AliPay);

            var cardSetting = await mallCardSettingRepo.GetAsync(t => t.MallID == request.MallID);

            string format = string.IsNullOrWhiteSpace(request.Format) ? "txt" : request.Format.ToLower();
            var sections = BuildSections(mallName, user, userInfo, wxOpenID, wxMiniOpenID, aliPayUID, cardSetting);

            //Loger.GetInstance.LogBiz(request.MallID, UID, "ExportPersonalData", "导出成功", user.Mobile, "", new { Format = format });

            string fileName = $"个人资料_{request.MallID}_{DateTime.Now:yyyyMMddHHmmss}.{format}";
            if (format == "xlsx")
            {
                byte[] xlsxBytes = FormatAsXlsx(sections);
                return File(xlsxBytes, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", fileName);
            }

            string content = format == "html" ? FormatAsHtml(sections) : FormatAsTxt(sections);
            byte[] bytes = Encoding.UTF8.GetBytes(content);
            return File(bytes, format == "html" ? "text/html" : "text/plain", fileName);
        }

        private static async Task<string> GetSNSOauthID(long mallID, long userID, SNSType snsType)
        {
            var sns = await userSNSInfoRepo.GetAsync(t => t.MallID == mallID && t.UserID == userID && t.SNSEnum == snsType && t.Status == Status.Normal, sortExp: t => t.UpdateTime, sortType: SortType.Descending);
            return sns?.OauthID;
        }

        private static async Task<string> GetWxMiniOpenID(long mallID, string wxOpenID)
        {
            if (string.IsNullOrWhiteSpace(wxOpenID))
                return null;
            var list = await wxOpenidAndMimiRepo.GetListAsync(t => t.MallID == mallID && t.OpenID == wxOpenID && t.Status == Status.Normal);
            return list?.FirstOrDefault()?.MiniOpenID;
        }

        private static List<(string Title, List<(string Label, string Value)> Items)> BuildSections(
            string mallName, User user, UserInfo userInfo,
            string wxOpenID, string wxMiniOpenID, string aliPayUID,
            MallCardSetting cardSetting)
        {
            string exportTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string unfill = "未填写";
            string unbind = "未绑定";

            return new List<(string Title, List<(string Label, string Value)> Items)>
            {
                ("导出说明", new List<(string, string)>
                {
                    ("商场名称", string.IsNullOrWhiteSpace(mallName) ? unfill : mallName),
                    ("导出时间", exportTime),
                    ("安全提示", "本文件包含您的个人隐私信息，请妥善保管，请勿泄露给他人。")
                }),
                ("账号信息", new List<(string, string)>
                {
                    ("用户ID（UID）", user.ID.ToString()),
                    ("手机号", string.IsNullOrWhiteSpace(user.Mobile) ? unfill : user.Mobile),
                    ("注册时间", user.CreateTime.ToString("yyyy-MM-dd HH:mm:ss"))
                }),
                ("个人资料", BuildPersonalDataItems(userInfo, cardSetting)),
                ("第三方平台标识", new List<(string, string)>
                {
                    ("微信公众号openid", string.IsNullOrWhiteSpace(wxOpenID) ? unbind : wxOpenID),
                    ("微信小程序openid", string.IsNullOrWhiteSpace(wxMiniOpenID) ? unbind : wxMiniOpenID),
                    ("支付宝uid", string.IsNullOrWhiteSpace(aliPayUID) ? unbind : aliPayUID)
                })
            };
        }

        private static List<(string Label, string Value)> BuildPersonalDataItems(
            UserInfo userInfo,
            MallCardSetting cardSetting)
        {
            var items = new List<(string, string)>();
            if (cardSetting == null || userInfo == null) return items;

            var fields = new List<MallCardFieldsSetting>();
            if (cardSetting.RequiredFieldsList != null) fields.AddRange(cardSetting.RequiredFieldsList);
            if (cardSetting.ProfileFieldsList != null) fields.AddRange(cardSetting.ProfileFieldsList);

            fields = fields.Where(f => f.IsDisplay && f.Type != MallCardFieldsType.Password && f.OpenMallCardField != OpenMallCardField.Mobile)
                           .OrderBy(f => f.Sort)
                           .ToList();

            string unfill = "未填写";
            foreach (var f in fields)
            {
                if (f.Type == MallCardFieldsType.Credentials)
                {
                    items.Add(($"{f.Desc}类型", GetCredentialsTypeText(userInfo.CredentialsType)));
                    items.Add(($"{f.Desc}号码", string.IsNullOrWhiteSpace(userInfo.Credentials) ? unfill : userInfo.Credentials));
                    continue;
                }

                string fieldName = f.OpenMallCardField.ToString();
                if (fieldName.StartsWith("Remark"))
                {
                    var prop = typeof(UserInfo).GetProperty(fieldName);
                    var val = prop?.GetValue(userInfo)?.ToString();
                    items.Add((f.Desc, string.IsNullOrWhiteSpace(val) ? unfill : val));
                    continue;
                }

                string value = f.OpenMallCardField switch
                {
                    OpenMallCardField.UserName => string.IsNullOrWhiteSpace(userInfo.UserName) ? unfill : userInfo.UserName,
                    OpenMallCardField.Gender => GetGenderText(userInfo.Gender),
                    OpenMallCardField.Birthday => userInfo.Birthday?.ToString("yyyy-MM-dd") ?? unfill,
                    OpenMallCardField.IDNum => string.IsNullOrWhiteSpace(userInfo.IDNum) ? unfill : userInfo.IDNum,
                    OpenMallCardField.Email => string.IsNullOrWhiteSpace(userInfo.Email) ? unfill : userInfo.Email,
                    OpenMallCardField.Education => GetEducationText(userInfo.Education),
                    OpenMallCardField.Marital => GetMaritalText(userInfo.Marital),
                    OpenMallCardField.HasChildren => GetHasChildrenText(userInfo.HasChildren),
                    OpenMallCardField.ChildrenCount => userInfo.ChildrenCount?.ToString() ?? unfill,
                    OpenMallCardField.Province => GetLocationText(userInfo.ProvincialAreas),
                    OpenMallCardField.Address => string.IsNullOrWhiteSpace(userInfo.Address) ? unfill : userInfo.Address,
                    OpenMallCardField.Business => string.IsNullOrWhiteSpace(userInfo.Business) ? unfill : userInfo.Business,
                    OpenMallCardField.Income => GetIncomeText(userInfo.Income),
                    OpenMallCardField.Conveyance => GetConveyanceText(userInfo.Conveyance),
                    OpenMallCardField.CarNO => string.IsNullOrWhiteSpace(userInfo.CarNO) ? unfill : userInfo.CarNO,
                    OpenMallCardField.Wechat => string.IsNullOrWhiteSpace(userInfo.Wechat) ? unfill : userInfo.Wechat,
                    OpenMallCardField.Reference => string.IsNullOrWhiteSpace(userInfo.Reference) ? unfill : userInfo.Reference,
                    OpenMallCardField.InviteCode => string.IsNullOrWhiteSpace(userInfo.InviteCode) ? unfill : userInfo.InviteCode,
                    OpenMallCardField.ThirdCardNo => string.IsNullOrWhiteSpace(userInfo.ThirdCardNo) ? unfill : userInfo.ThirdCardNo,
                    OpenMallCardField.Age => userInfo.Age?.ToString() ?? unfill,
                    OpenMallCardField.IsPostal => userInfo.IsPostal == true ? "是" : (userInfo.IsPostal == false ? "否" : unfill),
                    OpenMallCardField.Hobby => GetHobbyText(userInfo.HobbyList),
                    OpenMallCardField.FocusInfo => GetFocusInfoText(userInfo.FocusInfoList),
                    OpenMallCardField.AcceptInfoType => GetAcceptInfoTypeText(userInfo.AcceptInfoTypeList),
                    OpenMallCardField.ShoppingInterest => GetShoppingInterestText(userInfo.ShoppingInterestList),
                    OpenMallCardField.ActiveInterest => GetActiveInterestText(userInfo.ActiveInterestList),
                    OpenMallCardField.ChildrenBirthday1 => userInfo.ChildrenBirthday1?.ToString("yyyy-MM-dd") ?? unfill,
                    OpenMallCardField.ChildrenBirthday2 => userInfo.ChildrenBirthday2?.ToString("yyyy-MM-dd") ?? unfill,
                    OpenMallCardField.ChildrenBirthday3 => userInfo.ChildrenBirthday3?.ToString("yyyy-MM-dd") ?? unfill,
                    OpenMallCardField.Remark1 => string.IsNullOrWhiteSpace(userInfo.Remark1) ? unfill : userInfo.Remark1,
                    OpenMallCardField.Remark2 => string.IsNullOrWhiteSpace(userInfo.Remark2) ? unfill : userInfo.Remark2,
                    OpenMallCardField.Remark3 => string.IsNullOrWhiteSpace(userInfo.Remark3) ? unfill : userInfo.Remark3,
                    OpenMallCardField.Remark4 => string.IsNullOrWhiteSpace(userInfo.Remark4) ? unfill : userInfo.Remark4,
                    OpenMallCardField.Remark5 => string.IsNullOrWhiteSpace(userInfo.Remark5) ? unfill : userInfo.Remark5,
                    OpenMallCardField.Remark6 => string.IsNullOrWhiteSpace(userInfo.Remark6) ? unfill : userInfo.Remark6,
                    OpenMallCardField.Remark7 => string.IsNullOrWhiteSpace(userInfo.Remark7) ? unfill : userInfo.Remark7,
                    OpenMallCardField.Remark8 => string.IsNullOrWhiteSpace(userInfo.Remark8) ? unfill : userInfo.Remark8,
                    OpenMallCardField.Remark9 => string.IsNullOrWhiteSpace(userInfo.Remark9) ? unfill : userInfo.Remark9,
                    OpenMallCardField.Remark10 => string.IsNullOrWhiteSpace(userInfo.Remark10) ? unfill : userInfo.Remark10,
                    OpenMallCardField.Remark11 => string.IsNullOrWhiteSpace(userInfo.Remark11) ? unfill : userInfo.Remark11,
                    OpenMallCardField.Remark12 => string.IsNullOrWhiteSpace(userInfo.Remark12) ? unfill : userInfo.Remark12,
                    OpenMallCardField.Remark13 => string.IsNullOrWhiteSpace(userInfo.Remark13) ? unfill : userInfo.Remark13,
                    OpenMallCardField.Remark14 => string.IsNullOrWhiteSpace(userInfo.Remark14) ? unfill : userInfo.Remark14,
                    OpenMallCardField.Remark15 => string.IsNullOrWhiteSpace(userInfo.Remark15) ? unfill : userInfo.Remark15,
                    OpenMallCardField.Remark16 => string.IsNullOrWhiteSpace(userInfo.Remark16) ? unfill : userInfo.Remark16,
                    OpenMallCardField.Remark17 => string.IsNullOrWhiteSpace(userInfo.Remark17) ? unfill : userInfo.Remark17,
                    OpenMallCardField.Remark18 => string.IsNullOrWhiteSpace(userInfo.Remark18) ? unfill : userInfo.Remark18,
                    OpenMallCardField.Remark19 => string.IsNullOrWhiteSpace(userInfo.Remark19) ? unfill : userInfo.Remark19,
                    OpenMallCardField.Remark20 => string.IsNullOrWhiteSpace(userInfo.Remark20) ? unfill : userInfo.Remark20,

                    _ => unfill
                };
                items.Add((f.Desc, value));
            }
            return items;
        }

        private static string FormatAsTxt(List<(string Title, List<(string Label, string Value)> Items)> sections)
        {
            var sb = new StringBuilder();
            sb.AppendLine("====================================");
            sb.AppendLine("          个人资料导出");
            sb.AppendLine("====================================");
            sb.AppendLine();
            foreach (var section in sections)
            {
                sb.AppendLine($"【{section.Title}】");
                foreach (var item in section.Items)
                    sb.AppendLine($"{item.Label}：{item.Value}");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private static string FormatAsHtml(List<(string Title, List<(string Label, string Value)> Items)> sections)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html><head><meta charset=\"utf-8\"><title>个人资料</title>");
            sb.AppendLine("<style>body{font-family:sans-serif;padding:20px;max-width:680px;margin:0 auto;}h2{text-align:center;}h3{border-bottom:2px solid #333;padding-bottom:5px;margin-top:20px;}.row{margin:5px 0;}.label{display:inline-block;width:150px;color:#666;}</style>");
            sb.AppendLine("</head><body>");
            sb.AppendLine("<h2>个人资料导出</h2>");
            foreach (var section in sections)
            {
                sb.AppendLine($"<h3>{System.Net.WebUtility.HtmlEncode(section.Title)}</h3>");
                foreach (var item in section.Items)
                    sb.AppendLine($"<div class=\"row\"><span class=\"label\">{System.Net.WebUtility.HtmlEncode(item.Label)}：</span>{System.Net.WebUtility.HtmlEncode(item.Value)}</div>");
            }
            sb.AppendLine("</body></html>");
            return sb.ToString();
        }

        private static byte[] FormatAsXlsx(List<(string Title, List<(string Label, string Value)> Items)> sections)
        {
            var workbook = new NPOI.XSSF.UserModel.XSSFWorkbook();
            var sheet = workbook.CreateSheet("个人资料");

            var headerStyle = workbook.CreateCellStyle();
            var headerFont = workbook.CreateFont();
            headerFont.IsBold = true;
            headerStyle.SetFont(headerFont);

            var headerRow = sheet.CreateRow(0);
            var sectionCell = headerRow.CreateCell(0);
            sectionCell.SetCellValue("分类");
            sectionCell.CellStyle = headerStyle;
            var labelCell = headerRow.CreateCell(1);
            labelCell.SetCellValue("字段");
            labelCell.CellStyle = headerStyle;
            var valueCell = headerRow.CreateCell(2);
            valueCell.SetCellValue("值");
            valueCell.CellStyle = headerStyle;

            int rowIdx = 1;
            foreach (var section in sections)
            {
                foreach (var item in section.Items)
                {
                    var row = sheet.CreateRow(rowIdx++);
                    row.CreateCell(0).SetCellValue(section.Title);
                    row.CreateCell(1).SetCellValue(item.Label);
                    row.CreateCell(2).SetCellValue(item.Value);
                }
            }

            sheet.SetColumnWidth(0, 20 * 256);
            sheet.SetColumnWidth(1, 25 * 256);
            sheet.SetColumnWidth(2, 50 * 256);

            using var ms = new System.IO.MemoryStream();
            workbook.Write(ms, true);
            return ms.ToArray();
        }

        private static string GetLocationText(object provincialAreas)
        {
            if (provincialAreas == null) return "未填写";
            try
            {
                var json = provincialAreas.ToString();
                if (string.IsNullOrWhiteSpace(json)) return "未填写";
                var areas = JsonConvert.DeserializeObject<Dictionary<string, string>>(json);
                if (areas == null) return "未填写";
                var parts = new List<string>();
                if (areas.TryGetValue("Province", out var p) && !string.IsNullOrWhiteSpace(p)) parts.Add(p);
                if (areas.TryGetValue("City", out var c) && !string.IsNullOrWhiteSpace(c)) parts.Add(c);
                if (areas.TryGetValue("Districts", out var d) && !string.IsNullOrWhiteSpace(d)) parts.Add(d);
                return parts.Count > 0 ? string.Join(" ", parts) : "未填写";
            }
            catch { return "未填写"; }
        }

        private static string GetGenderText(GenderType? gender) => gender switch
        {
            GenderType.Male => "男",
            GenderType.Female => "女",
            GenderType.Unknown => "保密",
            _ => "未填写"
        };

        private static string GetEducationText(Education? education) => education switch
        {
            Education.MiddleSchool => "初中",
            Education.HighSchool => "高中",
            Education.JuniorCollege => "专科",
            Education.Unergraduate => "本科",
            Education.Postgraduate => "研究生",
            Education.Doctor => "博士",
            Education.Secret => "保密",
            _ => "未填写"
        };

        private static string GetMaritalText(Marital? marital) => marital switch
        {
            Marital.Unmarried => "未婚",
            Marital.Married => "已婚",
            Marital.Secret => "保密",
            _ => "未填写"
        };

        private static string GetHasChildrenText(HasChildren? hasChildren) => hasChildren switch
        {
            HasChildren.Yes => "有子女",
            HasChildren.No => "无子女",
            HasChildren.Secret => "保密",
            _ => "未填写"
        };

        private static string GetIncomeText(Income? income) => income switch
        {
            Income.LessThree => "3000以下",
            Income.ThreeFive => "3000-5000",
            Income.FiveEight => "5000-8000",
            Income.EightFifteen => "8000-15000",
            Income.FifteenTwentyFive => "15000-25000",
            Income.HighTwentyFive => "25000以上",
            Income.Secret => "保密",
            _ => "未填写"
        };

        private static string GetConveyanceText(Conveyance? conveyance) => conveyance switch
        {
            Conveyance.Metro => "地铁",
            Conveyance.Bus => "公交",
            Conveyance.Car => "自驾",
            Conveyance.Bike => "骑行",
            Conveyance.Walk => "步行",
            _ => "未填写"
        };

        private static string GetCredentialsTypeText(CredentialsType type) => type switch
        {
            CredentialsType.Nil => "未填写",
            CredentialsType.IDCard => "身份证",
            CredentialsType.Officer => "军官证",
            CredentialsType.Passport => "护照",
            CredentialsType.HangkongAndMacaoResidentPass => "港澳居民通行证",
            CredentialsType.TaiwanResidentPass => "台湾居民通行证",
            CredentialsType.Other => "其他",
            _ => "未填写"
        };

        private static readonly Dictionary<Hobby, string> HobbyMap = new()
        {
            { Hobby.Sports, "运动健身" }, { Hobby.DIY, "DIY" }, { Hobby.Movie, "看电影" },
            { Hobby.Food, "吃美食" }, { Hobby.Cosmetics, "美容护肤" }, { Hobby.Shopping, "逛街购物" },
            { Hobby.Photography, "摄影" }, { Hobby.Travel, "旅行" }
        };

        private static readonly Dictionary<FocusInfo, string> FocusInfoMap = new()
        {
            { FocusInfo.Clothes, "衣服" }, { FocusInfo.BagShoes, "箱包鞋履" }, { FocusInfo.Cosmetics, "化妆护肤" },
            { FocusInfo.Jewelry, "珠宝首饰" }, { FocusInfo.Digital, "数码产品" }, { FocusInfo.Household, "家居个护" },
            { FocusInfo.Food, "美食" }, { FocusInfo.Accessories, "配饰" }, { FocusInfo.Maternal, "母婴" },
            { FocusInfo.Parenting, "亲子" }
        };

        private static readonly Dictionary<AcceptInfoType, string> AcceptInfoTypeMap = new()
        {
            { AcceptInfoType.Email, "邮件" }, { AcceptInfoType.Post, "邮递" },
            { AcceptInfoType.Message, "短信" }, { AcceptInfoType.Wechat, "微信" }
        };

        private static readonly Dictionary<ActiveInterest, string> ActiveInterestMap = new()
        {
            { ActiveInterest.Beauty, "美容养生" }, { ActiveInterest.KTV, "K歌" },
            { ActiveInterest.Dine, "聚餐" }, { ActiveInterest.Movie, "看电影" }
        };

        private static string GetHobbyText(List<Hobby> list) =>
            list == null || list.Count == 0 ? "未填写" : string.Join("、", list.Select(h => HobbyMap.TryGetValue(h, out var v) ? v : h.ToString()));

        private static string GetFocusInfoText(List<FocusInfo> list) =>
            list == null || list.Count == 0 ? "未填写" : string.Join("、", list.Select(x => FocusInfoMap.TryGetValue(x, out var v) ? v : x.ToString()));

        private static string GetShoppingInterestText(List<ShoppingInterest> list) =>
            list == null || list.Count == 0 ? "未填写" : string.Join("、", list.Select(x => FocusInfoMap.TryGetValue((FocusInfo)Convert.ToInt32(x), out var v) ? v : x.ToString()));

        private static string GetAcceptInfoTypeText(List<AcceptInfoType> list) =>
            list == null || list.Count == 0 ? "未填写" : string.Join("、", list.Select(a => AcceptInfoTypeMap.TryGetValue(a, out var v) ? v : a.ToString()));

        private static string GetActiveInterestText(List<ActiveInterest> list) =>
            list == null || list.Count == 0 ? "未填写" : string.Join("、", list.Select(a => ActiveInterestMap.TryGetValue(a, out var v) ? v : a.ToString()));

        #endregion
    }
}
