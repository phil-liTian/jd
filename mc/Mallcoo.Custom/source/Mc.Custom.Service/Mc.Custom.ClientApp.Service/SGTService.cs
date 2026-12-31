using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service.ContractModel.SGT;
using Mc.Mall.Code;
using Mc.Mall.Service.ContractModel;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class SGTService
    {
        #region 商场楼层信息
        /// <summary>
        /// 获取商场楼层信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallFloorResponse> GetFloor(SGTMallRequest request)
        {
            var result = new MallFloorResponse();
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallInfo(new Mall.Service.ContractModel.GetMallInfoRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                result.Code = 0;
                result.Message = "商场不存在";
            }
            result.Data = Mc.Util.ModelConverter.ConvertObject<List<Mall.Service.ContractModel.Floor>, List<MallFloorInfoModel>>(mallRes.Data.FloorList);
            return result;
        }
        #endregion

        #region 商场商户业态和美食业态
        /// <summary>
        /// 获取商场业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCateListResponse> GetMallCategoryList(SGTMallRequest request)
        {
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryList(new Mall.Service.ContractModel.GetMallCateListRequest
            {
                MallID = request.MallID
            });
            if (mallRes.Code != 1)
            {
                mallRes.Code = 0;
                mallRes.Message = "业态配置不存在";
            }
            return mallRes;
        }


        /// <summary>
        /// 获取美食业态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallCateListResponse> GetMallCateCategoryList(SGTMallRequest request)
        {
            var mallRes = Mc.Mall.Client.APIClient.GetInstance.GetMallCategoryList(new Mall.Service.ContractModel.GetMallCateListRequest
            {
                MallID = request.MallID
            });

            if (mallRes.Code != 1)
            {
                mallRes.Code = 0;
                mallRes.Message = "业态配置不存在";
            }
            return mallRes;
        }

        #endregion

        #region 商户列表
        /// <summary>
        /// 获取全部商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallShopListResponse> GetMallShopList(MallShopListRequest request)
        {
            var shoplistinfo = new MallShopListInfoModel();

            // 缓存处理
            string redisKey = $"SGTMallShopList:{request.MallID}";
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

            if (redisModel != null)
            {
                var cacheShopResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MallShops>(redisModel);

                shoplistinfo = await SearchShopList(cacheShopResObj.d.ShopList, request);

                return new MallShopListResponse { Code = 1, Data = shoplistinfo };
            }
            var shopResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMallShops", new List<string> { request.MallID.ToString() })).ConfigureAwait(false);
            //var mallResddd = Mc.Mall.Client.APIClient.GetInstance.GetShopList(new Mall.Service.ContractModel.GetShopListRequest
            //{
            //    MallID = request.MallID,
            //    Count = 10000,
            //});
            if (shopResult.m != (int)CodeEnum.Success)
            {
                return new MallShopListResponse { Code = (int)CodeEnum.Error, Message = shopResult._e };
            }

            var shopResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MallShops>(shopResult.d.Response);
            if (shopResObj.d != null && shopResObj.d.ShopList != null && shopResObj.d.ShopList.Count > 0)
            {
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<string>(redisKey, shopResult.d.Response, TimeSpan.FromMinutes(30));
            }

            shoplistinfo = await SearchShopList(shopResObj.d.ShopList, request);

            return new MallShopListResponse { Code = 1, Data = shoplistinfo };
        }
        #endregion

        #region 美食列表 及 排号信息
        /// <summary>
        /// 获取全部美食商户列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallShopListResponse> GetMallCateShopList(MallShopListRequest request)
        {
            var shoplistinfo = new MallShopListInfoModel();

            // 缓存处理
            string redisKey = $"SGTMallCateShopList:{request.MallID}";
            var redisModel = await RedisServiceClient.CacheInstance.GetAsync<string>(redisKey);

            if (redisModel != null)
            {
                var cacheShopResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MallShops>(redisModel);

                shoplistinfo = await SearchShopList(cacheShopResObj.d.FoodList, request);

                shoplistinfo = await GetMallCateLineInfo(shoplistinfo, request);

                return new MallShopListResponse { Code = 1, Data = shoplistinfo };
            }
            var shopResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMallCates", new List<string> { request.MallID.ToString() })).ConfigureAwait(false);

            if (shopResult.m != (int)CodeEnum.Success)
            {
                return new MallShopListResponse { Code = (int)CodeEnum.Error, Message = shopResult._e };
            }

            var shopResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MallShops>(shopResult.d.Response);
            if (shopResObj.d != null && shopResObj.d.FoodList != null && shopResObj.d.FoodList.Count > 0)
            {
                // 添加缓存
                RedisServiceClient.CacheInstance.Set<string>(redisKey, shopResult.d.Response, TimeSpan.FromMinutes(10));
            }

            shoplistinfo = await SearchShopList(shopResObj.d.FoodList, request);
            //shoplistinfo = await GetMallCateLineInfo(shoplistinfo, request);//去掉排号

            return new MallShopListResponse { Code = 1, Data = shoplistinfo };
        }


        /// <summary>
        /// 获取全部美食商户 排号信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallShopListInfoModel> GetMallCateLineInfo(MallShopListInfoModel model, MallShopListRequest request)
        {
            var shopid = new List<long>();

            foreach (MallShoplist item in model.ShopList)
            {
                shopid.Add(item.ID);
            }

            var shopResult = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(1, "GetMallCatesLine", new List<string> { request.MallID.ToString(), shopid.ToJson() })).ConfigureAwait(false);
            //.ToJson()
            if (shopResult.m != (int)CodeEnum.Success)
            {
                return model;
            }
            var shopResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<MallCatesLine>(shopResult.d.Response);
            if (shopResObj.d != null && shopResObj.d.ShopQueueStatusList != null && shopResObj.d.ShopQueueStatusList.Count > 0)
            {
                foreach (MallShoplist item in model.ShopList)
                {
                    foreach (ShopQueueStatusList status in shopResObj.d.ShopQueueStatusList)
                    {
                        if (item.ID == status.ShopID)
                        {
                            item.ShopQueueStatus = status.ShopQueueStatus;
                            break;
                        }
                    }
                }
            }
            return model;
        }


        #endregion

        #region 商户搜索
        /// <summary>
        /// 搜索商户
        /// </summary>
        /// <param name="array"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallShopListInfoModel> SearchShopList(List<MallShoplist> array, MallShopListRequest request)
        {
            var shoplistinfo = new MallShopListInfoModel();
            List<MallShoplist> cacheShopList = array;

            var index = 0;
            var size = request.pageSize;
            if (request.pageIndex > 1)
            {
                index = (request.pageIndex - 1) * request.pageSize + 0;
                size = request.pageIndex * request.pageSize;
            }

            if (!string.IsNullOrEmpty(request.FloorID))
            {
                cacheShopList = cacheShopList.FindAll(t => t.FloorID == request.FloorID);
            }
            if (request.CategoryID != 0)
            {
                cacheShopList = cacheShopList.FindAll(t => t.CommercialTypeID == request.CategoryID);
            }
            if (request.SubCategoryID != 0)
            {
                cacheShopList = cacheShopList.FindAll(t => t.SubCommercialTypeID == request.SubCategoryID);
            }
            if (!string.IsNullOrEmpty(request.Key))
            {
                cacheShopList = cacheShopList.FindAll(t => (string.IsNullOrEmpty(t.PinYin) ? "" : t.PinYin.Substring(0, 1)).Contains(request.Key));
            }

            //查找字符串中包含saurus的字符,利用了匿名方法(第一种方式）
            //List<MallShoplist> listFind = array.FindAll(delegate (MallShoplist s) {
            //    return s.FloorName.Contains("3");
            //});

            var cachecount = cacheShopList.Count / request.pageSize;
            if (cacheShopList.Count % request.pageSize > 0)
            {
                cachecount += 1;
            }
            shoplistinfo.PageCount = cachecount;
            shoplistinfo.ShopList = cacheShopList.Take(size).Skip(index).ToList(); ;

            return shoplistinfo;
        }


        #endregion

        #region 商场所有的会员权益
        /// <summary>
        /// 获取商场所有的会员权益
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<MallMemberPrivilegeResponse> GetMallMemberPrivilege(SGTMallRequest request)
        {
            var result = new List<MallMemberCardInfo>();

            var cardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberCardConfigAsync(new ClientUser.Service.ContractModel.MemberCardConfigRequest
            {
                MallID = request.MallID,
            });
            if (cardRes.Code != 1 || cardRes.Data == null)
            {
                return new MallMemberPrivilegeResponse { Code = cardRes.Code, Message = cardRes.Message };
            };
            foreach (var item in cardRes.Data)
            {
                var cardInfo = new MallMemberCardInfo
                {
                    MemberCardConfigID = item.ID,
                    Title = item.Title,
                    Photo = item.Photo,
                    CardLevel = (int)item.CardLevel,
                    Code = item.Code,
                    MemberPrivilegeItemList = new List<MemberprivilegeItemModel>()
                };
                result.Add(cardInfo);
            }


            var mallRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMemberPrivilegeAsync(new ClientUser.Service.ContractModel.GetMemberPrivilegeRequest
            {
                MallID = request.MallID,
            });
            if (mallRes.Code != 1 || mallRes.Data == null)
            {
                return new MallMemberPrivilegeResponse { Code = mallRes.Code, Message = mallRes.Message };
            };
            foreach (var item in mallRes.Data.MemberPrivilegeItemList)
            {
                foreach(var carditem in item.CardTypePrivilegeList)
                {
                    var rCard = result.Find(t => t.MemberCardConfigID == carditem.MemberCardConfigID);
                    if (rCard != null)
                    {
                        var privilege = new MemberprivilegeItemModel
                        {
                            MainTitle = item.MainTitle,
                            SubTitle = item.SubTitle,
                            Detail = item.Detail
                        };
                        rCard.MemberPrivilegeItemList.Add(privilege);
                    }
                }

            }



            return new MallMemberPrivilegeResponse { Code = 1, Data = result };
        }
        #endregion


    }
}
