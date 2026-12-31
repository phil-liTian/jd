using Mc.CardVoucher.ClientApp.Business;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon;
using Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon.Param;
using Mc.CardVoucher.ClientApp.Service.Lapp;
using Mc.CardVoucher.ClientApp.Service.Shared;
using Mc.CardVoucher.ContractModel;
using Mc.CardVoucher.Enum;
using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.ClientUser.Service.ContractModel;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon;
using Mc.Mall.Code;
using Mc.Mobile.API.Util.Filters;
using Mc.Util;
using Microsoft.AspNetCore.Mvc;

namespace Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers
{
    /// <summary>
    /// 我的券包接口API
    /// </summary>
    public class MyCouponController : BaseApiController
    {
        private static MyCouponService myCouponService = new MyCouponService();

        private static MallService mallService = new MallService();

        #region 获取券明细
        /// <summary>
        /// 根据券ID获取券明细信息（券详情页面适用）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<GetDetailByIDModel>> GetDetailByID(GetDetailByIDParam request)
        {
            return await myCouponService.GetDetailByID(UID, request);
        }
        #endregion

        #region 获取即将到期的券
        /// <summary>
        /// 获取即将到期的券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetAboutToExpireCoupon(GetMyCouponListParam request)
        {
            request.UserID = UID;
            request.OverdueTimeBegin = DateTime.Now.Date;
            request.OverdueTimeEnd = DateTime.Now.Date.AddDays(myCouponService.GetCouponVerdueCount(request, WebConfig.CouponVerdueCount)).AddSeconds(-1);
            request.SearchType = 1;
            //TODO 临时处理，有个用户返回的数据量太大了，券包出不来数据
            if (request.PageSize == 999)
            {
                request.PageSize = 100;
            }

            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
            LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };

            //临时将单张券的适用商户限制为最多10个
            if (response.Data != null && response.Data.Count > 0)
            {
                foreach (var coupon in response.Data)
                {
                    if (coupon.JoinShopList != null && coupon.JoinShopList.Count > 5)
                    {
                        coupon.JoinShopList = coupon.JoinShopList.Take(5).ToList();
                    }
                }
            }

            return response;
        }
        #endregion

