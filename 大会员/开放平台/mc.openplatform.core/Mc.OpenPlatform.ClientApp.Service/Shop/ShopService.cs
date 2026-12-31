using Mc.Mall.Client;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.ClientApp.Service.Common;
using Mc.OpenPlatform.Entity;
using Mc.OpenPlatform.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using HuiModel = Mc.Promotion.Service.ContractModel;

namespace Mc.OpenPlatform.ClientApp.Service.Shop
{
    /// <summary>
    /// 商家 单日调用量最高16024
    /// </summary>
    public class ShopService
    {
        private ThirdPartyShopCodeRepositoryAsync tpscRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
        }

        /// <summary>
        /// 获取商场商户列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="floorId">楼层编号</param>
        /// <returns>商户列表</returns>
        public async Task<APIResponse<IEnumerable<ShopSuggestModel>>> GetListSuggest(long MallID, string Keyword, int count, int? FloorID = null)
        {
            var result = new APIResponse<IEnumerable<ShopSuggestModel>>();

            var request = new Mc.Mall.Service.ContractModel.GetShopListRequest() { MallID = MallID, Keyword = Keyword, Count = count, FloorID = FloorID };
            var response = await APIClient.GetInstance.GetShopListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null || response.Data.Count == 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopSuggestModel>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new ShopSuggestModel
            {
                McShopID = t.ShopID,
                Name = t.ShopName,
                CrmShopID = t.ShopCode

            }).ToList();

