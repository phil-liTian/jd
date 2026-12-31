using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.DataAccess.lite;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Service.Model.Dto;
using Mallcoo.LiteApp.Service.Model.Query;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Mallcoo.LiteApp.WechatEnity.LiveInfo.Request;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Headers;
using System.Text;

namespace Mallcoo.LiteApp.Service
{
    public class LiveInfoService
    {
        private Mc.OPService.Client.APIClient _opClient = Mc.OPService.Client.APIClient.GetInstance;
        private LiveInfoRepository _liveRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoRepository>();
        private SourceCodeUtil _sourceUtil = new SourceCodeUtil(new LiteLogService());

        /// <summary>
        /// 创建直播间
        /// </summary>
        /// <param name="liveRoom"></param>
        /// <returns></returns>
        public async Task AddLiveInfo(LiveInfo liveRoom)
        {
            #region 模型验证
            //直播间名称 6-34 字节长度，汉字两个字节
            var roomNameLen = Encoding.Unicode.GetByteCount(liveRoom.RoomName);
            if (roomNameLen < 6 || roomNameLen > 34)
            {
                throw new Exception("直播间名称最短3个汉字，最长17个汉字，1个汉字相当于2个字符");
            }
            //主播昵称 4-30 字节长度，汉字两个字节
            var anchorNameLen = Encoding.Unicode.GetByteCount(liveRoom.AnchorName);
            if (anchorNameLen < 4 || anchorNameLen > 30)
            {
                throw new Exception("主播昵称最短2个汉字，最长15个汉字，1个汉字相当于2个字符");
            }

            var now = DateTime.Now;
            var startDiff = liveRoom.StartTime.Subtract(now).TotalSeconds;
            //开播时间需要在当前时间的10分钟后 并且 开始时间不能在 6 个月后
            if (startDiff < 60 * 10 || startDiff > 60 * 60 * 24 * 30 * 6)
            {
                throw new Exception("开播时间需要在当前时间的10分钟后 并且 开始时间不能在 6 个月后");
            }
            var endDiff = liveRoom.EndTime.Subtract(liveRoom.StartTime).TotalSeconds;
            //开播时间和结束时间间隔不得短于30分钟，不得超过24小时
            if (endDiff < 60 * 30 || endDiff > 60 * 60 * 24)
            {
                throw new Exception("开播时间和结束时间间隔不得短于30分钟，不得超过24小时");
            }

            #endregion


            //获取token
            string token = await TokenUtils.GetMiniToken(liveRoom.AppId);
            #region 上传图片至素材库
            //背景图
            var coverRes = await UploadTempMedia(token, "image", liveRoom.CoverImg);
            if (coverRes.errcode > 0)
            {
                throw new Exception($"上传背景图至微信素材库失败:{coverRes.errmsg}");
            }

            //分享图
            var shareRes = await UploadTempMedia(token, "image", liveRoom.ShareImg);
            if (coverRes.errcode > 0)
            {
                throw new Exception($"上传分享图至微信素材库失败:{shareRes.errmsg}");
            }
            //feedsImg
            var feedsRes = await UploadTempMedia(token, "image", liveRoom.FeedsImg);
            if (feedsRes.errcode > 0)
            {
                throw new Exception($"上传分享图至微信素材库失败:{feedsRes.errmsg}");
            }


            liveRoom.CoverImgMediaId = coverRes.media_id;
            liveRoom.ShareImgMediaId = shareRes.media_id;
            liveRoom.FeedsImgMediaId = feedsRes.media_id;
            #endregion
            #region 同步到微信小程序
            var roomReq = new CreateLiveRoomRequest()
            {
                access_token = token,
                name = liveRoom.RoomName,
                coverImg = liveRoom.CoverImgMediaId,
                //startTime = (liveRoom.StartTime.ToUniversalTime().Ticks - 621355968000000000) / 10000000,
                startTime = Convert.ToInt64(Util.DateTimeToUnixtimeStamp(liveRoom.StartTime)),
                //endTime = (liveRoom.EndTime.ToUniversalTime().Ticks - 621355968000000000) / 10000000,
                endTime = Convert.ToInt64(Util.DateTimeToUnixtimeStamp(liveRoom.EndTime)),
                feedsImg = liveRoom.FeedsImgMediaId,
                anchorName = liveRoom.AnchorName,
                anchorWechat = liveRoom.AnchorWechat,
                shareImg = liveRoom.ShareImgMediaId,
                type = liveRoom.Type,
                screenType = liveRoom.ScreenType,
                closeLike = liveRoom.CloseLike,
                closeComment = liveRoom.CloseComment,
                closeGoods = liveRoom.CloseGoods
            };
            var res = await _sourceUtil.CreateLiveRoom(roomReq, appId: liveRoom.AppId);
            if (res.errcode != 0)
            {
                var msg = res.errmsg;
                throw new Exception(msg);
            }
            liveRoom.RoomId = res.RoomId;
            liveRoom.LiveSatus = LiveStatus.NotStart;
            #endregion
            //保存至本地数据库
            await _liveRepo.AddOne(liveRoom);

        }

