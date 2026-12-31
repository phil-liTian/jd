using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Entity.PageBuild;
using Mc.Mall.Enum;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.ViewModel;
using MongoDB.Bson;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Xml.Linq;
using SysFuncOptionVM = Mc.Mall.Service.ContractModel.SysFuncOptionVM;

namespace Mc.Mall.MP.Business
{
    /// <summary>
    /// 系统功能
    /// </summary>
    public static class SysfuncBusiness
    {
        #region 初始化
        /// <summary>
        /// 系统功能资源
        /// </summary>
        private static SysfunctionResRepo sysfunctionResRepo
        {
            get { return RepositoryContainer.Resolve<SysfunctionResRepo>(); }
        }

        private static PromotionCategoryRepo promotionCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<PromotionCategoryRepo>();
            }
        }

        #endregion

        #region 系统功能
        #region 解析系统功能url或js事件
        /// <summary>
        /// 解析系统功能url或js事件
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetSysfunctionUrlResponse> GetSysfunctionUrl(GetSysfunctionUrlRequest request, PQRLocation pQRLocation = null)
        {
            var res = new GetSysfunctionUrlResponse() { Data = new SysfunctionModel() { SysfunctionResID = request.SysfunctionResID } };
            try
            {
                SysfunctionRes entity = null;
                if (request.SysfunctionResID > 0)
                {
                    entity = await sysfunctionResRepo.GetAsync(request.SysfunctionResID);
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
                        res.Data.Url = GetSysFuncURL(entity.MallID, entity.OptionType, entity.OptionLevel1, entity.OptionLevel2, entity.CategoryID, entity.SubCategoryID, entity.RefID, pQRLocation);
                        break;
                    case SysfuncOptionType.JsEvent:
                        res.Data.JsEvent = entity.JsEvent;
                        break;
                    default:
                        res.Code = (int)CodeEnum.Fail;
                        res.Message = "无效的系统功能类型";
                        return res;
                }

                if (entity.OptionLevel1.HasValue)
                {
                    res.Data.TarOption = entity.OptionLevel1;
                }
                //如果有二级选项，以二级选项为最终选项
                if (entity.OptionLevel2.HasValue)
                {
                    res.Data.TarOption = entity.OptionLevel2;
                }

                if (res.Data == null || string.IsNullOrWhiteSpace(res.Data.Url) && res.Data.JsEvent.HasValue == false)
                {
                    res.Code = (int)CodeEnum.Fail;
                    res.Message = "解析url失败";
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
                            SysfunctionResID = itemResID
                        });
                        if (resItem.Code != (int)CodeEnum.Success)
                        {
                            res.Data.Add(new SysfunctionModel()
                            {
                                SysfunctionResID = itemResID,
                                Url = resItem.Data.Url,
                                JsEvent = resItem.Data.JsEvent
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
        private static string GetSysFuncURL(long mallID, SysfuncOptionType optionType, MSysfunctionList? optionLevel1, MSysfunctionList? optionLevel2, long? categoryID, long? subCategoryID, long? refID, PQRLocation pQRLocation = null)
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
                    url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString());
                    break;
                case SysfuncOptionType.Category:
                    url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", "-1");
                    break;
                case SysfuncOptionType.SubCategory:
                    url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", subCategoryID.Value.ToString());
                    break;
                case SysfuncOptionType.Detail:
                    url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{refID}", refID.Value.ToString());
                    break;
                default:
                    break;
            }

            return url;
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
            var payUrl = $"https://m{envFlag}.mallcoo.cn/a/mallcoopay/";
            return payUrl;
        }

        #endregion
        /// <summary>
        /// 根据系统功能获得url
        /// </summary>
        /// <returns></returns>
        public static string GetSysFuncURL(long mallID, ActivityType activityType)
        {
            string url = "";
            //home
            if (activityType == ActivityType.Wait)
            {
                url = BusWebConfig.SiteDomain_SPLapp + mallID + "/Other/Comingsoon";
            }
            else if (activityType == ActivityType.Feedback)//意见反馈
            {
                url = BusWebConfig.SiteDomain_SPLapp + mallID + "/Feedback/List";
            }
            else if (activityType == ActivityType.CouponPack)//我的券包
            {
                url = BusWebConfig.SiteDomain_SPLapp + mallID + "/Coupon/Index";
            }
            else if (activityType == ActivityType.MyQueue)//我的排号
            {
                url = BusWebConfig.SiteDomain_SPLapp + mallID + "/Food/RankList";
            }

            //uesr
            else if (activityType == ActivityType.Mine)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/Center";
            }
            else if (activityType == ActivityType.BonusSearch)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/Point/List";
            }
            else if (activityType == ActivityType.MemberBenefits)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/Right/Privilege";
            }
            else if (activityType == ActivityType.CheckIn)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/Checkin/Detail";
            }
            else if (activityType == ActivityType.Notice)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/Notice/List";
            }
            else if (activityType == ActivityType.SelfIntegral)
            {
                url = BusWebConfig.SiteDomain_UserCenter + mallID + "/SelfIntegral";
            }

            //park车场
            else if (activityType == ActivityType.Park)
            {
                url = BusWebConfig.SiteDomain_Park + mallID + "/Park/List";
            }
            else if (activityType == ActivityType.ParkOrder)
            {
                url = BusWebConfig.SiteDomain_Park + mallID + "/Order/List";
            }

            //团购
            else if (activityType == ActivityType.MallGroupon)
            {
                url = BusWebConfig.SiteDomain_SPLappTuan + mallID + "/Order/Index";
            }

            //电影
            else if (activityType == ActivityType.MovieOrder)//电影订单
            {
                url = BusWebConfig.SiteDomain_SPLappMovie + mallID + "/Order/List";
            }


            return url;
        }


        /// <summary>
        /// 根据轻应用站点获取域名
        /// </summary>
        /// <param name="site"></param>
        /// <returns></returns>
        public static string GetDomain(LappSite site)
        {
            string domain = "";
            switch (site)
            {
                case LappSite.Home_Mobile:
                    domain = BusWebConfig.SiteDomain_SPLapp;
                    break;
                case LappSite.User_Mobile:
                    domain = BusWebConfig.SiteDomain_UserCenter;
                    break;
                case LappSite.Groupon_Mobile:
                    domain = BusWebConfig.SiteDomain_SPLappTuan;
                    break;
                case LappSite.Park_Mobile:
                    domain = BusWebConfig.SiteDomain_Park;
                    break;
                case LappSite.Movie_Mobile:
                    domain = BusWebConfig.SiteDomain_SPLappMovie;
                    break;
                case LappSite.LuckDraw_Mobile:
                    domain = BusWebConfig.SiteDomain_SPLuckDraw;
                    break;
                case LappSite.Content_Mobile:
                    domain = BusWebConfig.SiteDomain_LappContent;
                    break;
                default:
                    break;
            }

            return domain;
        }

        ///// <summary>
        ///// 从xml文件中获取系统功能列表，不包含具体详情列表、具体分类列表等动态数据
        ///// </summary>
        //public static List<SysFuncOptionVM> GetSysFuncOptionList()
        //{
        //    var optionList = new List<SysFuncOptionVM>();

        //    //string enumString = "";//生成枚举代码
        //    //string enumStringFormat = "/// <summary>\r\n/// {0}\r\n/// </summary>\r\n{1},\r\n";

        //    //获取完整系统功能xml
        //    string xmlFilePath = AppDomain.CurrentDomain.BaseDirectory + "Util\\MSysfunction.xml";
        //    var xmlLevel1List = XElement.Load(xmlFilePath).Elements("Level1");
        //    if (xmlLevel1List != null)
        //    {
        //        foreach (var t1 in xmlLevel1List)
        //        {
        //            //一级系统功能
        //            SysFuncOptionVM optionLevel1 = GetSysFuncOptionVM(t1);
        //            if (optionLevel1 == null)
        //            {
        //                continue;
        //            }
        //            //enumString += string.Format(enumStringFormat, optionLevel1.Name, optionLevel1.Code);

        //            var t2List = t1.Elements("Level2");
        //            if (t2List != null)
        //            {
        //                optionLevel1.ChildrenList = new List<SysFuncOptionVM>();
        //                foreach (var t2 in t2List)
        //                {
        //                    //二级系统功能
        //                    SysFuncOptionVM optionLevel2 = GetSysFuncOptionVM(t2);
        //                    if (optionLevel2 == null)
        //                    {
        //                        continue;
        //                    }
        //                    //enumString += string.Format(enumStringFormat, optionLevel2.Name, optionLevel2.Code);
        //                    optionLevel1.ChildrenList.Add(optionLevel2);
        //                }

        //            }

        //            optionList.Add(optionLevel1);
        //        }
        //    }

        //    return optionList;
        //}

        ///// <summary>
        ///// 从一个xml元素中获取系统功能数据
        ///// </summary>
        ///// <param name="xElement"></param>
        ///// <returns></returns>
        //private static SysFuncOptionVM GetSysFuncOptionVM(XElement xElement)
        //{
        //    if (xElement == null)
        //    {
        //        return null;
        //    }
        //    MSysfunctionList mSysfunction = MSysfunctionList.Movie;
        //    LappSite oSite = LappSite.Home_Mobile;
        //    SysfuncOptionType optionType = SysfuncOptionType.Label;
        //    MJsEvent jsEvent = MJsEvent.WXScan;

        //    var model = new SysFuncOptionVM();
        //    model.Name = xElement.Attribute("name").Value;
        //    model.Code = xElement.Attribute("code").Value;
        //    if(System.Enum.TryParse<MSysfunctionList>(xElement.Attribute("code").Value, out mSysfunction))
        //    {
        //        model.MSysfunction = mSysfunction;
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    if (System.Enum.TryParse<SysfuncOptionType>(xElement.Attribute("type").Value, out optionType))
        //    {
        //        model.OptionType = optionType;
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    model.Url = xElement.Attribute("url").Value;
        //    if (System.Enum.TryParse<LappSite>(xElement.Attribute("siteID").Value, out oSite))
        //    {
        //        model.Site = oSite;
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //    if (xElement.Attribute("jsevent")!=null && System.Enum.TryParse<MJsEvent>(xElement.Attribute("jsevent").Value, out jsEvent))
        //    {
        //        model.JsEvent = jsEvent;
        //    }

        //    return model;
        //}

        /// <summary>
        /// 根据所选系统功能获取分类数据
        /// </summary>
        public static async Task<List<SysfuncCategoryVM>> GetSysfuncCategoryList(long mallID, MSysfunctionList parentMsysfunction)
        {
            var categoryList = new List<SysfuncCategoryVM>();

            switch (parentMsysfunction)
            {
                //分类
                case MSysfunctionList.ActivityCategory://活动分类
                    {
                        var list = await promotionCategoryRepo.GetList(mallID, PromotionUsedForType.Activity, false);
                        if (list != null)
                        {
                            foreach (var t in list)
                            {
                                categoryList.Add(new SysfuncCategoryVM() { ID = t.ID.ToString(), Name = t.Name, Level = t.Level, ParentID = t.ParentID.ToString() });
                            }
                        }
                    }
                    break;
                case MSysfunctionList.PromotionCategory://优惠分类
                    {
                        var list = await promotionCategoryRepo.GetList(mallID, PromotionUsedForType.Promotion, false);
                        if (list != null)
                        {
                            foreach (var t in list)
                            {
                                categoryList.Add(new SysfuncCategoryVM() { ID = t.ID.ToString(), Name = t.Name, Level = t.Level, ParentID = t.ParentID.ToString() });
                            }
                        }
                    }
                    break;

                case MSysfunctionList.MallGrouponCategory://团购分类
                    {
                        var CategoryResult = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetCategorysAsync(new Mc.Tuan.API.ContractModel.TuanList.GetCategoryList() { MallID = mallID });
                        if (CategoryResult.Code == 1)
                        {
                            var list = CategoryResult.Data;
                            if (list != null)
                            {
                                foreach (var t in list)
                                {
                                    categoryList.Add(new SysfuncCategoryVM() { ID = t.Id.ToString(), Name = t.Name, Level = 1, ParentID = "" });
                                }
                            }
                        }
                    }
                    break;

                case MSysfunctionList.GiftCategory://礼品分类
                    {
                        var result = await Mc.Gift.Client.APIClient.GetInstance.GetCategoryListAsync(new Gift.ClientApp.Service.ContractModel.GiftCategoryRequest
                        {
                            MallID = mallID,
                            PageSize = 50 
                        });
                        if(result.Code==1 && result.Data != null)
                        {
                            foreach(var t in result.Data)
                            {
                                categoryList.Add(new SysfuncCategoryVM() { ID = t.ID.ToString(), Name = t.Name, Level = 1, ParentID = "" });
                            }
                        }
                    }
                    break;
                case MSysfunctionList.ProductChoiseCategory:// 电商精选分类
                    {
                        // 获取电商精选分类
                        //var shoppingMallResult = ShoppingMall.Service.Client.APIClient.GetInstance.GetProductChosenCategory(mallId: mallID);
                        var shoppingMallResult = ShoppingMall.Service.Client.APIClient.GetInstance.GetCategoryChosen(mallId: mallID);
                        if (shoppingMallResult.Code==1 && shoppingMallResult.Data!=null)
                        {
                            foreach(var t in shoppingMallResult.Data)
                            {
                                categoryList.Add(new SysfuncCategoryVM() { ID = t.ID.ToString(), Name = t.Name, Level = 1, ParentID = "" });
                            }
                        }
                    }
                    break;

                default:
                    break;
            }

            return categoryList;
        }


        ///// <summary>
        ///// 获取url（js事件类型返回js事件名）
        ///// </summary>
        ///// <param name="mallID"></param>
        ///// <param name="optionType"></param>
        ///// <param name="optionLevel1"></param>
        ///// <param name="optionLevel2"></param>
        ///// <param name="categoryID"></param>
        ///// <param name="subCategoryID"></param>
        ///// <param name="refID"></param>
        ///// <returns></returns>
        //public static string GetSysFuncURL(long mallID, SysfuncOptionType optionType, MSysfunctionList optionLevel1, MSysfunctionList? optionLevel2, long? categoryID, long? subCategoryID, long? refID)
        //{
        //    string siteDomain = "";
        //    string url = "";
        //    string urlFormat = "";

        //    var tarSysFuncOptionVM = new SysFuncOptionVM();
        //    var optionList = GetSysFuncOptionList();
        //    var optionList1 = optionList.Where(t => t.MSysfunction == optionLevel1).ToList();
        //    if(optionList1==null || optionList1.Count == 0)
        //    {
        //        return url;
        //    }

        //    if (optionLevel2.HasValue == false)//没有第二级选项,或者二级选项是具体分类或具体详情
        //    {
        //        tarSysFuncOptionVM = optionList1[0];
        //    }
        //    else
        //    {
        //        if (optionList1[0].ChildrenList != null)
        //        {
        //            var optionList2 = optionList1[0].ChildrenList.Where(t => t.MSysfunction == optionLevel2).ToList();
        //            if(optionList2!=null && optionList2.Count > 0)
        //            {
        //                tarSysFuncOptionVM = optionList2[0];
        //            }
        //        }
        //    }

        //    //if (type== SysFuncOptionType.JsEvent)
        //    //{
        //    //    return tarSysFuncOptionVM.JsEvent;
        //    //}

        //    urlFormat = tarSysFuncOptionVM.Url;
        //    if (string.IsNullOrWhiteSpace(urlFormat))
        //    {
        //        return url;
        //    }
        //    siteDomain = GetDomain(tarSysFuncOptionVM.Site);

        //    switch (optionType)
        //    {
        //        case SysfuncOptionType.Url:
        //            url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString());
        //            break;
        //        case SysfuncOptionType.Category:
        //            url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", "-1");
        //            break;
        //        case SysfuncOptionType.SubCategory:
        //            url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{cateID}", categoryID.Value.ToString()).Replace("{subCateID}", subCategoryID.Value.ToString());
        //            break;
        //        case SysfuncOptionType.Detail:
        //            url = siteDomain + urlFormat.Replace("{mallID}", mallID.ToString()).Replace("{refID}", refID.Value.ToString());
        //            break;
        //        default:
        //            break;
        //    }

        //    return url;
        //}

        private static void FillMiniprogramUrl(SysfunctionRes res)
        {
            if (res.CmsType != CmsType.Miniprogram)
            {
                return;
            }

            var envFlag = Utils.WebConfig.EnvironmentDomainFlag;
            var mallid = res.MallID;
            var appid = res.Miniprogram.AppID;
            var path = !string.IsNullOrEmpty(res.Miniprogram.Path) ? HttpUtility.UrlEncode(res.Miniprogram.Path) : "";
            var extraData = !string.IsNullOrEmpty(res.Miniprogram.ExtraData) ? HttpUtility.UrlEncode(res.Miniprogram.ExtraData) : "";

            res.Url = $"http://m{envFlag}.mallcoo.cn/a/liteapp/{mallid}/navigateToMiniProgram?appId={appid}&path={path}&params={extraData}";
        }

        /// <summary>
        /// 保存系统功能资源
        /// </summary>
        /// <param name="model"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static async Task UpdateSysfunctionRes(SysfunctionRes model, long userID, string userName)
        {
            DateTime now = DateTime.Now;

            FillMiniprogramUrl(model);

            if (model.ID > 0)
            {//编辑
                var orginModel = await sysfunctionResRepo.GetAsync(t => t.ID == model.ID && t.MallID == model.MallID, readPreference: MongoDB.Driver.ReadPreference.Primary);
                if (orginModel == null)
                {
                    return;
                }
                var oldomcc = orginModel.ToBsonDocument();

                //update
                orginModel.CmsType = model.CmsType;
                orginModel.Url = model.Url;
                orginModel.OptionType = model.OptionType;
                orginModel.OptionLevel1 = model.OptionLevel1;
                orginModel.OptionLevel2 = model.OptionLevel2;
                orginModel.CategoryID = model.CategoryID;
                orginModel.SubCategoryID = model.SubCategoryID;
                orginModel.RefID = model.RefID;
                orginModel.RefName = model.RefName;
                orginModel.JsEvent = model.JsEvent;
                orginModel.ResDesc = model.ResDesc;
                orginModel.Miniprogram = model.Miniprogram;

                orginModel.UpdateTime = now;
                orginModel.UpdatorID = userID;
                orginModel.Updator = userName;

                await sysfunctionResRepo.UpdateAsync(t => t.ID == orginModel.ID, orginModel, oldomcc, true);
                model = orginModel;
            }
            else
            {//新增
                model.CreateTime = now;
                model.CreatorID = userID;
                model.Creator = userName;

                model.UpdateTime = model.CreateTime;
                model.UpdatorID = userID;
                model.Updator = userName;

                await sysfunctionResRepo.InsertAsync(model, true);
            }
        }

        public static async Task DelSysfunctionRes(long ID, long userID, string userName)
        {
            if (ID <= 0)
            {
                return;
            }

            DateTime now = DateTime.Now;
            var orginModel = await sysfunctionResRepo.GetAsync(t => t.ID == ID, readPreference: MongoDB.Driver.ReadPreference.Primary);
            if (orginModel == null)
            {
                return;
            }
            var oldomcc = orginModel.ToBsonDocument();
            orginModel.Status = Status.Deleted;
            orginModel.UpdateTime = now;
            orginModel.UpdatorID = userID;
            orginModel.Updator = userName;

            await sysfunctionResRepo.UpdateAsync(t => t.ID == orginModel.ID, orginModel, oldomcc, true);
        }

        public static List<string> CheckSysfunctionRes(FocusPhotos model)
        {
            //Dictionary<long, SysfunctionRes> errDictRes = new Dictionary<long, SysfunctionRes>();
            List<string> errList = new List<string>();
            int i = 0;
            string err = null;
            string errFormat = "商场{0}共个{1}滚屏，检测：失败；第{2}个滚屏，{3}";
            string successFormat = "商场{0}共个{1}滚屏，检测：OK";
            foreach (var t in model.PhotoInfoList)
            {
                var sysRes = GetNewSysfunctionRes(model.MallID, t, out err);
                if (sysRes == null)
                {
                    errList.Add(string.Format(errFormat, model.MallID, model.PhotoInfoList.Count, i, err));
                }
                i++;
            }
            if (errList.Count == 0)
            {
                errList.Add(string.Format(successFormat, model.MallID, model.PhotoInfoList != null ? model.PhotoInfoList.Count : 0));
            }

            return errList;
        }

        public static List<string> CheckSysfunctionRes(IndexMenu model)
        {
            //Dictionary<long, SysfunctionRes> errDictRes = new Dictionary<long, SysfunctionRes>();
            List<string> errList = new List<string>();
            int i = 0;
            string err = null;
            string errFormat = "商场{0}共{1}个菜单项，检测：失败；第{2}个菜单项，{3}";
            string successFormat = "商场{0}共{1}个菜单项，检测：OK";
            foreach (var t in model.MenuItemList)
            {
                var sysRes = GetNewSysfunctionRes(model.MallID, t, out err);
                if (sysRes == null)
                {
                    errList.Add(string.Format(errFormat, model.MallID, model.MenuItemList.Count, i, err));
                }
                i++;
            }
            if (errList.Count == 0)
            {
                errList.Add(string.Format(successFormat, model.MallID, model.MenuItemList != null ? model.MenuItemList.Count : 0));
            }

            return errList;
        }

        public static List<string> CheckSysfunctionRes(UserCenterSetting model)
        {
            List<string> errList = new List<string>();
            int i = 0;
            string err = null;
            string errFormat = "商场{0}第{1}个功能模块共{2}个列表项，检测：失败；第{3}个菜单项，{4}";
            string successFormat = "商场{0}共{1}个菜单项，检测：OK，待转换系统功能{2}个";
            if (model.FunctionList == null)
            {
                return errList;
            }

            int itemCount=0;
            int willFuncCount=0;//待转换系统功能
            int funcIndex=0;
            foreach (var aFunction in model.FunctionList)//功能模块
            {
                if (aFunction.FuncItemList == null)
                {
                    funcIndex++;
                    continue;
                }
                foreach (var item in aFunction.FuncItemList)
                {
                    if (item.SysfunctionResID > 0)
                    {
                        i++;
                        continue;
                    }
                    var sysRes = GetNewSysfunctionRes(model.MallID, item, out err);
                    if (sysRes == null)
                    {
                        errList.Add(string.Format(errFormat, model.MallID, funcIndex, aFunction.FuncItemList.Count, i, err));
                    }
                    i++;
                    willFuncCount++;
                }
                itemCount += aFunction.FuncItemList.Count;
                funcIndex++;
            }
            if (errList.Count == 0)
            {
                errList.Add(string.Format(successFormat, model.MallID, itemCount, willFuncCount));
            }

            return errList;
        }

        public static List<string> CheckSysfunctionRes(TempleteActivity model)
        {
            List<string> errList = new List<string>();
            int i = 0;
            string err = null;
            string errFormat = "商场{0}共{1}个菜单项，检测：失败；第{2}个菜单项，{3}";
            string successFormat = "商场{0}共{1}个菜单项，检测：OK";
            foreach (var t in model.ActivityInfoList)
            {
                var sysRes = GetNewSysfunctionRes(model.MallID, t, out err);
                if (sysRes == null)
                {
                    errList.Add(string.Format(errFormat, model.MallID, model.ActivityInfoList.Count, i, err));
                }
                i++;
            }
            if (errList.Count == 0)
            {
                errList.Add(string.Format(successFormat, model.MallID, model.ActivityInfoList != null ? model.ActivityInfoList.Count : 0));
            }

            return errList;
        }



        /// <summary>
        /// 旧系统功能转换成新系统功能
        /// </summary>
        /// <param name="oldModel"></param>
        /// <returns></returns>
        public static SysfunctionRes GetNewSysfunctionRes(long mallID, PhotoInfo oldModel, out string err)
        {
            err = "";
            return GetNewSysfunctionRes(out err, mallID, oldModel.TargetPageType, oldModel.Type, SysfuncUsage.FocusPhoto, 1, oldModel.ActivityID, oldModel.ActivityName, oldModel.Url, oldModel.CategoryID, oldModel.CategoryName, oldModel.SubCategoryID, oldModel.SubCategoryName);
        }

        /// <summary>
        /// 旧系统功能转换成新系统功能
        /// </summary>
        /// <param name="oldModel"></param>
        /// <returns></returns>
        public static SysfunctionRes GetNewSysfunctionRes(long mallID, MenuItem oldModel, out string err)
        {
            err = "";
            return GetNewSysfunctionRes(out err, mallID, oldModel.TargetPageType, oldModel.Type, SysfuncUsage.IndexMenu, 1, oldModel.ActivityID, oldModel.ActivityName, oldModel.Url, oldModel.CategoryID, oldModel.CategoryName, oldModel.SubCategoryID, oldModel.SubCategoryName);
        }


        public static async Task GetNewSysfunctionRes(UserCenterSetting model)
        {
            string err = "";
            foreach (var aFunction in model.FunctionList)//功能模块
            {
                if (aFunction.FuncItemList == null)
                {
                    continue;
                }
                foreach (var item in aFunction.FuncItemList)
                {
                    if (item.SysfunctionResID > 0)
                    {
                        continue;
                    }
                    var sysRes = SysfuncBusiness.GetNewSysfunctionRes(model.MallID, item, out err);
                    if (sysRes != null)
                    {
                        await UpdateSysfunctionRes(sysRes, model.UpdatorID, model.Updator);
                        item.SysfunctionResID = sysRes.ID;
                        item.ResDesc = sysRes.ResDesc;
                    }
                }
            }
        }

        /// <summary>
        /// 旧系统功能转换成新系统功能
        /// </summary>
        /// <param name="oldModel"></param>
        /// <returns></returns>
        public static SysfunctionRes GetNewSysfunctionRes(long mallID, FunctionModule oldModel, out string err)
        {
            err = "";
            return GetNewSysfunctionRes(out err, mallID, oldModel.CmsType, oldModel.ActivityType, oldModel.FuntionURL, SysfuncUsage.UserCenter, 1);
        }

        /// <summary>
        /// 旧系统功能转换成新系统功能
        /// </summary>
        /// <param name="oldModel"></param>
        /// <returns></returns>
        public static SysfunctionRes GetNewSysfunctionRes(long mallID, ItemActivityInfo oldModel, out string err)
        {
            err = "";
            return GetNewSysfunctionRes(out err, mallID, oldModel.TargetPageType, oldModel.Type, SysfuncUsage.Row, 1, oldModel.ActivityID, oldModel.ActivityName, oldModel.Url, oldModel.CategoryID, oldModel.CategoryName, oldModel.SubCategoryID, oldModel.SubCategoryName);
        }

        /// <summary>
        /// 旧系统功能转换成新系统功能（模板图文的标题）
        /// </summary>
        /// <param name="oldModel"></param>
        /// <returns></returns>
        public static SysfunctionRes GetNewSysfunctionRes(long mallID, TempleteActivity oldModel, out string err)
        {
            err = "";
            return GetNewSysfunctionRes(out err, mallID, oldModel.TargetPageType, oldModel.Type, SysfuncUsage.Row, 1, null, "", oldModel.Url, oldModel.CategoryID, oldModel.CategoryName, oldModel.SubCategoryID, oldModel.SubCategoryName);
        }

        /// <summary>
        /// 将旧系统功能选项转换为新系统功能资源
        /// </summary>
        /// <param name="cmsType"></param>
        /// <returns></returns>
        private static SysfunctionRes GetNewSysfunctionRes(out string err, long mallID, TargetPageType targetPageType, ActivityType type, SysfuncUsage usage, int publishState, long? refID = null, string refName = "", string url = "", long? categoryID = null,string cateName=null, long? subCategoryID = null,string subCateName=null)
        {
            err = "";
            var res = new SysfunctionRes()
            {
                MallID = mallID,
                Usage = usage,
                PublishState = publishState,
                RefName = refName
            };

            long cateID = categoryID.HasValue ? categoryID.Value : -1;
            long subCateID = subCategoryID.HasValue ? subCategoryID.Value : -1;

            if (targetPageType == TargetPageType.WebView)//链接
            {
                res.CmsType = CmsType.CustomUrl;
                res.OptionType = SysfuncOptionType.CustomUrl;
                res.Url = url;
                res.ResDesc = url;
                return res;
            }
            else if (targetPageType == TargetPageType.List || targetPageType == TargetPageType.Detail)//"列表"，对应新系统功能：列表、一级分类、二级分类；详情
            {
                res.CmsType = CmsType.Sysfunc;
                if (targetPageType == TargetPageType.List)
                {
                    res.OptionType = SysfuncOptionType.Url;
                }
                else
                {
                    res.OptionType = SysfuncOptionType.Detail;
                }

                switch (type)
                {
                    case ActivityType.Activity:
                        res.OptionLevel1 = MSysfunctionList.Activity;

                        if (targetPageType == TargetPageType.List)//"列表"，对应新系统功能：列表、一级分类、二级分类
                        {
                            if (cateID <= 0)
                            {//根分类，那就是列表咯
                                res.OptionLevel2 = MSysfunctionList.ActivityList;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            }
                            else
                            {
                                res.OptionType = SysfuncOptionType.Category;
                                res.OptionLevel2 = MSysfunctionList.ActivityCategory;//分类
                                res.CategoryID = cateID;
                                res.CategoryName = cateName;
                                if (subCateID <= 0)
                                {//一级分类
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.CategoryName;
                                }
                                else
                                {//二级分类
                                    res.SubCategoryID = subCateID;
                                    res.SubCategoryName = subCateName;
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.SubCategoryName;
                                }
                            }
                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            if (refID.HasValue)
                            {
                                res.OptionLevel2 = MSysfunctionList.ActivityDetail;
                                res.RefID = refID;
                                res.RefName = refName;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.RefName;
                            }
                            else
                            {
                                err = "活动详情没有refID";
                                return null;
                            }
                        }
                        break;

                    case ActivityType.Promotion:
                        res.OptionLevel1 = MSysfunctionList.Promotion;

                        if (targetPageType == TargetPageType.List)
                        {
                            if (cateID <= 0)
                            {//根分类，那就是列表咯
                                res.OptionLevel2 = MSysfunctionList.PromotionList;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            }
                            else
                            {
                                res.OptionType = SysfuncOptionType.Category;
                                res.OptionLevel2 = MSysfunctionList.PromotionCategory;//分类
                                res.CategoryID = cateID;
                                res.CategoryName = cateName;
                                if (subCateID <= 0)
                                {//一级分类
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.CategoryName;
                                }
                                else
                                {//二级分类
                                    res.SubCategoryID = subCateID;
                                    res.SubCategoryName = subCateName;
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.SubCategoryName;
                                }
                            }

                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            if (refID.HasValue)
                            {
                                res.OptionLevel2 = MSysfunctionList.PromotionDetail;
                                res.RefID = refID;
                                res.RefName = refName;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.RefName;
                            }
                            else
                            {
                                err = "优惠详情没有refID";
                                return null;
                            }
                        }
                        break;


                    case ActivityType.Shop:
                        res.OptionLevel1 = MSysfunctionList.Shop;

                        if (targetPageType == TargetPageType.List)
                        {
                            res.OptionLevel2 = MSysfunctionList.ShopList;
                            res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //if (cateID <= 0)
                            //{//根分类，那就是列表咯
                            //    res.OptionLevel2 = MSysfunctionList.ShopList;
                            //    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //}
                            //else
                            //{//商户没有分类
                            //    err = "商户分类没有对应的新系统功能";
                            //    return null;
                            //}
                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            if (refID.HasValue)
                            {
                                res.OptionLevel2 = MSysfunctionList.ShopDetail;
                                res.RefID = refID;
                                res.RefName = refName;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.RefName;
                            }
                            else
                            {
                                err = "商户详情没有refID";
                                return null;
                            }
                        }
                        break;


                    case ActivityType.ResShop:
                        res.OptionLevel1 = MSysfunctionList.Food;
                        if (targetPageType == TargetPageType.List)
                        {
                            res.OptionLevel2 = MSysfunctionList.FoodList;
                            res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //if (cateID <= 0)
                            //{//根分类，那就是列表咯
                            //    res.OptionLevel2 = MSysfunctionList.FoodList;
                            //    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //}
                            //else
                            //{//餐饮商户没有分类
                            //    err = "餐饮商户分类没有对应的新系统功能";
                            //    return null;
                            //}
                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            err = "餐饮商户详情没有对应的新系统功能";
                            return null;
                        }
                        break;


                    case ActivityType.MallGroupon://团购
                        res.OptionLevel1 = MSysfunctionList.MallGroupon;
                        if (targetPageType == TargetPageType.List)
                        {
                            if (cateID <= 0)
                            {//根分类，那就是列表咯
                                res.OptionLevel2 = MSysfunctionList.MallGrouponList;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            }
                            else
                            {
                                res.OptionType = SysfuncOptionType.Category;
                                res.OptionLevel2 = MSysfunctionList.MallGrouponCategory;//分类
                                res.CategoryID = cateID;
                                if (subCateID <= 0)
                                {//一级分类
                                    res.CategoryName = cateName;
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.CategoryName;
                                }
                                else
                                {//二级分类
                                    res.SubCategoryID = subCateID;
                                    res.SubCategoryName = subCateName;
                                    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.SubCategoryName;
                                }
                            }
                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            if (refID.HasValue)
                            {
                                res.OptionLevel2 = MSysfunctionList.MallGrouponDetail;
                                res.RefID = refID;
                                res.RefName = refName;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.RefName;
                            }
                            else
                            {
                                err = "团购详情没有refID";
                                return null;
                            }
                        }
                        break;


                    case ActivityType.Movie:
                        res.OptionLevel1 = MSysfunctionList.Movie;

                        if (targetPageType == TargetPageType.List)
                        {
                            res.OptionLevel2 = MSysfunctionList.CinemaList;
                            res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //if (cateID <= 0)
                            //{//根分类，那就是列表咯
                            //    res.OptionLevel2 = MSysfunctionList.CinemaList;
                            //    res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                            //}
                            //else
                            //{//电影没有分类
                            //    err = "电影分类没有对应的新系统功能";
                            //    return null;
                            //}
                        }
                        else if (targetPageType == TargetPageType.Detail)//"详情")
                        {
                            if (refID.HasValue)
                            {
                                res.OptionLevel2 = MSysfunctionList.CinemaDetail;
                                res.RefID = refID;
                                res.RefName = refName;
                                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description() + ">" + res.RefName;
                            }
                            else
                            {
                                err = "电影详情（影院）没有refID";
                                return null;
                            }
                        }
                        break;

                    default:
                        err = "此列表/详情没有对应的新系统功能：" + type.ToString() + "（" + type.Description() + "）";
                        return null;
                }

                return res;
            }
            else if (targetPageType == TargetPageType.Link)//"系统功能")
            {
                res.CmsType = CmsType.Sysfunc;
                res.OptionType = SysfuncOptionType.Url;
                res.OptionLevel1 = MSysfunctionList.UserCenter;//默认都是个人中心

                switch (type)
                {
                    case ActivityType.Mine://"我的"
                        res.OptionLevel2 = MSysfunctionList.UserCenterIndex;
                        break;
                    case ActivityType.BonusSearch://"积分查询"
                        res.OptionLevel2 = MSysfunctionList.BonusSearch;
                        break;
                    case ActivityType.MemberBenefits:// "会员权益"
                        res.OptionLevel2 = MSysfunctionList.MemberBenefits;
                        break;
                    case ActivityType.CheckIn:// "签到"，对应：应用功能>扫一扫
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.Checkin;
                        break;
                    case ActivityType.Notice:// "消息"
                        res.OptionLevel1 = MSysfunctionList.Notice;
                        break;
                    case ActivityType.Park://"停车场"
                        res.OptionLevel1 = MSysfunctionList.Park;
                        res.OptionLevel2 = MSysfunctionList.ParkList;
                        break;
                    case ActivityType.SelfIntegral://"自助积分"
                        res.OptionLevel1 = MSysfunctionList.Integral;
                        res.OptionLevel2 = MSysfunctionList.SelfIntegral;
                        break;
                    case ActivityType.Scan://"扫一扫"，对应：应用功能>扫一扫
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.ScanQRCode;
                        break;
                    case ActivityType.Wait://"敬请期待"，对应：应用功能>敬请期待
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.Wait;
                        break;

                    default:
                        err = "此系统功能没有对应的新系统功能：" + type.ToString() + "（" + type.Description() + "）";
                        return null;
                        break;
                }

                res.ResDesc = res.OptionLevel1.Description() + ">" + res.OptionLevel2.Description();
                return res;
            }
            else
            {
                err = "此系统功能没有对应的新系统功能，未知道的targetPageType：" + targetPageType.ToString();
                return null;
            }

            return res;
        }


        /// <summary>
        /// 将旧系统功能选项转换为新系统功能资源
        /// </summary>
        /// <param name="cmsType"></param>
        /// <returns></returns>
        private static SysfunctionRes GetNewSysfunctionRes(out string err, long mallID, string cmsType, ActivityType? type, string url, SysfuncUsage usage, int publishState)
        {
            err = "";
            var res = new SysfunctionRes()
            {
                MallID = mallID,
                Usage = usage,
                PublishState = publishState,
            };

            if (cmsType == "sysfunc")
            {
                res.CmsType = CmsType.Sysfunc;
                res.OptionType = SysfuncOptionType.Url;
                switch (type)
                {
                    case ActivityType.BonusSearch:
                        res.OptionLevel1 = MSysfunctionList.UserCenter;
                        res.OptionLevel2 = MSysfunctionList.BonusSearch;
                        break;
                    case ActivityType.MemberBenefits:
                        res.OptionLevel1 = MSysfunctionList.UserCenter;
                        res.OptionLevel2 = MSysfunctionList.MemberBenefits;
                        break;
                    case ActivityType.CheckIn:
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.Checkin;
                        break;
                    case ActivityType.Notice:
                        res.OptionLevel1 = MSysfunctionList.Notice;
                        break;
                    case ActivityType.Park:
                        res.OptionLevel1 = MSysfunctionList.Park;
                        res.OptionLevel2 = MSysfunctionList.ParkList;
                        break;
                    case ActivityType.SelfIntegral:
                        res.OptionLevel1 = MSysfunctionList.Integral;
                        res.OptionLevel2 = MSysfunctionList.SelfIntegral;
                        break;
                    case ActivityType.Wait:
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.Wait;
                        break;
                    case ActivityType.Feedback:
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.Feedback;
                        break;
                    case ActivityType.CouponPack:
                        res.OptionLevel1 = MSysfunctionList.UserCenter;
                        res.OptionLevel2 = MSysfunctionList.CouponIndex;
                        break;
                    case ActivityType.MyQueue:
                        res.OptionLevel1 = MSysfunctionList.Application;
                        res.OptionLevel2 = MSysfunctionList.MyQueue;
                        break;
                    case ActivityType.MallGroupon:
                        res.OptionLevel1 = MSysfunctionList.MallGroupon;
                        res.OptionLevel2 = MSysfunctionList.MallGrouponList;
                        break;
                    case ActivityType.ParkOrder:
                        res.OptionLevel1 = MSysfunctionList.UserCenter;
                        res.OptionLevel2 = MSysfunctionList.ParkOrderList;
                        break;
                    case ActivityType.MovieOrder:
                        res.OptionLevel1 = MSysfunctionList.UserCenter;
                        res.OptionLevel2 = MSysfunctionList.MovieOrderList;
                        break;
                    default:
                        err = "此系统功能没有对应的新系统功能：" + type.ToString() + "（" + type.Description() + "）";
                        return null;
                }

                if (res.CmsType == CmsType.Sysfunc)
                {
                    res.ResDesc = res.OptionLevel1.Description();
                    if (res.OptionLevel2.HasValue)
                    {
                        res.ResDesc += ">" + res.OptionLevel2.Description();
                    }
                }

            }
            else if (cmsType == "url")
            {
                res.Url = url;
                res.CmsType = CmsType.CustomUrl;
                res.OptionType = SysfuncOptionType.CustomUrl;
                res.ResDesc = res.Url;
            }
            else
            {
                err = "此系统功能没有对应的新系统功能，未知的cmsType：" + cmsType;
                return null;
            }


            return res;
        }

        /// <summary>
        /// 根据ID新资源复制到orginID资源（相当于更新了orginID的资源内容）
        /// </summary>
        /// <param name="ID"></param>
        /// <param name="orginID">被覆盖的资源ID，0则新建资源</param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static async Task<SysfunctionRes> CopySysfunctionRes(long ID,long orginID, long userID, string userName)
        {
            if (orginID < 0 || ID<=0)
            {
                return null;
            }

            var model = await sysfunctionResRepo.GetAsync(ID);
            if (model != null)
            {
                model.ID = orginID;
                await UpdateSysfunctionRes(model, userID, userName);
            }
            return model;
        }

        public static async Task CopyRes(List<ISysfunctionRes> itemList, List<long> orgResIDList = null, long userID=0, string userName="")
        {
            if (itemList == null)
            {
                return;
            }

            int resCount = orgResIDList != null ? orgResIDList.Count : 0;
            int resIndex = 0;
            foreach (var item in itemList)
            {
                var resID = resIndex < resCount ? orgResIDList[resIndex] : 0;
                await CopyRes(item, resID, userID, userName);
                resIndex++;
            }
        }

        private static async Task CopyRes(ISysfunctionRes item, long orgResID, long userID = 0, string userName = "")
        {
            var sysRes = await CopySysfunctionRes(item.SysfunctionResID, orgResID, userID, userName);
            if (sysRes != null)
            {
                item.SysfunctionResID = sysRes.ID;
            }
        }


        public static async Task CopyNewRes(List<ISysfunctionRes> itemList, List<long> srcResIDList, long userID = 0, string userName = "")
        {
            if (itemList == null || srcResIDList==null)
            {
                return;
            }

            int resCount = srcResIDList.Count;
            int resIndex = 0;
            foreach (var item in itemList)
            {
                if(resIndex >= resCount)
                {
                    break;
                }
                var resID = srcResIDList[resIndex];
                await CopyNewRes(item, resID, userID, userName);
                resIndex++;
            }
        }

        /// <summary>
        /// 将srcResID资源复制新建一份，并将新资源id返回给item
        /// </summary>
        /// <param name="item"></param>
        /// <param name="srcResID"></param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        private static async Task CopyNewRes(ISysfunctionRes item, long srcResID, long userID = 0, string userName = "")
        {
            if(item==null || srcResID <= 0)
            {
                return;
            }

            var sysRes = await CopySysfunctionRes(srcResID, 0, userID, userName);
            if (sysRes != null)
            {
                item.SysfunctionResID = sysRes.ID;
            }
        }

        /// <summary>
        /// 将用一个资源的内容覆盖另一个资源
        /// </summary>
        /// <param name="srcID">源ID</param>
        /// <param name="trgID">目标ID，将被覆盖的资源</param>
        /// <param name="userID"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        public static async Task CoverSysfunctionRes(long srcID,long trgID, long userID, string userName)
        {
            var srcModel = await sysfunctionResRepo.GetAsync(srcID);
            var trgModel = await sysfunctionResRepo.GetAsync(trgID);
            if (srcModel != null && trgModel!=null)
            {
                trgModel = Mc.Util.ModelConverter.ConvertObject<SysfunctionRes, SysfunctionRes>(srcModel);
                trgModel.ID = trgID;
                await UpdateSysfunctionRes(trgModel, userID, userName);
            }
        }
        #endregion

        public static async Task DealRes(long mallID, List<ISysfunctionRes> itemList, List<SysfunctionRes> sysResList, long userID, string userName)
        {
            if (itemList == null || sysResList == null)
            {
                return;
            }

            int resIndex = 0;
            foreach (var item in itemList)
            {
                if(resIndex>= sysResList.Count)
                {
                    return;
                }
                var sysRes = sysResList[resIndex];
                await DealRes(mallID, item, sysRes, userID, userName);
                resIndex++;
            }
        }

        public static async Task DealRes(long mallID, ISysfunctionRes item, SysfunctionRes sysRes, long userID, string userName)
        {
            if (sysRes == null)
            {
                return;
            }

            if (sysRes.ID > 0 && sysRes.CmsType == 0)
            {
                await DelSysfunctionRes(item.SysfunctionResID, userID, userName);
                item.SysfunctionResID = 0;//选择了无
            }
            else
            {
                sysRes.ID = item.SysfunctionResID;
                sysRes.MallID = mallID;
                await UpdateSysfunctionRes(sysRes, userID, userName);
                item.SysfunctionResID = sysRes.ID;
            }
        }

        public static async Task FixSysfunctionRes_SelfIntegral(long userID, string userName)
        {
            var list =  await sysfunctionResRepo.GetListAsync(t => t.OptionLevel1 == MSysfunctionList.UserCenter && t.OptionLevel2 == MSysfunctionList.SelfIntegral);
            foreach(var item in list)
            {
                item.OptionLevel1 = MSysfunctionList.Integral;
                item.ResDesc = "积分>自动积分";
                await UpdateSysfunctionRes(item, userID, userName);
            }
        }

        public static async Task FixSysfunctionRes_OptionType(long userID, string userName)
        {
            var list = await sysfunctionResRepo.GetListAsync(t => t.CmsType == CmsType.Sysfunc && t.OptionType == SysfuncOptionType.CustomUrl);
            foreach (var item in list)
            {
                item.OptionType = SysfuncOptionType.Url;
                await UpdateSysfunctionRes(item, userID, userName);
            }
        }


        public static async Task<List<long>> FixSysfunctionRes_UCUrl(long userID, string userName)
        {
            var list = await sysfunctionResRepo.GetListAsync(t => t.Url.Contains("m-p.mallcoo.cn") );
            foreach (var item in list)
            {
                item.Url = item.Url.Replace("m-p.mallcoo.cn", "m.mallcoo.cn");
                item.ResDesc = item.ResDesc.Replace("m-p.mallcoo.cn", "m.mallcoo.cn");
                await UpdateSysfunctionRes(item, userID, userName);
            }
            return list.Select(t => t.ID).ToList();
        }

        public static async Task FixSysfunctionRes_Notice(long userID, string userName)
        {
            var list = await GetSysfunctionRes_RowNotice();
            foreach (var item in list)
            {
                item.OptionLevel1 = MSysfunctionList.Notice;
                item.OptionLevel2 = null;
                item.ResDesc = "消息中心";
                await UpdateSysfunctionRes(item, userID, userName);
            }
        }

        public static async Task<List<SysfunctionRes>> GetSysfunctionRes_RowNotice()
        {
            var list = await sysfunctionResRepo.GetListAsync(t => t.OptionLevel2 == MSysfunctionList.Notice && t.Usage == SysfuncUsage.Row);
            return list;
        }
    }
}
