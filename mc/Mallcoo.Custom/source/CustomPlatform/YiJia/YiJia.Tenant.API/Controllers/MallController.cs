using Mc.Custom.BIAPIClient.ContractModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;
using YiJia.Tenant.ContractModel;
using YiJia.Tenant.ContractModel.BI;
using YiJia.Tenant.ContractModel.MP;
using YiJia.Tenant.Entity;
using YiJia.Tenant.Service;

namespace YiJia.Tenant.API.Controllers
{
    public class MallController : BaseAPIController
    {
        static readonly long[] AllMallIds = new long[] { 10229, 10435, 10553 };
        /// <summary>
        /// MP商场列表
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public Mc.Mall.Service.ContractModel.GetMallListResponse AllMallList()
        {
            if (BaseServive.IsDebug == true || CMSUser.IdentityType == Mc.MPUserIdentity.Enum.CMSUserType.InnerUser)
            {
                return new Mc.Mall.Service.ContractModel.GetMallListResponse
                {
                    Data = new List<Mc.Mall.Service.ContractModel.MallInfoModel> {
                    new Mc.Mall.Service.ContractModel.MallInfoModel{
                        MallID =  10229,
                        MallName = "无锡荟聚中心"
                    },
                    new Mc.Mall.Service.ContractModel.MallInfoModel{
                        MallID =  10435,
                        MallName = "北京荟聚中心"
                    },
                    new Mc.Mall.Service.ContractModel.MallInfoModel{
                        MallID =  10553,
                        MallName = "武汉荟聚中心"
                    }
                }
                };
            }
            var requestMallIds = CMSUser.MallIDList.Intersect(AllMallIds).ToList();
            if (requestMallIds.Count == 0)
            {
                return new Mc.Mall.Service.ContractModel.GetMallListResponse() { Code = 0 };
            }
            else
            {
                return Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mc.Mall.Service.ContractModel.GetMallListRequest
                {
                    MallIDList = requestMallIds
                });
            }
        }


        [HttpPost]
        public UserInfoResponse UserInfo()
        {
            return new UserInfoResponse()
            {
                Data = new UserInfoModel()
                {
                    UserName = CMSUser.NickName
                }
            };
        }

        /// <summary>
        /// 商场商户基础信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<MallShopListResponse> MallShopList(MallInfoRequest request)
        {
            string redisKey = request.MallID + "_" + "MallShopList";
            var mallShops = new List<MallShopItemModel>();
            mallShops = await RedisServiceClient.CacheInstance.GetAsync<List<MallShopItemModel>>(redisKey);
            if (mallShops == null)
            {
                var bi_request = await BaseServive.GetBIRequest("MallShopList");
                bi_request.StartDate = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
                bi_request.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
                bi_request.HasBIWebData = false;
                bi_request.ConditionGroup = new BIConditionGroupModel
                {
                    Conditions = new List<BIConditionModel>
                    {
                         new BIConditionModel{
                               Code ="_mall_id" ,
                               Operator="equals" ,
                               Values = new List<string> { request.MallID.ToString() }
                        }
                    }
                };
                mallShops = await BaseServive.BIInvoke<MallShopItemModel, BIRequest>(bi_request);
                if (mallShops != null && mallShops.Count > 0)
                {
                    RedisServiceClient.CacheInstance.Set<List<MallShopItemModel>>(redisKey, mallShops, TimeSpan.FromDays(1));
                }
            }

            var floors = new List<KeyValuePair<string, string>>();
            var shops = new List<ShopItemModel>();
            var commercials = new List<string>();

            if (mallShops != null && mallShops.Count > 0)
            {
                foreach (var shop in mallShops)
                {
                    //if (shops.Count <= 15)
                    //{
                    shops.Add(new ShopItemModel
                    {
                        ID = shop._shop_id_dim,
                        Name = shop._shop_name_dim
                    });
                    //}
                    // 楼层
                    if (!floors.Exists(o => o.Value == shop._floor_name_dim))
                    {
                        floors.Add(new KeyValuePair<string, string>(shop._floor_id_dim, shop._floor_name_dim));
                    }
                    // 业态
                    if (!commercials.Contains(shop._commercial_type_to_b_dim))
                    {
                        commercials.Add(shop._commercial_type_to_b_dim);
                    }
                }
            }
            return new MallShopListResponse
            {
                Data = new MallShopFloorItemModel
                {
                    Commercials = commercials,
                    Floors = floors.OrderByDescending(o => o.Key).ToList(),
                    Shops = shops
                }
            };
        }

