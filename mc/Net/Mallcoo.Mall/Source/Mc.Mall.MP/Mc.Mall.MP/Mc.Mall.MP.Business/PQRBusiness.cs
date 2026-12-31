using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.MP.Business.Core;
using Mc.Mall.MP.Business.PQR;
using Mc.Mall.MP.Repository;
using Mc.Mall.Service.ContractModel;
using Mc.Mall.ViewModel.PQR;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace Mc.Mall.MP.Business
{
    public class PQRBusiness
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

        #region 带参二维码-扫码后处理（项目版）

        /// <summary>
        /// 带参二维码-扫码后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PRQLinkResponse> PQRLinkDeal(long MallID, string LocationID, string MiniProgramOpenID,  bool isGetFullUrl = false)
        {
            return await PQRScanDealForPP(MallID, LocationID,  MiniProgramOpenID,  isGetFullUrl: isGetFullUrl);
        }


        /// <summary>
        /// 带参二维码-扫码后处理（项目版）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<PRQLinkResponse> PQRScanDealForPP(long MallID, string LocationID, string MiniProgramOpenID,  bool isGetFullUrl = false)
        {
            var result = new PRQLinkResponse();
            var url = string.Empty;


            long _locationId = 0L;

            if (MallID < 0 || string.IsNullOrEmpty(LocationID) || string.IsNullOrWhiteSpace(MiniProgramOpenID))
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
            await InsertScanRecord( MiniProgramOpenID,  pQRLocation, pQRScene);
            //拼接url
            if (!string.IsNullOrEmpty(pQRScene.URL))
            {
                url = pQRScene.URL;
            }
            else if (pQRScene.SysfunctionResID.HasValue)
            {
                SysfunctionRes sysfunctionRes = await SysfunctionResRepository.GetAsync(pQRScene.SysfunctionResID.Value);
                if (sysfunctionRes != null)
                {
                    if (sysfunctionRes.CmsType == CmsType.CustomUrl)
                        url = sysfunctionRes.Url;
                    if (sysfunctionRes.CmsType == CmsType.Sysfunc)
                    {
                        switch (sysfunctionRes.OptionType)
                        {
                            case SysfuncOptionType.Category:
                            case SysfuncOptionType.SubCategory:
                                url = PQRCommonService.UrlCompile_SP(pQRScene.ActivityType, TargetPageType.List, MallID, pQRScene.ActivityID, "", sysfunctionRes.CategoryID, sysfunctionRes.SubCategoryID);
                                break;
                            case SysfuncOptionType.Detail:
                                url = PQRCommonService.UrlCompile_SP(pQRScene.ActivityType, TargetPageType.Detail, MallID, pQRScene.ActivityID);
                                break;
                        }
                    }
                }
            }
            else
            {
                url = PQRCommonService.UrlCompile_SP(pQRScene.ActivityType, TargetPageType.Detail, MallID, pQRScene.ActivityID);
            }
            result.Code = 1;
            result.Message = "success";
            result.Data = new PQRLinkModel { Url = url };
            return result;
        }



        private static async Task InsertScanRecord(  string MiniProgramOpenID,  PQRLocation pQRLocation, PQRScene pQRScene)
        {
            #region 插入记录
            try
            {
                var pqrScanRecord = new PQRScanRecord();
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

        #endregion

    }

}
