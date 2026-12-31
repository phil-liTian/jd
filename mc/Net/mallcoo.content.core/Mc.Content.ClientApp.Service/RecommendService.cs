using EmitMapper;
using Mc.Content.ClientApp.Repository;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity;
using Mc.Mall.Service.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Service
{
    /// <summary>
    /// 推荐位
    /// </summary>
    public class RecommendService
    {
        #region 初始化

        /// <summary>
        /// 推荐位
        /// </summary>
        private static RecommendRepo recommendRepo = RepositoryContainer.Resolve<RecommendRepo>();

        #endregion

        #region Instance

        private RecommendService() { }

        private static readonly Lazy<RecommendService> lazyRecommend = new Lazy<RecommendService>(() => { return new RecommendService(); });

        public static RecommendService GetInstance
        {
            get
            {
                return lazyRecommend.Value;
            }
        }

        #endregion

        /// <summary>
        /// 获取当前模块下可用的那一个推荐位
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<RecommendModel> GetUsable(RecommendRequest request,string baseUrl)
        {
            //获取当前模块下所有可用的推荐位信息
            var recommendList = await recommendRepo.GetList(request.MallID, request.ModuleID, request.SubModuleID, request.RefID);
            if (!recommendList.Any())
            {
                return null;
            }
            #region 选择前端需要显示的那个推荐位
            /*
             * 符合要求的推荐位最多只有一个，选取规则如下：
             * 若只有单独推荐位，则使用该单独推荐位
             * 若只有公共推荐位，则使用该公共推荐位
             * 若公共和单独推荐位都有，则看“若设置单独推荐位，则不使用公共推荐位”开关是否打开
             * 开关打开：使用单独推荐位，关闭：使用公共推荐位
             */
            //前端用使用的推荐位
            RecommendModel rModel = null;
            //单独推荐位
            Recommend rModel_Along = recommendList.FirstOrDefault(x => x.RecommendType == Enum.RecommendType.Alone);
            //公共推荐位【多图仅支持公共推荐位】
            Recommend rModel_Common = recommendList.FirstOrDefault(x => x.RecommendType == Enum.RecommendType.Common);
            if(rModel_Common!=null && rModel_Common.Version == 1 
               && rModel_Common.ScrollPictureList!=null && rModel_Common.ScrollPictureList.Count > 0)
            {
                var morePicEn = rModel_Common.ScrollPictureList.FirstOrDefault();
                rModel_Common.Title = morePicEn.Title;
                rModel_Common.Photo = morePicEn.Photo;
                rModel_Common.Desc1 = morePicEn.Desc1;
                rModel_Common.Desc2 = morePicEn.Desc2;
                rModel_Common.Desc3 = morePicEn.Desc3;
                rModel_Common.SysfunctionResID = morePicEn.SysfunctionResID;
                rModel_Common.ResDesc = morePicEn.ResDesc;
            }
            if (rModel_Along == null)
            {
                rModel = ObjectMapperManager.DefaultInstance.GetMapper<Recommend, RecommendModel>().Map(rModel_Common);
            }
            else if (rModel_Common == null)
            {
                rModel = ObjectMapperManager.DefaultInstance.GetMapper<Recommend, RecommendModel>().Map(rModel_Along);
            }
            else
            {
                //若设置单独推荐位，则不使用公共推荐位
                if (rModel_Common.DisablePublicForPrivate)
                {
                    rModel = ObjectMapperManager.DefaultInstance.GetMapper<Recommend, RecommendModel>().Map(rModel_Along);
                }
                else
                {
                    rModel = ObjectMapperManager.DefaultInstance.GetMapper<Recommend, RecommendModel>().Map(rModel_Common);
                }
            }
            #endregion

            #region 解析跳转URL
            if (rModel.SysfunctionResID.HasValue && rModel.SysfunctionResID.Value > 0)
            {
                var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrl(new GetSysfunctionUrlRequest()
                {
                    MallID = request.MallID,
                    SysfunctionResID = rModel.SysfunctionResID.Value
                });

                if (res.Code == 1 && res.Data != null)
                {
                    rModel.ResUrl = res.Data.Url;
                    if (res.Data.JsEvent.HasValue)
                    {
                        rModel.JsEvent = res.Data.JsEvent;
                    }
                }
            }
            #endregion

            #region 解析多图跳转Url
            if (rModel.ScrollPictureList != null && rModel.ScrollPictureList.Count > 0)
            {
                try
                {
                    var tupleItem = BindResUrlModelListValue(rModel.ScrollPictureList);
                    var sysIdList = tupleItem.Item1;
                    rModel.ResUrlModelList = tupleItem.Item2;
                    var newResUrlList = tupleItem.Item3;

                    var res = Mc.Mall.Client.APIClient.GetInstance.GetSysfunctionUrlList(new GetSysfunctionUrlListRequest()
                    {
                        MallID = rModel.MallID,
                        SysfunctionResIDList = sysIdList
                    });
                    if(res.Code == 1 && res.Data !=null && res.Data.Count > 0)
                    {
                        foreach(var item in res.Data)
                        {
                            var sysfunctionModel = rModel.ResUrlModelList.Find(x => x.SysfunctionResID == item.SysfunctionResID);
                            sysfunctionModel.JsEvent = item.JsEvent;
                            sysfunctionModel.ResUrl = item.Url;
                            newResUrlList.Add(sysfunctionModel);
                        }
                    }
                    if(newResUrlList!=null && newResUrlList.Count>0)
                    {
                        newResUrlList = newResUrlList.OrderBy(x => x.Sort).ToList();
                    }
                    rModel.ResUrlModelList = newResUrlList;
                    if(newResUrlList!=null && newResUrlList.Count> 0)
                    {
                        var firstDefaultEn = newResUrlList.FirstOrDefault();                      
                        if (rModel.ShowType == 0)
                        {
                            rModel.Title =firstDefaultEn.Title;
                        }
                        rModel.Desc1 = firstDefaultEn.Desc1;
                        rModel.Desc2 = firstDefaultEn.Desc2;
                        rModel.Desc3 = firstDefaultEn.Desc3;
                        rModel.JsEvent = firstDefaultEn.JsEvent;
                        rModel.Photo = firstDefaultEn.Photo;
                        rModel.ResDesc = firstDefaultEn.ResDesc;
                        rModel.ResUrl = firstDefaultEn.ResUrl;
                        rModel.SysfunctionResID = firstDefaultEn.SysfunctionResID;
                    }
                    rModel.ScrollPictureList = new List<RecommendPic>();
                }
                catch
                {

                }
            }
            else
            {
                rModel.ResUrlModelList = new List<RecommendResUrlModel>();
                rModel.ResUrlModelList.Add(new RecommendResUrlModel()
                {
                    Title = rModel.Title,
                    Photo = rModel.Photo,
                    Desc1 = rModel.Desc1,
                    Desc2 = rModel.Desc2,
                    Desc3 = rModel.Desc3,
                    SysfunctionResID = rModel.SysfunctionResID,
                    ResDesc = rModel.ResDesc,
                    ResUrl = rModel.ResUrl,
                    JsEvent = rModel.JsEvent,
                    Sort = 1
                });
            }
            #endregion

            #region 判断是否开启了 微信广告 并选择了插件渠道
            if (rModel.IsEnableWechatAd && rModel.AdvertisingChannel == 1)
            {
                if (string.IsNullOrEmpty(request.AppID))
                {
                    rModel.IsEnableWechatAd = false;
                    rModel.AdvertisingChannel = 0;
                    rModel.WechatAdType = 0;
                    rModel.WechatAdID = "";
                    rModel.Desc = "AppID为空";
                }
                else
                {
                    var checkStatus = CheckProjectAdvertiseStatus(baseUrl: baseUrl, mid: request.MallID, appId: request.AppID);
                    if (!checkStatus)
                    {
                        rModel.IsEnableWechatAd = false;
                        rModel.AdvertisingChannel = 0;
                        rModel.WechatAdType = 0;
                        rModel.WechatAdID = "";
                        rModel.Desc = "商场未开启";
                    }
                }
            }

            #endregion

            return rModel;
        }

        #region 赋值数据
        /// <summary>
        /// 转换需要的数据
        /// </summary>
        /// <param name="picList">配置的跳转链接集合</param>
        /// <returns></returns>
        private Tuple<List<long>, List<RecommendResUrlModel>, List<RecommendResUrlModel>> BindResUrlModelListValue(List<RecommendPic> picList)
        {
            // 所有配置的
            var resUrlModelList = new List<RecommendResUrlModel>();
            // 非无的配置
            var newResUrlList = new List<RecommendResUrlModel>();
            var sysIdList = new List<long>();
            foreach (var item in picList)
            {
                if (item.SysfunctionResID.HasValue && item.SysfunctionResID.Value > 0)
                {
                    sysIdList.Add(item.SysfunctionResID.Value);
                }
                var resUrlModel = new RecommendResUrlModel()
                {
                    SysfunctionResID = item.SysfunctionResID,
                    Desc1 = item.Desc1,
                    Desc2 = item.Desc2,
                    Desc3 = item.Desc3,
                    ResDesc = item.ResDesc,
                    Photo = item.Photo,
                    Sort = item.Sort,
                    Title = item.Title
                };
                // 先把没有配置的增加
                if (!item.SysfunctionResID.HasValue || item.SysfunctionResID.Value < 1)
                {
                    newResUrlList.Add(resUrlModel);
                }
                resUrlModelList.Add(resUrlModel);
            }
            return new Tuple<List<long>, List<RecommendResUrlModel>, List<RecommendResUrlModel>>(sysIdList, resUrlModelList, newResUrlList);
        }
        #endregion



        #region 私有

        #region 查询customv3  判断项目是否开启广告投放
        private bool CheckProjectAdvertiseStatus(string baseUrl, long mid,string appId)
        {
            string url = baseUrl + "advertise/checkProjectAdvertiseStatus";
            var request = new CheckProjectAdvertiseStatusRequest(mid, appId);
            try
            {
                var res = Util.HttpClientUtil.Post<Customv3Result<Customerv3Data>>(url, JsonConvert.SerializeObject(request));
                if (res.m == 1 && res.d != null && res.d.bizCode == 1)
                {
                    return res.d.data;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }

        }
        #endregion

        #endregion
    }
}
