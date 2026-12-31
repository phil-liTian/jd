using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mobile.WebSite.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;

namespace Mc.Mall.Service
{
    /// <summary>
    /// 系统功能组件
    /// </summary>
    public class SysfunctionService
    {
        #region 仓储
        private static SysfunctionResRepo sysfunctionResRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SysfunctionResRepo>(); }
        }
        #endregion

        #region 解析系统功能url或js事件
        /// <summary>
        /// 解析系统功能url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetSysfunctionUrlResponse> GetSysfunctionUrl(GetSysfunctionUrlRequest request,PQRLocation pQRLocation=null )
        {
            var res = new GetSysfunctionUrlResponse() { Data = new SysfunctionModel() { SysfunctionResID = request.SysfunctionResID } };
            try {
                SysfunctionRes entity = null;
                if (request.SysfunctionResID > 0)
                {
                    entity = await sysfunctionResRepo.GetAsync(request.SysfunctionResID, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
                }
                else if (request.SysResObj != null)
                {
                    entity = Mc.Util.ModelConverter.ConvertObject<SysfunctionResModel, SysfunctionRes>(request.SysResObj);
                }

                if (entity == null)
                {
                    res.Code = (int)CodeEnum.Fail;
                    res.Message = "找不到系统功能资源";
                    return res;
                }

                if (entity.CmsType == CmsType.CustomUrl)
                {
                    res.Data.Url = entity.Url;
                    return res;
                }

                if (entity.CmsType == CmsType.Miniprogram)
                {
                    res.Data.Url = GetMiniprogramUrl(entity);
                    return res;
                }

                switch (entity.OptionType)
                {
                    case SysfuncOptionType.Url:
                    case SysfuncOptionType.Category:
                    case SysfuncOptionType.SubCategory:
                    case SysfuncOptionType.Detail:
                        res.Data.Url = GetSysFuncURL(entity.MallID, entity.OptionType, entity.OptionLevel1, entity.OptionLevel2, entity.CategoryID, entity.SubCategoryID, entity.RefID,pQRLocation,isUseAfferentMallID:request.IsUseAfferentMallID,afferentMallID:request.MallID);
                        break;
                    case SysfuncOptionType.JsEvent:
                        res.Data.JsEvent = entity.JsEvent;
                        break;
                    default:
                        res.Code = (int)CodeEnum.Fail;
                        res.Message = "无效的系统功能类型";
                        return res;
                }

                if (entity.OptionLevel1.HasValue && entity.OptionLevel1.Value == MSysfunctionList.GoldCoinParadise)
                {
                    // 如果一级分类是金币乐园 则直接绑定金币乐园
                    res.Data.TarOption = MSysfunctionList.GoldCoinParadise;
                    res.Data.Url = GetDZGoldUrl();
                }
                else
                {
                    if (entity.OptionLevel1.HasValue)
                    {
                        res.Data.TarOption = entity.OptionLevel1;
                    }
                    //如果有二级选项，以二级选项为最终选项
                    if (entity.OptionLevel2.HasValue)
                    {
                        res.Data.TarOption = entity.OptionLevel2;
                    }
                }
                if (res.Data==null || string.IsNullOrWhiteSpace(res.Data.Url) && res.Data.JsEvent.HasValue == false)
                {
                    res.Code = (int)CodeEnum.Fail;
                    res.Message = "解析url失败";
                }
            }
            catch(Exception ex)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = "异常："+ex.Message;
            }

            return res;
        }


        /// <summary>
        /// 批量解析系统功能url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetSysfunctionUrlListResponse> GetSysfunctionUrlList(GetSysfunctionUrlListRequest request)
        {
            var res = new GetSysfunctionUrlListResponse() { Data = new List<SysfunctionModel>() };
            try
            {
                if (request.SysfunctionResIDList != null)
                {
                    foreach (var itemResID in request.SysfunctionResIDList)
                    {
                        var resItem = await GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                        {
                            MallID = request.MallID,
                            SysfunctionResID = itemResID,
                            IsUseAfferentMallID = request.IsUseAfferentMallID
                        });
                        if(resItem.Code != (int)CodeEnum.Success)
                        {
                            res.Data.Add(new SysfunctionModel()
                            {
                                SysfunctionResID = itemResID,
                                Url = resItem.Data.Url,
                                JsEvent = resItem.Data.JsEvent,
                                TarOption=resItem.Data.TarOption
                            });
                        }
                        else
                        {
                            res.Data.Add(resItem.Data);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = "异常：" + ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 获取url（js事件类型返回js事件名）
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="optionType"></param>
        /// <param name="optionLevel1"></param>
        /// <param name="optionLevel2"></param>
        /// <param name="categoryID"></param>
        /// <param name="subCategoryID"></param>
        /// <param name="refID"></param>
        /// <returns></returns>
        private static string GetSysFuncURL(long mallID, SysfuncOptionType optionType, MSysfunctionList? optionLevel1, MSysfunctionList? optionLevel2, long? categoryID, long? subCategoryID, long? refID,PQRLocation pQRLocation=null,bool isUseAfferentMallID = false,long afferentMallID = 0)
        {
            string siteDomain = "";
            string url = "";
            string urlFormat = "";

            var tarSysFuncOptionVM = new SysFuncOptionVM();
            var optionList = GetSysFuncOptionList();
            var optionList1 = optionList.Where(t => t.MSysfunction == optionLevel1).ToList();
            if (optionList1 == null || optionList1.Count == 0)
            {
                return url;
            }

            if (optionLevel2.HasValue == false)//没有第二级选项,或者二级选项是具体分类或具体详情
            {
                tarSysFuncOptionVM = optionList1[0];
            }
            else
            {
                if (optionList1[0].ChildrenList != null)
                {
                    var optionList2 = optionList1[0].ChildrenList.Where(t => t.MSysfunction == optionLevel2).ToList();
                    if (optionList2 != null && optionList2.Count > 0)
                    {
                        tarSysFuncOptionVM = optionList2[0];
                    }
                }
            }

            //if (type== SysFuncOptionType.JsEvent)
            //{
            //    return tarSysFuncOptionVM.JsEvent;
            //}

            urlFormat = tarSysFuncOptionVM.Url;
            if (string.IsNullOrWhiteSpace(urlFormat))
            {
                return url;
            }
            siteDomain = GetDomain(tarSysFuncOptionVM.Site);
            
            switch (optionType)
            {
                case SysfuncOptionType.Url:
                    url = siteDomain + urlFormat.Replace("{mallID}", (isUseAfferentMallID && afferentMallID > 0) ? afferentMallID.ToString() : mallID.ToString());
                    break;
                case SysfuncOptionType.Category:
                    url = siteDomain + urlFormat.Replace("{mallID}", (isUseAfferentMallID && afferentMallID > 0) ? afferentMallID.ToString() : mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", "-1");
                    break;
                case SysfuncOptionType.SubCategory:
                    url = siteDomain + urlFormat.Replace("{mallID}", (isUseAfferentMallID && afferentMallID > 0) ? afferentMallID.ToString() : mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", subCategoryID.Value.ToString());
                    break;
                case SysfuncOptionType.Detail:
                    url = siteDomain + urlFormat.Replace("{mallID}", (isUseAfferentMallID && afferentMallID > 0) ? afferentMallID.ToString() : mallID.ToString()).Replace("{refID}", refID.Value.ToString());
                    break;
                default:
                    break;
            }

            return url;
        }


        /// <summary>
        /// 根据轻应用站点获取域名
        /// </summary>
        /// <param name="site"></param>
        /// <returns></returns>
        private static string GetDomain(LappSite site)
        {
            string domain = "";
            switch (site)
            {
                case LappSite.Home_Mobile:
                    domain = BasicWebConfig.SiteDomain_Home;
                    break;
                case LappSite.User_Mobile:
                    domain = BasicWebConfig.SiteDomain_UserCenter;
                    break;
                case LappSite.Groupon_Mobile:
                    domain = BasicWebConfig.SiteDomain_Tuan;
                    break;
                case LappSite.Park_Mobile:
                    domain = BasicWebConfig.SiteDomain_Park;
                    if (domain.IndexOf("parking") == -1)//升级为3.0, park为2.0, parking为3.0
                    {
                        domain = domain.Replace("park", "parking");
                    }
                    break;
                case LappSite.Movie_Mobile:
                    domain = BasicWebConfig.SiteDomain_Movie;
                    break;
                case LappSite.LuckDraw_Mobile:
                    domain = BasicWebConfig.SiteDomain_Lottery;
                    break;
                case LappSite.Content_Mobile:
                    domain = BasicWebConfig.SiteDomain_Content;
                    break;
                case LappSite.Catering_Mobile:
                    domain = BasicWebConfig.SiteDomain_Catering;
                    break;
                case LappSite.Gift_Mobile:
                    domain = BasicWebConfig.SiteDomain_Gift;
                    break;
                case LappSite.Promotion_Mobile:
                    domain = BasicWebConfig.SiteDomain_Hui;
                    break;
                case LappSite.Coupon_Mobile:
                    domain = BasicWebConfig.SiteDomain_Coupon;
                    break;
                case LappSite.Shopping_Mobile:
                    domain = BasicWebConfig.SiteDomain_Shopping;
                    break;
                case LappSite.MallcooPay_Mobile:
                    domain = GetMallcooPayUrl();
                    break;
                case LappSite.Medal_Mobile:
                    domain = GetMedalUrl();
                    break;
                case LappSite.WeChat_Mobile:
                    domain = GetWeChatUrl();
                    break;

                default:
                    break;
            }

            return domain;
        }

        /// <summary>
        /// 从xml文件中获取系统功能列表，不包含具体详情列表、具体分类列表等动态数据
        /// </summary>
        public static List<SysFuncOptionVM> GetSysFuncOptionList()
        {
            var optionList = new List<SysFuncOptionVM>();

            //string enumString = "";//生成枚举代码
            //string enumStringFormat = "/// <summary>\r\n/// {0}\r\n/// </summary>\r\n{1},\r\n";

            //获取完整系统功能xml
            string xmlFilePath = AppDomain.CurrentDomain.BaseDirectory + "Res\\MSysfunction.xml";
            var xmlLevel1List = XElement.Load(xmlFilePath).Elements("Level1");
            if (xmlLevel1List != null)
            {
                foreach (var t1 in xmlLevel1List)
                {
                    //一级系统功能
                    SysFuncOptionVM optionLevel1 = GetSysFuncOptionVM(t1);
                    if (optionLevel1 == null)
                    {
                        continue;
                    }
                    //enumString += string.Format(enumStringFormat, optionLevel1.Name, optionLevel1.Code);

                    var t2List = t1.Elements("Level2");
                    if (t2List != null)
                    {
                        optionLevel1.ChildrenList = new List<SysFuncOptionVM>();
                        foreach (var t2 in t2List)
                        {
                            //二级系统功能
                            SysFuncOptionVM optionLevel2 = GetSysFuncOptionVM(t2);
                            if (optionLevel2 == null)
                            {
                                continue;
                            }
                            //enumString += string.Format(enumStringFormat, optionLevel2.Name, optionLevel2.Code);
                            optionLevel1.ChildrenList.Add(optionLevel2);
                        }

                    }

                    optionList.Add(optionLevel1);
                }
            }

            return optionList;
        }

        /// <summary>
        /// 从一个xml元素中获取系统功能数据
        /// </summary>
        /// <param name="xElement"></param>
        /// <returns></returns>
        private static SysFuncOptionVM GetSysFuncOptionVM(XElement xElement)
        {
            if (xElement == null)
            {
                return null;
            }
            MSysfunctionList mSysfunction = MSysfunctionList.Movie;
            LappSite oSite = LappSite.Home_Mobile;
            SysfuncOptionType optionType = SysfuncOptionType.Label;
            MJsEvent jsEvent = MJsEvent.WXScan;

            var model = new SysFuncOptionVM();
            model.Name = xElement.Attribute("name").Value;
            model.Code = xElement.Attribute("code").Value;
            if (System.Enum.TryParse<MSysfunctionList>(xElement.Attribute("code").Value, out mSysfunction))
            {
                model.MSysfunction = mSysfunction;
            }
            else
            {
                return null;
            }

            if (System.Enum.TryParse<SysfuncOptionType>(xElement.Attribute("type").Value, out optionType))
            {
                model.OptionType = optionType;
            }
            else
            {
                return null;
            }

            model.Url = xElement.Attribute("url").Value;
            if (System.Enum.TryParse<LappSite>(xElement.Attribute("siteID").Value, out oSite))
            {
                model.Site = oSite;
            }
            else
            {
                return null;
            }

            if (xElement.Attribute("jsevent") != null && System.Enum.TryParse<MJsEvent>(xElement.Attribute("jsevent").Value, out jsEvent))
            {
                model.JsEvent = jsEvent;
            }

            return model;
        }


        private static string GetMiniprogramUrl(SysfunctionRes res)
        {
            var envFlag = Utils.WebConfig.EnvironmentDomainFlag;
            var mallid = res.MallID;
            var appid = res.Miniprogram.AppID;
            var path = !string.IsNullOrEmpty(res.Miniprogram.Path) ? HttpUtility.UrlEncode(res.Miniprogram.Path) : "";
            var extraData = !string.IsNullOrEmpty(res.Miniprogram.ExtraData) ? HttpUtility.UrlEncode(res.Miniprogram.ExtraData) : "";

            var url = $"http://m{envFlag}.mallcoo.cn/a/liteapp/{mallid}/navigateToMiniProgram?appId={appid}&path={path}&params={extraData}";

            return url;
        }

        /// <summary>
        /// 获取买单地址
        /// </summary>
        /// <returns></returns>
        private static string GetMallcooPayUrl()
        {
            var envFlag = Utils.WebConfig.EnvironmentDomainFlag;
            //var payUrl = $"https://m{envFlag}.mallcoo.cn/a/mallcoopay/";
            var payUrl = $"https://m{envFlag}.mallcoo.cn/v/mallcoopay/";
            return payUrl;
        }

        private static string GetMedalUrl()
        {
            var envFlag = Utils.WebConfig.EnvironmentDomainFlag;
            var medalUrl = $"https://m{envFlag}.mallcoo.cn/a/medal/";
            return medalUrl;
        }
        /// <summary>
        /// 企微前端域名
        /// </summary>
        /// <returns></returns>
        private static string GetWeChatUrl()
        {
            var envFlag = Utils.WebConfig.EnvironmentDomainFlag;
            var wechatUrl = $"https://m{envFlag}.mallcoo.cn/v/view/";
            return wechatUrl;
        }
        /// <summary>
        /// 金币乐园首页地址
        /// </summary>
        /// <returns></returns>
        private static string GetDZGoldUrl()
        {
            var testUrl = "http://m-t.mallcoo.cn/a/liteapp/10001/navigateToMiniProgram?appId=wxc228ff8641d0b392&path=%2Fviews%2Fhome%2Findex%2Findex%3F_needlogin%3D1";
            var goldUrl = "http://m.mallcoo.cn/a/liteapp/11470/navigateToMiniProgram?appId=wx665a3c2f392569f0&path=%2Fviews%2Fhome%2Findex%2Findex%3F_needlogin%3D1";
            if(Utils.WebConfig.EnvironmentDomainFlag == "-t")
            {
                return testUrl;
            }
            else
            {
                return goldUrl;
            }
        }

        private static void FillMiniprogramUrl(SysfunctionRes res)
        {
            if(res.CmsType!= CmsType.Miniprogram)
            {
                return;
            }

            res.Url = GetMiniprogramUrl(res);
        }
        #endregion

        #region 保存系统功能资源
        /// <summary>
        /// 保存系统功能资源
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<UpdateSysfunctionResResponse> UpdateSysfunctionRes(UpdateSysfunctionResRequest request)
        {
            var res = new UpdateSysfunctionResResponse() { Data = new List<long>() };
            try
            {
                DateTime now = DateTime.Now;
                var entityList = ModelConvertJson.ConvertModel<List<SysfunctionResModel>, List<SysfunctionRes>>(request.UpdateList);
                if (entityList != null)
                {
                    foreach (var entity in entityList)
                    {
                        entity.UpdateTime = now;
                        if (entity.ID <= 0)
                        {
                            entity.CreateTime = now;
                            await sysfunctionResRepo.InsertAsync(entity);
                        }
                        else
                        {
                            await sysfunctionResRepo.UpdateOneAsync(t => t.ID == entity.ID, entity);
                        }
                        res.Data.Add(entity.ID);
                    }
                }
            }
            catch(Exception ex)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = "异常：" + ex.Message;
            }
            return res;
        }
        #endregion

        #region 获取系统功能资源列表
        public static async Task<GetSysfunctionResListResponse> GetSysfunctionResList(GetSysfunctionResListRequest request)
        {
            var res = new GetSysfunctionResListResponse() { Data = new List<SysfunctionResModel>()};
            try
            {
                var entityList = await sysfunctionResRepo.GetListAsync(t => request.ResIDList.Contains(t.ID));
                res.Data = ModelConvertJson.ConvertModel<List<SysfunctionRes>, List<SysfunctionResModel>>(entityList);
            }
            catch (Exception ex)
            {
                res.Code = (int)CodeEnum.Error;
                res.Message = "异常：" + ex.Message;
            }
            return res;
        }
        #endregion

    }
}