        /// <summary>
        /// 搜索商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<ShopItemModel>>> SearchShopList(ShopListRequest request)
        {
            var bi_request = await BaseServive.GetBIRequest("MallShopList");
            bi_request.StartDate = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
            bi_request.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
            string redisKey = $"YiJia_Tenant_{request.MallID}_MallShopList";


            bi_request.ConditionGroup = new BIConditionGroupModel { Conditions = new List<BIConditionModel> { } };

            List<BIConditionModel> bIConditionModels = new List<BIConditionModel>()
            {
                new BIConditionModel()
                {
                    Code = "_mall_id",
                    Operator = "equals",
                    Values = new List<string> { request.MallID.ToString() }
                },
               //new BIConditionModel(){
               //     Code = "_floor_name",
               //     Operator= "equals",
               //     Values = new List<string> { request.FloorName }
               // },
               //new BIConditionModel(){
               //     Code = "_shop_name",
               //     Operator = "contains",
               //     Values = new List<string> { request.Keyword }
               // },
               // new BIConditionModel()
               // {
               // Code = "_commercial_type_to_b",
               //     Operator = "equals",
               //     Values = new List<string> { request.FirstCategory }
               // },
               // new BIConditionModel(){
               //     Code = "_sub_commercial_type_to_b",
               //     Operator = "equals",
               //     Values = new List<string> { request.SecondCategory }
               // },
               // new BIConditionModel(){

               //     Code = "_third_commercial_type_to_b",
               //     Operator = "in",
               //     Values = request.ThirdCategory
               // },
                new BIConditionModel()
                {
                    Code = "_status",
                    Operator = "equals",
                    Values = new List<string> { "正常" },
                }
            };

            if (request.MallID > 0)
            {
                bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_mall_id").FirstOrDefault());
            }

            //if (!string.IsNullOrEmpty(request.FloorName))
            //{
            //    bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_floor_name").FirstOrDefault());
            //}
            //if (!string.IsNullOrEmpty(request.Keyword))
            //{
            //    bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_shop_name").FirstOrDefault());
            //}
            //if (!string.IsNullOrEmpty(request.FirstCategory))
            //{
            //    bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_commercial_type_to_b").FirstOrDefault());

            //}
            //if (!string.IsNullOrEmpty(request.SecondCategory))
            //{
            //    bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_sub_commercial_type_to_b").FirstOrDefault());

            //}
            //if (request.ThirdCategory != null && request.ThirdCategory.Count > 0)
            //{

            //    bi_request.ConditionGroup.Conditions.Add(bIConditionModels.Where(x => x.Code == "_third_commercial_type_to_b").FirstOrDefault());
            //}


            IEnumerable<MallShopItemModel> mallShops = new List<MallShopItemModel>();
            mallShops = await RedisServiceClient.CacheInstance.GetAsync<List<MallShopItemModel>>(redisKey);
            if (mallShops == null || mallShops.ToList().Count == 0)
            {
                mallShops = await BaseServive.BIInvoke<MallShopItemModel, BIRequest>(bi_request);
                RedisServiceClient.CacheInstance.Set<List<MallShopItemModel>>(redisKey, mallShops.ToList(), new DateTimeOffset(DateTime.Now.Date.AddDays(1)));
            }

            if (request.MallID > 0)
            {
                mallShops = mallShops.Where(x => x._mall_id_dim == request.MallID);
            }

            if (!string.IsNullOrEmpty(request.FloorName))
            {
                mallShops = mallShops.Where(x => x._floor_name_dim == request.FloorName);
            }
            if (!string.IsNullOrEmpty(request.Keyword))
            {
                mallShops = mallShops.Where(x => x._shop_name_dim.IndexOf(request.Keyword, StringComparison.OrdinalIgnoreCase) >= 0);

            }
            if (!string.IsNullOrEmpty(request.FirstCategory))
            {
                mallShops = mallShops.Where(x => x._commercial_type_to_b_dim == request.FirstCategory);


            }
            if (!string.IsNullOrEmpty(request.SecondCategory))
            {
                mallShops = mallShops.Where(x => x._sub_commercial_type_to_b_dim == request.SecondCategory);


            }
            if (request.ThirdCategory != null && request.ThirdCategory.Count > 0)
            {
                mallShops = mallShops.Where(x => request.ThirdCategory.Contains(x._third_commercial_type_to_b_dim));

            }

            var shops = new List<ShopItemModel>();
            if (mallShops != null && mallShops.ToList().Count > 0)
            {
                foreach (var shop in mallShops)
                {
                    if (request.MallID == 0 && !shops.Any(e => e.Name == shop._shop_name_dim))
                    {
                        shops.Add(new ShopItemModel
                        {
                            ID = shop._shop_id_dim,
                            Name = shop._shop_name_dim,
                            Code = shop._shop_code_dim
                        });
                    }
                    else if (request.MallID > 0)
                    {
                        shops.Add(new ShopItemModel
                        {
                            ID = shop._shop_id_dim,
                            Name = shop._shop_name_dim,
                            Code = shop._shop_code_dim
                        });
                    }

                    if (request.Num != 0 && shops.Count > request.Num)
                    {
                        break;
                    }
                }
            }
            return new ResponseModel<List<ShopItemModel>>
            {
                Data = shops
            };
        }

