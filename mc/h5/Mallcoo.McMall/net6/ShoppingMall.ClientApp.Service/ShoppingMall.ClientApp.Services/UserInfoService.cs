using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ShoppingMall.ClientApp.ServiceModel;
using ShoppingMall.ClientApp.Business;
using ShoppingMall.Entity;
using ShoppingMall.Web.Util;
using ShoppingMall.ClientApp.BusinessModel;
using Newtonsoft.Json;
using ShoppingMall.ClientApp.Code;
using Mall.Entity;
using ShoppingMall.ClientApp.ServiceModel.Request;
using ShoppingMall.ThirdParty.Service.Model.JD.JDOrder;
using Microsoft.Extensions.Caching.Memory;
using ShoppingMall.Web.Util.Cache.Cache.ExpireTime;

namespace ShoppingMall.ClientApp.Service
{
    /// <summary>
    /// 用户相关信息（例如收货地址，用户评价）
    /// </summary>
    public class UserInfoService
    {
        private static Lazy<IMemoryCache> memoryCache = new Lazy<IMemoryCache>(() => new MemoryCache(new MemoryCacheOptions()));

        #region 收货地址
        /// <summary>
        /// 获取收货地址
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public UserAddressResponse GetUserAddressList(long uid)
        {
            List<UserAddress> chosenCateList = UserInfoBusiness.GetInstance.GetUserAddressListByUID(uid);

            //用户敏感信息处理
            PIIHelper.HandleUserAddressList(chosenCateList);

            UserAddressResponse data = new UserAddressResponse();
            data.GetUserAddressList = chosenCateList.Select(x => ModelConverter.ConvertObject<UserAddress, UserAddressSModel>(x)).ToList();

            return data;
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="addSModel"></param>
        /// <returns></returns>
        public ResponseModel<long> AddOrUpdateUserAddress(UserAddressSModel addSModel)
        {
            Result<long> result = UserInfoBusiness.GetInstance.AddOrUpdateUserAddress(ModelConverter.ConvertObject<UserAddressSModel, UserAddress>(addSModel));

            if (result.Code == CodeEnum.Success)
            {
                MQMessagePushBusiness.GetInstance.UserAddressChangeToMQ(result.Data, addSModel.ID > 0 ? 2 : 1);
            }

            ResponseModel<long> response = new ResponseModel<long>();
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = result.Data;
            return response;
        }

        /// <summary>
        /// 删除一条收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="id">收货地址主键</param>
        public ResponseModel DeleteById(long uid, long id)
        {
            ResponseModel response = new ResponseModel();
            UserInfoBusiness.GetInstance.DeleteById(uid, id);

            //推送MQ
            MQMessagePushBusiness.GetInstance.UserAddressChangeToMQ(id, 3);

            return response;
        }

        /// <summary>
        /// 根据用户id和主键id获取其对应的用户收货地址实体
        /// </summary>
        /// <param name="uid">用户id</param>
        /// <param name="id">主键id</param>
        /// <returns></returns>
        public ResponseModel<UserAddressForEditResponse> GetByUidAndId(long uid, long id)
        {
            ResponseModel<UserAddressForEditResponse> response = new ResponseModel<UserAddressForEditResponse>();

            var ua = UserInfoBusiness.GetInstance.GetByUidAndId(uid, id);
            if (ua != null)
            {
                UserAddressForEditResponse uafe = new UserAddressForEditResponse();

                uafe.UserAddressSModel = ModelConverter.ConvertObject<UserAddress, UserAddressSModel>(ua);
                List<ShoppingMall.Entity.Region> provlist = RegionBusiness.GetInstance.GetRegionList(0);
                List<ShoppingMall.Entity.Region> citylist = RegionBusiness.GetInstance.GetRegionList(uafe.UserAddressSModel.ProvinceID);
                List<ShoppingMall.Entity.Region> districtlist = RegionBusiness.GetInstance.GetRegionList(uafe.UserAddressSModel.CityID);
                List<ShoppingMall.Entity.Region> townlist = RegionBusiness.GetInstance.GetRegionList(uafe.UserAddressSModel.DistrictID);
                uafe.ProvinceSModelList = new List<ProvinceSModel>();
                foreach (var prov in provlist)
                {
                    ProvinceSModel model = new ProvinceSModel()
                    {
                        Id = prov.ID,
                        Name = prov.Name
                    };
                    uafe.ProvinceSModelList.Add(model);
                }
                uafe.CitySModelList = new List<CitySModel>();
                foreach (var city in citylist)
                {
                    CitySModel model = new CitySModel()
                    {
                        Id = city.ID,
                        Name = city.Name
                    };
                    uafe.CitySModelList.Add(model);
                }
                uafe.DistrictSModelList = new List<DistrictSModel>();
                foreach (var district in districtlist)
                {
                    DistrictSModel model = new DistrictSModel()
                    {
                        Id = district.ID,
                        Name = district.Name
                    };
                    uafe.DistrictSModelList.Add(model);
                }
                uafe.TownSModelList = new List<TownSModel>();
                foreach (var town in townlist)
                {
                    TownSModel model = new TownSModel()
                    {
                        Id = town.ID,
                        Name = town.Name
                    };
                    uafe.TownSModelList.Add(model);
                }

                response.Data = uafe;
            }
            else
            {
                response.Code = CodeEnum.Error;
                response.Message = "用户信息已被删除，请刷新后重试";
            }
            return response;
        }

        /// <summary>
        /// 设置默认收货地址
        /// </summary>
        /// <param name="addrId">收货地址主键</param>
        /// <param name="uid">用户UID</param>
        public ResponseModel SetDefault(long addrId, long uid)
        {
            ResponseModel response = new ResponseModel();
            UserInfoBusiness.GetInstance.SetDefault(addrId, uid);
            return response;
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="postData">收货地址实体的json字符串</param>
        /// <param name="mallID">MallID</param>
        public ResponseModel UpdateById(long uid, string postData, long mallID)
        {
            ResponseModel response = new ResponseModel();

            var userAddress = JsonConvert.DeserializeObject(postData, typeof(UserAddress)) as UserAddress;

            var towns = RegionBusiness.GetInstance.GetRegionList(userAddress.DistrictID);
            if (userAddress == null || userAddress.ID <= 0)
            {
                response.Message = "传输数据非法，请重试";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.UserName))
            {
                response.Message = "请填写收货人姓名";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.Mobile))
            {
                response.Message = "请填写手机号";
            }
            else if (userAddress.ProvinceID <= 0)
            {
                response.Message = "请选择省";
            }
            else if (userAddress.CityID <= 0)
            {
                response.Message = "请选择市";
            }
            else if (userAddress.DistrictID <= 0)
            {
                response.Message = "请选择区";
            }
            //else if (userAddress.TownID <= 0 && towns.Count>0)
            //{
            //    response.Message = "请选择乡镇、街道";
            //}
            else if (string.IsNullOrWhiteSpace(userAddress.Address))
            {
                response.Message = "请填写详细地址";
            }
            //else if (string.IsNullOrWhiteSpace(userAddress.ZipCode))
            //{
            //    response.Message = "请填写邮编";
            //}
            else
            {

                //区域ids
                var regionIds = new int[] { userAddress.ProvinceID, userAddress.CityID, userAddress.DistrictID, userAddress.TownID };
                var regionDict = RegionBusiness.GetInstance.GetRegionListByIds(regionIds).ToDictionary(x => x.ID);
                userAddress.Province = regionDict.ContainsKey(userAddress.ProvinceID) ? regionDict[userAddress.ProvinceID].Name : "";
                userAddress.City = regionDict.ContainsKey(userAddress.CityID) ? regionDict[userAddress.CityID].Name : "";
                userAddress.District = regionDict.ContainsKey(userAddress.DistrictID) ? regionDict[userAddress.DistrictID].Name : "";
                userAddress.Town = regionDict.ContainsKey(userAddress.TownID) ? regionDict[userAddress.TownID].Name : "";

                if (string.IsNullOrWhiteSpace(userAddress.Province))
                {
                    response.Message = "请选择省";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.City))
                {
                    response.Message = "请选择市";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.District))
                {
                    response.Message = "请选择区";
                }