            return result;
        }

        /// <summary>
        /// 获取商场商户列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="floorId">楼层编号</param>
        /// <returns>商户列表</returns>
        public async Task<APIResponse<IEnumerable<ShopModel>>> GetListAsync(long MallID, string Keyword, int? FloorID = null, int? BlockID = null, int? commercialTypeId = null, int PageIndex = 1, int PageSize = 10)
        {
            var result = new APIResponse<IEnumerable<ShopModel>>();

            var request = new GetShopPageListRequest() { MallID = MallID, Keyword = Keyword, FloorID = FloorID, BlockID = BlockID, PageIndex = PageIndex, PageSize = PageSize, CommercialTypeID = commercialTypeId };
            var response = await APIClient.GetInstance.GetShopPageListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null || response.Data.Count == 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopModel>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new ShopModel
            {
                McShopID = t.ShopID,
                CrmShopID = t.ShopCode,
                Name = t.ShopName,
                Logo = CommonService.GetPhotoByUrl(t.Logo),
                ShopType = (ShopType)t.ShopType,
                CommercialTypeID = t.CommercialTypeID,
                CommercialTypeName = t.CommercialTypeName,
                SubCommercialTypeID = t.SubCommercialTypeID,
                SubCommercialTypeName = t.SubCommercialTypeName,
                FloorID = t.FloorID,
                FloorName = t.FloorName,
                DoorNo = t.DoorNo,
                UpdateTime = t.UpdateTime,
                ShopMode = t.ShopMode,
                HasPromotion = t.HasPromotion,
                HasActivity = t.HasActivity,
                HasGroupon = t.HasGroupon,
                PromotionInfo = t.PromotionInfo,
                BlockID = t.BlockID,
                BlockName = t.BlockName,
                MainShopID = t.MainID,
                Address = t.Address,
                OpStatus = t.OpStatus
            }).ToList();

            return result;
        }

        /// <summary>
        /// 定制获取商家列表。专门为香港置地定制。
        /// 返回字段与 GetList 一致，并额外返回电话、简介（最长 2000 个字符）、营业时间。
        /// 不返回商家级 FloorID、FloorName、DoorNo，全部楼层在 ShopFloorList 中按条返回。
        /// </summary>
        public async Task<APIResponse<IEnumerable<CustomShopListModel>>> GetCustomListAsync(long MallID, string Keyword, int? FloorID = null, int? BlockID = null, int? commercialTypeId = null, int PageIndex = 1, int PageSize = 10)
        {
            var result = new APIResponse<IEnumerable<CustomShopListModel>>();

            var request = new GetShopPageListRequest() { MallID = MallID, Keyword = Keyword, FloorID = FloorID, BlockID = BlockID, PageIndex = PageIndex, PageSize = PageSize, CommercialTypeID = commercialTypeId };
            var response = await APIClient.GetInstance.GetShopPageListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null || response.Data.Count == 0)
            {
                return ResponseBuilder.Create<IEnumerable<CustomShopListModel>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new CustomShopListModel
            {
                McShopID = t.ShopID,
                CrmShopID = t.ShopCode,
                Name = t.ShopName,
                Logo = CommonService.GetPhotoByUrl(t.Logo),
                ShopType = (ShopType)t.ShopType,
                CommercialTypeID = t.CommercialTypeID,
                CommercialTypeName = t.CommercialTypeName,
                SubCommercialTypeID = t.SubCommercialTypeID,
                SubCommercialTypeName = t.SubCommercialTypeName,
                ShopFloorList = t.ShopFloorList == null
                    ? new List<Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model.ShopFloor>()
                    : t.ShopFloorList.Select(sf => new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model.ShopFloor
                    {
                        FloorID = sf.FloorID,
                        FloorName = sf.FloorName,
                        DoorNo = sf.DoorNo
                    }).ToList(),
                UpdateTime = t.UpdateTime,
                ShopMode = t.ShopMode,
                HasPromotion = t.HasPromotion,
                HasActivity = t.HasActivity,
                HasGroupon = t.HasGroupon,
                PromotionInfo = t.PromotionInfo,
                BlockID = t.BlockID,
                BlockName = t.BlockName,
                MainShopID = t.MainID,
                Address = t.Address,
                OpStatus = t.OpStatus,
                Phone = t.TelphoneList != null && t.TelphoneList.Any() && !string.IsNullOrWhiteSpace(t.TelphoneList[0].Phone)
                    ? t.TelphoneList[0].Phone
                    : (t.Phone ?? string.Empty),
                Desc = string.IsNullOrEmpty(t.Desc) || t.Desc.Length <= 2000 ? t.Desc : t.Desc.Substring(0, 2000),
                BusinessHours = t.BusinessHours
            }).ToList();

            return result;
        }

        /// <summary>
        /// 获取商场商户列表
        /// </summary>
        /// <param name="mallId">商场编号</param>
        /// <param name="keyword">搜索关键字</param>
        /// <param name="floorId">楼层编号</param>
        /// <returns>商户列表</returns>
        public async Task<APIResponse<IEnumerable<ShopModelByMall>>> GetListByMallAsync(long MallID, int PageIndex = 1, int PageSize = 10)
        {
            var result = new APIResponse<IEnumerable<ShopModelByMall>>();

            var request = new GetShopPageListRequest() { MallID = MallID, PageIndex = PageIndex, PageSize = PageSize };
            var response = await APIClient.GetInstance.GetShopPageListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }
            if (response.Data == null || response.Data.Count == 0)
            {
                return ResponseBuilder.Create<IEnumerable<ShopModelByMall>>(ClientCode.DataIsNull);
            }

            result.Code = 1;
            result.Data = response.Data.Select(t => new ShopModelByMall
            {
                ShopID = t.ShopID,
                ShopName = t.ShopName,
                Logo = CommonService.GetPhotoByUrl(t.Logo),
                ShopType = (ShopType)t.ShopType,
                CommercialTypeID = t.CommercialTypeID,
                SubCommercialTypeName = t.SubCommercialTypeName,
                ShopMode = t.ShopMode,
            });
            return result;
        }


        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopId">商户编号</param>
        /// <param name="mallId">商场编号</param>
        /// <returns>商户信息</returns>
        public async Task<APIResponse<ShopDetailModel>> GetDetailAsync(long mallId, long shopId)
        {
            var result = new APIResponse<ShopDetailModel>();

            var request = new GetShopInfoRequest() { MallID = mallId, ShopID = shopId };
            var response = await APIClient.GetInstance.GetShopInfoAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            if (response.Data == null)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.DataIsNull);
            }

            var shopFloor = new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model.ShopFloor();
            var shopFloorList = new List<Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model.ShopFloor>();
            if (response.Data.ShopFloorList != null && response.Data.ShopFloorList.Any())
            {
                //doorNoStr = response.Data.ShopFloorList.Select(o=>o.DoorNo).Aggregate((c, n) => string.Format("{0}/{1}", c, n));

                shopFloorList = response.Data.ShopFloorList.Select(sf => new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shop.Model.ShopFloor()
                {
                    FloorID = sf.FloorID,
                    FloorName = sf.FloorName,
                    DoorNo = sf.DoorNo,
                }).ToList();

                shopFloor = shopFloorList.FirstOrDefault();
            }

            result.Code = 1;

            #region 取固话首条
            var phone = "";
            if (response.Data.TelphoneList != null && response.Data.TelphoneList.Any())
            {
                phone = response.Data.TelphoneList[0].Phone;
            }
            #endregion

            result.Data = new ShopDetailModel
            {
                ID = response.Data.ShopID,
                CrmShopID = response.Data.ShopCode,
                Name = response.Data.ShopName,
                Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Photo),
                Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Logo),
                ShopType = (ShopType)response.Data.ShopType,
                CommercialTypeID = response.Data.CommercialTypeID,
                CommercialTypeName = response.Data.CommercialTypeName,
                SubCommercialTypeID = response.Data.SubCommercialTypeID,
                SubCommercialTypeName = response.Data.SubCommercialTypeName,
                FloorID = shopFloor.FloorID,//
                FloorName = shopFloor.FloorName,//
                BlockID = response.Data.BlockID,
                BlockName = response.Data.BlockName,
                DoorNo = shopFloor.DoorNo,//
                ShopFloorList = shopFloorList,//
                PerCost = response.Data.PerCost,
                Phone = phone,
                Desc = response.Data.Desc,
                PromotionEndTime = response.Data.PromotionEndTime,
                PromotionInfo = response.Data.PromotionInfo,
                OpStatus = response.Data.OpStatus,
                BusinessHours = response.Data.BusinessHours,
                Area = response.Data.Area,
                Address = response.Data.Address
            };

            return result;
        }

        /// <summary>
        /// 获取商户
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID">该商户在猫酷系统中的唯一编号</param>
        /// <param name="crmShopID">该商户在商场CRM系统中的唯一编号</param>
        /// <param name="devShopID">该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统</param>
        /// <param name="devID">开发者ID</param>
        /// <returns></returns>
        public async Task<long> GetShopID(long mallID, long? shopID, string crmShopID, string devShopID, long? devID)
        {
            if (shopID.HasValue)
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = shopID.Value });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null && shopRes.Data.Status == ShopStatus.Normal)
                    return shopRes.Data.ShopID;
            }
            if (!string.IsNullOrEmpty(crmShopID))
            {
                var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = 0, ShopCode = crmShopID });
                if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null && shopRes.Data.Status == ShopStatus.Normal)
                    return shopRes.Data.ShopID;
            }
            if (!string.IsNullOrEmpty(devShopID) && devID.HasValue)
            {
                var tpsc = await tpscRep.Get(mallID, devID.Value, devShopID);
                if (tpsc != null)
                    return tpsc.ShopID;
            }
            return 0;
        }


        /// <summary>
        /// 更新商户（同步）
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> UpdateAsync(long mallID, string appID, UpdateShopListParam param)
        {
            var result = new APIResponse();

            var request = new UpdateShopListRequest()
            {
                MallID = mallID,
                UpdateShopModelList = param.ShopList.Select(o => new Mc.Mall.Service.ContractModel.UpdateShopModel()
                {
                    ShopID = o.ID,
                    Name = HttpUtility.UrlDecode(o.Name),
                    SecondaryName = HttpUtility.UrlDecode(o.SecondaryName),
                    PinYin = o.PinYin,
                    CommercialTypeID = o.CommercialID,
                    SubCommercialTypeID = o.SubCommercialID,
                    ShopType = o.ShopType,
                    Desc = HttpUtility.UrlDecode(o.Desc),
                    Address = HttpUtility.UrlDecode(o.Address),
                    Status = o.Status,
                    SearchNum = o.SearchNum,
                    UpdatorID = 0,
                    Updator = "开放平台(" + appID + ")",

                    TelphoneList = (o.TelphoneList == null || !o.TelphoneList.Any()) ? null : o.TelphoneList.Select(t => new Mc.Mall.Service.ContractModel.TelPhone()
                    {
                        Phone = t.Phone,
                        PhoneRemark = HttpUtility.UrlDecode(t.PhoneRemark),
                    }).ToList(),

                }).ToList()
            };

            var response = await APIClient.GetInstance.UpdateShopListAsync(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            result = ResponseBuilder.Create(ClientCode.Success);

            return result;
        }

        /// <summary>
        /// 同步商户属性字段
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse> UpdateShopField(long mallID, string appID, long shopId, UpdateShopFieldParam param)
        {
            var result = new APIResponse();

            var request = new ShopModelRequest()
            {
                MallID = mallID,
                ShopID = shopId,
                Name = HttpUtility.UrlDecode(param.Name),
                ShopCode = HttpUtility.UrlDecode(param.ShopCode),
                Area = param.Area,
                UpdatorID = 0,
                Updator = "开放平台(" + appID + ")",
            };

            var response = await APIClient.GetInstance.UpdateShopField(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            result = ResponseBuilder.Create(ClientCode.Success);

            return result;
        }


        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopId">商户编号</param>
        /// <param name="mallId">商场编号</param>
        /// <returns>商户信息</returns>
        public async Task<HuiModel.ActListResponse> GetActListAsync(long mallId, long shopId)
        {
            var request = new HuiModel.GetActListRequest() { MallID = mallId, ID = shopId };
            var response = await Mc.Promotion.Service.Client.APIClient.GetInstance.GetActListAsync(request);

            return response;
        }



        #region  通过商户ID获取第三方商户信息
        public async Task<APIResponse<ThirdPartyShopListModel>> GetThirdPartyShopListByShopID(long shopID, long mallID)
        {
            APIResponse<ThirdPartyShopListModel> result = new APIResponse<ThirdPartyShopListModel>();
            result.Data = new ThirdPartyShopListModel();

            var list = await tpscRep.GetThirdPartyShopCodeList(mallID, shopID);
            var thirdDevList = list.Where(t => t.IsInline == true).ToList();
            var thirdPlatform = list.Where(t => t.IsInline == false).ToList();

            var shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = shopID });
            if (shopRes.Code == (int)ClientCode.Success && shopRes.Data != null && shopRes.Data.Status == ShopStatus.Normal)
            {
                result.Data.CrmShopID = shopRes.Data.ShopCode;
            }
            result.Data.McShopID = shopID;

            result.Data.ThirdDevList = thirdDevList.Select(t => new ThirdDev()
            {
                DevID = t.DevID,
                DevShopID = t.ThirdPartyCode

            }).ToList();

            result.Data.ThirdPlatformList = thirdPlatform.Select(t => new ThirdPlatform()
            {
                PtfID = t.TPSTID,
                PtfShopID = t.ThirdPartyCode

            }).ToList();

            result.Code = 1;

            return result;
        }
        #endregion

    }

}
