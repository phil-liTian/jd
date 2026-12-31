using Mc.Mall.Entity;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.Service.ContractModel.PQRCode;
using Mc.Mall.Service.HostCore.Filter;
using Mc.Mall.Service.HostCore.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Mall.Service.HostCore.Controllers
{
    [TracingLog]
    public class PQRController : BaseApiController
    {
        #region 带参二维码-链接处理
        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PQRLinkResponse> PQRLinkDeal(PQRLinkRequest request)
        {
            return await PQRLinkService.PQRLinkDeal(request.MallID,request.LocationID,request.MiniProgramOpenID, request.OpenID, request.NeedStatistic);
        }
        #endregion

        #region  带参二维码-扫码后处理

        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PQRResponse> PQRScanDeal(PQRRequest request)
        {
            return await PQRService.PQRScanDeal(request);
        }


        /// <summary>
        /// 带参二维码-扫码后处理（OPservice调用的是这个方法）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<PQRResponse> GetPQRScanDeal(long mid, string pqrid, string oid, long? uid,bool isf)
        {
            var request = new PQRRequest()
            {
                MallID = mid,
                PQRID = pqrid,
                OpenID = oid,
                UID = uid,
                IsFirstTime= isf
            };

            return await PQRService.PQRScanDeal(request);
        }

        /// <summary>
        /// 带参二维码-扫码后处理（OPservice调用的是这个方法）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<WeixinContentResponse> GetPQRScanDealV2(PQRRequestV2 request)
        {
            var requestParam = new PQRRequest()
            {
                MallID = request.MallID,
                PQRID = request.PQRID,
                OpenID = request.OpenID,
                UID = request.UID,
                IsFirstTime = request.Subscribe
            };


            return await WXPQRScanDeal(requestParam, isGetFullUrl:true);            
        }

        private  async Task<WeixinContentResponse> WXPQRScanDeal(PQRRequest request, bool isGetFullUrl = false)
        {
            var result = new WeixinContentResponse();
            var resultData = new WeixinContentDTO();
            var wxArticle = new List<WXArticle>();
            PQRResponse pQRResponse = new PQRResponse();
            pQRResponse.Code = -1;
            if (request.MallID < 10000)
            {
                pQRResponse = await PQRService.PQRScanDealForPP(request, isGetFullUrl: isGetFullUrl);//项目版
            }
            else
            {
                pQRResponse = await PQRService.PQRScanDealForSP(request, isGetFullUrl: isGetFullUrl);//标准版
            }

            if (pQRResponse.Code == 1 && pQRResponse.Data != null)
            {
                if (!string.IsNullOrEmpty(pQRResponse.Data.cmsType) && (pQRResponse.Data.cmsType.ToLower() == "richtext" || pQRResponse.Data.cmsType.ToLower() == "text"))
                {
                    if (pQRResponse.Data.cmsType.ToLower() == "richtext")
                    {
                        var getWeixinArticleTemplate = (WeixinArticleTemplate)pQRResponse.Data.content;
                        if (getWeixinArticleTemplate != null)
                        {
                            resultData.MsgType = "News";
                            foreach (var item in getWeixinArticleTemplate.ArticleList)
                            {
                                resultData.ArticleList.Add(new WXArticle()
                                {
                                    Title = item.Title,
                                    Description = item.Abstract,
                                    //Url = item.Url,
                                    Url= string.IsNullOrEmpty(item.Url) ? CommonBLL.UrlCompile(item.Type, item.TargetPageType, request.MallID, refID: item.RefID) : item.Url,
                                    PicUrl = item.Thumb
                                });
                                //
                                
                            }
                        }
                    }
                    //CommonBLL.UrlCompile(response.Data.ActivityType.Value, Enum.TargetPageType.Detail, request.MallID, refID: response.Data.ActivityID) : response.Data.URL
                    // 暂时未用到
                    if (pQRResponse.Data.cmsType.ToLower() == "text")
                    {
                        var getWeixinArticleTemplate = (WeixinArticleTemplate)pQRResponse.Data.content;
                        if (getWeixinArticleTemplate != null)
                        {
                            resultData.MsgType = "Text";
                        }
                    }
                }
            }
            result.Data = resultData;
            result.Code = pQRResponse.Code;
            result.Message = pQRResponse.Message;
            return result;
        }

        /// <summary>
        /// 带参二维码-扫码后处理
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PQRResponse> PostPQRScanDeal(long mid,string pqrid,string oid ,long?uid, bool isf)
        {
            var request = new PQRRequest() { 
               MallID=mid,
               PQRID=pqrid,
               OpenID=oid,
               UID = uid,
               IsFirstTime = isf
            };

            return await PQRService.PQRScanDeal(request);
        }

        #endregion


        #region 投放点-查看、编辑（猫管家）

        /// <summary>
        /// 投放点-查看
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<PQRModel>> PQRScanMG(PQRScanRequest request)
        {
            var result = new ResponseModel<PQRModel>();

            var response=await PQRService.GetPQRLocation(request);
            if (response.Code!=1) {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }

            result.Data = new PQRModel
            {
                BusinessType = response.Data.BusinessType,
                SceneID = response.Data.SceneID,
                Scene = response.Data.Scene,
                LocationID = response.Data.LocationID,
                Location = response.Data.Location,
                ReplyTitle = response.Data.ReplyTitle,
                ReplyPhoto = response.Data.ReplyPhoto,
                URL = response.Data.ActivityType.HasValue ? CommonBLL.UrlCompile(response.Data.ActivityType.Value, Enum.TargetPageType.Detail, request.MallID, refID: response.Data.ActivityID) : response.Data.URL
            };

            return result;
        }

        /// <summary>
        /// 投放点-更新
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel> PQRUpdateLocation(PQRLocationRequest request)
        {
            return await PQRService.UpdateLocation(request);
        }

        #endregion

        /// <summary>
        /// 获取带参二维码场景列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<PQRSceneResponse> GetPQRSceneList(PQRSceneRequest request)
        {
            return await PQRService.GetPQRSceneList(request);
        }

    }
}
