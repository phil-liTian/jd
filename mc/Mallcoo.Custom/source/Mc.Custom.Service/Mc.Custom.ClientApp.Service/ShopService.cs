using Mc.Custom.ClientApp.Repository.WeiXin;
using Mc.Custom.ClientApp.Service.ContractModel.WeiXin;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel.Shop;
using Newtonsoft.Json;
using Mc.MallCardHelper;
using Mc.Mall.Code;
using Mc.Custom.ClientApp.Repository.OpenPlatform_Ext;
using Mc.Custom.ClientApp.Repository.OpenPlatform;

namespace Mc.Custom.ClientApp.Service
{
    public class ShopService
    {
        private static ThirdPartyShopCodeRepo thirdPartyShopCodeRepo => RepositoryContainer.Resolve<ThirdPartyShopCodeRepo>();
        private static AppKeyRepo appKeyRepo => RepositoryContainer.Resolve<AppKeyRepo>();
        public static async Task<GetShopListSearchResponse> GetShopList(GetShopListRequest request)
        {
            var result = new GetShopListSearchResponse();
            //var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopListAsync(new Mall.Service.ContractModel.GetShopListRequest()
            //{
            //    MallID = request.MallID,
            //    Keyword = request.Keyword,
            //    Count = request.Count,
            //});

            var shopResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMallShopList", new List<string> {
                request.MallID.ToString(),
                request.Keyword,
                null,
                null,
                "0",
                "1",
                "1",
                request.Count.ToString()
            })).ConfigureAwait(false);
            //var mallResddd = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mall.Service.ContractModel.GetShopListRequest
            //{
            //    MallID = request.MallID,
            //    Count = 10000,
            //});
            if (shopResult.m != (int)CodeEnum.Success)
            {
                result.Code = shopResult.m;
                result.Message = shopResult._e;
                return result;
            }
            var response = JsonConvert.DeserializeObject<GetShopListSearchResponse>(shopResult.d.Response);
            if (response.Code != (int)CodeEnum.Success)
            {
                result.Code = response.Code;
                result.Message = response.Message;
                return result;
            }
            result = response;
            //result.list = response.Data.Select(o => new GetShopListItemModel()
            //{
            //    id = o.ShopID.ToString(),
            //    title = o.ShopName,
            //    summary = $"{ o.CommercialTypeName},{o.SubCommercialTypeName}",
            //    label = $"{o.FloorName} {o.DoorNo}",
            //    thumbnail = o.Photo,
            //    tag = "导航",
            //    anchor = $"https://m.mallcoo.cn/a/map/{o.MallID}/shop/P2#p=p1&mode=shop&fid={o.FloorID}&searchType=3&searchVal={o.ShopID}",
            //    //testId = JsonConvert.SerializeObject(o)
            //});
            return result;
        }

        public static async Task<long> GetShopID(long mallId, long shopId, string shopCode, string devShopID, string publicKey = "")
        {
            if (shopId > 0)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallId, ShopID = shopId });
                if (shopRes.Code == (int)Mc.Mall.Code.CodeEnum.Success && shopRes.Data != null && shopRes.Data.Status == Mall.Service.ContractModel.ShopStatus.Normal)
                    return shopRes.Data.ShopID;
            }
            if (!string.IsNullOrEmpty(shopCode))
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallId, ShopCode = shopCode });
                if (shopRes.Code == (int)Mc.Mall.Code.CodeEnum.Success && shopRes.Data != null && shopRes.Data.Status == Mall.Service.ContractModel.ShopStatus.Normal)
                    return shopRes.Data.ShopID;
            }
            if (!string.IsNullOrEmpty(devShopID))
            {
                if (string.IsNullOrEmpty(publicKey))
                {
                    return await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(mallId, devShopID);
                }
                else
                {
                    var devId = await appKeyRepo.GetDevIDAsync(publicKey);
                    return await thirdPartyShopCodeRepo.GetShopIDByThirdPartyCode(mallId, devShopID, devId);
                }
            }
            return 0;
        }
        /// <summary>
        /// 获取活动的活动，优惠，团购
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<GetActListResponse> GetActList(GetActListRequest request)
        {
            var SGModelList = new List<SGModel>();
            var SAModelList = new List<SAModel>();
            var SPModelList = new List<SPModel>();

            try
            {
                var res = await Mc.Tuan.Service.Client.APIClient.GetInstance.GetShopTuanListAsync(new Tuan.API.ContractModel.GetShopTuanListRequest()
                {
                    MallID = request.MallID,
                    ShopID = request.ShopID
                });

                if (res.Code == 1 && res.Data.Tuans != null && res.Data.Tuans.Any())
                {
                    SGModelList = res.Data.Tuans.Select(o => new SGModel()
                    {
                        GrouponID = o.ID,
                        Name = o.Name,
                        Photo = o.BigImage,
                        MarketPrice = o.MarketPrice,
                        Price = o.Price,
                        StartTime = o.BeginTime,
                        EndTime = o.EndTime,
                        Stock = o.Stock
                    }).ToList();
                }

                var actRes = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetActListAsync(new Promotion.Service.ContractModel.GetActListRequest()
                {
                    ID = request.ShopID,
                    MallID = request.MallID
                });

                if (actRes != null && actRes.Code == 1)
                {
                    if (actRes.Data != null && actRes.Data.SAModelList != null && actRes.Data.SAModelList.Any())
                    {
                        SAModelList = actRes.Data.SAModelList.Select(t => new SAModel()
                        {
                            ActivityID = t.ID,
                            Name = t.Name,
                            Photo = t.Photo,
                            StartTime = t.StartTime,
                            EndTime = t.EndTime
                        }).ToList();
                    }

                    if (actRes.Data != null && actRes.Data.SPModelList != null && actRes.Data.SPModelList.Any())
                    {
                        SPModelList = actRes.Data.SPModelList.Select(t => new SPModel()
                        {
                            PromotionID = t.ID,
                            Name = t.Name,
                            Photo = t.Photo,
                            StartTime = t.StartTime,
                            EndTime = t.EndTime
                        }).ToList();
                    }
                }
            }
            catch (Exception e)
            {
                return new GetActListResponse()
                {
                    Code = 0,
                    Message = e.Message
                };
            }
            return new GetActListResponse()
            {
                Code = 1,
                Data = new ActListModel()
                {

                    SGModelList = SGModelList,
                    SAModelList = SAModelList,
                    SPModelList = SPModelList
                }
            };
        }
    }
}
