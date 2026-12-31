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

    [DependencyIoc(typeof(LiveGoodsDataImportService))]
    public class LiveGoodsDataImportService  : LiveGoodsServiceBase
    { 
        private LiveGoodsRepository liveGoodsRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsRepository>();
        private LiveGoodsDataImportTaskRepository liveGoodsImportTaskRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveGoodsDataImportTaskRepository>();

        private SourceCodeUtil sourceUtil = new SourceCodeUtil(new LiteLogService());

        public async Task<LiveGoodsDataImportTask> GetNextTask()
        {
            return await liveGoodsImportTaskRepo.GetNextExecuteTask();
        }

        public async Task ImportData(LiveGoodsDataImportTask task)
        {
            var goodsList = await GetAllGoods(task.AppId);
            if (goodsList.IsEmptyList())
            {
                await FinishTask(task, 0);
                return;
            }
            var dataCount = await InsertLocalDB(goodsList, task.MallId, task.AppId);
            await FinishTask(task, dataCount);
        }

        private async Task FinishTask(LiveGoodsDataImportTask task, int dataCount)
        {
            await liveGoodsImportTaskRepo.FinishTask(task.ID, dataCount);
        }

        private async Task<int> InsertLocalDB(List<GetApprovedGoodsInfo> goodsList, long mallId, string appId)
        {
            var newGoodsList = new List<LiveGoods>();
            foreach (var goods in goodsList)
            {
                var newGoods = new LiveGoods();
                newGoods.MallId = mallId;
                newGoods.AppId = appId;
                newGoods.AuditId = 0;//导入的商品，不能获取到审核id,这部分商品，不能进行商品撤销审核，重新提交审核操作
                newGoods.GoodsId = goods.goodsId;
                newGoods.System = ((int)GetSytemType(goods.url)).ToString();
                newGoods.BussinessId = AnalysisGoodsId(goods.url);
                newGoods.CoverImgUrl = goods.coverImgUrl;
                newGoods.Name = goods.name;
                newGoods.Url = goods.url;
                newGoods.PriceType = goods.priceType;
                newGoods.Price = goods.price;
                newGoods.Price2 = goods.price2;
                newGoods.AuditStatus = (LiveGoodsAuditStatus)System.Enum.Parse(typeof(LiveGoodsAuditStatus), goods.auditStatus.ToString());
                newGoods.ThirdPartyTag = (LiveGoodsThirdPartyTag)System.Enum.Parse(typeof(LiveGoodsThirdPartyTag), goods.thirdPartyTag.ToString());
                newGoodsList.Add(newGoods);
            }
            await liveGoodsRepo.InsertBatchAsync(newGoodsList);
            return newGoodsList.Count;
        }

        private async Task<List<GetApprovedGoodsInfo>> GetAllGoods(string appId)
        {
            var allGoods = new List<GetApprovedGoodsInfo>();
            List<GetApprovedGoodsInfo> allStatusGoodsList = null;
            for (var status = 0; status <= 3; status++)//四种审核状态分别去获取商品列表数据
            {
                allStatusGoodsList = await GetAllStatusGoods(appId, status);
                if (allStatusGoodsList.IsEmptyList()) continue;
                allGoods.AddRange(allStatusGoodsList);
            }
            return allGoods;
        }

        private async Task<List<GetApprovedGoodsInfo>> GetAllStatusGoods(string appId, int status)
        {
            const int pageSize = 50;
            int pageIndex = 0;
            var allStatusGoods = new List<GetApprovedGoodsInfo>();
            List<GetApprovedGoodsInfo> goodsList = null;
            do
            {
                var offset = pageIndex * pageSize;
                goodsList = await GetPageGoodsFromWechat(appId, offset, pageSize, status);
                if (goodsList.IsEmptyList()) break;
                allStatusGoods.AddRange(goodsList);
                pageIndex++;
            }
            while (goodsList != null && pageSize == goodsList.Count);
            allStatusGoods.ForEach(x => x.auditStatus = status);//统一赋值审核状态
            return allStatusGoods;
        }

        private async Task<List<GetApprovedGoodsInfo>> GetPageGoodsFromWechat(string appId, int offset, int limit, int status)
        {
            var request = new WxaApiBroadcastGetApprovedGoodsRequest()
            {
                access_token = await GetAccessToken(appId),
                offset = offset,
                limit = limit,
                status = status
            };
            var result = await sourceUtil.WxaApiBroadcastGetApprovedGoods(request, "JOB", appId);
            if (result.errcode != 0)
            {
                throw new Exception("get approved goods exception:" + result.errcode + ":" + result.errmsg);
            }
            return result.goods;
        }
    }
}
