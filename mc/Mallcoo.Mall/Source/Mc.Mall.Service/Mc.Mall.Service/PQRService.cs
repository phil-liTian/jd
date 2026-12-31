using Mc.Mall.Service.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Raven.MessageQueue.WithRabbitMQ;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Configuration;
using Newtonsoft.Json;
using MongoDB.Driver.Builders;
using Mc.Mall.Service.Core;

namespace Mc.Mall.Service
{
    public class Loger : Mc.Util.Loger, Raven.MessageQueue.ILoger
    { }

    /// <summary>
    /// 带参二维码服务
    /// </summary>
    public class PQRService
    {
        #region 实例化
        private static PQRSceneRepo PQRSceneRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PQRSceneRepo>(); }
        }

        private static PQRLocationRepo PQRLocationRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PQRLocationRepo>(); }
        }

        private static PQRLocationLogRepo PQRLocationLogRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PQRLocationLogRepo>(); }
        }

        private static PQRCodeRepo PQRCodeRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PQRCodeRepo>(); }
        }

        private static PQRScanRecordRepo PQRScanRecordRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PQRScanRecordRepo>(); }
        }

        //private static UserSNSEventRepo UserSNSEventRepository
        //{
        //    get { return MongoDB.Repository.RepositoryContainer.Resolve<UserSNSEventRepo>(); }
        //}

        //private static SharedRepository.UserSNSInfoRepo UserSNSInfoRepository
        //{
        //    get { return MongoDB.Repository.RepositoryContainer.Resolve<SharedRepository.UserSNSInfoRepo>(); }
        //}

        private static WeixinArticleTemplateRepo weixinArticleTemplateRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<WeixinArticleTemplateRepo>(); }
        }



        #endregion


        static Mc.Util.RabbitMQConfig rabbitMqConfig = new Mc.Util.RabbitMQConfig("RabbitMQ");
        private static RabbitMQClient rabbitMQClient = RabbitMQClient.GetInstance(new Options()
        {
            HostName = rabbitMqConfig.hostName,
            UserName = rabbitMqConfig.username,
            Password = rabbitMqConfig.password,
            SerializerType = Raven.Serializer.SerializerType.NewtonsoftJson
        });


        #region 带参二维码-扫码后处理（项目版）

        /// <summary>
        /// 带参二维码-扫码后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRResponse> PQRScanDeal(PQRRequest request, bool isGetFullUrl = false)
        {
            if (request.MallID < 10000)
            {
                return await PQRScanDealForPP(request,isGetFullUrl:isGetFullUrl);//项目版
            }
            else
            {
                return await PQRScanDealForSP(request,isGetFullUrl:isGetFullUrl);//标准版
            }
        }

        public static async Task<WeixinContentResponse> WXPQRScanDeal1(PQRRequest request, bool isGetFullUrl = false)
        {
            var result = new WeixinContentResponse();
            var resultData = new WeixinContentDTO();
            var wxArticle = new List<WXArticle>();
            PQRResponse pQRResponse = new PQRResponse();            
            pQRResponse.Code = -1;
            if (request.MallID < 10000)
            {
                pQRResponse = await PQRScanDealForPP(request, isGetFullUrl: isGetFullUrl);//项目版
            }
            else
            {
                pQRResponse= await PQRScanDealForSP(request, isGetFullUrl: isGetFullUrl);//标准版
            }

            if (pQRResponse.Code == 1 && pQRResponse.Data != null)
            {
                if (!string.IsNullOrEmpty(pQRResponse.Data.cmsType) && (pQRResponse.Data.cmsType.ToLower() == "richtext" || pQRResponse.Data.cmsType.ToLower() == "text"))
                {
                    if (pQRResponse.Data.cmsType.ToLower() == "richtext")
                    {
                        var getWeixinArticleTemplate = (WeixinArticleTemplate)pQRResponse.Data.content;
                        if(getWeixinArticleTemplate != null)
                        {
                            resultData.MsgType = "News";
                            foreach(var item in getWeixinArticleTemplate.ArticleList)
                            {
                                resultData.ArticleList.Add(new WXArticle()
                                {
                                    Title = item.Title,
                                    Description = item.Abstract,
                                    Url = item.Url,
                                    PicUrl = item.Thumb
                                });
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
        /// 带参二维码-扫码后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRResponse> PQRScanDealForPP(PQRRequest request,bool isGetFullUrl=false)
        {
            var result = new PQRResponse();

            string cmsType = null;
            var pqrScanRecord = new PQRScanRecord();


            if (request.MallID < 0 || string.IsNullOrWhiteSpace(request.PQRID) || string.IsNullOrWhiteSpace(request.OpenID))
            {
                result.Code = -1;
                result.Message = "传入参数不合法！";

                return result;
            }

            //PQRCode
            var pQRCode = await PQRCodeRepository.GetByPQRID(request.MallID, request.PQRID);
            if (pQRCode == null)
            {
                result.Code = -1;
                result.Message = "不存在相应二维码！";

                return result;
            }
            //PQRLocation
            var pQRLocation = await PQRLocationRepository.GetAsync(o => o.MallID == pQRCode.MallID && o.ID == pQRCode.LocationID);

            //QRScene
            var pQRScene = await PQRSceneRepository.GetAsync(pQRCode.SceneID);
            if (pQRScene == null)
            {
                result.Code = -1;
                result.Message = string.Format("不存在相应场景！二维码的场景编号为{0}", pQRCode.SceneID);

                return result;
            }

            //小程序带参二维码
            if (pQRScene.PQRType == 2)
            {
                if (pQRScene.AppletMsgType == 2)
                {
                    #region 小程序文本消息

                    return result;

                    #endregion
                }
                else if (pQRScene.AppletMsgType == 3)
                {
                    #region 小程序卡片

                    #region 获取跳转的路径
                    var sysUrl = "";
                    if (pQRScene.WeAppType == 1)
                    {
                        #region 第三方小程序
                        sysUrl = pQRScene.URL;
                        #endregion
                    }
                    else
                    {
                        var sysfunctionUrl = await SysfunctionService.GetSysfunctionUrl(new GetSysfunctionUrlRequest { MallID = pQRScene.MallID, SysfunctionResID = pQRScene.SysfunctionResID.Value });
                        if (sysfunctionUrl!=null && sysfunctionUrl.Code == 1 && sysfunctionUrl.Data!=null)
                        {
                            sysUrl = sysfunctionUrl.Data.Url;
                            if (sysUrl.Contains("?") && pQRLocation!=null)
                            {
                                sysUrl += $"&_ops_id=22&_ops_data={pQRLocation.ID}";
                            }
                            else if(pQRLocation != null)
                            {
                                sysUrl += $"?_ops_id=22&_ops_data={pQRLocation.ID}";
                            }
                            if (pQRScene.WeAppType == 0)
                            {
                                sysUrl = $"pages/index/index?q={System.Web.HttpUtility.UrlEncode(sysUrl)}";
                            }
                        }
                    }
                    #endregion

                    var appletSendParam = new MessageCenter.Protocol.NewsMessage()
                    {
                        MallId = pQRScene.MallID,
                        OpenId = request.OpenID,
                        Title = pQRScene.TemplateMessage!=null? pQRScene.MessageContent.Title:"",
                        ThumbMediaID = "",
                        ThumbFileUrl = pQRScene.MessageContent!=null?Mc.Web.Util.ImageUtility.GetPhotoByUrl(pQRScene.MessageContent.ImgUrl, 520, 416, Mc.Web.Util.PhotoResizeTypeEnum.Scaling):"",
                        MiniProgramAppId = pQRScene.WeAppID,
                        MiniProgramPagepath = sysUrl
                    };
                    try
                    {
                        var sendResult = Mc.MessageCenter.Client.NewsMessageService.Instance.Send(appletSendParam);

                        result.Code = 1;
                        result.Data = null;
                    }
                    catch(Exception ex)
                    {
                        result.Code = 0;
                        result.Message = $"推送小程序卡片异常,场景编号{pQRCode.SceneID};异常信息:{ex.Message}";
                        result.Data = null;
                    }

                    #region 
                    try
                    {
                        pqrScanRecord.LocationID = pQRLocation == null ? 0 : pQRLocation.ID;
                        pqrScanRecord.Location = pQRLocation == null ? pQRCode.Location : pQRLocation.Location;

                        pqrScanRecord.PQRID = pQRCode.PQRID;

                        pqrScanRecord.SceneID = pQRScene.ID;
                        pqrScanRecord.Scene = pQRScene.Scene;

                        pqrScanRecord.BusinessType = pQRScene.BusinessType;
                        pqrScanRecord.ActivityType = pQRScene.ActivityType;
                        pqrScanRecord.ActivityID = pQRScene.ActivityID;
                        pqrScanRecord.ActivityName = pQRScene.ActivityName;
                        pqrScanRecord.ActivityStartTime = pQRScene.ActivityStartTime;
                        pqrScanRecord.ActivityEndTime = pQRScene.ActivityEndTime;

                        pqrScanRecord.OpenID = request.OpenID;
                        pqrScanRecord.IsFirstTime = request.IsFirstTime;

                        pqrScanRecord.MallID = pQRCode.MallID;
                        pqrScanRecord.MallName = pQRCode.MallName;
                        pqrScanRecord.ShopID = pQRCode.ShopID;
                        pqrScanRecord.CreateTime = DateTime.Now;

                        //直接入MongoDB（仅记录）
                        await PQRScanRecordRepository.InsertAsync(pqrScanRecord);
                        //写队列，入Hadoop库（统计）
                        pqrScanRecord.LocationID = pQRLocation != null && pQRLocation.Version == 2 ? pQRLocation.ID : 0;
                        /*注释说明：取消BI队列注入，全部采用下方发布订阅形式  2020/3/5 xyy*/
                        //rabbitMQClient.Send("Mallcoo.PQRScanRecord", pqrScanRecord, true, true);
                        //消息队列发布带参二维码事件
                        PQRMQClient.Publish(pqrScanRecord);

                    }
                    catch
                    {

                    }
                    #endregion

                    return result;

                    #endregion
                }
                // else if (pQRScene.AppletMsgType == 0 || pQRScene.AppletMsgType == 1)
                else
                {
                    #region 推送模板消息

                    if (pQRScene.TemplateMessage != null && pQRScene.TemplateMessage.PQRTemplateParamList != null && pQRScene.TemplateMessage.PQRTemplateParamList.Any())
                    {
                        #region 读取配置，拼装、推送模板消息

                        //拼装模板消息
                        string data = TemplateParamListToJSON(pQRScene.TemplateMessage.PQRTemplateParamList);
                        //拼装小程序跳转地址
                        var sysUrl = "";
                        var url = "";
                        var opServiceCode = "";
                        var opServiceMessage = "";
                        if (pQRScene.WeAppType == 0)
                        {
                            var sysfunctionUrl = await SysfunctionService.GetSysfunctionUrl(new GetSysfunctionUrlRequest { MallID = pQRScene.MallID, SysfunctionResID = pQRScene.SysfunctionResID.Value });
                            if (sysfunctionUrl.Code == 1)
                            {
                                sysUrl = sysfunctionUrl.Data.Url;
                            }
                            url = string.Format("pages/index/index?q={0}", WebUtility.UrlEncode(sysUrl));
                        }
                        else if (pQRScene.WeAppType == 1)
                        {
                            sysUrl = ConfigurationManager.AppSettings["SiteDomain_SPLapp"] + pQRScene.MallID;
                            url = pQRScene.URL;
                        }

                        //推送模板消息
                        try
                        {
                            var req = new Mc.OPService.ContractModel.SendTemplateMessageRequest();
                            req.data = data;
                            req.MallID = pQRScene.MallID;
                            req.PlatForm = Mc.OPService.Enum.PlatForm.WeiXin;
                            req.templateID = pQRScene.TemplateMessage.TemplateID;
                            req.url = sysUrl;
                            req.OpenID = request.OpenID;
                            req.miniprogram = new Mc.OPService.ContractModel.TempleteModel_MiniProgram() { appid = pQRScene.WeAppID, pagepath = url };
                            req.dataFormat = 1;

                            var res = await Mc.OPService.Client.APIClient.GetInstance.SendTemplateMessageAsync(req);
                            opServiceCode = res.Code.ToString();
                            opServiceMessage = res.Message;
                        }
                        catch (Exception ex)
                        {
                            result.Code = -1;
                            result.Message = string.Format("模板消息推送异常！二维码的场景编号为{0};异常信息：{1};Message:{2}", pQRCode.SceneID, ex.StackTrace, ex.Message);

                            return result;
                        }

                        #endregion

                        pqrScanRecord.LocationID = pQRLocation == null ? 0 : pQRLocation.ID;
                        pqrScanRecord.Location = pQRLocation == null ? pQRCode.Location : pQRLocation.Location;

                        pqrScanRecord.PQRID = pQRCode.PQRID;

                        pqrScanRecord.SceneID = pQRScene.ID;
                        pqrScanRecord.Scene = pQRScene.Scene;

                        pqrScanRecord.BusinessType = pQRScene.BusinessType;
                        pqrScanRecord.ActivityType = pQRScene.ActivityType;
                        pqrScanRecord.ActivityID = pQRScene.ActivityID;
                        pqrScanRecord.ActivityName = pQRScene.ActivityName;
                        pqrScanRecord.ActivityStartTime = pQRScene.ActivityStartTime;
                        pqrScanRecord.ActivityEndTime = pQRScene.ActivityEndTime;

                        pqrScanRecord.OpenID = request.OpenID;
                        pqrScanRecord.IsFirstTime = request.IsFirstTime;

                        pqrScanRecord.MallID = pQRCode.MallID;
                        pqrScanRecord.MallName = pQRCode.MallName;
                        pqrScanRecord.ShopID = pQRCode.ShopID;
                        pqrScanRecord.CreateTime = DateTime.Now;

                        //直接入MongoDB（仅记录）
                        await PQRScanRecordRepository.InsertAsync(pqrScanRecord);
                        //写队列，入Hadoop库（统计）
                        pqrScanRecord.LocationID = pQRLocation != null && pQRLocation.Version == 2 ? pQRLocation.ID : 0;
                        /*注释说明：取消BI队列注入，全部采用下方发布订阅形式  2020/3/5 xyy*/
                        //rabbitMQClient.Send("Mallcoo.PQRScanRecord", pqrScanRecord, true, true);
                        //消息队列发布带参二维码事件
                        PQRMQClient.Publish(pqrScanRecord);               

                        result.Message = "操作成功   " + "OPServiceCode:" + opServiceCode + "OPServiceMessage:" + opServiceMessage;
                        result.Data = null;

                        return result;
                    }
                    else
                    {
                        result.Code = -1;
                        result.Message = string.Format("模板消息配置异常！二维码的场景编号为{0}", pQRCode.SceneID);

                        return result;
                    }
                    #endregion
                }
            }
            else
            {
                #region 普通带参二维码（推送图文消息）
                //普通带参二维码（推送图文消息）
                dynamic model = null;
                dynamic content = null;

                if (string.IsNullOrWhiteSpace(cmsType))
                {
                    cmsType = pQRScene.ReplyType.ToString();
                }
                if (pQRCode != null)
                {
                    model = pQRCode;
                }
                var mediaID = "";
                switch (cmsType)
                {
                    case "Text":
                        content = new WeixinText { Content = pQRScene.ReplyContent };
                        break;
                    case "RichText":
                        var weixinArticleTemplate = GetWeixinArticleTemplate(pQRScene, pQRLocation,isGetFullUrl: isGetFullUrl);//构建模板消息
                        if (weixinArticleTemplate != null)
                        {
                            mediaID = weixinArticleTemplate.WxMediaID;
                        }
                        content = weixinArticleTemplate;
                        break;
                    case "MultRichText":
                        cmsType = "RichText";
                        if (!pQRScene.ArticleRefID.HasValue || pQRScene.ArticleRefID.Value <= 0)
                        {
                            result.Code = -1;
                            result.Message = string.Format("素材id错误，{0}", pQRCode.SceneID);
                            return result;
                        }
                        var weixinArticleTemplate1 = GetWeixinArticleTemplate(pQRScene, pQRLocation, isGetFullUrl: isGetFullUrl);//构建模板消息
                        if (weixinArticleTemplate1 != null)
                        {
                            mediaID = weixinArticleTemplate1.WxMediaID;
                        }
                        content = weixinArticleTemplate1;
                        if (content == null)
                        {
                            result.Code = -1;
                            result.Message = string.Format("没找到模版，{0}", pQRCode.SceneID);
                            return result;
                        }
                        break;
                }

                pqrScanRecord.LocationID = pQRLocation == null ? 0 : pQRLocation.ID;
                pqrScanRecord.Location = pQRLocation == null ? pQRCode.Location : pQRLocation.Location;

                pqrScanRecord.PQRID = pQRCode.PQRID;

                pqrScanRecord.SceneID = pQRScene.ID;
                pqrScanRecord.Scene = pQRScene.Scene;

                pqrScanRecord.BusinessType = pQRScene.BusinessType;
                pqrScanRecord.ActivityType = pQRScene.ActivityType;
                pqrScanRecord.ActivityID = pQRScene.ActivityID;
                pqrScanRecord.ActivityName = pQRScene.ActivityName;
                pqrScanRecord.ActivityStartTime = pQRScene.ActivityStartTime;
                pqrScanRecord.ActivityEndTime = pQRScene.ActivityEndTime;

                pqrScanRecord.OpenID = request.OpenID;
                pqrScanRecord.IsFirstTime = request.IsFirstTime;

                pqrScanRecord.MallID = pQRCode.MallID;
                pqrScanRecord.MallName = pQRCode.MallName;
                pqrScanRecord.ShopID = pQRCode.ShopID;
                pqrScanRecord.CreateTime = DateTime.Now;

                //直接入MongoDB（仅记录）
                await PQRScanRecordRepository.InsertAsync(pqrScanRecord);

                //写队列，入Hadoop库（统计）
                pqrScanRecord.LocationID = pQRLocation != null && pQRLocation.Version == 2 ? pQRLocation.ID : 0;

                /*注释说明：取消BI队列注入，全部采用下方发布订阅形式  2020/3/5 xyy*/
                //rabbitMQClient.Send("Mallcoo.PQRScanRecord", pqrScanRecord, true, true);

                //消息队列发布带参二维码事件
                PQRMQClient.Publish(pqrScanRecord);
                result.Message = "操作成功【" + mediaID + "】";

                #region 调用OPService接口不管返回
                //try
                //{
                //    if (!string.IsNullOrEmpty(mediaID) && (cmsType == "RichText" || cmsType == "MultRichText"))
                //    {
                //        var req = new Mc.OPService.ContractModel.SendCustomMessageRequest()
                //        {
                //            MallID = request.MallID,
                //            OpenID = request.OpenID,
                //            Type = Mc.OPService.ContractModel.ResponseMsgType.MultipleNews,
                //            MediaID = mediaID
                //        };
                //        var res = Mc.OPService.Client.APIClient.GetInstance.SendCustomMessage(req);
                //    }
                //    else
                //    {
                //        result.Data = new PQRCModel { content = content, cmsType = cmsType };
                //    }
                //}
                //catch
                //{

                //}
                #endregion

                result.Data = new PQRCModel { content = content, cmsType = cmsType };

                return result;

                #endregion
            }
        }

        /// <summary>
        /// 带参二维码-扫码后处理（标准版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRResponse> PQRScanDealForSP(PQRRequest request, bool isGetFullUrl = false)
        {
            return await PQRScanDealForPP(request, isGetFullUrl: isGetFullUrl);
        }

        #region 构建模板消息

        /// <summary>
        /// 构建模板消息
        /// </summary>
        /// <param name="pQRScene"></param>
        /// <returns></returns>
        private static WeixinArticleTemplate GetWeixinArticleTemplate(PQRScene pQRScene,PQRLocation pQRLocation,bool isGetFullUrl=false)
        {
            //多图文的
            if (pQRScene.ReplyType == ReplyType.MultRichText)
            {
                var d = Task.Run(() => weixinArticleTemplateRepo.Get(pQRScene.ArticleRefID.Value)).Result;
                if (d != null && d.ArticleList != null)
                {
                    foreach (var item in d.ArticleList)
                    {
                        if (!string.IsNullOrEmpty(item.Thumb))
                        {
                            item.Thumb = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Thumb, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        }
                        else
                        {
                            item.Thumb = CommonService.GetPhotoUrl(item.Thumb);
                        }
                        item.PicUrl = CommonService.GetPhotoUrl(item.PicUrl);
                        
                    }
                }
                return d;
            }


            #region 图文的
            var model = new WeixinArticleTemplate()
            {
                MallID = pQRScene.MallID,
                ArticleList = new List<WeixinArticle>()
            };

            if (pQRScene.ReplyType == ReplyType.RichText)
            {
                var wxArticle = new WeixinArticle();

                wxArticle.MallID = pQRScene.MallID;

                if (pQRScene.ActivityType.HasValue)
                {
                    wxArticle.TargetPageType = TargetPageType.Detail;
                    wxArticle.Type = pQRScene.ActivityType.Value;
                    wxArticle.RefID = pQRScene.ActivityID;
                }
                else
                {
                    wxArticle.TargetPageType = TargetPageType.WebView;
                    wxArticle.Url = GetUrl(pQRScene,pQRLocation);//获取跳转URL
                }

                wxArticle.Title = pQRScene.ReplyTitle;
                wxArticle.Abstract = pQRScene.ReplyContent;
                if (!isGetFullUrl)
                {
                    wxArticle.Thumb = CommonService.GetPhotoUrl(pQRScene.ReplyPhoto);
                }
                else
                {
                    if (!string.IsNullOrEmpty(pQRScene.ReplyPhoto))
                    {                        
                        var src = Mc.Web.Util.ImageUtility.GetPhotoByUrl(pQRScene.ReplyPhoto, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                        wxArticle.Thumb = src;
                    }
                    else
                    {
                        wxArticle.Thumb = "";
                    }
                }
                model.ArticleList.Add(wxArticle);
            }
            return model;
            #endregion
        }



        /// <summary>
        /// 获取跳转URL
        /// </summary>
        /// <param name="pQRScene"></param>
        /// <returns></returns>
        public static string GetUrl(PQRScene pQRScene,PQRLocation pQRLocation)
        {
            string url = string.Empty;

            if (pQRScene.BusinessType == PQRBusinessType.Park)
            {
                url = GetParkUrlV2(pQRScene.MallID);
            }
            else
            {
                url = pQRScene.URL;
                if (pQRLocation != null)
                {
                    if (url.Contains("?"))
                    {
                        url += $"&_ops_id=22&_ops_data={pQRLocation.ID}";
                    }
                    else
                    {
                        url += $"?_ops_id=22&_ops_data={pQRLocation.ID}";
                    }
                }
            }

            return url;
        }


        /// <summary>
        /// 获取跳转UR-车场
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static string GetParkUrl(long mallId)
        {
            string url = string.Empty;
            string parkUrl = "http://lapp.mallcoo.cn/v2/park/MallParkDetails";
            string parkId = "1";

            if (mallId < 10000)
            {
                parkUrl = mallId.GetConfig("ParkUrl");
                parkId = mallId.GetConfig("ParkID");

                if (string.IsNullOrWhiteSpace(parkUrl) || string.IsNullOrWhiteSpace(parkId))
                {
                    parkUrl = "http://lapp.mallcoo.cn/v2/park/MallParkDetails";
                    parkId = "1";
                }
            }

            url = string.Format("{0}?parkid={1}&_mid={2}", parkUrl, parkId, mallId);

            return url;
        }

        /// <summary>
        /// 获取跳转UR-车场
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static string GetParkUrlV2(long mallId)
        {
            string parkUrl = string.Format("http://park.m.mallcoo.cn/{0}/park/list",mallId);

            if (mallId < 10000)
            {
                parkUrl = mallId.GetConfig("ParkUrl");

                if (string.IsNullOrWhiteSpace(parkUrl))
                {
                    parkUrl = string.Format("http://park.m.mallcoo.cn/{0}/park/list", mallId);
                }
                else
                {
                    parkUrl= string.Format("{0}?_mid={1}", parkUrl, mallId);//http://lapp.mallcoo.cn/park/parklist?_mid=x
                }
            }

            return parkUrl;
        }

        #endregion

        #region  获取车场跳转配置CMS

        /// <summary>
        /// 获取跳转UR-车场
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static string GetParkUrl2(long mallId)
        {
            string url = string.Empty;
            string parkUrl = "http://lapp.mallcoo.cn/v2/park/MallParkDetails";
            string parkId = "1";

            if (mallId < 10000)
            {
                var nodeList = GetParkConfig(mallId);
                if (nodeList.Count > 0)
                {
                    var nodeParkUrl = nodeList.FirstOrDefault(o => o.Name == "ParkUrl");
                    var nodeParkID = nodeList.FirstOrDefault(o => o.Name == "ParkID");
                    if (nodeParkUrl != null && nodeParkID != null)
                    {
                        parkUrl = nodeParkUrl.Value;
                        parkId = nodeParkID.Value;
                    }
                }
            }

            url = string.Format("{0}?parkid={1}&_mid={2}", parkUrl, parkId, mallId);

            return url;
        }

        public static List<XmlNode> GetParkConfig(long mallId)
        {
            string domain = ConfigurationManager.AppSettings["InnerConfig"];
            string url = string.Format("{0}XmlConfig/GetConfig?MallID={1}", domain, mallId);

            WebClient client = new WebClient();
            client.Encoding = System.Text.Encoding.UTF8;
            string result = client.DownloadString(url);

            var xmlConfigResult = JsonConvert.DeserializeObject<XmlConfigResult>(result, new JsonSerializerSettings()
            {
                NullValueHandling = NullValueHandling.Ignore
            });

            var nodeList = new List<XmlNode>();
            if (xmlConfigResult.m == 1)
            {
                if (!string.IsNullOrWhiteSpace(xmlConfigResult.d))
                {
                    nodeList = JsonConvert.DeserializeObject<List<XmlNode>>(xmlConfigResult.d, new JsonSerializerSettings()
                    {
                        NullValueHandling = NullValueHandling.Ignore
                    });
                }
            }

            return nodeList;
        }

        #endregion
        
        #endregion

        public static async Task<PQRScene> GetPQRSceneById(string sceneId)
        {
            var result = await PQRSceneRepository.GetAsync(sceneId);
            return result;
        }

        #region 猫管家扫码

        /// <summary>
        /// 获取投放点信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<PQRSceneModel>> GetPQRLocation(PQRScanRequest request)
        {
            var result = new ResponseModel<PQRSceneModel>();

            if (request.MallID < 0 || string.IsNullOrWhiteSpace(request.Url))
            {
                result.Code = -1;
                result.Message = "传入参数不合法！";

                return result;
            }

            //带参二维码
            var pqrCode = await PQRCodeRepository.GetAsync(o=>o.MallID==request.MallID && o.Url==request.Url);
            if (pqrCode == null)
            {
                result.Code = -1;
                result.Message = "无效的二维码！";

                return result;
            }
            //场景
            var pqrScene = await PQRSceneRepository.GetAsync(o => o.MallID == request.MallID && o.ID == pqrCode.SceneID);
            if (pqrScene == null)
            {
                result.Code = -1;
                result.Message = "未找到相应的场景信息！";

                return result;
            }
            //投放点
            var pqrLocation=await PQRLocationRepository.GetAsync(o => o.MallID == request.MallID && o.ID==pqrCode.LocationID);
            if (pqrLocation == null)
            {
                result.Code = -1;
                result.Message = "未找到相应的投放点信息！";

                return result;
            }

            result.Code = 1;
            result.Data = new PQRSceneModel
            {
                BusinessType = pqrScene.BusinessType.Description(),
                SceneID = pqrScene.ID,
                Scene = pqrScene.Scene,
                LocationID = pqrLocation.ID,
                Location = pqrLocation.Location,
                ReplyTitle = pqrScene.ReplyTitle,
                ReplyPhoto = pqrScene.ReplyPhoto,
                URL = string.IsNullOrWhiteSpace(pqrScene.URL) ? string.Empty : pqrScene.URL,
                ActivityType= pqrScene.ActivityType,
                ActivityID = pqrScene.ActivityID

            };

            return result;
        }


        /// <summary>
        /// 编辑投放点信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateLocation(PQRLocationRequest request)
        {
            var result = new ResponseModel();

            if (request.MallID < 0 || request.LocationID <= 0 || string.IsNullOrWhiteSpace(request.Location))
            {
                result.Code = -1;
                result.Message = "传入参数不合法！";

                return result;
            }

            //投放点
            var location = await PQRLocationRepository.GetAsync(o => o.MallID == request.MallID && o.ID==request.LocationID);
            if (location==null)
            {
                result.Code = -1;
                result.Message = "修改失败，该投放点不存在！";

                return result;
            }
            if (location.BusinessType== PQRBusinessType.Shop)
            {
                result.Code = -1;
                result.Message = "修改失败，该投放点业务类型为【商户店铺】，不允许修改！";

                return result;
            }
            if (location.Version==1)
            {
                result.Code = -1;
                result.Message = "修改失败，该投放点为历史投放点，不允许修改！";

                return result;
            }

            //投放点
            var existsLocation = await PQRLocationRepository.ExistsAsync(o => o.MallID == request.MallID && o.SceneID==request.SceneID && o.Location==request.Location);
            if (existsLocation)
            {
                result.Code = -1;
                result.Message = "修改失败，该投放点已存在！";

                return result;
            }

            //更新投放点
            var flag = await PQRLocationRepository.UpdateLocation(request.MallID,request.LocationID,request.Location);

            //记录日志
            var log = new PQRLocationLog();
            log.MallID = location.MallID;
            log.MallName = location.MallName;
            log.SceneID = location.SceneID;
            log.Scene = location.Scene;
            log.LocationOld = location.Location;
            log.LocationID = request.LocationID;
            log.Location = request.Location;
            log.UpdatorID = request.UpdatorID;
            log.Updator = request.Updator;
            await PQRLocationLogRepository.InsertAsync(log);

            result.Code = 1;
            result.Message = "修改成功！";

            return result;
        }
        #endregion

        #region Private

        /// <summary>
        /// 按微信接口要求格式化模板
        /// </summary>
        /// <returns></returns>
        private static string TemplateParamList2JSON(List<PQRTemplateParam> paramList)
        {
            StringBuilder builder = new StringBuilder();

            builder.Append("{");
            foreach (var param in paramList)
            {
                //builder.AppendFormat("\"{0}\":{\"value\":\"{1}\",\"color\":\"{2}\"}", param.Key, param.Value, param.Color);
                builder.AppendFormat("\"{0}\":\"{1}\"", param.Key, param.Value);

                if (paramList.IndexOf(param) < paramList.Count() - 1)
                {
                    builder.Append(",");
                }
            }
            builder.Append("}");

            return builder.ToString();
        }

        /// <summary>
        /// TemplateParamListToJSON
        /// </summary>
        /// <param name="paramList"></param>
        /// <returns></returns>
        private static string TemplateParamListToJSON(List<PQRTemplateParam> paramList)
        {
            var dict = new Dictionary<string, MessageParamValue>();

            foreach (var param in paramList)
            {
                dict.Add(param.Key, new MessageParamValue() { value = param.Value, color = param.Color });
            }

            var data = Newtonsoft.Json.JsonConvert.SerializeObject(dict);

            return data;
        }

        #endregion

        #region 刷新数据

        /// <summary>
        /// 刷新数据
        /// </summary>
        /// <returns></returns>
        public async static Task<bool> DealPQRData()
        {
            PQRLocation model = null;
            int count = 0;

            //获取所有场景及投放点
            var sceneList =await PQRSceneRepository.GetListAsync();
            foreach (var scene in sceneList)
            {
                if (scene.LocationList != null && scene.LocationList.Any())
                {
                    foreach (var location in scene.LocationList)
                    {
                        //添加历史投放点到PQRLocation
                        model = new PQRLocation();

                        model.BusinessType = scene.BusinessType;
                        model.SceneID = scene.ID;
                        model.Scene = scene.Scene;
                        model.Location = location;
                        model.MallID = scene.MallID;
                        model.MallName = scene.MallName;
                        model.CreatorID = scene.CreatorID;
                        model.Creator = scene.Creator;
                        model.CreateTime = scene.CreateTime;
                        model.Version = 1;

                        await PQRLocationRepository.InsertAsync(model);

                        count++;
                        System.Console.WriteLine("{0}-Scene:{1},Location:{2}", count, scene.Scene, model.Location);

                    }
                }

            }

            System.Console.ReadLine();

            return true;
        }


        /// <summary>
        /// 刷新数据,业务类型为商家的数据
        /// </summary>
        /// <returns></returns>
        public async static Task<bool> DealPQRData_Shop()
        {
            //删除错误投放点数据(HCONNECT)
            await PQRLocationRepository.DeleteOneAsync(o=>o.ID==9643);

            int count = 0;
            long shopId = 0;

            //获取所有场景及投放点
            var sceneList = await PQRSceneRepository.GetListAsync(o=>o.BusinessType==PQRBusinessType.Shop);
            foreach (var scene in sceneList)
            {
                if (scene.LocationList != null && scene.LocationList.Any() && scene.LocationList.Count== scene.ShopIDList.Count)
                {
                    foreach (var location in scene.LocationList)
                    {
                        shopId = scene.ShopIDList[scene.LocationList.IndexOf(location)];

                        await PQRLocationRepository.UpdateShopID(scene.ID,location, shopId);

                        count++;
                        System.Console.WriteLine("{0}-Scene:{1},Location:{2},ShopID:{3}", count, scene.Scene, location,shopId);

                    }
                }

            }

            System.Console.ReadLine();

            return true;
        }


        #endregion

        /// <summary>
        /// 获取带参二维码场景列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRSceneResponse> GetPQRSceneList(PQRSceneRequest request)
        {
            var res = new PQRSceneResponse();
            res.Data = new PQRSceneListResponse();
            res.Data.PQRSceneList = new List<PQRSceneListModel>();
            
            var list = await PQRSceneRepository.GetListAsync(request.MallID,request.pageIndex,request.pageSize);

            if (list != null && list.Count > 0)
            {
                res.Data.Count = list.Count;

                list.ForEach(t => res.Data.PQRSceneList.Add(new PQRSceneListModel()
                {
                    ID = t.ID,
                    Scene = t.Scene,
                    BusinessType = t.BusinessType
                }));
            }

            return res;
        }
    }


    #region XmlConfigResult
    [Serializable]
    public class XmlConfigResult
    {
        public int m;
        public string _e;
        public string d;

    }

    [Serializable]
    public class XmlNode
    {
        public string Name;
        public string Value;
        public string Description;
    }
    #endregion

    #region TemplateMessage

    public class MessageParamValue
    {
        public string value;
        public string color;
    }


    #endregion

}