        #region 获取非即将到期的券
        /// <summary>
        /// 获取非即将到期的券
        /// </summary> 
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetNotAboutToExpireCoupon(GetMyCouponListParam request)
        {
            request.UserID = UID;
            request.SearchType = 1;
            request.OverdueTimeBegin = DateTime.Now.Date.AddDays(myCouponService.GetCouponVerdueCount(request, WebConfig.CouponVerdueCount));

            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
            LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };
            return response;
        }
        #endregion

        #region 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
        /// <summary>
        /// 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetAboutCoupon(GetMyCouponListParam request)
        {
            request.UserID = UID;
            return await myCouponService.GetAboutCoupon(request, WebConfig.CouponVerdueCount);
        }
        #endregion


        #region 获取分类下的券
        /// <summary>
        /// 获取分类下的券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetCouponByType(GetMyCouponListParam request)
        {
            request.UserID = UID;

            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
            LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };
            return response;
        }
        #endregion

        #region 获取历史券

        /// <summary>
        /// 获取历史券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponListModel>>> GetHistoryCoupon(GetMyCouponListParam request)
        {
            request.UserID = UID;
            if (request.SearchType <= 0)
            {
                request.SearchType = 3;
            }

            var myCouponListResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetMyCouponListAsync(request);
            LappResponse<List<GetMyCouponListModel>> response = new LappResponse<List<GetMyCouponListModel>>()
            { Code = (Mc.CardVoucher.ClientCode.Code)myCouponListResponse.Code, Message = myCouponListResponse.Message, Data = myCouponListResponse.Data };
            return response;
        }

        #endregion

        #region 删除券

        /// <summary>
        /// 删除券
        /// </summary>
        /// <param name="id">券ID</param>
        /// <param name="mid">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<MyCouponListModel>> DeleteCoupon(long id, long mid)
        {
            var rm = new LappResponse<MyCouponListModel>();
            rm.Code = ClientCode.Code.Failure;
            rm.Message = "券不支持删除功能";
            return rm;

            //if (id < 1 || UID < 1)
            //{
            //    rm.Code = Mc.CardVoucher.ClientCode.Code.ParameterError;
            //    rm.Message = Mc.CardVoucher.ClientCode.Code.DataError.Description();
            //    return rm;
            //}

            ////查询券是否为当前用户的，如果不是则返回错误
            //var couponinfo = await APIClient.GetInstance.GetMallByUser_Lapp(mid, UID, id);
            //if (couponinfo == null || couponinfo.Data == null)
            //{
            //    rm.Code = Mc.CardVoucher.ClientCode.Code.ParameterError;
            //    rm.Message = Mc.CardVoucher.ClientCode.Code.DataError.Description();
            //    return rm;
            //}

            ////删除券
            //var data = await APIClient.GetInstance.DeleteCoupon_Lapp(id, UID);
            //rm.Code = Mc.CardVoucher.ClientCode.Code.Success;
            //rm.Message = data.Message;

            //return rm;
        }

        #endregion

        #region 获取业态与商户信息

        /// <summary>
        /// 获取业态与商户信息
        /// </summary>
        /// <param name="couponID">券ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="dataType">数据类别</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LappResponse<List<GetShopByCVRIDModel>>> GetShopByCouponID(long couponID, long mallID = 0, int dataType = 0)
        {
            var request = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetShopByCouponIDParam { CouponID = couponID, MallID = mallID, DataType = dataType };
            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetShopByCouponIDAsync(request);
            LappResponse<List<GetShopByCVRIDModel>> response = new LappResponse<List<GetShopByCVRIDModel>>();
            response.Code = (Mc.CardVoucher.ClientCode.Code)((int)result.Code);
            response.Message = result.Message;
            response.Data = result.Data;

            //适用商户集合去重
            JoinShopDistinct(response.Data);

            return response;
        }

        /// <summary>
        /// 适用商户去重
        /// </summary>
        /// <param name="mallShopList"></param>
        private void JoinShopDistinct(List<GetShopByCVRIDModel> mallShopList)
        {
            if (mallShopList == null || mallShopList.Count == 0)
            {
                return;
            }

            foreach (var mallShop in mallShopList)
            {
                if (mallShop.ShopList == null || mallShop.ShopList.Count <= 1)
                {
                    return;
                }
                mallShop.ShopList = mallShop.ShopList.ToDistinctBy(x => new { x.ShopID }).ToList();
            }
        }

        /// <summary>
        /// 获取业态与商户信息
        /// </summary>
        /// <param name="cvrID">券模板ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        public async Task<LappResponse<List<GetShopByCVRIDModel>>> GetShopByCVRID(long cvrID, long mallID = 0)
        {
            var request = new Coupon.API.ContractModel.DTO.V1.QueryCoupon.GetShopByCVRIDParam() { CVRID = cvrID, MallID = mallID };
            var result = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetShopByCVRIDAsync(request);
            LappResponse<List<GetShopByCVRIDModel>> response = new LappResponse<List<GetShopByCVRIDModel>>();
            response.Code = (Mc.CardVoucher.ClientCode.Code)((int)result.Code);
            response.Message = result.Message;
            response.Data = result.Data;
            return response;
        }
        //[Obsolete("废弃，改为使用GetShopByCVRID")]
        //public async Task<LappResponse<List<ShopAndCommercialTypeModel>>> GetShopAndCommercialType(long id)
        //{
        //    var rm = new LappResponse<List<ShopAndCommercialTypeModel>>();

        //    if (id < 1)
        //    {
        //        rm.Code = Mc.CardVoucher.ClientCode.Code.ParameterError;
        //        rm.Message = Mc.CardVoucher.ClientCode.Code.DataError.Description();
        //        return rm;
        //    }

        //    //获取业态与商户信息
        //    var data = await APIClient.GetInstance.GetShopAndCommercialType_Lapp(id);
        //    rm.Code = Mc.CardVoucher.ClientCode.Code.Success;
        //    rm.Message = data.Message;
        //    rm.Data = data.Data;

        //    return rm;
        //}

        #endregion

        #region 口令核销

        /// <summary>
        /// 口令核销
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> PasswordVerification(CouponPwdVerifyParam cpvm)
        {
            var rm = new ResponseModel<string>();

            if (string.IsNullOrWhiteSpace(cpvm.vcode) || string.IsNullOrWhiteSpace(cpvm.pwd))
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            var mall = await mallService.Get(cpvm.mallID);
            if (mall == null)
            {
                rm.Code = (int)CardVoucher.Enum.Code.ParameterError;
                rm.Message = CardVoucher.Enum.Code.ParameterError.Description();
                return rm;
            }

            //判断当前登录者的手机号码是否通过验证
            if (await GetMobileNumberAuth(cpvm.mallID, UID))
            {
                var param = new PasswordUseParam();
                param.MallID = cpvm.mallID;
                param.MallName = mall.Data.Name;
                param.VCode = cpvm.vcode;
                param.Password = cpvm.pwd;
                param.UserID = UID;
                param.ChangeChannel = Mc.CouponCenter.Enum.CouponChangeChannelV2.PassWord;
                param.ChangePlatform = CovertChannel(cpvm.ChangeChannel);
                //口令核销
                var data = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PasswordUseAsync(param);
                rm.Code = data.Code == Coupon.API.ClientCode.APIClientCode.Failure ? 0 : (int)data.Code;
                rm.Message = data.Message;
            }
            else
            {
                rm.Code = (int)CardVoucher.Enum.Code.MobileNotEmpty;
                rm.Message = CardVoucher.Enum.Code.MobileNotEmpty.Description();
            }

            return rm;
        }

        /// <summary>
        /// 转换变更渠道
        /// </summary>
        /// <param name="channel"></param>
        /// <returns></returns>
        private Mc.CouponCenter.Enum.CouponChangePlatformV2 CovertChannel(int channel)
        {
            Mc.CouponCenter.Enum.CouponChangePlatformV2 result;
            switch (channel)
            {
                case 1: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.Android; break;
                case 2: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.IOS; break;
                case 3: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web; break;
                case 4: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.WinFrom; break;
                case 5: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.WiXin; break;
                case 6: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.Web; break;
                case 7: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.Other; break;
                default: result = Mc.CouponCenter.Enum.CouponChangePlatformV2.Android; break;
            }
            return result;
        }

        #endregion

        #region 获取用户手机号码是否通过验证

        /// <summary>
        /// 获取用户手机号码是否通过验证
        /// </summary>
        /// <returns></returns>
        private async Task<bool> GetMobileNumberAuth(long mallID, long userID)
        {
            var data = await ClientUser.Service.Client.APIClient.GetInstance.GetAuthStatusByOauthIDAsync(new ClientUser.Service.ContractModel.GetAuthStatusByOauthIDRequest() { MallID = mallID, UserID = userID });
            if (data.Code == 1)
            {
                return data.Data == ClientUser.Enum.AuthStatus.Authenticated ? true : false;
            }
            return false;
        }

        /// <summary>
        /// 检查用户是否验证手机号
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<bool>> CheckMobileAuth(CheckMobileAuthParam request)
        {
            LappResponse<bool> response = new LappResponse<bool>() { Code = ClientCode.Code.Success };

            bool check = await GetMobileNumberAuth(request.MallID, UID);
            response.Data = check;

            return response;
        }

        #endregion


        #region 领取全部券结果页 用户基本信息
        [HttpPost]
        [CheckUserToken]
        public async Task<GetUserForOpenResponse> GetUserForOpen(GetUserForOpenParam request)
        {
            return await ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest() { MallID = request.MallID, UID = UID });
        }
        #endregion

        #region 领取全部券结果界面


        /// <summary>
        /// 领取全部券结果界面
        /// </summary>
        /// 会员卡号 CardNumber
        /// 标识  GUID
        ///   冻结表 ID
        ///   商场ID MallID
        ///   昵称 NickName
        ///   操作人ID   OperatorID
        ///   会员手机号   PhoneNumber
        ///   用户ID  UserID
        /// <returns>  </returns> 
        [HttpPost]
        public async Task<Response<SendCatCouponModel>> ReceiveAllCouponResult(SendCatCouponParam param)
        {
            var result = new Response<SendCatCouponModel>();
            result.Data = new SendCatCouponModel();
            var resultForAPI = await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.RecieveALLCatCouponAsyn(param);
            if (resultForAPI.Code == CatCoupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = Code.Success;
                result.Message = Code.Success.Description();
                result.Data = resultForAPI.Data;
                return result;
            }
            int codeint = (int)resultForAPI.Code;
            result.Code = Code.Failure;
            result.Message = Code.Failure.Description();
            if (System.Enum.IsDefined(typeof(Code), codeint))
            {
                var codenum = System.Enum.Parse(typeof(Code), codeint.ToString());
                result.Code = (Code)codenum;
                result.Message = ((Code)codenum).Description();
            }
            return result;
        }

        #endregion

        #region 领取全部券 券列表界面

        /// <summary>
        /// 领取全部券 券列表界面
        /// </summary>
        /// 标识  GUID
        ///   冻结表 ID
        ///   商场ID MallID
        ///   用户ID UID
        /// <returns>  </returns> 
        [HttpPost]
        public async Task<Response<CatCoupon.API.ContractModel.DTO.WXReceiveListModel>> ReceiveCouponList(GetRecieveCatCouponListParam param)
        {
            var result = new Response<CatCoupon.API.ContractModel.DTO.WXReceiveListModel>();
            result.Data = new CatCoupon.API.ContractModel.DTO.WXReceiveListModel();

            param.UID = UID;
            var resultAPI = await Mc.CatCoupon.API.Client.CatCouponAPIClient.GetInstance.GetRecieveCatCouponListAsync(param);

            if (resultAPI.Code == CatCoupon.API.ClientCode.APIClientCode.Success)
            {
                result.Code = Code.Success;
                result.Message = Code.Success.Description();
                result.Data = resultAPI.Data;
                return result;
            }
            int codeint = (int)resultAPI.Code;
            result.Code = Code.Failure;
            result.Message = Code.Failure.Description();
            if (System.Enum.IsDefined(typeof(Code), codeint))
            {
                var codenum = System.Enum.Parse(typeof(Code), codeint.ToString());
                result.Code = (Code)codenum;
                result.Message = ((Code)codenum).Description();
            }
            result.Message = Code.Failure.Description();
            return result;
        }

        #endregion

        #region 小票二维码领券
        /// <summary>
        /// 小票二维码领券
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Response<long>> GetCoupon(ContractModel.DTO.V1.Lapp.Coupon.GetCouponParam request)
        {
            var result = new Response<long>();

            #region 基础参数校验
            if (string.IsNullOrWhiteSpace(request.ID))
            {
                result.Code = Code.ParameterError;
                result.Message = Code.ParameterError.GetDesc();
                return result;
            }
            #endregion

            #region 获取用户信息
            var api_User_Param = new ClientUser.Service.ContractModel.UserGetRequest();
            api_User_Param.UID = UID;
            api_User_Param.MallID = request.MallID;
            var api_User_Data = await ClientUser.Service.Client.APIClient.GetInstance.GetUserAsync(api_User_Param);
            ClientUser.Service.ContractModel.UserCModel user = null;
            if (api_User_Data.Code == 1 && api_User_Data.Data != null)
            {
                user = api_User_Data.Data;
            }
            else
            {
                result.Code = (Code)api_User_Data.Code;
                result.Message = api_User_Data.Message;
                return result;
            }
            #endregion

            #region 获取会员卡信息
            var api_MallCard_Param = new ClientUser.Service.ContractModel.MallCardGetRequest();
            api_MallCard_Param.MallID = request.MallID;
            api_MallCard_Param.UserID = UID;
            var api_MallCard_Data = await ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(api_MallCard_Param);
            ClientUser.Service.ContractModel.MallCardCModel mallCard = null;
            if (api_MallCard_Data.Code == 1 && api_MallCard_Data.Data != null)
            {
                mallCard = api_MallCard_Data.Data;
            }
            else
            {
                mallCard = new ClientUser.Service.ContractModel.MallCardCModel();
            }
            #endregion

            //

            var param = new Mall.Service.ContractModel.SendCouponBySCIIDParam()
            {
                SCIID = request.ID,
                UserID = UID,
                CardNo = mallCard.CardNo,
                GetOPType = (int)DataSource,
                Mobile = user.Mobile,
                NickName = user.NickName,
                UserName = user.Name
            };
            var dataResult = await Mc.Mall.Client.APIClient.GetInstance.SendCouponBySCIID(param);
            result.Code = (Enum.Code)dataResult.Code;
            result.Message = dataResult.Message;
            if (dataResult.Code == 1)
            {
                result.Data = dataResult.Data.ID;
            }
            //#region 调用领券接口（注：虽然是V1领券接口，但实际里面是调用的V2接口，神奇）
            //var getCouponParam = new GetCoupon_MGParam();
            //getCouponParam.GetOPType = (OPType)DataSource;
            //getCouponParam.SCIID = request.ID;
            //getCouponParam.UserID = UID;
            //getCouponParam.NickName = user.NickName;
            //getCouponParam.Mobile = user.Mobile;
            //getCouponParam.UserName = user.Name;
            //getCouponParam.CardNo = mallCard.CardNo;
            //getCouponParam.Type = request.sendType;
            //var data = await APIClient.GetInstance.GetCoupon_MG(getCouponParam);
            //#endregion

            //#region 拼接结果集
            //result.Code = data.Code;
            //result.Message = data.Message;
            //if (data != null && data.Data != null)
            //{
            //    result.Data = data.Data.ID;
            //}
            //#endregion

            return result;
        }
        #endregion


        #region 电子印章核销
        /// <summary>
        /// 电子印章核销API
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<ElectronicSealUseModel>> ElectronicSealUse(ElectronicSealUseParam request)
        {
            ResponseModel<ElectronicSealUseModel> response = new ResponseModel<ElectronicSealUseModel>();

            #region 基础参数校验
            if (request == null || request.MallID <= 0 || request.UseInfoList == null || request.UseInfoList.Count == 0)
            {
                response.Code = (int)Code.ParameterError;
                response.Message = Code.ParameterError.Description();
                return response;
            }
            #endregion

            #region 获取要核销的券所属的核销方
            VerificationType verification = await myCouponService.GetVerifiByVCode(request.MallID, request.UserID, request.UseInfoList[0].VCode);
            #endregion

            #region 调用电子印章接口验证
            var assignRequest = new Echoss.ContractModel.Service.V1.Echoss.AssignStampRequest()
            {
                MallID = request.MallID,
                UserID = request.UserID,
                EchossType = Verify2EchossType(verification),
                LicenseID = request.LicenseID,
                Token = request.Token,
                Service = request.Service,
                ServiceNode = request.ServiceNode
            };
            var assignResponse = await Mc.Echoss.Service.Client.APIClient.GetInstance.AssignStampAsync(assignRequest);
            if (assignResponse.Code != (int)CodeEnum.Success)
            {
                response.Code = assignResponse.Code;
                response.Message = assignResponse.Message;
                return response;
            }
            #endregion

            #region 商场和商户基础信息获取及校验
            var mall = await mallService.Get(request.MallID);
            string mallName = mall.Data != null ? mall.Data.Name : string.Empty;

            string shopName = string.Empty;
            if (assignResponse.Data.EchossType == Echoss.Code.Echoss.EchossType.DPS && assignResponse.Data.ShopID > 0)
            {
                shopName = await mallService.GetShopNameByID(request.MallID, assignResponse.Data.ShopID);
            }
            #endregion

            #region 调用核销接口
            if (request.ChangeChannel == CouponChangeChannelV2.None) { request.ChangeChannel = CouponChangeChannelV2.ElectronicSeal; }
            var useRequest = new UseCouponParam()
            {
                IsAllSuccess = request.IsAllSuccess,
                MallID = request.MallID,
                MallName = mallName,
                UseShopID = assignResponse.Data.EchossType == Echoss.Code.Echoss.EchossType.DPS ? assignResponse.Data.ShopID : 0,
                UseShopName = shopName,
                ChangeChannel = (Mc.CouponCenter.Enum.CouponChangeChannelV2)request.ChangeChannel,
                ChangePlatform = Mc.Coupon.API.Client.CouponUtil.DataSource2CouponPlatform(request.DataSource),
                POSID = request.POSID,
                OrderNo = request.OrderNo,
                ThirdOperator = request.ThirdOperator,
                TradeSerialNo = request.TradeSerialNo,
                OperatorID = 0,//TODO 电子印章相关的没有 long 类型的值
                OperatorName = assignResponse.Data.Stamp,
                UseInfoList = request.UseInfoList.Select(x => ModelConverter.ConvertObject<ElectronicSealUse_In, UseCoupon_Input>(x)).ToList()
            };
            var useResponse = await Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.Use(useRequest);
            #endregion

            #region 拼接结果集
            response.Code = (int)useResponse.Code;
            response.Message = useResponse.Message;
            if (useResponse.Code == Coupon.API.ClientCode.APIClientCode.Success && useResponse.Data != null)
            {
                response.Data = new ElectronicSealUseModel()
                {
                    MallID = useResponse.Data.MallID,
                    UseInfoList = ModelConverter.ConvertObject<List<UseCoupon_Out>, List<ElectronicSealUse>>(useResponse.Data.UseInfoList)
                };
            }
            #endregion

            return response;
        }

        #region 将卡券的核销方转换为 使用的电子印章的所属方
        /// <summary>
        /// 将卡券的核销方转换为 使用的电子印章的所属方
        /// </summary>
        /// <param name="verification"></param>
        /// <returns></returns>
        private Echoss.Code.Echoss.EchossType Verify2EchossType(VerificationType verification)
        {
            Echoss.Code.Echoss.EchossType echossType = 0;

            switch (verification)
            {
                case VerificationType.MallVerification:
                    echossType = Echoss.Code.Echoss.EchossType.SPM;
                    break;
                case VerificationType.ShopVerification:
                    echossType = Echoss.Code.Echoss.EchossType.DPS;
                    break;
            }

            return echossType;
        }
        #endregion

        #endregion


        #region 获取用户最新获得的一批券模板名称
        /// <summary>
        /// 获取用户最新获得的一批券模板名称
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<LappResponse<List<GetMyCouponLatestRuleModel>>> GetMyCouponLatestRuleList(GetMyCouponLatestRuleListParam request)
        {
            request.UserID = UID;
            return await myCouponService.GetMyCouponLatestRuleList(request);
        }
        #endregion
    }
}
