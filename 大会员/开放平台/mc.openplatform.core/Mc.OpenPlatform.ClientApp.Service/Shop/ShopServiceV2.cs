using Mc.Mall.Client;
using Mc.Mall.Service.ContractModel;
using Mc.OpenPlatform.ClientApp.Business;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Basic;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Param;
using Mc.OpenPlatform.ClientApp.Repository;
using Mc.OpenPlatform.Enum;
using Mc.OpenPlatform.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Mc.OpenPlatform.ClientApp.Service.Shop
{
    /// <summary>
    /// 商家 配合其他使用，单日1万
    /// </summary>
    public class ShopServiceV2
    {
        private ThirdPartyShopCodeRepositoryAsync tpscRep
        {
            get { return RepositoryContainer.Resolve<ThirdPartyShopCodeRepositoryAsync>(); }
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

        public async Task<GetShopInfoResponse> GetShop(long mallID, long? shopID, string crmShopID, string devShopID, long? devID)
        {
            var shopRes = new GetShopInfoResponse();
            if (shopID.HasValue)
            {
                shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = shopID.Value, IsIgoredStatus=true });
            }
            if (!string.IsNullOrEmpty(crmShopID))
            {
                shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = 0, ShopCode = crmShopID, IsIgoredStatus = true });
            }
            if (!string.IsNullOrEmpty(devShopID) && devID.HasValue)
            {
                var tpsc = await tpscRep.Get(mallID, devID.Value, devShopID);
                if (tpsc != null) {
                    shopRes = await Mc.Mall.Client.APIClient.GetInstance.GetShopInfoAsync(new Mc.Mall.Service.ContractModel.GetShopInfoRequest { MallID = mallID, ShopID = tpsc.ShopID, IsIgoredStatus = true });
                }
            }
            return shopRes;

        }

        /// <summary>
        /// 新增商家 单日调用量最高1万
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ShopFieldReturnModel>> AddShopField(CheckAPIAuthority BasicInfo, AddShopFieldParam param)
        {
            var result = new APIResponse<ShopFieldReturnModel>();

            //【三方ID+外部ID】判重：同一开发者下外部ID(DevShopID)已存在则直接报错，避免产生重复的ThirdPartyShopCode
            var existTpsc = await tpscRep.Get(BasicInfo.MallID, BasicInfo.DevID, param.DevShopID);
            if (existTpsc != null)
            {
                return ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.ParamsError, "开发者商家ID(外部ID)已存在");
            }

            //ShopFloorList
            var shopFloorList = new List<Mc.Mall.Service.ContractModel.ShopFloor> ();
            if (param.ShopFloorList != null && param.ShopFloorList.Count > 0)
            {
                param.ShopFloorList.ForEach(x=> {
                    shopFloorList.Add(new Mc.Mall.Service.ContractModel.ShopFloor() {
                        FloorID=x.FloorID,
                        FloorName=x.FloorName,
                        DoorNo=x.DoorNo
                    });
                });
            }
            var telphoneList = new List<Mc.Mall.Service.ContractModel.TelPhone>();
            if (param.TelphoneList != null && param.TelphoneList.Count > 0)
            {
                param.TelphoneList.ForEach(x => {
                    telphoneList.Add(new Mc.Mall.Service.ContractModel.TelPhone()
                    {
                        PhoneRemark = x.PhoneRemark,
                        Phone = x.Phone
                    });
                });
            }

            var logo = "";
            var photo = "";
            try {
                if (!string.IsNullOrWhiteSpace(param.Logo))
                {
                    var imgUpload2 = ImageTools.Upload2(param.Logo);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    logo = "sp_mall/" + imgUpload2.filePath;
                }
                else {
                    logo = param.Logo;
                }
                if (!string.IsNullOrWhiteSpace(param.Photo))
                {
                    var imgUpload2 = ImageTools.Upload2(param.Photo);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    photo = "sp_mall/" + imgUpload2.filePath;
                }
                else {
                    photo = param.Photo;
                }
            }
            catch (Exception e )
            {
                result.Code = -1;
                result.Message = "图片上传失败:"+e.Message;
                return result;

            }

            var request = new AddShopFieldRequest()
            {
                MallID = BasicInfo.MallID,
                Name = HttpUtility.UrlDecode(param.Name),
                ShopCode = HttpUtility.UrlDecode(param.CrmShopID),
                SecondaryName = HttpUtility.UrlDecode(param.SecondaryName),
                PinYin = param.PinYin,
                CommercialTypeID = param.CommercialTypeID,
                SubCommercialTypeID = param.SubCommercialTypeID,
                ShopType = param.ShopType,
                ShopMode = param.ShopMode,
                Area = param.Area,
                Desc = HttpUtility.UrlDecode(param.Desc),
                Address = HttpUtility.UrlDecode(param.Address),
                Logo = logo,
                Photo = photo,
                Status = param.Status,
                ShopFloorList = shopFloorList,
                TelphoneList = telphoneList,
                BusinessHours = param.BusinessHours,
                BlockID = param.BlockID,
                OpStatus = param.OpStatus,
                MainID = param.MainShopID,
                UpdatorID = 0,
                Updator = "开放平台(" + BasicInfo.AppID + ")",
            };
            var response = new AddShopFieldResponse();
            try
            {
                response = await APIClient.GetInstance.AddShopField(request);
            } catch (Exception e) { 

            }
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            var data = new ShopFieldReturnModel() { McShopID = response.Data.ShopID, CrmShopID = response.Data.ShopCode };

            //新增开发者商户外部关系
            await tpscRep.AddDevShop(BasicInfo.MallID, BasicInfo.DevID, data.McShopID,param.DevShopID);

            result = ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.Success, data: data);

            return result;
        }

        /// <summary>
        /// 更新商户属性字段
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public async Task<APIResponse<ShopFieldReturnModel>> UpdateShopField(long mallID,string appID,long shopId, UpdateShopFieldParam param)
        {
            var result = new APIResponse<ShopFieldReturnModel>();
            //ShopFloorList
            var shopFloorList = new List<Mc.Mall.Service.ContractModel.ShopFloor>();
            if (param.ShopFloorList != null && param.ShopFloorList.Count > 0)
            {
                #region 校验 ShopFloorList是否可以更新
                //var mallInfo = APIClient.GetInstance.GetMallInfo(new GetMallInfoRequest() { MallID = mallID });
                //if (mallInfo != null && mallInfo.Data != null && mallInfo.Data.MapVersion == "BaseMap")
                //{
                //    result.Code = -1;
                //    result.Message = "商场已使用猫酷地图，无法更新商户楼层列表（ShopFloorList）,请在后台地图管理进行操作";
                //    return result;
                //}
                #endregion

                param.ShopFloorList.ForEach(x => {
                    shopFloorList.Add(new Mc.Mall.Service.ContractModel.ShopFloor()
                    {
                        FloorID = x.FloorID,
                        FloorName = x.FloorName,
                        DoorNo = x.DoorNo
                    });
                });
            }
            var telphoneList = new List<Mc.Mall.Service.ContractModel.TelPhone>();
            if (param.TelphoneList != null && param.TelphoneList.Count > 0)
            {
                param.TelphoneList.ForEach(x => {
                    telphoneList.Add(new Mc.Mall.Service.ContractModel.TelPhone()
                    {
                        PhoneRemark = x.PhoneRemark,
                        Phone = x.Phone
                    });
                });
            }

            var logo = "";
            var photo = "";
            try
            {
                if (!string.IsNullOrWhiteSpace(param.Logo))//&& !param.Logo.Contains("i1.mallcoo.cn")
                {
                    var imgUpload2 = ImageTools.Upload2(param.Logo);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    logo = "sp_mall/" + imgUpload2.filePath;
                }
                else
                {
                    logo = param.Logo;
                }
                if (!string.IsNullOrWhiteSpace(param.Photo))//&& !param.Photo.Contains("i1.mallcoo.cn")
                {
                    var imgUpload2 = ImageTools.Upload2(param.Photo);
                    if (!string.IsNullOrEmpty(imgUpload2.err) && imgUpload2.filePath == null)
                    {
                        result.Code = -1;
                        result.Message = "图片上传失败:" + imgUpload2.err;
                        return result;
                    }
                    photo = "sp_mall/" + imgUpload2.filePath;
                }
                else
                {
                    photo = param.Photo;
                }
            }
            catch (Exception e)
            {
                result.Code = -1;
                result.Message = "图片上传失败:" + e.Message;
                return result;

            }

            var request = new UpdateShopFieldRequest()
            {
                MallID = mallID,
                ShopID = shopId,
                Name = HttpUtility.UrlDecode(param.Name),
                SecondaryName = HttpUtility.UrlDecode(param.SecondaryName),
                PinYin = param.PinYin,
                CommercialTypeID = param.CommercialTypeID,
                SubCommercialTypeID = param.SubCommercialTypeID,
                ShopType = param.ShopType,
                ShopMode = param.ShopMode,
                Status = param.Status,
                Area = param.Area,
                Desc = HttpUtility.UrlDecode(param.Desc),
                Address = HttpUtility.UrlDecode(param.Address),
                Logo = logo,
                Photo = photo,
                ShopFloorList = shopFloorList,
                TelphoneList = telphoneList,
                BusinessHours = param.BusinessHours,
                BlockID = param.BlockID,
                MainID = param.MainShopID,
                ShopCode = HttpUtility.UrlDecode(param.ShopCode),
                OpStatus = param.OpStatus,
                UpdatorID = 0,
                Updator = "开放平台(" + appID + ")",
            };

            var response = await APIClient.GetInstance.UpdateShopFieldV2(request);
            if (response.Code != 1)
            {
                result.Code = -1;
                result.Message = response.Message;
                return result;
            }

            var data = new ShopFieldReturnModel() { McShopID = response.Data.ShopID,CrmShopID= response.Data.ShopCode };

            result = ResponseBuilder.Create<ShopFieldReturnModel>(ClientCode.Success,data:data);

            return result;
        }

        /// <summary>
        /// 获取商户信息
        /// </summary>
        /// <param name="shopId">商户编号</param>
        /// <param name="mallId">商场编号</param>
        /// <returns>商户信息</returns>
        public async Task<APIResponse<ShopDetailModel>> GetDetailAsync(long mallID, long? shopID, string crmShopID, string devShopID, long? devID)
        {
            var result = new APIResponse<ShopDetailModel>();

            var response = await GetShop(mallID, shopID, crmShopID, devShopID, devID);
            if (response.Code != 1 || response.Data == null)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ShopIsNull);
            }

            if (response.Data !=null && response.Data.Status == ShopStatus.Freezed)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ShopIsFreezed);
            }

            if (response.Data != null && response.Data.Status == ShopStatus.Deleted)
            {
                return ResponseBuilder.Create<ShopDetailModel>(ClientCode.ShopIsNull);
            }

            var shopFloor = new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model.ShopFloor();
            var shopFloorList = new List<Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model.ShopFloor>();
            if (response.Data.ShopFloorList != null && response.Data.ShopFloorList.Any())
            {
                shopFloorList = response.Data.ShopFloorList.Select(sf => new Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V2.Shop.Model.ShopFloor()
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
                SecondaryName = response.Data.SecondaryName,
                Photo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Photo),
                Logo = Mc.Web.Util.ImageUtility.GetPhotoByUrl(response.Data.Logo),
                TagList = response.Data.TagList,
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
                MainShopID = response.Data.MainID,
                Corner = response.Data.Corner,
                Address = response.Data.Address,
            };

            return result;
        }

    }

}
