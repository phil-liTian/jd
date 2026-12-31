using Mc.CardVoucher.ContractModel;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using Mc.Mall.Repository;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Coupon.API.ClientCode;
using MongoDB.Driver;
using Mc.Mall.Code;
using Mc.Util;

namespace Mc.Mall.Service
{
    public class ShopInfoService
    {
        #region 仓储
        private static ShopRepo shopRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopRepo>(); }
        }
        private static ShopConfigRepo shopConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopConfigRepo>(); }
        }
        private static MallRepo mallRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallRepo>(); }
        }
        private static MallCategoryRepo mallCategoryRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallCategoryRepo>(); }
        }
        private static PromotionRepo promotionRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<PromotionRepo>(); }
        }
        private static MallConfigRepo mallConfigRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<MallConfigRepo>(); }
        }
        #endregion


        /// <summary>
        /// 获取商户信息列表
        /// </summary>
        /// <returns>返回shopID,shopName列表；注意：由于获取列表用不到业态颜色值，因此没有返回</returns>
        public static async Task<GetShopListResponse> GetShopList(GetShopListRequest request)
        {
            var res = new GetShopListResponse();

            try
            {
                var shopList = await shopRepo.GetShopList(request.MallID, request.FloorID, request.Keyword, request.Count, shopType: request.ShopType, blockID: request.BlockID);
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                var shopModelList = new List<ShopInfoModel>();
                if (shopList != null && shopList.Count > 0)
                {
                    foreach (var t in shopList)
                    {
                        var isBonusShop = true;
                        if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(t.ID))
                        {
                            isBonusShop = false;
                        }
                        var shopModel = new ShopInfoModel()
                        {
                            MallID = t.MallID,
                            ShopID = t.ID,
                            ShopCode = t.ShopCode,
                            ShopName = t.Name,
                            ShopType = (int)t.ShopType,
                            Logo = t.Logo,
                            Photo = t.Photo,
                            TagList = t.TagList,
                            CommercialTypeID = t.CommercialTypeID,
                            CommercialTypeName = t.CommercialTypeName,
                            SubCommercialTypeID = t.SubCommercialTypeID,
                            SubCommercialTypeName = t.SubCommercialTypeName,
                            BlockID = t.BlockID,
                            BlockName = t.BlockName,
                            FloorID = t.ShopFloorList != null && t.ShopFloorList.Count > 0 ? t.ShopFloorList[0].FloorID : 0,
                            FloorName = t.ShopFloorList != null && t.ShopFloorList.Count > 0 ? t.ShopFloorList[0].FloorName : "",
                            ShopFloorList = t.ShopFloorList != null ? ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.ShopFloor>, List<Mc.Mall.Service.ContractModel.ShopFloor>>(t.ShopFloorList) : null,
                            HasPromotion = t.HasPromotion,
                            HasActivity = t.HasActivity,
                            HasGroupon = t.HasGroupon,
                            PromotionInfo = t.PromotionInfo,
                            MainID = t.MainID
                        };
                        shopModel.IsBonusShop = isBonusShop;
                        ShopStatus s = ShopStatus.Deleted;
                        if (System.Enum.TryParse(((int)t.Status).ToString(), out s))
                        {
                            shopModel.Status = s;
                        }
                        ShopOperatingStatus ops = ShopOperatingStatus.Close;
                        if (System.Enum.TryParse(((int)t.OpStatus).ToString(), out ops))
                        {
                            shopModel.OpStatus = ops;
                        }

                        shopModelList.Add(shopModel);
                    }

                    #region 获取商户优惠信息
                    if (request.IsGetPromtion)
                    {
                        List<long> shopIDList = shopList.Where(t => t.HasPromotion).Select(t => t.ID).ToList();
                        var reqCard = new CouponCardVoucherRuleSearchParam()
                        {
                            MallID = request.MallID,
                            JoinShopIDList = shopIDList
                        };
                        //取得商户与券关系
                        var resCard = await Mc.CardVoucher.Service.Client.APIClient.GetInstance.GetCVRByMallIDAndShopIDList(reqCard);
                        if (resCard.Code != CardVoucher.Enum.Code.Success)
                        {
                            res.Code = 0;
                            res.Message = "获取券信息失败，" + resCard.Code + resCard.Message;
                            return res;
                        }
                        var cardList = resCard.Data;
                        if (cardList != null && cardList.Count > 0)
                        {

                            //取得优惠与券关系
                            var promotionList = await promotionRepo.GetPromotionList(request.MallID, cardList.Select(t => t.ID).ToList());
                            if (promotionList != null && promotionList.Count > 0)
                            {

                                //关联得到商户的优惠信息
                                foreach (var shopID in shopIDList)
                                {
                                    var aCardList = cardList.Where(t => t.JoinShopList.Exists(s => s.ID == shopID)).Select(t => t.ID).ToList();
                                    if (aCardList == null)
                                    {
                                        continue;
                                    }
                                    //一个商户可能会有多个券，一个券可能会在多个优惠里投放，但是我只要一个
                                    var promotion = promotionList.Where(t => t.RewardPlanList.Exists(s => aCardList.Contains(s.CardVoucherID))).OrderByDescending(o => o.UpdateTime).FirstOrDefault();
                                    //foreach (var card in aCardList)
                                    //{
                                    //    var promotion = promotionList.FirstOrDefault(t=>t.RewardPlanList.Exists(s=>s.CardVoucherID==card.ID));
                                    //}
                                    if (promotion != null)
                                    {
                                        var shopModel = shopModelList.FirstOrDefault(t => t.ShopID == shopID);
                                        if (shopModel != null)
                                        {
                                            shopModel.HasPromotion = true;
                                            shopModel.PromotionName = promotion.Name;
                                        }

                                    }
                                }
                            }
                        }
                    }
                    #endregion
                }
                if (request.HasPromotion.HasValue == false)
                {
                    res.Data = shopModelList;
                }
                else if (request.HasPromotion.HasValue)
                {
                    res.Data = shopModelList.Where(t => t.HasPromotion == request.HasPromotion.Value).ToList();
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        public static async Task<GetShopInfoResponse> GetShopInfo(GetShopInfoRequest request)
        {
            var res = new GetShopInfoResponse();
            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }
                Entity.Shop shop = null;
                if (request.ShopID > 0)
                {
                    if (request.IsIgoredStatus)
                    {
                        shop = await shopRepo.GetAsync(t => t.ID == request.ShopID && t.MallID == request.MallID);
                    }
                    else
                    {
                        shop = await shopRepo.GetAsync(t => t.ID == request.ShopID && t.MallID == request.MallID && t.Status == Status.Normal);
                    }
                }
                else if (!string.IsNullOrEmpty(request.ShopCode))
                {
                    if (request.IsIgoredStatus)
                    {
                        shop = await shopRepo.GetAsync(t => t.ShopCode.Equals(request.ShopCode) && t.MallID == request.MallID);
                    }
                    else
                    {
                        shop = await shopRepo.GetAsync(t => t.ShopCode.Equals(request.ShopCode) && t.MallID == request.MallID && t.Status == Status.Normal);
                    }

                }
                else if (!string.IsNullOrEmpty(request.MainID))
                {
                    if (request.IsIgoredStatus)
                    {
                        shop = await shopRepo.GetAsync(t => t.MainID.Equals(request.MainID) && t.MallID == request.MallID);
                    }
                    else
                    {
                        shop = await shopRepo.GetAsync(t => t.MainID.Equals(request.MainID) && t.MallID == request.MallID && t.Status == Status.Normal);
                    }
                }
                if (shop == null)
                {
                    res.Code = 0;
                    res.Message = "找不到商户信息";
                    return res;

                }
                var mall = await mallRepo.GetAsync(t => t.ID == shop.MallID);
                if (mall == null)
                {
                    res.Code = 0;
                    res.Message = "找不到商场信息";
                    return res;
                }

                var category = await mallCategoryRepo.Get(shop.MallID, shop.CommercialTypeID);
                var isBonusShop = true;
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(shop.ID))
                {
                    isBonusShop = false;
                }
                ShopStatus status = ShopStatus.Normal;
                ShopOperatingStatus opStatus = ShopOperatingStatus.Open;
                if (System.Enum.TryParse(((int)shop.Status).ToString(), out status) == false)
                {
                    res.Code = 0;
                    res.Message = "请检查商户状态" + ((int)shop.Status).ToString();
                    return res;
                }
                if (System.Enum.TryParse(((int)shop.OpStatus).ToString(), out opStatus) == false)
                {
                    res.Code = 0;
                    res.Message = "请检查营业状态" + ((int)shop.OpStatus).ToString();
                    return res;
                }

                #region 取固话首条
                var phone = "";
                if (shop.TelphoneList != null && shop.TelphoneList.Any())
                {
                    phone = shop.TelphoneList[0].Phone;
                }
                #endregion

                var model = new ShopInfoModel();
                model.MallID = mall.ID;
                model.MallName = mall.Name;
                model.ShopID = shop.ID;
                model.ShopCode = shop.ShopCode;
                model.ShopName = shop.Name;
                model.SecondaryName = shop.SecondaryName;
                model.PinYin = shop.PinYin;
                model.ShopType = (int)shop.ShopType;
                model.Logo = shop.Logo;
                model.Photo = shop.Photo;
                model.TagList = shop.TagList;
                model.CommercialTypeID = shop.CommercialTypeID;
                model.CommercialTypeName = shop.CommercialTypeName;
                model.SubCommercialTypeID = shop.SubCommercialTypeID;
                model.SubCommercialTypeName = shop.SubCommercialTypeName;
                model.BlockID = shop.BlockID;
                model.BlockName = shop.BlockName;
                model.ShopFloorList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.ShopFloor>, List<Mc.Mall.Service.ContractModel.ShopFloor>>(shop.ShopFloorList);
                model.FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0;
                model.FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "";
                model.CategoryColor = category == null ? "" : category.Color;
                model.Status = status;
                model.OpStatus = opStatus;
                model.BusinessHours = shop.BusinessHours;
                model.Area = shop.Area;
                model.DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : "";
                model.PerCost = shop.PerCost;
                model.Phone = phone;
                model.TelphoneList = ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.TelPhone>, List<Mc.Mall.Service.ContractModel.TelPhone>>(shop.TelphoneList);
                model.Desc = shop.Desc;
                model.PromotionEndTime = shop.PromotionEndTime;
                model.PromotionInfo = shop.PromotionInfo;
                model.ShopMode = shop.ShopMode;
                model.Address = shop.Address;
                model.IsBonusShop = isBonusShop;
                model.MainID = shop.MainID;
                model.Corner = shop.Corner;
                res.Data = model;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="request">请求参数</param>
        public async Task<GetShopInfoByIDResponse> GetShopInfoByID(GetShopInfoByIDRequest request)
        {
            GetShopInfoByIDResponse response = new GetShopInfoByIDResponse();

            #region 基础参数校验
            if (request == null || request.ShopID <= 0)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = Code.CodeEnum.ParamsError.Description();
                return response;
            }
            #endregion

            Shop shop = await shopRepo.GetAsync(x => x.ID == request.ShopID);
            Entity.Mall mall = null;
            if (shop != null) { mall = await mallRepo.GetAsync(t => t.ID == shop.MallID); }

            #region 拼接结果集
            if (shop != null && mall != null)
            {
                response.Data = new GetShopInfoByIDModel()
                {
                    MallID = mall.ID,
                    MallName = mall.Name,
                    ShopID = shop.ID,
                    ShopName = shop.Name,
                    ShopCode = shop.ShopCode
                };
            }
            #endregion

            return response;
        }

        /// <summary>
        /// 判断shopID列表是否存在，返回不存在的shopID列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel<List<long>>> ExistsShopIDs(ExistsShopIDsRequest request)
        {
            var res = new ResponseModel<List<long>>() { Data = new List<long>() };
            try
            {
                var shopList = await shopRepo.GetListAsync(t => request.ShopIDs.Contains(t.ID) && t.Status == Status.Normal);
                var existsList = shopList.Select(t => t.ID).ToList();
                request.ShopIDs.RemoveAll(t => existsList.Contains(t));
                res.Data = request.ShopIDs;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 更新商户信息
        /// </summary>
        public static async Task<ResponseModel> UpdateShopInfo(UpdateShopInfoRequest request)
        {
            var res = new ResponseModel();
            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }

                var floorList = ModelConvertJson.ConvertModel<List<Mc.Mall.Service.ContractModel.ShopFloor>, List<Mc.Mall.Entity.ShopFloor>>(request.ShopFloorList);
                await shopRepo.UpdateShopFloor(request.MallID, request.ShopID, floorList);
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 更新商户状态
        /// </summary>
        public static async Task<ResponseModel> UpdateShopStatus(UpdateShopStatusRequest request)
        {
            var res = new ResponseModel();
            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }

                Status status = Status.Normal;
                if (System.Enum.TryParse(((int)request.Status).ToString(), out status) == false)
                {
                    res.Code = 0;
                    res.Message = "状态参数有误" + request.Status.ToString();
                    return res;
                }
                await shopRepo.UpdateShopStatus(request.MallID, request.ShopID, status);

                //更新shopConfig
                var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == request.ShopID);
                if (shopconfig != null)
                {
                    shopconfig.Status = status;
                    shopconfig.UpdateTime = DateTime.Now;
                    await shopConfigRepo.UpdateOneAsync(x => x.ShopID == request.ShopID, shopconfig);
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 更新商户主入口
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateShopDoorLoc(UpdateShopDoorLocRequest request)
        {
            var res = new ResponseModel();
            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }
                string err = await shopRepo.UpdateShopDoorLoc(request.MallID, request.ShopID, request.MapAreaID, request.InnerLocationX, request.InnerLocationY);
                if (err != "")
                {
                    res.Code = 0;
                    res.Message = "更新失败，" + err;
                }
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }


        /// <summary>
        /// 获取商户信息列表
        /// </summary>
        /// <returns>返回shopID,shopName列表；注意：由于获取列表用不到业态颜色值，因此没有返回</returns>
        public static async Task<GetShopListResponse> GetList(GetShopPageListRequest request)
        {
            var res = new GetShopListResponse();

            try
            {
                var shopList = await shopRepo.GetList(request.MallID, request.Keyword, request.FloorID,request.BlockID, request.CommercialTypeID, request.PageIndex, request.PageSize);
                var mallConfig = await mallConfigRepo.GetAsync(t => t.MallID == request.MallID);
                var shopModelList = new List<ShopInfoModel>();
                if (shopList != null && shopList.Count > 0)
                {
                    foreach (var t in shopList)
                    {
                        var isBonusShop = true;
                        if (mallConfig != null && mallConfig.NotPosTicketBonusShopList != null && mallConfig.NotPosTicketBonusShopList.Count > 0 && mallConfig.NotPosTicketBonusShopList.Contains(t.ID))
                        {
                            isBonusShop = false;
                        }
                        var shopModel = new ShopInfoModel()
                        {
                            MallID = t.MallID,
                            ShopID = t.ID,
                            ShopCode = t.ShopCode,
                            ShopName = t.Name,
                            ShopType = (int)t.ShopType,
                            Logo = t.Logo,
                            Photo = t.Photo,
                            DoorNo = t.ShopFloorList != null && t.ShopFloorList.Count > 0 ? t.ShopFloorList[0].DoorNo : "",
                            TagList = t.TagList,
                            CommercialTypeID = t.CommercialTypeID,
                            CommercialTypeName = t.CommercialTypeName,
                            SubCommercialTypeID = t.SubCommercialTypeID,
                            SubCommercialTypeName = t.SubCommercialTypeName,
                            BlockID = t.BlockID,
                            BlockName = t.BlockName,
                            FloorID = t.ShopFloorList != null && t.ShopFloorList.Count > 0 ? t.ShopFloorList[0].FloorID : 0,
                            FloorName = t.ShopFloorList != null && t.ShopFloorList.Count > 0 ? t.ShopFloorList[0].FloorName : "",
                            ShopFloorList = t.ShopFloorList != null ? ModelConvertJson.ConvertModel<List<Mc.Mall.Entity.ShopFloor>, List<Mc.Mall.Service.ContractModel.ShopFloor>>(t.ShopFloorList) : null,
                            UpdateTime = t.UpdateTime,
                            ShopMode = t.ShopMode,
                            HasPromotion = t.HasPromotion,
                            HasActivity = t.HasActivity,
                            HasGroupon = t.HasGroupon,
                            PromotionInfo = t.PromotionInfo,
                            MainID = t.MainID
                        };
                        shopModel.IsBonusShop = isBonusShop;
                        ShopStatus s = ShopStatus.Deleted;
                        if (System.Enum.TryParse(((int)t.Status).ToString(), out s))
                        {
                            shopModel.Status = s;
                        }
                        ShopOperatingStatus ops = ShopOperatingStatus.Close;
                        if (System.Enum.TryParse(((int)t.OpStatus).ToString(), out ops))
                        {
                            shopModel.OpStatus = ops;
                        }

                        shopModelList.Add(shopModel);
                    }
                }

                res.Data = shopModelList;
            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 获取商户列表(后台分页)
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopListWithTotalResponse> GetListWithTotal(GetShopListWithTotalRequest request)
        {
            GetShopListWithTotalResponse result = new GetShopListWithTotalResponse();

            List<ShopMPModel> listModel = new List<ShopMPModel>();

            var list = await shopRepo.GetListWithTotal(request.MallID, request.ShopType,request.Keyword,request.PageIndex, request.PageSize);
            if (list.Item1.Any())
            {
                listModel = ModelConverter.ConvertObject<List<Shop>, List<ShopMPModel>>(list.Item1);
            }

            result.Data = new GetShopListWithTotalModel()
            {
                ShopList = listModel,
                Count = list.Item2
            };

            return result;
        }

        /// <summary>
        /// 根据商户ID集合获取对应的商户信息集合
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetShopListByIDsResponse>> GetShopListByIDs(GetShopListByIDsRequest request)
        {
            ResponseModel<GetShopListByIDsResponse> response = new ResponseModel<GetShopListByIDsResponse>();
            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.shopIds == null || request.shopIds.Count == 0)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = Code.CodeEnum.ParamsError.Description();
                return response;
            }
            #endregion

            #region 获取商户信息
            var shopList = await shopRepo.GetListAsync(x => x.MallID == request.MallID && request.shopIds.Contains(x.ID)
            , m => new { m.ID, m.Name, m.Logo, m.CommercialTypeID, m.CommercialTypeName,m.ShopFloorList,m.DoorNo });
            if (shopList == null || shopList.Count == 0)
            {
                response.Code = (int)Code.CodeEnum.DataIsNull;
                response.Message = Code.CodeEnum.DataIsNull.Description();
                return response;
            }
            #endregion

            #region 拼接结果集
            response.Data = new GetShopListByIDsResponse()
            {
                MallID = request.MallID,
                ShopList = new List<ContractModel.GetShopListByIDs>()
            };
            foreach (var shop in shopList)
            {
                GetShopListByIDs model = new GetShopListByIDs()
                {
                    ShopID = shop.ID,
                    Name = shop.Name,
                    Logo = shop.Logo,
                    CommercialTypeID = shop.CommercialTypeID,
                    CommercialTypeName = shop.CommercialTypeName,
                    FloorID = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorID : 0,
                    FloorName = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].FloorName : "",
                    DoorNo = shop.ShopFloorList != null && shop.ShopFloorList.Count > 0 ? shop.ShopFloorList[0].DoorNo : ""
                };
                response.Data.ShopList.Add(model);
            }
            #endregion

            return response;

        }

        /// <summary>
        /// 批量获取商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetBatchShopsResponse>> GetBatchShops(GetBatchShopsRequest request)
        {
            ResponseModel<GetBatchShopsResponse> response = new ResponseModel<GetBatchShopsResponse>();

            #region 基础参数校验

            if (request == null || request.GetBatchShopsReqModel.Count <= 0)
            {
                response.Code = (int)Code.CodeEnum.ParamsError;
                response.Message = Code.CodeEnum.ParamsError.Description();
            }

            #endregion

            #region 批量获取其对应的商场和商户信息
            List<long> mallIDList = new List<long>();
            List<long> shopIDList = new List<long>();
            foreach (var batchShop in request.GetBatchShopsReqModel)
            {
                mallIDList.Add(batchShop.MallID);
                if (batchShop.shopIds != null && batchShop.shopIds.Count > 0)
                {
                    shopIDList.AddRange(batchShop.shopIds);
                }
            }
            List<Entity.Mall> mallList = await mallRepo.GetListAsync(x => mallIDList.Contains(x.ID), s => new { s.ID, s.Name });
            List<Entity.Shop> shopList = await shopRepo.GetListAsync(x => shopIDList.Contains(x.ID), s => new { s.ID, s.Name, s.ShopCode, s.Logo, s.Address, s.CommercialTypeID, s.CommercialTypeName ,s.Status});
            #endregion

            #region 遍历Malls，获取商户信息
            response.Data = new GetBatchShopsResponse() { GetBatchShopsResModelList = new List<GetBatchShopsResModel>() };

            foreach (var M in request.GetBatchShopsReqModel)
            {
                GetBatchShopsResModel model = new GetBatchShopsResModel() { ShopList = new List<GetBatchShopInfo>() };

                Entity.Mall mallInfo = mallList.First(x => x.ID == M.MallID);
                model.MallID = mallInfo.ID;
                model.MallName = mallInfo.Name;

                if (M.shopIds != null && M.shopIds.Count > 0)
                {
                    List<Entity.Shop> shopListByMall = shopList.Where(x => M.shopIds.Contains(x.ID)).ToList();
                    if (shopListByMall != null && shopListByMall.Count > 0)
                    {
                        shopListByMall.ForEach(S =>
                        {
                            GetBatchShopInfo shopInfo = new GetBatchShopInfo()
                            {
                                ShopID = S.ID,
                                Name = S.Name,
                                ShopCode = S.ShopCode,
                                ShopLogo = S.Logo,
                                Address = S.Address,
                                TypeID = S.CommercialTypeID,
                                TypeName = S.CommercialTypeName,
                                Status =S.Status
                            };
                            model.ShopList.Add(shopInfo);
                        });
                    }
                }

                response.Data.GetBatchShopsResModelList.Add(model);
            }

            #endregion

            return response;
        }

        /// <summary>
        /// 获取商户数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetShopCountResponse> GetShopCount(GetShopCountRequest request)
        {
            GetShopCountResponse res = new GetShopCountResponse();
            res.Data = new ShopCountModel();

            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }

                var shopCount = await shopRepo.CountAsync(t => t.MallID == request.MallID && t.Status == Status.Normal&&t.ShelfOff!=true);
                res.Data.Count = shopCount;

            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }

            return res;
        }

        /// <summary>
        /// 修改商户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ResponseModel> UpdateShopInfoData(UpdateShopInfoDataRequest request)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                if (request.MallID < 10000)
                {
                    res.Code = 0;
                    res.Message = "参数有误，非标准版商场";
                    return res;
                }
                if (request == null || request.ShopID < 0)
                {
                    res.Code = 0;
                    res.Message = "参数有误";
                    return res;
                }
                var telPhoneList = ModelConvertJson.ConvertModel<List<Mc.Mall.Service.ContractModel.TelPhone>, List<Mc.Mall.Entity.TelPhone>>(request.TelphoneList);
                var update = ShopRepo.Update.Set(t => t.SecondaryName, request.SecondaryName)
                    .Set(t => t.PinYin, request.PinYin)
                    .Set(t => t.Logo, request.Logo)
                    .Set(t => t.Photo, request.Photo)
                    .Set(t => t.PerCost, request.PerCost)
                    .Set(t => t.Desc, request.Desc)
                    .Set(t => t.TelphoneList, telPhoneList);

                await shopRepo.FindOneAndUpdateAsync(t => t.MallID == request.MallID && t.ID == request.ShopID, update);

            }
            catch (Exception ex)
            {
                res.Code = -1;
                res.Message = ex.Message;
            }
            return res;
        }

        /// <summary>
        /// 更新商户
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<ResponseModel> UpdateShopList(UpdateShopListRequest request)
        {
            ResponseModel res = new ResponseModel();

            var mallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID == 0 && x.Status == Status.Normal);
            if (mallcategorylist == null || mallcategorylist.Count == 0)
            {
                res.Code = -1;
                res.Message = "商场一级业态数据未配置";
                return res;
            }
            var submallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID != 0 && x.Status == Status.Normal);
            if (submallcategorylist == null || submallcategorylist.Count == 0)
            {
                res.Code = -1;
                res.Message = "商场二级业态数据未配置";
                return res;
            }

            if (request != null && request.UpdateShopModelList != null && request.UpdateShopModelList.Count > 0)
            {
                List<Shop> shoplist = new List<Shop>();
                foreach (var s in request.UpdateShopModelList)
                {
                    var commercialType = mallcategorylist.FirstOrDefault(p => p.RefID == s.CommercialTypeID && p.Level == 1);
                    if (commercialType == null)
                    {
                        res.Message += "商户：" + s.Name + "一级业态配置和线上不一致</br>";
                    }
                    var subCommercialType = submallcategorylist.FirstOrDefault(p => p.RefID == s.SubCommercialTypeID && p.Level == 2);
                    if (subCommercialType == null)
                    {
                        res.Message += "商户：" + s.Name + "二级业态配置和线上不一致";
                    }
                    Shop nShop = null;
                    nShop = await shopRepo.GetAsync(x => x.MallID == request.MallID && (((x.RefID != null && x.RefID != "") && x.RefID == s.ShopID.ToString()) || ((x.RefID == null || x.RefID == "") && x.Name == System.Web.HttpUtility.UrlDecode(s.Name))));
                    if (nShop == null)
                    {
                        nShop = new Shop();
                    }
                    nShop.MallID = request.MallID;
                    nShop.Name = System.Web.HttpUtility.UrlDecode(s.Name);
                    nShop.SecondaryName = System.Web.HttpUtility.UrlDecode(s.SecondaryName);
                    nShop.SearchNum = System.Web.HttpUtility.UrlDecode(s.SearchNum);
                    nShop.PinYin = System.Web.HttpUtility.UrlDecode(s.PinYin);
                    nShop.ShopType = s.ShopType;
                    nShop.ShopMode = ShopMode.RealityShop; //s.ShopMode;
                    nShop.UpdateTime = DateTime.Now;
                    nShop.CommercialTypeID = commercialType != null ? commercialType.Code : 0;
                    nShop.CommercialTypeName = commercialType != null ? commercialType.Name : nShop.CommercialTypeName;
                    nShop.SubCommercialTypeID = subCommercialType != null ? subCommercialType.Code : 0;
                    nShop.SubCommercialTypeName = subCommercialType != null ? subCommercialType.Name : nShop.SubCommercialTypeName;
                    nShop.Status = s.Status;
                    nShop.RefID = s.ShopID;
                    nShop.ShopCode = s.ShopID;
                    nShop.Desc = s.Desc;
                    nShop.TelphoneList = new List<Entity.TelPhone>();
                    nShop.Address = s.Address;
                    if (s.TelphoneList != null && s.TelphoneList.Count > 0)
                    {
                        foreach (var a in s.TelphoneList)
                        {
                            nShop.TelphoneList.Add(new Entity.TelPhone() { Phone = a.Phone, PhoneRemark = System.Web.HttpUtility.UrlDecode(a.PhoneRemark) });
                        }
                    }
                    if (nShop.ID != 0)
                    {
                        nShop.UpdatorID = s.UpdatorID;
                        nShop.Updator = s.Updator;
                        await shopRepo.UpdateOneAsync(t => t.ID == nShop.ID, nShop);

                        //更新shopConfig
                        var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == nShop.ID);
                        if (shopconfig != null)
                        {
                            shopconfig.Status = nShop.Status;
                            shopconfig.UpdateTime = DateTime.Now;
                            await shopConfigRepo.UpdateOneAsync(x => x.ShopID == nShop.ID, shopconfig);
                        }
                    }
                    else
                    {
                        nShop.CreatorID = s.UpdatorID;
                        nShop.Creator = s.Updator;
                        shoplist.Add(nShop);
                    }
                }
                if (shoplist.Count > 0)
                {
                    await shopRepo.InsertBatchAsync(shoplist);
                }
            }
            return res;
        }

        /// <summary>
        /// 同步商户字段【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="request">request</param>
        /// <returns></returns>
        public async Task<ResponseModel> ShopFieldSync(ShopModelRequest request)
        {
            ResponseModel result = new ResponseModel();

            #region 参数是否正常
            if (request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = 0;
                result.Message = "参数有误";
                return result;
            }
            //如果商家名称Or商户Code为空 并且面积也小于等于0  则代表此次没有数据可修改
            if (request.Area <= 0 && string.IsNullOrEmpty(request.ShopCode) && string.IsNullOrEmpty(request.Name))
            {
                result.Code = 0;
                result.Message = "当前无任何修改值，默认不修改任何参数";
                return result;
            }
            #endregion

            #region 判断商家是否存在
            var shopEn = await shopRepo.GetAsync(x => x.ID == request.ShopID, m => new { m.MallID, m.Status, m.ID });
            if (shopEn == null || shopEn.MallID != request.MallID || shopEn.Status != Status.Normal)
            {
                result.Code = 0;
                result.Message = "商家不存在";
                return result;
            }
            #endregion

            #region 调用仓储
            var isExists = await shopRepo.ModifyShopFieldSync(id: request.ShopID, area: request.Area, name: request.Name, shopCode: request.ShopCode, updatorID:request.UpdatorID, updator:request.Updator);
            #endregion

            #region 返回结果
            if (!isExists)
            {
                result.Code = 0;
                result.Message = "修改失败,商家状态异常";
                return result;
            }
            else
            {
                result.Code = 1;
                result.Message = "成功";
                return result;
            }
            #endregion

        }


        /// <summary>
        /// 同步商户字段【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="request">request</param>
        /// <returns></returns>
        public async Task<UpdateShopFieldResponse> ShopFieldSyncV2(UpdateShopFieldRequest request)
        {
            UpdateShopFieldResponse result = new UpdateShopFieldResponse();


            #region 参数是否正常
            if (request.MallID < 1 || request.ShopID < 1)
            {
                result.Code = 0;
                result.Message = "参数有误";
                return result;
            }
            #endregion

            #region 判断商家是否存在
            var shopEn = await shopRepo.GetAsync(x => x.ID == request.ShopID && x.MallID == request.MallID);
            if (shopEn == null)
            {
                result.Code = (int)CodeEnum.ShopNotExist;
                result.Message = "商家不存在";
                return result;
            }
            #endregion
            MallCategory commercialType = null;
            MallCategory subCommercialType = null;
            #region  业态判断
            if (request.CommercialTypeID.HasValue && request.CommercialTypeID > 0)
            {
                var mallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID == 0 && x.Status == Status.Normal);
                if (mallcategorylist == null || mallcategorylist.Count == 0)
                {
                    result.Code = -1;
                    result.Message = "商场一级业态数据未配置";
                    return result;
                }

                commercialType = mallcategorylist.FirstOrDefault(p => p.Code == request.CommercialTypeID && p.Level == 1);
                if (commercialType == null)
                {
                    result.Code = -1;
                    result.Message += "一级业态数据未找到";
                    return result;
                }
            }

            if (request.SubCommercialTypeID.HasValue && request.SubCommercialTypeID > 0)
            {
                var submallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID != 0 && x.Status == Status.Normal);
                if (submallcategorylist == null || submallcategorylist.Count == 0)
                {
                    result.Code = -1;
                    result.Message = "商场二级业态数据未配置";
                    return result;
                }

                subCommercialType = submallcategorylist.FirstOrDefault(p => p.Code == request.SubCommercialTypeID && p.Level == 2);
                if (subCommercialType == null)
                {
                    result.Code = -1;
                    result.Message += "二级业态数据未找到";
                    return result;
                }
            }
            #endregion

            #region 街区判断
            Mc.Mall.Entity.Block block = null;
            if (request.BlockID.HasValue && request.BlockID > 0)
            {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
                block = mall.BlockList.Find(t => t.ID == request.BlockID);
                if (block == null)
                {
                    result.Code = -1;
                    result.Message = "未找到该街区";
                    return result;
                }
            }
            #endregion

            #region 更新商家数据

            shopEn.Name = string.IsNullOrWhiteSpace(request.Name) ? shopEn.Name : System.Web.HttpUtility.UrlDecode(request.Name);
            shopEn.ShopCode = string.IsNullOrWhiteSpace(request.ShopCode) ? shopEn.ShopCode : request.ShopCode;
            shopEn.SecondaryName = string.IsNullOrWhiteSpace(request.SecondaryName) ? shopEn.SecondaryName : System.Web.HttpUtility.UrlDecode(request.SecondaryName);
            shopEn.SearchNum = string.IsNullOrWhiteSpace(request.SearchNum) ? shopEn.SearchNum : System.Web.HttpUtility.UrlDecode(request.SearchNum);
            shopEn.PinYin = string.IsNullOrWhiteSpace(request.PinYin) ? shopEn.PinYin : System.Web.HttpUtility.UrlDecode(request.PinYin);
            shopEn.ShopType = !request.ShopType.HasValue ? shopEn.ShopType : request.ShopType.Value;
            shopEn.ShopMode = !request.ShopMode.HasValue ? shopEn.ShopMode : request.ShopMode.Value;
            shopEn.CommercialTypeID = !request.CommercialTypeID.HasValue ? shopEn.CommercialTypeID : request.CommercialTypeID.Value;
            shopEn.CommercialTypeName = commercialType!=null ? commercialType.Name: shopEn.CommercialTypeName;
            shopEn.SubCommercialTypeID = !request.SubCommercialTypeID.HasValue ? shopEn.SubCommercialTypeID : request.SubCommercialTypeID.Value;
            shopEn.SubCommercialTypeName = subCommercialType!=null ? subCommercialType.Name: shopEn.SubCommercialTypeName;
            shopEn.Status = !request.Status.HasValue ? shopEn.Status : request.Status.Value;
            shopEn.Desc = string.IsNullOrWhiteSpace(request.Desc) ? shopEn.Desc : request.Desc;
            shopEn.Address = string.IsNullOrWhiteSpace(request.Address) ? shopEn.Address : System.Web.HttpUtility.UrlDecode(request.Address);
            shopEn.Area = !request.Area.HasValue ? shopEn.Area : request.Area.Value;
            shopEn.UpdateTime = DateTime.Now;
            shopEn.Updator = request.Updator;
            shopEn.UpdatorID = request.UpdatorID;
            shopEn.Logo = string.IsNullOrWhiteSpace(request.Logo) ? shopEn.Logo : request.Logo;
            shopEn.Photo = string.IsNullOrWhiteSpace(request.Photo) ? shopEn.Photo : request.Photo;
            shopEn.BusinessHours = string.IsNullOrWhiteSpace(request.BusinessHours) ? shopEn.BusinessHours : request.BusinessHours;
            shopEn.BlockID = block != null ? block.ID : shopEn.BlockID;
            shopEn.BlockName = block != null ? block.Name : shopEn.BlockName;
            shopEn.MainID = request.MainID;

            if (request.TelphoneList != null && request.TelphoneList.Any())
            {
                shopEn.TelphoneList = new List<Entity.TelPhone>();
                foreach (var a in request.TelphoneList)
                {
                    shopEn.TelphoneList.Add(new Entity.TelPhone() { Phone = a.Phone, PhoneRemark = System.Web.HttpUtility.UrlDecode(a.PhoneRemark) });
                }
            }
            if (request.ShopFloorList != null && request.ShopFloorList.Any())
            {
                shopEn.ShopFloorList = new List<Entity.ShopFloor>();
                foreach (var sf in request.ShopFloorList)
                {
                    shopEn.ShopFloorList.Add(new Entity.ShopFloor() { FloorID = sf.FloorID, FloorName = sf.FloorName, DoorNo = sf.DoorNo });
                }
            }

            #endregion

            await shopRepo.UpdateOneAsync(t => t.ID == shopEn.ID, shopEn);

            //更新shopConfig
            var shopconfig = await shopConfigRepo.GetAsync(x => x.ShopID == shopEn.ID);
            if (shopconfig != null)
            {
                shopconfig.Status = shopEn.Status;
                shopconfig.UpdateTime = DateTime.Now;
                await shopConfigRepo.UpdateOneAsync(x => x.ShopID == shopEn.ID, shopconfig);
            }

            #region 返回结果

            result.Code = 1;
            result.Data = new ShopFieldReturn() { ShopID = shopEn.ID, ShopCode = shopEn.ShopCode };
            result.Message = "成功";
            return result;

            #endregion

        }

        /// <summary>
        /// 同步商户字段【商户名称、商户自定义编号、营业面积】
        /// </summary>
        /// <param name="request">request</param>
        /// <returns></returns>
        public async Task<AddShopFieldResponse> AddShopField(AddShopFieldRequest request)
        {
            AddShopFieldResponse result = new AddShopFieldResponse();

            #region 参数是否正常
            if (request.MallID < 1 || string.IsNullOrEmpty(request.Name))
            {
                result.Code = 0;
                result.Message = "参数有误";
                return result;
            }
            #endregion

            #region 判断商家是否存在
            var shopName = request.Name.Trim();
            Shop shopEn ;
            if (!string.IsNullOrEmpty(request.ShopCode))
            {
                 shopEn = await shopRepo.GetAsync(x => x.Name == shopName && x.MallID == request.MallID && x.Status != Status.Deleted && x.ShopCode == request.ShopCode);
            }
            else {
                 shopEn = await shopRepo.GetAsync(x => x.Name == shopName && x.MallID == request.MallID && x.Status != Status.Deleted);
            }

            if (shopEn != null && shopEn.ID > 0)
            {
                result.Code = (int)CodeEnum.ShopHasExist;
                result.Message = "商家已存在";
                return result;
            }
            else 
            {
                shopEn = new Shop();
            }
            
            #endregion

            #region  业态判断
            MallCategory commercialType = null;
            if (request.CommercialTypeID.HasValue && request.CommercialTypeID > 0)
            {
                var mallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID == 0 && x.Status == Status.Normal);
                if (mallcategorylist == null || mallcategorylist.Count == 0)
                {
                    result.Code = -1;
                    result.Message = "商场一级业态数据未配置";
                    return result;
                }

                commercialType = mallcategorylist.FirstOrDefault(p => p.Code == request.CommercialTypeID && p.Level == 1);
                if (commercialType == null)
                {
                    result.Code = -1;
                    result.Message += "一级业态数据未找到";
                    return result;
                }
            }
            MallCategory subCommercialType = null;
            if (request.SubCommercialTypeID.HasValue && request.SubCommercialTypeID > 0)
            {
                var submallcategorylist = await mallCategoryRepo.GetListAsync(x => x.MallID == request.MallID && x.ParentID != 0 && x.Status == Status.Normal);
                if (submallcategorylist == null || submallcategorylist.Count == 0)
                {
                    result.Code = -1;
                    result.Message = "商场二级业态数据未配置";
                    return result;
                }

                subCommercialType = submallcategorylist.FirstOrDefault(p => p.Code == request.SubCommercialTypeID && p.Level == 2);
                if (subCommercialType == null)
                {
                    result.Code = -1;
                    result.Message += "二级业态数据未找到";
                    return result;
                }
            }
            #endregion

            #region 街区判断
            Mc.Mall.Entity.Block block = null;
            if (request.BlockID.HasValue && request.BlockID>0) {
                var mall = await mallRepo.GetAsync(t => t.ID == request.MallID);
                block = mall.BlockList.Find(t => t.ID == request.BlockID);
                if (block == null) {
                    result.Code = -1;
                    result.Message = "未找到该街区";
                    return result;
                }
            }
			#endregion

			#region 更新商家数据
			shopEn.MallID = request.MallID;
            shopEn.Name = shopName;
            shopEn.ShopCode = request.ShopCode;
            shopEn.SecondaryName = System.Web.HttpUtility.UrlDecode(request.SecondaryName);
            shopEn.SearchNum = System.Web.HttpUtility.UrlDecode(request.SearchNum);
            shopEn.PinYin = System.Web.HttpUtility.UrlDecode(request.PinYin);
            shopEn.ShopType = !request.ShopType.HasValue ? ShopType.Noraml : request.ShopType.Value;
            shopEn.ShopMode = !request.ShopMode.HasValue ? ShopMode.RealityShop : request.ShopMode.Value;
            shopEn.CommercialTypeID = !request.CommercialTypeID.HasValue ? 0 : request.CommercialTypeID.Value;
            shopEn.CommercialTypeName = commercialType != null ? commercialType.Name : shopEn.CommercialTypeName;
            shopEn.SubCommercialTypeID = !request.SubCommercialTypeID.HasValue ? 0 : request.SubCommercialTypeID.Value;
            shopEn.SubCommercialTypeName = subCommercialType != null ? subCommercialType.Name: shopEn.SubCommercialTypeName;
            shopEn.Desc = System.Web.HttpUtility.UrlDecode(request.Desc);
            shopEn.Address = System.Web.HttpUtility.UrlDecode(request.Address);
            shopEn.Area = !request.Area.HasValue ? 0 : request.Area.Value;
            shopEn.Status = request.Status == null ? Status.Normal : request.Status.Value;
            shopEn.CreateTime = DateTime.Now;
            shopEn.CreatorID = request.UpdatorID;
            shopEn.Creator = request.Updator;
            shopEn.Logo = request.Logo;
            shopEn.Photo = request.Photo;
            shopEn.BusinessHours = request.BusinessHours;
            shopEn.BlockID = block!=null ? block.ID:0;
            shopEn.BlockName = block != null? block.Name:"";
            shopEn.OpStatus = !request.OpStatus.HasValue ? OperatingStatus.Open : request.OpStatus.Value;
            shopEn.MainID = request.MainID;

            shopEn.TelphoneList = new List<Entity.TelPhone>();
            shopEn.ShopFloorList = new List<Entity.ShopFloor>();

            if (request.TelphoneList != null && request.TelphoneList.Any())
            {
                foreach (var a in request.TelphoneList)
                {
                    shopEn.TelphoneList.Add(new Entity.TelPhone() { Phone = a.Phone, PhoneRemark = System.Web.HttpUtility.UrlDecode(a.PhoneRemark) });
                }
            }

            if (request.ShopFloorList != null && request.ShopFloorList.Any())
            {
                foreach (var sf in request.ShopFloorList)
                {
                    shopEn.ShopFloorList.Add(new Entity.ShopFloor() { FloorID = sf.FloorID, FloorName = sf.FloorName, DoorNo = sf.DoorNo });
                }
            }

            #endregion

            await shopRepo.InsertAsync(shopEn);

            #region 返回结果

            result.Code = 1;
            result.Data = new ShopFieldReturnAdd() { ShopID = shopEn.ID, ShopCode = shopEn.ShopCode };
            result.Message = "成功";
            return result;

            #endregion

        }

    }
}
