using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Enum;
using Mallcoo.LiteApp.Job.Repository;
using Mallcoo.LiteApp.Wechat;
using Mallcoo.LiteApp.WechatEnity;
using Microsoft.Extensions.DependencyInjection;

namespace Mallcoo.LiteApp.Job.Service
{

    [DependencyIoc(typeof(LiveGoodsService))]
    public class LiveGoodsService : LiveGoodsServiceBase
    { 
        private LiveGoodsRepository liveGoodsRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsRepository>();
        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        private LiveGoodsStatusUpdateTaskService LiveGoodsTaskService
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsStatusUpdateTaskService>();
            }
        }

        /// <summary>
        /// 获取所有appid列表
        /// </summary>
        /// <returns></returns>
        public async Task<List<string>> GetAppIdList()
        {
            var appIdList = await liveGoodsRepo.GetAllAppId();
            return appIdList;
        }

        public async Task DeleteTask(LiveGoodsStatusUpdateTask task)
        {
            await LiveGoodsTaskService.DeleteTask(task);
        }

        public async Task<LiveGoodsStatusUpdateTask> GetNextTask()
        {
            return await LiveGoodsTaskService.GetNextTask();
        }

        public async Task UpdateStatus(LiveGoodsStatusUpdateTask task)
        {
            var goodsList = await liveGoodsRepo.GetAllGoodsByAppId(task.AppId);
            if (goodsList == null || goodsList.Count == 0) return;
            long[] goodsIds = goodsList.Select(x => x.GoodsId).ToArray();
            var updateGoodsList = await GetStatusFromWechat(task.AppId, goodsIds);
            if (updateGoodsList.IsEmptyList()) return;
            foreach(var updateGoods in updateGoodsList)
            {
                var existGoods =  await liveGoodsRepo.GetByAppIdGoodsId(task.AppId, updateGoods.goods_id);
                if (existGoods == null) continue;
                existGoods.CoverImgUrl = updateGoods.cover_img_url;
                existGoods.Name = updateGoods.name;
                existGoods.Url = updateGoods.url;
                existGoods.System = ((int)GetSytemType(updateGoods.url)).ToString();
                existGoods.BussinessId = AnalysisGoodsId(updateGoods.url);
                existGoods.PriceType = updateGoods.price_type;
                existGoods.Price = updateGoods.price;
                existGoods.Price2 = updateGoods.price2;
                existGoods.AuditStatus = (LiveGoodsAuditStatus)System.Enum.Parse(typeof(LiveGoodsAuditStatus), updateGoods.audit_status.ToString()) ;
                existGoods.ThirdPartyTag = (LiveGoodsThirdPartyTag)System.Enum.Parse(typeof(LiveGoodsThirdPartyTag), updateGoods.third_party_tag.ToString());
                await liveGoodsRepo.UpdateLiveGoods(existGoods);
            }
        }

        private async Task<List<UpdateStatusGoodsInfo>> GetStatusFromWechat(string appId, long[] goodsIds)
        {
            var request = new WxaApiBroadcastGoodsUpdateStatusRequest()
            {
                access_token = await GetAccessToken(appId),
                 goods_ids = goodsIds
            };
            var result = await sourceUtil.WxaApiBroadcastGoodsUpdateStatus(request);
            if (result.errcode != 0)
            {
                throw new McException(Code.ApiReponseCode.WxaApiGoodsAddFailt, result.errmsg);
            }
            //测试数据
            //result.goods = new List<UpdateStatusGoodsInfo>()
            //{
            //    new UpdateStatusGoodsInfo()
            //    {
            //        goods_id = 22222,
            //        cover_img_url = "22222wewewewewe",
            //        name="11232323",
            //        audit_status = 4,
            //        url = "sdsfsdfsdf",
            //        price_type = 5,
            //        price = "1212",
            //        price2="2233",
            //        third_party_tag=0
            //    }
            //};
            return result.goods;
        }
    }
}