        /// <summary>
        /// 搜索商户业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<List<string>>> CategoryList(CategoryListRequest request)
        {
            string redisKey = request.MallID + "_" + "MallShopList";
            var mallShops = new List<MallShopItemModel>();
            mallShops = await RedisServiceClient.CacheInstance.GetAsync<List<MallShopItemModel>>(redisKey);
            if (mallShops == null)
            {
                var bi_request = await BaseServive.GetBIRequest("MallShopList");
                bi_request.StartDate = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
                bi_request.EndDate = DateTime.Now.ToString("yyyy-MM-dd");
                bi_request.HasBIWebData = false;
                bi_request.ConditionGroup = new BIConditionGroupModel
                {
                    Conditions = new List<BIConditionModel>
                    {
                         new BIConditionModel{
                               Code ="_mall_id" ,
                               Operator="equals" ,
                               Values = new List<string> { request.MallID.ToString() }
                        }
                    }
                };
                mallShops = await BaseServive.BIInvoke<MallShopItemModel, BIRequest>(bi_request);
                if (mallShops != null && mallShops.Count > 0)
                {
                    RedisServiceClient.CacheInstance.Set<List<MallShopItemModel>>(redisKey, mallShops, TimeSpan.FromDays(1));
                }
            }
            var commercials = new List<string>();

            if (mallShops != null && mallShops.Count > 0)
            {
                foreach (var shop in mallShops)
                {
                    // 业态
                    if (request.Type == 1 && shop._commercial_type_to_b_dim == request.Name && !commercials.Contains(shop._sub_commercial_type_to_b_dim))
                    {
                        commercials.Add(shop._sub_commercial_type_to_b_dim);
                    }
                    if (request.Type == 2 && shop._sub_commercial_type_to_b_dim == request.Name && !commercials.Contains(shop._third_commercial_type_to_b_dim))
                    {
                        commercials.Add(shop._third_commercial_type_to_b_dim);
                    }
                }
            }
            return new ResponseModel<List<string>>
            {
                Data = commercials
            };
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetFloorPlanSVG(MapSVGRequest request)
        {
            string url = $"https://m.mallcoo.cn/a/map/{request.MallID}/Shop/GetSVG";
            var resObject = new { res = "", st = 0 };
            var resStr = await PostAsync(url, $"{{\"floorID\":\"{request.FloorID}\",\"blockID\":\"{request.BlockID}\"}}");
            //var res = JsonConvert.DeserializeAnonymousType(resStr, resObject);
            //return new ResponseModel<string>()
            //{
            //    Data = res.res
            //};

            return new ResponseModel<string>()
            {
                Data = resStr
            };
        }

        [HttpPost]
        public async Task<ResponseModel<string>> GetFloorPlanMapInfo(MapSVGRequest request)
        {
            string url = $"https://m.mallcoo.cn/a/map/{request.MallID}/Shop/GetMapInfo";
            var resObject = new { res = "", st = 0 };
            var resStr = await PostAsync(url, $"{{\"floorID\":\"{request.FloorID}\",\"blockID\":\"{request.BlockID}\"}}");
            //var res = JsonConvert.DeserializeAnonymousType(resStr, resObject);
            //return new ResponseModel<string>()
            //{
            //    Data = res.res
            //};

            return new ResponseModel<string>()
            {
                Data = resStr
            };
        }
    }
}
