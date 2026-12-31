using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.HostCore.Filter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [PageTracingLog]
    public class PageController : BaseApiController
    {
        /// <summary>
        /// 获取页面管理Json，用于生成C端页面
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetPageJson(GetPageJsonRequest request)
        {
            var res = new ResponseModel<string>();
            var begin = DateTime.Now;
            try
            {
                if (request.PageID.HasValue && request.PageID.Value > 0)
                {
                    var data = await PageService.GetPageJsonV2(mallID: request.MallID, pageID: request.PageID.Value);
                    res.Data = data?.Item1;
                    if (string.IsNullOrEmpty(res.Data))
                    {
                        res.Code = 0;
                        res.Message = "找不到页面Json，请检查是否已配置页面数据";
                    }

                    if (data != null)
                    {
                        Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                    }
                }
                else if(request.PageType== Enum.PageBuild.PageType.ShoppingIndex)
                {
                    var data = await PageService.GetShoppingMallPageJsonV2(mallID: request.MallID);
                    res.Data = data?.Item1;
                    if (string.IsNullOrEmpty(res.Data) && request.IsReturnDefault)
                    {
                        try
                        {
                            data = await PageService.GetShoppingDefaultPageJson(mallID: request.MallID, defaultJson: "");
                            if (string.IsNullOrEmpty(data?.Item1))
                            {
                                var ShoppingDefaultJson = Util.CommonBLL.GetJsonFile();
                                data = await PageService.GetShoppingDefaultPageJson(mallID: request.MallID, defaultJson: ShoppingDefaultJson);                                
                            }
                            if (!string.IsNullOrEmpty(data?.Item1))
                                res.Data = data?.Item1;
                        }
                        catch
                        {

                        }
                    }
                    if (string.IsNullOrEmpty(res.Data))
                    {
                        res.Code = 0;
                        res.Message = "找不到页面Json，请检查是否已配置页面数据";
                    }

                    if (data != null)
                    {
                        Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                    }
                }
                else if(request.PageType == Enum.PageBuild.PageType.VipMember)
                {
                    var data = await PageService.GetVipMemberPageJsonV2(mallID: request.MallID);
                    res.Data = data?.Item1;
                    if (string.IsNullOrEmpty(res.Data))
                    {
                        res.Code = 0;
                        res.Message = "找不到页面Json，请检查是否已配置页面数据";
                    }

                    if (data != null)
                    {
                        Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                    }
                }
                else
                {
                    if(request.Platform == Enum.PlatForm.YunShanFuMini)
                    {
                        request.AppId = "";
                    }
                    var data = await PageService.GetPageJson(request);
                    if (string.IsNullOrEmpty(data?.Item1))
                    {
                        if (request.PageType == Enum.PageBuild.PageType.UCPage)
                        {
                            // 个人中心 是直接微信里面配置appid 
                            if (!string.IsNullOrEmpty(request.AppId))
                            {
                                #region 如果AppId不等于空
                                if(request.Platform== Enum.PlatForm.AliPayMini)
                                {
                                    #region 兼容老数据 如果传递的是小程序 则再微信中查找看看
                                    request.Platform = Enum.PlatForm.WeiXin;
                                    data = await PageService.GetPageJson(request);
                                    #endregion
                                }
                                else if (request.Platform == Enum.PlatForm.WeixinMini)
                                {
                                    #region 兼容老数据 如果传递的是小程序 则再微信中查找看看
                                    request.Platform = Enum.PlatForm.WeiXin;
                                    data = await PageService.GetPageJson(request);
                                    #endregion
                                }
                                else if (request.Platform == Enum.PlatForm.WeiXin)
                                {
                                    #region 如果传递的是微信 则在微信小程序中查找看看
                                    request.Platform = Enum.PlatForm.WeixinMini;
                                    data = await PageService.GetPageJson(request);
                                    #endregion
                                }

                                if (string.IsNullOrEmpty(data?.Item1))
                                {
                                    #region 如果此时还找不到 则直接读取微信的默认
                                    request.AppId = "";
                                    request.Platform = Enum.PlatForm.WeiXin;
                                    data = await PageService.GetPageJson(request);
                                    #endregion
                                }
                                #endregion
                            }
                            else
                            {
                                #region 如果此时还找不到 则直接读取微信的默认
                                request.AppId = "";
                                request.Platform = Enum.PlatForm.WeiXin;
                                data = await PageService.GetPageJson(request);
                                #endregion
                            }
                        }
                        else if (request.PageType == Enum.PageBuild.PageType.IndexPage)
                        {
                            if (request.Platform == Enum.PlatForm.AliPayMini)
                            {
                                #region  如果查询支付宝小程序 通过AppID没查询到数据 则查找微信
                                //if (!string.IsNullOrEmpty(request.AppId))
                                //{
                                    request.AppId = "";
                                    request.Platform = Enum.PlatForm.WeixinMini;
                                    data = await PageService.GetPageJson(request);
                                    if(string.IsNullOrEmpty(data?.Item1))
                                    {
                                        request.Platform = Enum.PlatForm.WeiXin;
                                        data = await PageService.GetPageJson(request);
                                    }
                                //}                                
                                #endregion
                            }
                            else if (request.Platform == Enum.PlatForm.YunShanFuMini)
                            {
                                request.AppId = "";
                                request.Platform = Enum.PlatForm.WeiXin;
                                data = await PageService.GetPageJson(request);
                            }
                            else
                            {
                                if (!string.IsNullOrEmpty(request.AppId))
                                {
                                    request.AppId = "";
                                    data = await PageService.GetPageJson(request);
                                    if (request.Platform == Enum.PlatForm.WeixinMini && string.IsNullOrEmpty(data?.Item1))
                                    {
                                        request.Platform = Enum.PlatForm.WeiXin;
                                        data = await PageService.GetPageJson(request);
                                    }
                                }
                            }
                        }
                        else if(request.PageType== Enum.PageBuild.PageType.WxMiniLogin)
                        {
                            request.AppId = "";
                            data = await PageService.GetPageJson(request);
                        }
                    }

                    res.Data = data?.Item1;
                    if (string.IsNullOrEmpty(res.Data))
                    {
                        res.Code = 0;
                        res.Message = "找不到页面Json，请检查是否已配置页面数据";
                    }
                    #region 兼容2.5之前老数据
                    if (request.PageType == Enum.PageBuild.PageType.UCPage)
                    {
                        try
                        {
                            var ucJobj = Newtonsoft.Json.Linq.JObject.Parse(res.Data);
                            // 获取最后修改时间  
                            var lastUpdatTime = ucJobj["Page"]["UpdateTime"] == null ? "" : ucJobj["Page"]["UpdateTime"].ToString();
                            if (!string.IsNullOrEmpty(lastUpdatTime))
                            {
                                //兼容数据 个人中心 2020-06-23 至 2020-09-24
                                var _lastUpdateTime = Convert.ToDateTime(lastUpdatTime);
                                if (_lastUpdateTime > Convert.ToDateTime("2020-06-23") &&
                                    _lastUpdateTime < Convert.ToDateTime("2020-09-24"))
                                {
                                    var exItemList = ucJobj["ExItemList"];
                                    if (exItemList != null && exItemList.Count() > 0)
                                    {
                                        foreach (var item in exItemList)
                                        {
                                            if (item["PageAsse"] != null && item["PageAsse"].ToString() == "2")
                                            {
                                                if (item["IndexMenuType"] != null)
                                                {
                                                    if (request.PageType == Enum.PageBuild.PageType.UCPage)
                                                    {
                                                        item["IndexMenuType"] = 1;
                                                    }                                                   
                                                }
                                            }
                                        }

                                        ucJobj["ExItemList"] = exItemList;
                                        var finalVModel = new
                                        {
                                            Page = ucJobj["Page"],
                                            ExItemList = exItemList
                                        };
                                        var timeFormat = new Newtonsoft.Json.Converters.IsoDateTimeConverter();
                                        timeFormat.DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
                                        var finalJson = Newtonsoft.Json.JsonConvert.SerializeObject(finalVModel, timeFormat);


                                        res.Data = finalJson;
                                    }
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                    #endregion
                    if (data != null)
                    {
                        Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                    }
                }

                //var data = await PageService.GetPageJson(request);
                //if (!string.IsNullOrEmpty(request.AppId) && string.IsNullOrEmpty(data?.Item1)) {///如果传了appId 没有找到，则找appid为空的配置
                //    request.AppId = "";
                //    data = await PageService.GetPageJson(request);
                //}
                //res.Data = data?.Item1;
                //if (string.IsNullOrEmpty(res.Data))
                //{
                //    res.Code = 0;
                //    res.Message = "找不到页面Json，请检查是否已配置页面数据";
                //}
                //if (data != null)
                //{
                //    Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                //}

            }
            catch(Exception ex)
            {
                var err = $"ex:({(DateTime.Now - begin).TotalMilliseconds:N0}ms),{ex} ";
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("ex", err);
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }


        /// <summary>
        /// 获取页面数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<HomeModel>> GetPage(GetPageJsonRequest request)
        {
            var begin = DateTime.Now;
            var res = new ResponseModel<HomeModel>();
            try
            {
                res = await PageService.GetPage(request);
                if (res.Code==-1|| res.Data == null)
                {
                    res.Code = 0;
                    res.Message = "找不到页面数据，请检查是否已配置页面数据";
                }
                if (res.Data != null)
                {
                    Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("GetPageTiming", res);
                }
            }
            catch (Exception ex)
            {
                var err = $"ex:({(DateTime.Now - begin).TotalMilliseconds:N0}ms),{ex} ";
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("ex", err);
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }

        #region 获取配置的定位信息
        /// <summary>
        /// 获取配置的定位信息
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetNavigatorJson(GetPageJsonRequest request)
        {
            return await PageService.GetNavigatorJson(request: request);
        }

        #endregion

        #region 获取全局配置
        /// <summary>
        /// 获取全局配置
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetGlobalJson(GetPageJsonRequest request)
        {
            var res = new ResponseModel<string>();
            var begin = DateTime.Now;
            try
            {
                #region 固定PageID
                if (request.PageID.HasValue && request.PageID.Value > 0)
                {
                    var data = await PageService.GetGlobalJsonByPageID(mallID: request.MallID, pageID: request.PageID.Value);
                    res.Data = data?.Item1;
                    if (string.IsNullOrEmpty(res.Data))
                    {
                        res.Code = 0;
                        res.Message = "找不到页面Json，请检查是否已配置页面数据";
                    }

                    if (data != null)
                    {
                        Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("Timing", data.Item2);
                    }
                }
                #endregion

                #region 其他情况
                else
                {
                    if (request.PageType == Enum.PageBuild.PageType.IndexPage || request.PageType == Enum.PageBuild.PageType.ShoppingIndex)
                    {
                        var data = await PageService.GetGlobalJsonBySomeID(request: request);
                        res.Data = data?.Item1;
                        if (string.IsNullOrEmpty(res.Data))
                        {
                            if(request.PageType == Enum.PageBuild.PageType.ShoppingIndex)
                            {
                                res.Code = 0;
                                res.Message = "找不到页面Json，请检查是否已配置页面数据";
                                return res;
                            }
                            if(request.Platform == Enum.PlatForm.WeixinMini)
                            {
                                if(!string.IsNullOrEmpty(request.AppId))
                                {
                                    // 读小程序默认
                                    request.AppId = "";
                                }
                                data = await PageService.GetGlobalJsonBySomeID(request: request);
                                res.Data = data?.Item1;
                                // 如果微信小程序默认找不到  直接查询 微信H5
                                if (!string.IsNullOrEmpty(res.Data))
                                {
                                    return res;
                                }
                            }
                            // 支付宝小程序肯定跟APPID 如果查询不到数据直接查询 微信H5
                            // 云闪付小程序不跟APPID  如果查不到直接查询 微信H5
                            request.Platform = Enum.PlatForm.WeiXin;
                            request.AppId = "";
                            data = await PageService.GetGlobalJsonBySomeID(request: request);
                            res.Data = data?.Item1;
                            if (string.IsNullOrEmpty(res.Data))
                            {
                                res.Code = 0;
                                res.Message = "找不到页面Json，请检查是否已配置页面数据";
                                return res;
                            }
                        }
                    }
                    else
                    {
                        res.Code = 0;
                        res.Message = "仅支持查询首页全局配置";
                    }
                }
                #endregion
            }
            catch(Exception ex)
            {
                var err = $"ex:({(DateTime.Now - begin).TotalMilliseconds:N0}ms),{ex} ";
                Raven.Rpc.Tracing.Helpers.TracingHelper.AddTraceLogsExtensions("ex", err);
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }
        #endregion

        #region 获取商场主题色
        /// <summary>
        /// 获取主题色配置
        /// </summary>
        /// <param name="request">入参</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetThemeConfig(GetMallThemeRequest request)
        {
            var res = new ResponseModel<string>();
            if(request.MallID < 1)
            {
                res.Code = 0;
                res.Message = "请传入商场ID";
                return res;
            }
            var themeJson = await PageService.getThemeConfig(request.MallID);
            res.Data = themeJson;
            return res;
        }
        #endregion
    }
}