        public async Task<Pager<LiveInfoPageResponse>> GetPageList(LiveInfoPageRequest query)
        {
            int roomId;
            int.TryParse(query.RoomId, out roomId);
            var info = new LiveInfo
            {
                AppId = query.AppId,
                RoomId = roomId,
                RoomName = query.RoomName,
                AnchorName = query.AnchorName,
                AnchorWechat = query.AnchorWechat,
                LiveSatus = query.LiveStatus,
                MallId = query.MallId
            };
            var res = await _liveRepo.GetPageList(info, query.PageSize, query.PageIndex);
            var result = new Pager<LiveInfoPageResponse>
            {
                Data = res.Data.Select(x => new LiveInfoPageResponse()
                {
                    AppId = x.AppId,
                    MallId = x.MallId,
                    RoomId = x.RoomId,
                    RoomName = x.RoomName,
                    CoverImg = x.CoverImg,
                    AnchorName = x.AnchorName ?? string.Empty,
                    AnchorWechat = x.AnchorWechat ?? string.Empty,
                    StartTime = x.StartTime,
                    EndTime = x.EndTime,
                    LiveStatus = x.LiveSatus
                }).ToList(),
                PageIndex = res.PageIndex,
                PageSize = res.PageSize,
                TotalCount = res.TotalCount
            };
            return result;
        }

        /// <summary>
        /// 上传微信media
        /// </summary>
        /// <param name="accessToken"></param>
        /// <param name="type"></param>
        /// <param name="file"></param>
        /// <returns></returns>
        private async Task<WxaApiBroadcastGoodsMediaImageUploadResponse> UploadTempMedia(string accessToken, string type, string file)
        {
            //读取图片流
            var fileName = Path.GetFileName(file);
            //如果file不是http的格式，转成http的格式
            var responseBytes = await SingletonProvider<HttpClient>.Instance.GetByteArrayAsync(FormatUrl(file));
            using (Stream fileStream = new MemoryStream(responseBytes))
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
        /// 格式化url链接
        /// </summary>
        /// <returns></returns>
        private string FormatUrl(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                if (url.StartsWith("//"))
                {
                    url = "https:" + url;
                }
            }
            return url;
        }

        private async Task<WxaApiBroadcastGoodsMediaImageUploadResponse> UploadTempMediaWechat(string accessToken, string type, MultipartContent media)
        {
            var request = new WxaApiBroadcastGoodsMediaImageUploadRequest()
            {
                access_token = accessToken,
                media = media,
                type = type
            };
            var result = await _sourceUtil.WxaApiBroadcastGoodsTempImageUpload(request);
            return result;
        }
    }
}