                var user = UserBusiness.GetInstance.GetByUID(uid, mallID);

                UserInfoBusiness.GetInstance.UpdateById(uid, user.NickName, userAddress);
            }

            if (response.Message.Length > 0)
            {
                response.Code = CodeEnum.Error;
            }

            if (response.Code == CodeEnum.Success)
            {
                //推送MQ
                MQMessagePushBusiness.GetInstance.UserAddressChangeToMQ(userAddress.ID, 2);
            }

            return response;
        }

        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="postData">收货地址实体的json字符串</param>
        /// <param name="mallID">MallID</param>
        public ResponseModel UpdateByIdForXCX(long uid, string postData, long mallID)
        {
            ResponseModel response = new ResponseModel();

            var userAddress = JsonConvert.DeserializeObject(postData, typeof(UserAddress)) as UserAddress;
            if (userAddress == null || userAddress.ID <= 0)
            {
                response.Message = "传输数据非法，请重试";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.UserName))
            {
                response.Message = "请填写收货人姓名";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.Mobile))
            {
                response.Message = "请填写手机号";
            }
            else if (userAddress.ProvinceID <= 0)
            {
                response.Message = "请选择省";
            }
            else if (userAddress.CityID <= 0)
            {
                response.Message = "请选择市";
            }
            else if (userAddress.DistrictID <= 0)
            {
                response.Message = "请选择区";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.Address))
            {
                response.Message = "请填写详细地址";
            }
            //else if (string.IsNullOrWhiteSpace(userAddress.ZipCode))
            //{
            //    response.Message = "请填写邮编";
            //}
            else
            {
                #region 省份信息获取

                var province = RegionBusiness.GetInstance.GetRegionByID(userAddress.ProvinceID);
                if (province == null && !string.IsNullOrEmpty(userAddress.Province))
                {
                    province = UserInfoBusiness.GetInstance.MappingRegion(1, userAddress.Province);
                }

                if (province == null || province.ID == 0)
                {
                    response.Code = CodeEnum.Error;
                    response.Message = "省份信息无法匹配";
                    return response;
                }

                #endregion

                #region City映射
                var city = RegionBusiness.GetInstance.GetRegionByID(userAddress.CityID, province.ID);
                if (city == null && !string.IsNullOrEmpty(userAddress.City))
                {
                    city = UserInfoBusiness.GetInstance.MappingRegion(2, userAddress.City, provinceName: province.Name, provinceId: province.ID);
                }

                if (city == null || city.ID == 0)
                {
                    response.Code = CodeEnum.Error;
                    response.Message = "城市信息无法匹配";
                    return response;
                }

                #endregion

                #region County映射
                var county = RegionBusiness.GetInstance.GetRegionByID(userAddress.DistrictID, city.ID);
                if (county == null && !string.IsNullOrEmpty(userAddress.District))
                {
                    county = UserInfoBusiness.GetInstance.MappingRegion(3, userAddress.District, provinceName: province.Name, provinceId: province.ID, cityName: city.Name, cityId: city.ID);
                }

                //因为区差异性大，为不影响用户使用，此处不做校验
                //if (county == null)
                //{
                //    result.Code = CodeEnum.Error;
                //    result.Message = "区域信息无法匹配";
                //    return result;
                //}

                #endregion

                userAddress.Province = province.Name;
                userAddress.ProvinceID = province.ID;
                userAddress.City = city.Name;
                userAddress.CityID = city.ID;
                if (county != null && county.ID > 0)
                {
                    userAddress.District = county.Name;
                    userAddress.DistrictID = county.ID;
                }
                else
                {
                    userAddress.DistrictID = 0;//错误的ID不记录，name保存记录
                }

                if (string.IsNullOrWhiteSpace(userAddress.Province))
                {
                    response.Message = "请选择省";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.City))
                {
                    response.Message = "请选择市";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.District))
                {
                    response.Message = "请选择区";
                }

                var user = UserBusiness.GetInstance.GetByUID(uid, mallID);

                UserInfoBusiness.GetInstance.UpdateById(uid, user.NickName, userAddress);
            }

            if (response.Message.Length > 0)
            {
                response.Code = CodeEnum.Error;
            }
            return response;
        }

        #endregion

        #region 用户评价
        public ResponseModel<UserEvaluateResponse> GetUserEvaluateList(long uid)
        {
            List<UserEvaluate> evaluateList = null;
            evaluateList = UserInfoBusiness.GetInstance.GetUserEvaluateListByUID(uid);
            ResponseModel<UserEvaluateResponse> response = new ResponseModel<UserEvaluateResponse>();
            response.Data = new UserEvaluateResponse();
            response.Data.GetUserEvaluateList = evaluateList.Select(x => ModelConverter.ConvertObject<UserEvaluate, UserEvaluateSModel>(x)).ToList();

            return response;
        }

        public Result AddUserEvaluate(UserEvaluateSModel evaSModel)
        {
            return UserInfoBusiness.GetInstance.AddUserEvaluate(ModelConverter.ConvertObject<UserEvaluateSModel, UserEvaluate>(evaSModel));
        }
        #endregion

        #region 发票

        /// <summary>
        /// 获取发票信息
        /// </summary>
        /// <returns></returns>
        public ResponseModel<InvoiceForOrderConfirmResponse> Invoice()
        {
            var invoiceContentList = DataDict.InvoiceContentDict.Select(x => new
            {
                val = x.Key,
                txt = x.Value
            }).ToList();
            List<InvoiceContentSModel> contentList = new List<InvoiceContentSModel>();
            foreach (var content in invoiceContentList)
            {
                InvoiceContentSModel contentModel = new InvoiceContentSModel()
                {
                    Key = content.val,
                    Value = content.txt
                };
                contentList.Add(contentModel);
            }
            var invoiceTitleList = DataDict.InvoiceTitleTypeDict.Select(x => new
            {
                val = (int)x.Key,
                txt = x.Value
            }).ToList();
            List<InvoiceTitleSModel> titleList = new List<InvoiceTitleSModel>();
            foreach (var title in invoiceTitleList)
            {
                InvoiceTitleSModel titleModel = new InvoiceTitleSModel()
                {
                    Key = title.val,
                    Value = title.txt
                };
                titleList.Add(titleModel);
            }
            ResponseModel<InvoiceForOrderConfirmResponse> response = new ResponseModel<InvoiceForOrderConfirmResponse>();
            InvoiceForOrderConfirmResponse invoiceModel = new InvoiceForOrderConfirmResponse()
            {
                InvoiceContentList = contentList,
                InvoiceTitleList = titleList
            };
            response.Data = invoiceModel;
            return response;
        }

        #endregion

        #region 用户信息
        /// <summary>
        /// 获取用户基本信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public UserSModel GetUserByUid(long uid, long mallId)
        {
            User user = UserBusiness.GetInstance.GetByUID(uid, mallId);
            UserSModel data = ModelConverter.ConvertObject<User, UserSModel>(user);
            return data;
        }

        /// <summary>
        /// 获取用户基本信息（包括实时积分）
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public ResponseModel<UserResponse> GetUserAndBonus(long uid, long mallId)
        {
            ResponseModel<UserResponse> response = new ResponseModel<UserResponse>();
            var userSModel = GetUserByUid(uid, mallId);
            if (userSModel != null)
            {
                var mallCard = MemberBusiness.GetInstance.GetMallCard(uid, mallId, true);
                decimal bonus = 0;
                string mcMessage = string.Empty;
                if (mallCard.Code == CodeEnum.Success && mallCard.Data != null)
                {
                    bonus = mallCard.Data.Bonus;
                }
                else
                {
                    //如果是排队中，则提示用户
                    if (mallCard.Code == (CodeEnum)407)
                    {
                        mcMessage = mallCard.Message;
                    }
                    //else if (mallCard.Code == (CodeEnum)403) //未开通会员卡，则跳转到开卡页面
                    //{ 
                    //    response.Code = mallCard.Code;
                    //    response.Message = mallCard.Message;
                    //}
                }
                userSModel.Avatar = ImageUtility.GetPhotoUrl(userSModel.Avatar);
                response.Data = new UserResponse()
                {
                    GetUser = userSModel,
                    Bonus = bonus,
                    MallCardMessage = mcMessage
                };
            }
            else
            {
                response.Code = CodeEnum.Error;
                response.Message = "找不到用户信息";
            }

            return response;
        }



        #endregion

        #region 良票兑换

        /// <summary>
        /// 良币兑换
        /// 将各个大悦城的会员积分兑换为良食局对应良币
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="maId">选择的商场ID</param>
        /// <param name="strMallid">良食局需要的MallID</param>
        /// <param name="Strvipaccountno">该会员对应所属大悦城的会员卡号</param>
        /// <param name="Strvipaccountnolocal">良食局中会员对应的会员卡号</param>
        /// <param name="Strbonus">兑换良币消耗的积分</param>
        /// <returns></returns>
        //public ResponseModel<long> LiangExchange(long mid, long maId, long uid, decimal Strbonus)
        //{
        //    ResponseModel<long> response = new ResponseModel<long>();
        //    //获取选择的商场对应配置的商场编号
        //    var mallConfig = MallConfigBusiness.GetInstance.GetByMallID(maId);
        //    if (mallConfig == null || string.IsNullOrWhiteSpace(mallConfig.MallCode))
        //    {
        //        response.Code = CodeEnum.Error;
        //        response.Message = "后台未配置转换编码，无法进行转换";
        //        return response;
        //    }

        //    //判断商场是否打开了关闭当前商场部分服务的配置
        //    var mallConfigLocal = MallConfigBusiness.GetInstance.GetByMallID(mid);
        //    if (mallConfigLocal != null && mallConfigLocal.IsStopService)
        //    {
        //        response.Code = CodeEnum.Error;
        //        response.Message = "商家暂时停止兑换服务，请稍后再试";
        //        return response;
        //    }

        //    //获取当前良食局商场对应的会员信息
        //    var mallCardLocal = MemberBusiness.GetInstance.GetMallCard(uid, mid);
        //    response = CheckMallCardState(mallCardLocal, mid);
        //    if (response.Code != CodeEnum.Success)
        //    {
        //        return response;
        //    }

        //    //获取选择的商场对应的会员信息
        //    var mallCard = MemberBusiness.GetInstance.GetMallCard(uid, maId);
        //    response = CheckMallCardState(mallCard, maId);
        //    if (response.Code != CodeEnum.Success)
        //    {
        //        return response;
        //    }

        //    var ret = UserInfoBusiness.GetInstance.LiangExchange(mid, mallConfig.MallCode, mallCard.Data.CardNo, mallCardLocal.Data.CardNo, Strbonus);
        //    response.Code = ret.Code;
        //    response.Message = ret.Message;
        //    return response;
        //}

        /// <summary>
        /// 验证该用户在对应商场中的会员卡是否正常
        /// </summary>
        /// <param name="mallCard"></param>
        /// <returns></returns>
        private ResponseModel<long> CheckMallCardState(Result<MallCard> mallCard, long mid)
        {
            ResponseModel<long> response = new ResponseModel<long>();
            #region 获取商场名称
            string mallName = MallBusiness.GetInstance.GetMallName(mid);

            #endregion
            if (mallCard.Code != CodeEnum.Success || mallCard.Data == null || mallCard.Data.SyncState != 2)
            {
                if (mallCard.Code != CodeEnum.Success || mallCard.Data == null)
                {
                    //此处不用403而用404是因为有可能跳转的会员开卡页面不是当前商场，而是来源商场
                    response.Code = (CodeEnum)404;
                    response.Data = mid;
                    response.Message = string.Format("您还未开通{0}的会员卡，无法进行此操作", mallName);
                }
                else if (mallCard.Data.SyncState == 1)
                {
                    response.Code = CodeEnum.Error;
                    response.Message = string.Format("您在{0}的会员卡正在排队开通中，请稍后再进行此操作", mallName);
                }
                else
                {
                    response.Code = CodeEnum.Error;
                    response.Message = string.Format("您在{0}的会员卡开通失败，请联系工作人员进行处理", mallName);
                }
            }
            return response;
        }

        #endregion

        #region 积分明细

        /// <summary>
        /// 获取用户的积分明细
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ResponseModel<BonusHistoryResponse> GetBonusHistoryList(long mallId, long uid, int pageIndex = 1, int pageSize = 10)
        {
            ResponseModel<BonusHistoryResponse> response = new ResponseModel<BonusHistoryResponse>();
            response.Data = new BonusHistoryResponse();
            var result = UserBusiness.GetInstance.GetBonusHistoryList(mallId, uid, pageIndex, pageSize);
            if (result != null && result.Count > 0)
            {
                response.Data.BonusHistorySModelList = result.Select(x => ModelConverter.ConvertObject<BonusHistoryBModel, BonusHistorySModel>(x)).ToList();
            }
            //获取用户当前总积分
            response.Data.TotalBonus = MemberBusiness.GetInstance.GetUserBonus(uid, mallId);
            return response;
        }

        #endregion

        #region 清关信息
        /// <summary>
        /// 根据用户ID获取其对应的清关信息
        /// </summary>
        /// <param name="uid"></param>
        /// <returns></returns>
        public ResponseModel<CustomClearanceInfoSModel> GetCustomClearanceInfoByUid(long uid)
        {
            ResponseModel<CustomClearanceInfoSModel> response = new ResponseModel<CustomClearanceInfoSModel>();
            Result<CustomClearanceInfo> result = UserInfoBusiness.GetInstance.GetCustomClearanceInfoByUid(uid);
            response.Code = result.Code;
            response.Message = result.Message;
            response.Data = ModelConverter.ConvertObject<CustomClearanceInfo, CustomClearanceInfoSModel>(result.Data);
            return response;
        }
        #endregion

        #region 商品开售提醒登记

        /// <summary>
        /// 商品开售提醒登记
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public ResponseModel ProductSaleRemind(long uid, long productId, string msgAuthApplyId)
        {
            var result = new ResponseModel();
            var res = UserInfoBusiness.GetInstance.ProductSaleRemind(uid, productId, msgAuthApplyId);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            return result;
        }

        /// <summary>
        /// 商品开售提醒登记取消
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="productId"></param>
        /// <returns></returns>
        public ResponseModel ProductSaleRemindCancel(long uid, long productId)
        {
            var result = new ResponseModel();
            var res = UserInfoBusiness.GetInstance.ProductSaleRemindCancel(uid, productId);
            if (res.Code != CodeEnum.Success)
            {
                result.Code = CodeEnum.Error;
                result.Message = res.Message;
            }
            return result;
        }
        #endregion

        #region 用户发票信息

        /// <summary>
        /// 获取用户发票信息
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public ResponseModel<UserInvoiceResponse> GetUserInvoice(long uid, long mid)
        {
            ResponseModel<UserInvoiceResponse> result = new ResponseModel<UserInvoiceResponse>();
            var m = UserInfoBusiness.GetInstance.GetUserInvoice(uid, mid);
            if (m != null)
            {
                result.Data = new UserInvoiceResponse();
                result.Data.ID = m.ID;
                result.Data.TaxNO = m.TaxNO;
                result.Data.TitleType = m.TitleType;
                result.Data.InvoiceType = m.InvoiceType;
                result.Data.Title = m.Title;
                result.Data.Email = m.Email;
                result.Data.AddrId = m.AddrId;
                result.Data.CompanyAddress = m.CompanyAddress;
                result.Data.CompanyMobile = m.CompanyMobile;
                result.Data.CompanyBank = m.CompanyBank;
                result.Data.BackAccount = m.BackAccount;
                var addrr = UserInfoBusiness.GetInstance.GetByUidAndId(uid, m.AddrId);
                if (addrr != null)
                {
                    result.Data.UserName = addrr.UserName;
                    result.Data.Mobile = addrr.Mobile;
                    result.Data.Address = addrr.Province + addrr.City + addrr.District + addrr.Town + addrr.Address;
                }
                else result.Data.AddrId = 0;
            }

            if ((result.Data?.AddrId ?? 0) == 0)
            {
                var addrr = UserInfoBusiness.GetInstance.GetUserAddressDefault(uid);
                if (addrr != null)
                {
                    if (m == null)
                        result.Data = new UserInvoiceResponse();
                    result.Data.AddrId = addrr.ID;
                    result.Data.UserName = addrr.UserName;
                    result.Data.Mobile = addrr.Mobile;
                    result.Data.Address = addrr.Province + addrr.City + addrr.District + addrr.Town + addrr.Address;
                }
            }
            return result;
        }
        /// <summary>
        /// 保存用户发票 信息
        /// </summary>
        /// <param name="userInvoice"></param>
        /// <returns></returns>
        public ResponseModel<UserInvoiceResponse> SaveInvoice(UserInvoiceRequest userInvoice, long batchOrderTradeId, long uid, long mid)
        {
            ResponseModel<UserInvoiceResponse> result = new ResponseModel<UserInvoiceResponse>();

            //if (userInvoice.AddrId <= 0)
            //{
            //    result.Code = CodeEnum.Error;
            //    result.Message = "请选择邮寄地址";
            //    return result;
            //}
            if (string.IsNullOrWhiteSpace(userInvoice.Title))
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "抬头不能为空";
                return result;
            }
            if (string.IsNullOrWhiteSpace(userInvoice.TaxNO) && userInvoice.TitleType == Enum.InvoiceTitleType.Company)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "税号不能为空";
                return result;
            }

            if (userInvoice.InvoiceType == Enum.InvoiceIssuedType.VATInvoice)
            {
                userInvoice.TitleType = Enum.InvoiceTitleType.Company;
            }
            if (userInvoice.TitleType == Enum.InvoiceTitleType.Person)
            {
                userInvoice.TaxNO = "";
                userInvoice.CompanyAddress = "";
                userInvoice.CompanyBank = "";
                userInvoice.CompanyMobile = "";
                userInvoice.BackAccount = "";
            }
            userInvoice.TaxNO = StringUtility.RemoveBlankSpace(userInvoice.TaxNO);
            var info = UserInfoBusiness.GetInstance.GetUserInvoice(uid, mid);
            var entity = new UserInvoice();
            if (info != null)
            {
                entity = info;
            }
            entity.Title = userInvoice.Title;
            entity.TaxNO = userInvoice.TaxNO;
            entity.Email = userInvoice.Email;
            entity.TitleType = userInvoice.TitleType;
            entity.CompanyAddress = userInvoice.CompanyAddress;
            entity.CompanyMobile = userInvoice.CompanyMobile;
            entity.CompanyBank = userInvoice.CompanyBank;
            entity.BackAccount = userInvoice.BackAccount;
            entity.InvoiceType = userInvoice.InvoiceType;
            if (userInvoice.InvoiceType == 0) { entity.InvoiceType = Enum.InvoiceIssuedType.Ordinary; }
            if (info == null)
            {
                entity.MallID = mid;
                entity.UID = uid;
                entity.CreateTime = DateTime.Now;
            }
            UserAddress userAddr = new UserAddress();
            if (userInvoice.AddrId > 0)
            {
                //用户地址
                userAddr = UserInfoBusiness.GetInstance.GetByUidAndId(uid, userInvoice.AddrId);
                if (userAddr == null)
                {
                    result.Code = CodeEnum.Error;
                    result.Message = "用户地址信息不存在";
                    return result;
                }
            }
            entity.AddrId = userAddr.ID;
            entity.UpdateTime = DateTime.Now;
            entity.UpdatorID = uid;
            var user = UserBusiness.GetInstance.GetByUID(uid, mid);
            entity.Updator = user.NickName;

            var m = UserInfoBusiness.GetInstance.SaveUserInvoice(entity);
            result.Data = new UserInvoiceResponse();
            result.Data.ID = m.ID;
            result.Data.TaxNO = m.TaxNO;
            result.Data.Title = m.Title;
            result.Data.TitleType = m.TitleType;
            result.Data.InvoiceType = m.InvoiceType;
            result.Data.Email = m.Email;
            result.Data.AddrId = m.AddrId;
            result.Data.Address = userAddr.Province + userAddr.City + userAddr.District + userAddr.Town + userAddr.Address;
            result.Data.UserName = userAddr.UserName ?? "";
            result.Data.Mobile = userAddr.Mobile ?? "";
            result.Data.CompanyAddress = m.CompanyAddress;
            result.Data.CompanyMobile = m.CompanyMobile;
            result.Data.CompanyBank = m.CompanyBank;
            result.Data.BackAccount = m.BackAccount;
            if (batchOrderTradeId > 0)
            {
                var res = OrderBusiness.GetInstance.SaveInvoiceByOrderTradeID(batchOrderTradeId, entity, userAddr);
                if (res.Code != CodeEnum.Success)
                {
                    result.Message = res.Message;
                    result.Code = res.Code;
                    return result;
                }
            }
            else if (userInvoice.OrderId > 0)
            {
                var res = OrderBusiness.GetInstance.SaveOrderInvoice(userInvoice.OrderId, entity, userAddr);
                if (res.Code != CodeEnum.Success)
                {
                    result.Message = res.Message;
                    result.Code = res.Code;
                    return result;
                }
            }
            return result;

        }


        #endregion

        #region 获取用户No
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="uid"></param>
        /// <param name="isMember"></param>
        /// <returns></returns>
        public ResponseModel<UserShareDTO> GetUserNo(long mid, long uid)
        {
            //从缓存中获取数据
            string cacheKey = $"UserInfoService_GetUserNo_{mid}_{uid}";
            bool getCache = memoryCache.Value.TryGetValue(cacheKey, out ResponseModel<UserShareDTO> cacheResponse);
            if (getCache)
            {
                return cacheResponse;
            }

            var result = new ResponseModel<UserShareDTO>();
            result.Data = new UserShareDTO();

            var info = UserInfoBusiness.GetInstance.GetUserNoRecord(mid, uid);
            if (info == null)
            {
                info = UserInfoBusiness.GetInstance.AddUserNoRecord(uid, mid);
            }
            result.Data.CustomNo = info.CustomNo;

            DateTime expireTime = ExpireTimeUtil.GetNextExpireTime(10, IntervalType.Minute).AddSeconds(7);
            memoryCache.Value.Set(cacheKey, result, expireTime);

            return result;
        }
        #endregion

        #region 接口重载
        /// <summary>
        /// 编辑收货地址
        /// </summary>
        /// <param name="uid">用户UID</param>
        /// <param name="postData">收货地址实体的json字符串</param>
        /// <param name="mallID">MallID</param>
        public ResponseModel UpdateById(long uid, AddressRequest addressResponse, long mallID)
        {
            ResponseModel response = new ResponseModel();
            var userAddress = ModelConverter.ConvertObject<AddressRequest, UserAddress>(addressResponse);
            var towns = RegionBusiness.GetInstance.GetRegionList(userAddress.DistrictID);
            if (userAddress == null || userAddress.ID <= 0)
            {
                response.Message = "传输数据非法，请重试";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.UserName))
            {
                response.Message = "请填写收货人姓名";
            }
            else if (string.IsNullOrWhiteSpace(userAddress.Mobile))
            {
                response.Message = "请填写手机号";
            }
            else if (userAddress.ProvinceID <= 0)
            {
                response.Message = "请选择省";
            }
            else if (userAddress.CityID <= 0)
            {
                response.Message = "请选择市";
            }
            else if (userAddress.DistrictID <= 0)
            {
                response.Message = "请选择区";
            }
            //else if (userAddress.TownID <= 0 && towns.Count>0)
            //{
            //    response.Message = "请选择乡镇、街道";
            //}
            else if (string.IsNullOrWhiteSpace(userAddress.Address))
            {
                response.Message = "请填写详细地址";
            }
            //else if (string.IsNullOrWhiteSpace(userAddress.ZipCode))
            //{
            //    response.Message = "请填写邮编";
            //}
            else
            {

                //区域ids
                var regionIds = new int[] { userAddress.ProvinceID, userAddress.CityID, userAddress.DistrictID, userAddress.TownID };
                var regionDict = RegionBusiness.GetInstance.GetRegionListByIds(regionIds).ToDictionary(x => x.ID);
                userAddress.Province = regionDict.ContainsKey(userAddress.ProvinceID) ? regionDict[userAddress.ProvinceID].Name : "";
                userAddress.City = regionDict.ContainsKey(userAddress.CityID) ? regionDict[userAddress.CityID].Name : "";
                userAddress.District = regionDict.ContainsKey(userAddress.DistrictID) ? regionDict[userAddress.DistrictID].Name : "";
                userAddress.Town = regionDict.ContainsKey(userAddress.TownID) ? regionDict[userAddress.TownID].Name : "";

                if (string.IsNullOrWhiteSpace(userAddress.Province))
                {
                    response.Message = "请选择省";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.City))
                {
                    response.Message = "请选择市";
                }
                else if (string.IsNullOrWhiteSpace(userAddress.District))
                {
                    response.Message = "请选择区";
                }

                var user = UserBusiness.GetInstance.GetByUID(uid, mallID);

                UserInfoBusiness.GetInstance.UpdateById(uid, user.NickName, userAddress);
            }

            if (response.Message.Length > 0)
            {
                response.Code = CodeEnum.Error;
            }
            return response;
        }
        #endregion

        /// <summary>
        /// 获取邀请记录
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="uid"></param>
        /// <param name="request"></param>
        /// <returns></returns>
        public ResponseModel<GetInviteRecordDto> GetInviteRecord(long mallId, long uid, GetInviteRecordRequest request)
        {
            var result = new ResponseModel<GetInviteRecordDto>();
            if (request.Year == 0 || request.Month == 0)
            {
                result.Code = CodeEnum.ParameterError;
                result.Message = "时间参数有误";
                return result;
            }
            if (request.PageIndex < 1) { request.PageIndex = 1; }
            if (request.PageSize < 1) { request.PageSize = 10; }
            result.Data = new GetInviteRecordDto();
            result.Data.RefreshTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            var searchTime = Convert.ToDateTime($"{request.Year}-{request.Month}-1 00:00:00");
            result.Data.List = UserInfoBusiness.GetInstance.GetInviteRecord(mallId, uid, searchTime, request.PageIndex, request.PageSize);
            return result;
        }
    }
}
