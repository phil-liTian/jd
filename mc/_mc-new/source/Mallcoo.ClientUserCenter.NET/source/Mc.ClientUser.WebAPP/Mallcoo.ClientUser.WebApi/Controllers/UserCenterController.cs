using Mc.ClientUser.API.Business;
using Mc.ClientUser.API.Repository;
using Mc.ClientUser.Util;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Microsoft.AspNetCore.Mvc;
using ApiCModel = Mc.ClientUser.API.ContractModel;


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
    }
}
