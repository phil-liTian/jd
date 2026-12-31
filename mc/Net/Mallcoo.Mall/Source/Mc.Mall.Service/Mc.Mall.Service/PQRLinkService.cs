using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.Core;
using Mc.Mall.Service.PQRCode;
using Mc.Mall.Service.ContractModel.PQRCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Service.ContractModel;
using System.Configuration;
using System.Net;

namespace Mc.Mall.Service
{
    public class PQRLinkService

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

        private static SysfunctionResRepo SysfunctionResRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<SysfunctionResRepo>(); }
        }


        private static WeixinArticleTemplateRepo weixinArticleTemplateRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<WeixinArticleTemplateRepo>(); }
        }



        #endregion

        #region 带参二维码-链接后处理（项目版）

        /// <summary>
        /// 带参二维码-链接后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRLinkResponse> PQRLinkDeal(long MallID, string LocationID, string MiniProgramOpenID, string OpenID, bool NeedStatistic, bool isGetFullUrl = false)
        {
            return await PQRLinkDealForPP(MallID, LocationID, MiniProgramOpenID, OpenID, NeedStatistic, isGetFullUrl: isGetFullUrl);
        }


        /// <summary>
        /// 带参二维码-链接后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PQRLinkResponse> PQRLinkDealForPP(long MallID, string LocationID, string MiniProgramOpenID, string OpenID, bool NeedStatistic, bool isGetFullUrl = false)
        {
            var result = new PQRLinkResponse();
            var url = string.Empty;


            long _locationId = 0L;

            if (MallID < 0 || string.IsNullOrEmpty(LocationID))
            {
                result.Code = -1;
                result.Message = "传入参数不合法！";

                return result;
            }
            _locationId = Convert.ToInt64(LocationID);
            //PQRLocation
            var pQRLocation = await PQRLocationRepository.GetAsync(o => o.MallID == MallID && o.ID == _locationId);
            if (pQRLocation == null)
            {
                result.Code = -1;
                result.Message = string.Format("投放点{0}不存在", _locationId);

                return result;
            }
            //QRScene
            var pQRScene = await PQRSceneRepository.GetAsync(pQRLocation.SceneID);
            if (pQRScene == null)
            {
                result.Code = -1;
                result.Message = string.Format("不存在相应场景！二维码的场景编号为{0}", pQRLocation.SceneID);

                return result;
            }
            //插入扫码记录
            if(NeedStatistic)
            await InsertScanRecord(MiniProgramOpenID,OpenID, pQRLocation, pQRScene);
            #region 拼接url
            url = await GetPQRUrl(url, pQRLocation, pQRScene);
            #endregion
            result.Code = 1;
            result.Message = "success";
            result.Data = new PQRLinkModel { Url = url ,Type=pQRScene.PQRType};
            return result;
        }

        private static async Task<string> GetPQRUrl(string url, PQRLocation pQRLocation, PQRScene pQRScene)
        {
            if (pQRScene.ActivityID.HasValue && pQRScene.ActivityType.HasValue)
            {
                url = PQRCommonService.UrlCompile_SP(pQRScene.ActivityType, TargetPageType.Detail, pQRScene.MallID, pQRScene.ActivityID);
            }
            else
            {
                if (pQRScene.PQRType == 1)//图文消息
                {
                    #region 普通带参二维码（图文消息）
                    //普通带参二维码（图文消息）
                    if (pQRScene.ReplyType == ReplyType.MultRichText)
                    {
                        var d = Task.Run(() => weixinArticleTemplateRepo.Get(pQRScene.ArticleRefID.Value)).Result;
                        if (d != null && d.ArticleList != null)
                        {
                            foreach (var item in d.ArticleList)
                            {
                                if (!string.IsNullOrEmpty(item.Thumb))
                                {
                                    //item.Thumb = Mc.Web.Util.ImageUtility.GetPhotoByUrl(item.Thumb, 300, 1, Mc.Web.Util.PhotoResizeTypeEnum.WidthBase);
                                    item.PicUrl = CommonService.GetPhotoUrl(item.PicUrl);
                                    url = item.Url;
                                    break;
                                }
                            }
                        }
                    }
                    if (pQRScene.ReplyType == ReplyType.RichText&&!pQRScene.ActivityType.HasValue) {
                        url = GetUrl(pQRScene, pQRLocation);
                    }
                    #endregion
                }
                else
                {
                    if (pQRScene.AppletMsgType == 2)
                    {
                        #region 小程序文本消息

                        url = "";

                        #endregion
                    }
                    else if (pQRScene.AppletMsgType == 3)
                    {
                        #region 小程序卡片

                        #region 获取跳转的路径
                        if (pQRScene.WeAppType == 1)
                        {
                            #region 第三方小程序
                            url = pQRScene.URL;
                            #endregion
                        }
                        else
                        {
                            var sysfunctionUrl = await SysfunctionService.GetSysfunctionUrl(new GetSysfunctionUrlRequest { MallID = pQRScene.MallID, SysfunctionResID = pQRScene.SysfunctionResID.Value });
                            if (sysfunctionUrl.Code == 1)
                            {
                                url = sysfunctionUrl.Data.Url;
                                if (url.Contains("?"))
                                {
                                    url += $"&_ops_id=22&_ops_data={pQRLocation.ID}";
                                }
                                else
                                {
                                    url += $"?_ops_id=22&_ops_data={pQRLocation.ID}";
                                }
                                if (pQRScene.WeAppType == 0)
                                {
                                    url = $"pages/index/index?q={System.Web.HttpUtility.UrlEncode(url)}";
                                }
                            }
                        }
                        #endregion



                        #endregion
                    }
                    else
                    {
                        #region 

                        if (pQRScene.WeAppType == 0)
                        {
                            var sysfunctionUrl = await SysfunctionService.GetSysfunctionUrl(new GetSysfunctionUrlRequest { MallID = pQRScene.MallID, SysfunctionResID = pQRScene.SysfunctionResID.Value });
                            if (sysfunctionUrl.Code == 1)
                            {
                                url = sysfunctionUrl.Data.Url;
                            }
                        }
                        else if (pQRScene.WeAppType == 1)
                        {
                            url = ConfigurationManager.AppSettings["SiteDomain_SPLapp"] + pQRScene.MallID;
                        }


                        #endregion
                    }
                }
            }

            return url;
        }

        private static async Task InsertScanRecord(string MiniProgramOpenID, string OpenID, PQRLocation pQRLocation, PQRScene pQRScene)
        {
            #region 插入记录
            try
            {
                var pqrScanRecord = new PQRScanRecord();
                pqrScanRecord.StatisticType = 1;
                pqrScanRecord.LocationID = pQRLocation.ID;
                pqrScanRecord.Location = pQRLocation.Location;


                pqrScanRecord.SceneID = pQRScene.ID;
                pqrScanRecord.Scene = pQRScene.Scene;

                pqrScanRecord.BusinessType = pQRScene.BusinessType;
                pqrScanRecord.ActivityType = pQRScene.ActivityType;
                pqrScanRecord.ActivityID = pQRScene.ActivityID;
                pqrScanRecord.ActivityName = pQRScene.ActivityName;
                pqrScanRecord.ActivityStartTime = pQRScene.ActivityStartTime;
                pqrScanRecord.ActivityEndTime = pQRScene.ActivityEndTime;

                pqrScanRecord.MiniProgramOpenID = MiniProgramOpenID;
                pqrScanRecord.OpenID = OpenID;

                pqrScanRecord.MallID = pQRLocation.MallID;
                pqrScanRecord.MallName = pQRLocation.MallName;
                pqrScanRecord.ShopID = pQRLocation.ShopID;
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
        }

        /// <summary>
        /// 获取跳转URL
        /// </summary>
        /// <param name="pQRScene"></param>
        /// <returns></returns>
        public static string GetUrl(PQRScene pQRScene, PQRLocation pQRLocation)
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
        public static string GetParkUrlV2(long mallId)
        {
            string parkUrl = string.Format("http://park.m.mallcoo.cn/{0}/park/list", mallId);

            if (mallId < 10000)
            {
                parkUrl = mallId.GetConfig("ParkUrl");

                if (string.IsNullOrWhiteSpace(parkUrl))
                {
                    parkUrl = string.Format("http://park.m.mallcoo.cn/{0}/park/list", mallId);
                }
                else
                {
                    parkUrl = string.Format("{0}?_mid={1}", parkUrl, mallId);//http://lapp.mallcoo.cn/park/parklist?_mid=x
                }
            }

            return parkUrl;
        }
        #endregion

    }
}
