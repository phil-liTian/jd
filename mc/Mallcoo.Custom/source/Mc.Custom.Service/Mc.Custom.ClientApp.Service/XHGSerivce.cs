using Mallcoo.LiteApp.Service.ContractModel.DTO;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.ITC;
using Mc.Custom.Entity.ITC;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class XHGSerivce : BaseBusiness
    {
        private static MLong_CustomRepostory<XHGHomeGiftsConfig> xhgHomeGiftConfigRepostory => RepositoryContainer.Resolve<MLong_CustomRepostory<XHGHomeGiftsConfig>>();
        private static MLong_CustomRepostory<XHGLiveConfig> _XHGLiveConfigRepo => RepositoryContainer.Resolve<MLong_CustomRepostory<XHGLiveConfig>>();

        public async Task<XHGGiftConfigResponse> GetConfig(XHGGiftConfigRequesrt request)
        {
            var customConfig = await MallExtentionConfigService.GetMallExtentionConfig(new ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
            {
                ConfigKey = "XHGGiftConfig",
                MallID = request.Mallid
            });
            List<XHGGOTO> listXHGGOTO = new List<XHGGOTO>();
            if (customConfig.Code == 1)
            {
                try
                {
                    listXHGGOTO = Newtonsoft.Json.JsonConvert.DeserializeObject<List<XHGGOTO>>(customConfig.Data.ConfigValue);
                }
                catch
                {
                }
            }
            var Tabs = new List<XHGTab>()
                 {
                     new XHGTab()
                     {
                          Type=-1,
                          paramter=-1,
                           title="全部",
                            Mallid=request.Mallid
                     }
                 };
            var giftCategorys = await Gift.Client.APIClient.GetInstance.GetCategoryListAsync(new Gift.ClientApp.Service.ContractModel.GiftCategoryRequest()
            {
                MallID = request.Mallid,
                PageIndex = 1,
                PageSize = 200
            });
            if (giftCategorys.Code == 1)
            {
                Tabs.AddRange(giftCategorys.Data.Where(x => x.ID > 0).Select(x => new XHGTab()
                {
                    paramter = x.ID,
                    title = x.Name,
                    Type = 1,
                    Mallid = request.Mallid

                }));
            }
            var huodong = new XHGTab()
            {
                Type = 0,
                paramter = 0,
                title = "活动",
                Mallid = request.Mallid
            };
            if (Tabs.Count > 1)
            {
                Tabs.Insert(2, huodong);
            }
            else
            {
                Tabs.Add(huodong);
            }
            return new XHGGiftConfigResponse()
            {
                Tabs = Tabs,
                Gotos = listXHGGOTO
            };
        }

        public async Task<List<XHGHomeGiftConfigResponse>> GetHomeGiftSource(XHGTab request)
        {
            List<XHGHomeGiftConfigResponse> result = new List<XHGHomeGiftConfigResponse>();
            if (request.Type == -1)
            {
                var configs = await xhgHomeGiftConfigRepostory.GetListAsync(x => x.MallID == request.Mallid && !x.IsDel, null, x => x.weight, SortType.Descending);
                result = configs.Select(x => new XHGHomeGiftConfigResponse()
                {
                    AppId = x.AppId,
                    extraData = x.extraData,
                    Img = "/" + x.Img,
                    Path = x.Path,
                    Points = x.Points,
                    Title = x.Title,
                    Type = x.Type,
                    Url = x.Url,
                    weight = x.weight,
                    IsRedictUrl = x.IsRedictUrl
                }).ToList();
            }
            else if (request.Type == 0)
            {
                var configs = await xhgHomeGiftConfigRepostory.GetListAsync(x => x.MallID == request.Mallid && !x.IsDel && x.Type == 0, null, x => x.weight, SortType.Descending);
                result = configs.Select(x => new XHGHomeGiftConfigResponse()
                {
                    AppId = x.AppId,
                    extraData = x.extraData,
                    Img = "/" + x.Img,
                    Path = x.Path,
                    Points = x.Points,
                    Title = x.Title,
                    Type = x.Type,
                    Url = x.Url,
                    IsRedictUrl = x.IsRedictUrl,
                    weight = x.weight
                }).ToList();
            }
            else if (request.Type == 1)
            {
                var gifts = await Gift.Client.APIClient.GetInstance.GetListAsync(new Gift.ClientApp.Service.ContractModel.GiftInfoListRequest()
                {
                    CategoryID = request.paramter,
                    MallID = request.Mallid
                });
                if (gifts.Code == 1 && gifts.Data != null)
                {
                    result = gifts.Data.Select(x => new XHGHomeGiftConfigResponse()
                    {
                        AppId = null,
                        extraData = null,
                        Img = string.IsNullOrEmpty(x.Thumbnail) ? x.Photo : x.Thumbnail,
                        Path = null,
                        Points = x.Bonus,
                        Title = x.Name,
                        Type = 1,
                        Url = $"https://m.mallcoo.cn/a/gift/{request.Mallid}/detail?gid=" + x.ID,
                        weight = 0,
                        IsRedictUrl = true
                    }).ToList();
                }
            }
            return result;

        }
        #region  直播间



        public async Task<PageResponseModel<List<XHGLiveConfigModel>>> GetLiveRooms(BaseMallIdRequest request)
        {
            var list = new PageResponseModel<List<XHGLiveConfigModel>>();
            var result = await _XHGLiveConfigRepo.GetListAsync(x => x.MallID == request.Mallid && x.IsDel == false);
            var count = await _XHGLiveConfigRepo.CountAsync(x => x.MallID == request.Mallid && x.IsDel == false);
            if (result != null && result.Count > 0)
            {
                list.Data = result.Select(x => new XHGLiveConfigModel
                {
                    Title = x.Title,
                    SubTitle = x.SubTitle,
                    Description = x.Description,
                    Rank = x.Rank,
                    Logo = x.Logo,
                    RoomId = x.Room.RoomId,
                }).ToList();
                var liteapp = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPageLiveinfoList(new Mallcoo.LiteApp.Service.ContractModel.DTO.PageLiveInfoListRequest
                {
                    MallId = request.Mallid,
                    PageSize = 100
                });
                List<PageLiveInfoListModelEntity> liveList = null;
                if (liteapp.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
                {
                    if (liteapp.Data != null && liteapp.Data.Data != null && liteapp.Data.Data.Count > 0)
                    {
                        liveList = liteapp.Data.Data;
                    }
                }
                if (list.Data != null && liveList != null)
                {
                    foreach (var item in list.Data)
                    {
                        foreach (var live in liveList)
                        {
                            if (item.RoomId == live.RoomId)
                                item.LiveStatus = live.LiveSatus;
                        }
                    }
                }
                list.Count = count;
            }
            return list;
        }
        public async Task<XHGLiveConfigModel> GetLiveRoom(XHGLiveRoomRequest request)
        {
            var model = new XHGLiveConfigModel();
            var liteapp = Mallcoo.LiteApp.API.Client.LiteAppServiceClient.GetInstance.GetPageLiveinfoList(new Mallcoo.LiteApp.Service.ContractModel.DTO.PageLiveInfoListRequest
            {
                MallId = request.Mallid,
                PageSize = 100
            });
            if (liteapp.Code == Mallcoo.LiteApp.Code.ApiReponseCode.Success)
            {
                if (liteapp.Data != null && liteapp.Data.Data != null && liteapp.Data.Data.Count > 0)
                {
                    var liveList = liteapp.Data.Data;
                    var live = liveList.Where(d => d.RoomId == request.RoomId).FirstOrDefault();
                    if (live != null)
                    {
                        model.RoomId = live.RoomId;
                        model.LiveStatus = live.LiveSatus;
                    }
                    //var totalCount = (int)liteapp.Data.TotalCount;
                }
            }
            return model;
        }

        #endregion
    }
}
