using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Code;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(LiveGoodsService))]
    public class LiveGoodsService : BaseService
    {
        private LiveGoodsRepository liveGoodsRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsRepository>();
        private WxMiniAppService appService = new WxMiniAppService();
        private LiveGoodsDataImportTaskService taskService = new LiveGoodsDataImportTaskService();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        private async Task CheckParam(RequestBase param)
        {
            CheckParamMallId(param.MallId);
            await CheckAppId(param);
        }

        /// <summary>
        /// 1、商品添加
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<bool> GoodsAdd(AddLiveGoodsRequest param)
        {
            await CheckParam(param);
            var mediaId = await GetMediaId(param.AppId, param.CoverImgFileUrl);
            var addResult = await AddWechatGoods(param, mediaId);
            await SaveLocalData(param, addResult.Item1, addResult.Item2, mediaId);
            return true;
        }

        /// <summary>
        /// 添加商品数据保存到本地
        /// </summary>
        /// <param name="param"></param>
        /// <param name="auditId"></param>
        /// <param name="goodsId"></param>
        /// <returns></returns>
        private async Task SaveLocalData(AddLiveGoodsRequest param, long auditId, long goodsId, string mediaId)
        {
            var liveGoods = new LiveGoods()
            {
                MallId = param.MallId,
                AppId = param.AppId,
                BussinessId = param.BusinessId,
                GoodsId = goodsId,
                AuditId = auditId,
                AuditStatus = LiveGoodsAuditStatus.Aduiting,
                CoverImageFileUrl = param.CoverImgFileUrl,
                CoverImgMediaId = mediaId,
                CoverImgUrl = "",//由微信服务器生成一个完整图片地址，在状态更新时候返回
                Name = param.Name,
                System = param.System,
                PriceType = param.PriceType,
                Price = param.Price,
                Price2 = param.Price2,
                Url = param.Url,
                Creator = param.Operator,
                ThirdPartyTag = LiveGoodsThirdPartyTag.ApiAdd
            };
            await liveGoodsRepo.AddLiveGoods(liveGoods);
        }

        /// <summary>
        /// 添加商品到微信
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<Tuple<long, long>> AddWechatGoods(AddLiveGoodsRequest param, string mediaId)
        {
            var request = new WxaApiBroadcastGoodsAddRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(param.AppId),
                goodsInfo = new GoodsInfo()
                {
                    coverImgUrl = mediaId,
                    name = param.Name,
                    priceType = param.PriceType,
                    price = param.Price,
                    price2 = param.Price2,
                    url = param.Url
                }
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsAdd(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsAddFailt, result.errmsg + "(" + result.errcode + ")");
            }

            var aduitId = result.auditId;
            var goodsId = result.goodsId;
            //测试数据
            //var aduitId = 1111;
            //var goodsId = 22222;
            return new Tuple<long, long>(aduitId, goodsId);
        }

        /// <summary>
        /// 验证MallId
        /// </summary>
        /// <param name="mallId"></param>
        private void CheckParamMallId(long mallId)
        {
            if (mallId == 0)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "参数MallId不能为空");
            }
        }

        private async Task CheckAppId(RequestBase param)
        {
            if (string.IsNullOrEmpty(param.AppId))//有appid，直接用
            {
                param.AppId = await GetAppId(param.MallId);//没有就取mallid的第一个appId
            }
            if (string.IsNullOrEmpty(param.AppId))//如果appId为空
            {
                throw new McException(Code.ApiReponseCode.ParameterError, Code.ApiReponseCode.NotFoundAppId.GetDesc());
            }
        }

        private async Task<string> GetAppId(long mallId)
        {
            var response = await appService.GetWxMiniAppList(mallId, true);
            if (response.Data.Count <= 0)
                return "";
            return response.Data.First().AppID;
        }

        /// <summary>
        /// 获取并验证小程序token
        /// </summary>
        /// <param name="miniAppId"></param>
        /// <returns></returns>
        private async Task<string> GetAndCheckMiniTokenAsync(string miniAppId)
        {
            var miniToken = await GetMiniToken(miniAppId);
            // var miniToken = ConfigurationManager.AppSettings["TestAccessToken"] ?? "";//测试用
            if (string.IsNullOrEmpty(miniToken))
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "生成的小程序token为空");
            }
            return miniToken;
        }

        /// <summary>
        /// 2、撤销商品审核
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task ResetAudit(ResetAuditRequest param)
        {
            await CheckParam(param);
            var liveGoods = await GetAndCheckLiveGoods(param);
            await ResetAuditWechat(param);
            await UpdateLiveGoodsData(liveGoods, LiveGoodsAuditStatus.NoAduit, param.Operator);
        }

        /// <summary>
        /// 获取和验证直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<LiveGoods> GetAndCheckLiveGoods(ResetAuditRequest param)
        {
            var liveGoods = await liveGoodsRepo.GetByAuditIdGoodsId(param.AppId, param.GoodsId);
            CheckLiveGoods(liveGoods);
            return liveGoods;
        }

        /// <summary>
        /// 调用微信接口撤销审核直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task ResetAuditWechat(ResetAuditRequest param)
        {
            var request = new WxaApiBroadcastGoodsResetAuditRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(param.AppId),
                auditId = param.AuditId,
                goodsId = param.GoodsId
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsResetAudit(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsResetAduitFailt, result.errmsg + "(" + result.errcode + ")");
            }
        }

        /// <summary>
        /// 修改商品数据到库中
        /// </summary>
        /// <param name="liveGoods"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        private async Task UpdateLiveGoodsData(LiveGoods liveGoods, LiveGoodsAuditStatus status, string updator, long auditId = 0)
        {
            liveGoods.AuditStatus = status;
            liveGoods.Updator = updator;
            liveGoods.AuditId = auditId;
            await liveGoodsRepo.UpdateAuditStatus(liveGoods);
        }

        private void CheckLiveGoods(LiveGoods liveGoods)
        {
            if (liveGoods == null)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "撤销审核商品数据不存在");
            }
            if (liveGoods.AuditStatus == LiveGoodsAuditStatus.Success || liveGoods.AuditStatus == LiveGoodsAuditStatus.Failure)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "审核完成的商品不能撤销审核");
            }
        }

        /// <summary>
        /// 3、重新提交审核
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task Audit(AuditRequest param)
        {
            await CheckParam(param);
            var liveGoods = await GetCheckAuditLiveGoods(param);
            var auditId = await AuditWechat(param);
            await UpdateLiveGoodsData(liveGoods, LiveGoodsAuditStatus.Aduiting, param.Operator, auditId);
        }

        /// <summary>
        /// 调用微信接口添重新提交审核直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<long> AuditWechat(AuditRequest param)
        {
            var request = new WxaApiBroadcastGoodsAuditRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(param.AppId),
                goodsId = param.GoodsId
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsAudit(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsAduitFailt, result.errmsg + "(" + result.errcode + ")");
            }
            //测试数据
            //result.auditId = 2323;
            return result.auditId;
        }

        /// <summary>
        /// 从库里获取直播商品数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<LiveGoods> GetCheckAuditLiveGoods(AuditRequest param)
        {
            var liveGoods = await liveGoodsRepo.GetByAuditIdGoodsId(param.AppId, param.GoodsId);
            CheckAuditLiveGoods(liveGoods);
            return liveGoods;
        }

        private void CheckAuditLiveGoods(LiveGoods liveGoods)
        {
            if (liveGoods == null)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "提审申请商品数据不存在");
            }
            if (liveGoods.AuditStatus != LiveGoodsAuditStatus.NoAduit)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "已撤回提审的商品才能发起提审申请");
            }
        }

        /// <summary>
        ///4、 删除直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task Delete(DeleteRequest param)
        {
            await CheckParam(param);
            await DeleteWechat(param);
            await DeleteLiveGoodsData(param);
        }

        /// <summary>
        /// 调用微信接口删除直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task DeleteWechat(DeleteRequest param)
        {
            var request = new WxaApiBroadcastGoodsDeleteRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(param.AppId),
                goodsId = param.GoodsId
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsDelete(request);
            if (result.errcode != 0 && result.errcode != 1003)//1003商品不存在，也要把本地的数据删除了，算是成功的
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsDeleteFailt, result.errmsg + "(" + result.errcode + ")");
            }
        }

        /// <summary>
        /// 物理删除本地库数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task DeleteLiveGoodsData(DeleteRequest param)
        {
            await liveGoodsRepo.DeleteGoods(param.AppId, param.GoodsId);
        }

        /// <summary>
        ///5、 更新直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task GoodsUpdate(UpdateLiveGoodsRequest param)
        {
            await CheckParam(param);
            var liveGoods = await GetAndCheckUpateLiveGoods(param);
            var mediaId = "";
            if (!string.IsNullOrEmpty(param.CoverImgFileUrl))
            {
                mediaId = await GetMediaId(param.AppId, param.CoverImgFileUrl);
            }
            await UpdateWechat(param, mediaId, liveGoods);
            await UpdateLiveGoodsData(liveGoods, param, mediaId);
        }

        /// <summary>
        /// 从库里获取直播商品数据
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task<LiveGoods> GetAndCheckUpateLiveGoods(UpdateLiveGoodsRequest param)
        {
            var liveGoods = await liveGoodsRepo.GetByAuditIdGoodsId(param.AppId, param.GoodsId);
            CheckUpdateLiveGoods(liveGoods, param);
            return liveGoods;
        }

        private void CheckUpdateLiveGoods(LiveGoods liveGoods, UpdateLiveGoodsRequest param)
        {
            if (liveGoods == null)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "商品数据不存在");
            }
            if (liveGoods.AuditStatus == LiveGoodsAuditStatus.Aduiting)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "审核中的商品不允许更新");
            }
            if (liveGoods.AuditStatus == LiveGoodsAuditStatus.Failure)
            {
                throw new McException(Code.ApiReponseCode.ParameterError, "审核失败的商品不允许更新");
            }
            if (liveGoods.AuditStatus == LiveGoodsAuditStatus.Success)//审核通过的商品只允许更新加个类型和价格，其他设置为空表明不会去修改
            {
                param.CoverImgFileUrl = "";
                param.Name = "";
                param.Url = "";
            }
        }

        /// <summary>
        /// 调用微信接口删除直播商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        private async Task UpdateWechat(UpdateLiveGoodsRequest param, string mediaId, LiveGoods liveGoods)
        {
            var request = new WxaApiBroadcastGoodsUpdateRequest()
            {
                access_token = await GetAndCheckMiniTokenAsync(param.AppId)
            };
            var updateGoodsInfo = new UpdateGoodsInfo()
            {
                goodsId = param.GoodsId
            };

            //修改需要更新的,不需要更新的就用原来的数据
            if (!string.IsNullOrEmpty(mediaId))
            {
                updateGoodsInfo.coverImgUrl = mediaId;
            }
            else
            {
                updateGoodsInfo.coverImgUrl = liveGoods.CoverImgUrl;
            }

            if (!string.IsNullOrEmpty(param.Name))
            {
                updateGoodsInfo.name = param.Name;
            }
            else
            {
                updateGoodsInfo.name = liveGoods.Name;
            }

            if (!string.IsNullOrEmpty(param.Url))
            {
                updateGoodsInfo.url = param.Url;
            }
            else
            {
                updateGoodsInfo.url = liveGoods.Url;
            }

            if (param.PriceType != 0)
            {
                updateGoodsInfo.priceType = param.PriceType;
            }
            else
            {
                updateGoodsInfo.priceType = liveGoods.PriceType;
            }

            if (param.Price != 0)
            {
                updateGoodsInfo.price = param.Price;
            }
            else
            {
                updateGoodsInfo.price = liveGoods.Price;
            }

            if (param.Price2 != 0)
            {
                updateGoodsInfo.price2 = param.Price2;
            }
            else
            {
                updateGoodsInfo.price2 = liveGoods.Price2;
            }

            request.goodsInfo = updateGoodsInfo;

            var result = await sourceUtil.WxaApiBroadcastGoodsUpdate(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsUpdateFailt, result.errmsg + "(" + result.errcode + ")");
            }
        }

        private async Task UpdateLiveGoodsData(LiveGoods liveGoods, UpdateLiveGoodsRequest param, string mediaId)
        {
            liveGoods.CoverImageFileUrl = param.CoverImgFileUrl;
            liveGoods.CoverImgMediaId = mediaId;
            liveGoods.CoverImgUrl = "";//这个由状态更新接口更新数据
            liveGoods.Name = param.Name;
            liveGoods.Url = param.Url;
            liveGoods.PriceType = param.PriceType;
            liveGoods.Price = param.Price;
            liveGoods.Price2 = param.Price2;
            liveGoods.Updator = param.Operator;
            await liveGoodsRepo.UpdateLiveGoodsData(liveGoods);
        }

        /// <summary>
        /// 6、添加房间的商品，一个可以添加多个商品
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task AddRoomGoods(AddRoomGoodsRequest param)
        {
            await CheckParam(param);
            await AddGoodsWechat(param);
        }

        private async Task AddGoodsWechat(AddRoomGoodsRequest param)
        {
            var request = new WxaApiBroadcastAddRoomGoodsRequest()
            {
                ids = param.GoodsIds,
                roomId = param.RoomId
            };

            var result = await sourceUtil.WxaApiBroadcastAddRoomGoods(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsAddRoomGoodsFailt, result.errmsg + "(" + result.errcode + ")");
            }
        }

        private async Task<string> GetMediaId(string appId, string fileUrl)
        {
            var token = await GetAndCheckMiniTokenAsync(appId);
            var uploadMedia = await UploadTempMedia(token, "image", fileUrl);
            var mediaId = uploadMedia.media_id;
            return mediaId;
        }

        public async Task<WxaApiBroadcastGoodsMediaImageUploadResponse> UploadTempMediaWechat(string accessToken, string type, MultipartContent media)
        {
            var request = new WxaApiBroadcastGoodsMediaImageUploadRequest()
            {
                access_token = accessToken,
                media = media,
                type = type
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsTempImageUpload(request);
            return result;
        }

        private async Task<WxaApiBroadcastGoodsMediaImageUploadResponse> UploadTempMedia(string accessToken, string type, string file)
        {
            //读取图片流
            var fileName = Path.GetFileName(file);
            using (System.IO.Stream fileStream = HttpsImageUtility.GetStreamSync(file))
            {
                //设置请求
                var multipart = new MultipartContent("form-data");
                multipart.Headers.ContentType.Parameters.ElementAt(0).Value = multipart.Headers.ContentType.Parameters.ElementAt(0).Value.Replace("\"", "");//去掉双引号，否则微信服务器提示media data missing
                var filePart = new StreamContent(fileStream);
                var contentDisposition = new ContentDispositionHeaderValue("form-data");
                contentDisposition.Name = "\"media\"";//增加双引号，否则微信服务器提示media data missing
                contentDisposition.FileName = "\"" + fileName + "\"";//增加双引号，否则微信服务器提示media data missing
                contentDisposition.FileNameStar = "";
                filePart.Headers.ContentDisposition = contentDisposition;
                filePart.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");//image/jpeg
                multipart.Add(filePart);
                var result = await UploadTempMediaWechat(accessToken, type, multipart);//这句图片上传一定要在close之前完成
                fileStream.Close();
                return result;
            }
        }

        /// <summary>
        /// 7、生成获取商品列表任务，所有小程序的商品列表
        /// </summary>
        /// <returns></returns>
        public async Task CreateGetGoodsTask()
        {
            var allWxMiniAppList = await appService.GetAllWxMiniAppList();
            if (allWxMiniAppList.IsEmptyList())
                throw new McException(Code.ApiReponseCode.DataIsNull, "找不到小程序数据");
            var taskList = new List<LiveGoodsDataImportTask>();
            foreach (var wxMiniApp in allWxMiniAppList)
            {
                var newTask = new LiveGoodsDataImportTask()
                {
                    MallId = wxMiniApp.MallID,
                    AppId = wxMiniApp.AppID,
                    WinxAppId = wxMiniApp.ID,
                    ExecuteTime = DateTime.Now,
                    IsFinished = false
                };
                taskList.Add(newTask);
            }
            await taskService.AddTaskList(taskList);
        }
    }

}
