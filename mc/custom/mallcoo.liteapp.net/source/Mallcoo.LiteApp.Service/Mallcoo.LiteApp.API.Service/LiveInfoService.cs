using Mallcoo.LiteApp.Business;
using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mallcoo.LiteApp.Service.Repository;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.API.Service
{
    [DependencyIoc(typeof(LiveInfoService))]
    public class LiveInfoService
    {
        private LiveInfoRepository liveInfoRepo = GlobalAppContext.ServiceProvider.GetRequiredService<LiveInfoRepository>();

        public async Task<PageLiveInfoListModel> GetPageLiveInfoList(string appId, long mallId, int pageSize, int pageIndex)
        {
            if (pageSize > 100 || pageSize < 1 || pageIndex < 1)
            {
                return null;
            }
            PageLiveInfoListModel pagerResult = new PageLiveInfoListModel();
            var liveInfoData = await liveInfoRepo.GetPageLiveInfoList(appId, mallId, pageSize, pageIndex);
            var liveInfoList = liveInfoData.Item1;
            var totalCount = liveInfoData.Item2;
            List<PageLiveInfoListModelEntity> pagerData = null;
            if (liveInfoList != null && liveInfoList.Count > 0)
            {
                pagerData = new List<PageLiveInfoListModelEntity>();

                foreach (var liveInfo in liveInfoList)
                {
                    pagerData.Add(CreateModel(liveInfo));
                }
            }
            pagerResult.Data = pagerData;
            pagerResult.TotalCount = totalCount;
            pagerResult.PageSize = pageSize;
            pagerResult.PageIndex = pageIndex;
            return pagerResult;
        }

        private PageLiveInfoListModelEntity CreateModel(LiveInfo liveInfo)
        {
            var model = new PageLiveInfoListModelEntity()
            {
                RoomId = liveInfo.RoomId,
                RoomName = liveInfo.RoomName,
                CoverImg = liveInfo.CoverImg,
                StartTime = liveInfo.StartTime,
                EndTime = liveInfo.EndTime,
                LiveSatus = (int)liveInfo.LiveSatus,
                Goods = liveInfo.Goods.IsEmptyList() ? null : liveInfo.Goods.Select(x => new LiteApp.Service.ContractModel.DTO.Good()
                {
                    Name = x.Name,
                    CoverImg = x.CoverImg,
                    Price = x.Price,
                    Url = x.Url
                }).ToList(),
                LiveReplay = liveInfo.LiveReplay.IsEmptyList() ? null : liveInfo.LiveReplay.Select(x => new LiteApp.Service.ContractModel.DTO.LiveReplay()
                {
                    CreateTime = x.CreateTime,
                    ExpireTime = x.ExpireTime,
                    MediaUrl = x.MediaUrl
                }).OrderBy(x => x.CreateTime).ToList()
            };
            return model;
        }

        public async Task<GoodsIsLiveModel> GetGoodsIsLive(string appId, long mallId, int systemId, long goodsId)
        {
            var liveList = await liveInfoRepo.GetMallLiveList(appId, mallId);
            if (liveList == null || liveList.Count <= 0)
                return new GoodsIsLiveModel();
            foreach (var live in liveList)
            {
                if (live.McGoods == null || live.McGoods.Count <= 0) continue;
                if (!IsExisitInMcGoods(live.McGoods, systemId, goodsId)) continue;
                return new GoodsIsLiveModel()
                {
                    IsLive = true,
                    RoomId = live.RoomId
                };
            }
            return new GoodsIsLiveModel();
        }

        private bool IsExisitInMcGoods(List<McGood> mcGoods, int systemId, long goodsId)
        {
            var mcGood = mcGoods.FirstOrDefault(x => x.SystemId == systemId && x.GoodsId == goodsId);
            if (mcGood == null) return false;
            return true;
        }
    }
}
