using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel.HL;
using Mc.Custom.ClientApp.Service.ContractModel.Lease;
using Mc.Custom.Util;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{
    public class HLController : BaseController<HLService>
    {
        private HLService hlService => new HLService();

        #region 恒隆会员信息(定制)

        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberProfileResponse> GetMemberProfile(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetMemberProfile(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberProfileResponse> GetMemberProfileV2(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetMemberProfileV2(request);
            return res;
        }

        #region  接口升级，返回猫酷线上卡开卡状态
        /// <summary>
        ///  GetMemberProfile => GetMemberProfileV3 接口升级，返回猫酷线上卡开卡状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberProfileResponse> GetMemberProfileV3(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetMemberProfileV3(request);
            return res;
        }
        #endregion

        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetMemberBirthdayResponse> GetMemberBirthday(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetMemberBirthday(request);
            return res;
        }

        #endregion

        #region 恒隆2.25.验证准会员(定制)
        [HttpPost]
        public async Task<RegisterPreMemberResponse> RegisterVerifyPreMember(RegisterPreMemberRequest request)
        {
            var res = await hlService.RegisterVerifyPreMember(request);
            return res;
        }
        [HttpPost]
        public async Task<RegisterPreMemberResponse> RegisterVerifyPreMemberV2(RegisterPreMemberRequest request)
        {
            var res = await hlService.RegisterVerifyPreMemberV2(request);
            return res;
        }
        #endregion

        #region 恒隆2.26.注册准会员(定制)
        [HttpPost]
        public async Task<RegisterPreMemberResponse> RegisterPreMember(RegisterPreMemberRequest request)
        {
            var res = await hlService.RegisterPreMember(request);
            return res;
        }
        #endregion

        #region 恒隆2.28.自助创建交易记录
        [HttpPost]
        [CheckUserToken]
        public async Task<SelfCreateTransactionResponse> SelfCreateTransaction(SelfCreateTransactionRequest request)
        {
            request.UID = UID;
            var res = await hlService.SelfCreateTransaction(request);
            return res;
        }
        #endregion

        #region 恒隆 2.29.上传交易图片
        [HttpPost]
        public async Task<UploadTransactionImageResponse> UploadTransactionImage(UploadTransactionImageRequest request)
        {
            var res = await hlService.UploadTransactionImage(request);
            return res;
        }
        #endregion

        #region 恒隆 2.31.查询商户
        [HttpPost]
        public async Task<GetTenantsResponse> GetTenants(GetTenantsRequest request)
        {
            var res = await hlService.GetTenants(request);
            return res;
        }
        #endregion


        #region 恒隆 重新开卡
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ReCreateMallcard(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.ReCreateMallcard(request);
            return res;
        }
        #endregion


        #region 恒隆 开卡
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> CreateMallcard(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.CreateMallcard(request);
            return res;
        }
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> HLCreateMallcard(GetMemberProfileRequest request)
        {//线上有卡，直接本地开卡，线上无卡，线上开卡
            request.UID = UID;
            var res = await hlService.HLCreateMallcard(request);
            return res;
        }
        #endregion


        #region 恒隆短信发送

        [HttpPost]
        public async Task<SendMobileMessageResponse> SendMobileMessage(SendMobileMessageRequest request)
        {
            var res = await hlService.SendMobileMessage(request);
            return res;
        }

        #endregion

        #region 恒隆积分商城
        /// <summary>
        /// 查询账户积分信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<string>> GetPointAccountInfo(GetPointAccountInfo request)
        {
            request.UID = UID;
            return await hlService.GetPointAccountInfo(request);
        }
        /// <summary>
        /// 查询账户积分历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetPointHistoryResponse> GetPointHistory(GetPointHistoryRequest request)
        {
            request.UID = UID;
            return await hlService.GetPointHistory(request);
        }

        /// <summary>
        /// 查询历史交易记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetTransactionHistoryResponse> GetTransactionHistory(GetTransactionHistoryRequest request)
        {
            request.UID = UID;
            return await hlService.GetTransactionHistory(request);
        }

        /// <summary>
        /// 查询兑换分类
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardSubjectResponse> GetRewardSubject(GetRewardSubjectRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardSubject(request);
        }

        /// <summary>
        /// 查询兑换列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardListResponse> GetRewardList(GetRewardListRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardList(request);
        }

        /// <summary>
        /// 查询奖赏详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardItemResponse> GetRewardItem(GetRewardItemRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardItem(request);
        }

        /// <summary>
        /// 查询会员类型
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetTiersResponse> GetTiers(GetTiersRequest request)
        {
            return await hlService.GetTiers(request);
        }

        /// <summary>
        /// 兑换奖赏
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardRedemptionResponse> GetRewardRedemption(GetRewardRedemptionRequest request)
        {
            request.UID = UID;
            return await hlService.GetRewardRedemption(request);
        }

        /// <summary>
        /// 查询奖赏兑换历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRedemptionHistoryResponse> GetRedemptionHistory(GetRedemptionHistoryRequest request)
        {
            request.UID = UID;
            return await hlService.GetRedemptionHistory(request);
        }

        /// <summary>
        /// 查询奖赏兑换历史
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRedemptionRecordResponse> GetRedemptionRecord(GetRedemptionRecordRequest request)
        {
            request.UID = UID;
            return await hlService.GetRedemptionRecord(request);
        }
        /// <summary>
        /// 取消兑换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GetVoidRedemptionResponse> GetVoidRedemption(GetVoidRedemptionRequest request)
        {
            request.UID = UID;
            return await hlService.GetVoidRedemption(request);
        }
        /// <summary>
        /// 检查是否VIP
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Service.ContractModel.ResponseModel<int>> CheckVIP(GetMemberProfileRequest request)
        {
            request.UID = UID;
            return await hlService.CheckVIP(request);
        }
        #endregion

        #region 无锡恒隆扫码积分
        /// <summary>
        /// 扫码积分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<SelfCreateTransactionResponse> GetBonus(QRSelfCreateTransactionRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetBonus(request);
            return res;
        }
        #endregion

        #region 恒隆 获取 国家代码
        [HttpPost]
        public async Task<GetCountryCodeResponse> GetCountryCode(GetCountryCodeRequest request)
        {
            var res = await hlService.GetCountryCode(request);
            return res;

        }
        #endregion

        #region 恒隆首页瀑布流
        [HttpPost]
        public async Task<GetLongPictureResponse> GetLongPictureList(GetLongPictureRequest request)
        {
            var res = await hlService.GetLongPictureList(request);
            return res;

        }
        #endregion

        #region 自助积分配置信息
        [HttpPost]
        public async Task<HLPointSettingResponse> GetPointSetting(HLPointSettingRequest request)
        {
            var res = await hlService.GetPointSetting(request);
            return res;
        }
        #endregion
        /// <summary>
        /// 获取恒隆的省市区
        /// </summary>
        /// <returns></returns>
        public async Task<ResponseModel<string>> Address()
        {
            var obj = await CacheUtil.getCache("HL.address", async () =>
            {
                var config = await MallExtentionConfigService.GetMallExtentionConfig(new Service.ContractModel.MallExtentionConfig.MallExtentionConfigRequest()
                {
                    ConfigKey = "HL_address",
                    MallID = 10000
                });
                if (config.Code == 1 && config.Data != null)
                {
                    return config.Data.ConfigValue;
                }
                return null;
            }
            );
            if (obj != null)
            {
                return new ResponseModel<string>()
                {
                    Code = 1,
                    Data = obj,
                };
            }
            return new ResponseModel<string>()
            {
                Code = 0,

            };
        }

        #region 武汉恒隆邀新活动
        [HttpPost]
        public async Task<GetQROpenCardActivityResponse> GetQROpenCardActivity(GetQROpenCardActivityRequest request)
        {
            var res = await hlService.GetQROpenCardActivity(request);
            return res;

        }
        [HttpPost]
        public async Task<GetQROpenCardActivityResponse> CheckQROpenCardActivity(GetQROpenCardActivityRequest request)
        {
            var res = await hlService.CheckQROpenCardActivity(request);
            return res;

        }
        #endregion

        #region 上海恒隆 绿宝地锁
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FloorLockListModelResponse> GetFloorLockList(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetFloorLockList(request);
            return res;
        }

        /// <summary>
        /// 获取当前用户 绑定车牌:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<string>>> GetMemberCarNoList(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await hlService.SetFloorLockUpdownState(request);
            return res;
        }

        /// <summary>
        /// 确认降锁:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel> ConfirmFloorLockUpdownState(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await hlService.ConfirmFloorLockUpdownState(request);
            return res;
        }

        /// <summary>
        /// 降锁记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<FloorLockLiftRecordResponse> GetFloorLockLiftRecord(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetFloorLockLiftRecord(request);
            return res;
        }
        #endregion


        #region 港汇恒隆 绿宝地锁
        /// <summary>
        /// 
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<List<GHFloorLockListModel>>> GetFloorLockListByGH(GetMemberProfileRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetFloorLockListByGH(request);
            return res;
        }
        /// <summary>
        /// 查询 地锁状态
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<string>> GetFloorLockUpdownStateByGH(GetGHGetFloorLockUpdownStateRequest request)
        {
            var res = await hlService.GetFloorLockUpdownStateByGH(request);
            return res;
        }

        /// <summary>
        /// 确认降锁:
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<string>> ConfirmFloorLockUpdownStateByGH(GetFloorLockListRequest request)
        {
            request.UID = UID;
            var res = await hlService.ConfirmFloorLockUpdownStateByGH(request);
            return res;
        }

        #endregion


        #region 武汉恒隆 机械车位

        /// <summary>
        /// 小程序-呼叫下单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<string>> CallToOrderByGarageNo(CallToOrderByGarageNoRequest request)
        {
            return await GetResult2(baseBusiness.CallToOrderByGarageNo, request);

        }
        /// <summary>
        /// 小程序-车位-工单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceOrderStatus>> GetParkingSpaceOrderStatus(GetParkingSpaceOrderStatusRequest request)
        {
            return await GetResult2(baseBusiness.GetParkingSpaceOrderStatus, request);
        }



        /// <summary>
        /// 小程序-车位-工单状态
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceOrderStatus>> GetUserParkingOrder(ParkingSpaceRequest request)
        {
            return await GetResult2(baseBusiness.GetUserParkingOrder, request);
        }

        /// <summary>
        /// 小程序-车位-结单评价
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceAppraiseModel>> GetUserParkingOrderDetail(ParkingSpaceAppraiseRequest request)
        {
            return await GetResult2(baseBusiness.GetUserParkingOrderDetail, request);
        }
        /// <summary>
        /// 小程序--结单评价
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> SubmitParkingOrderAppraise(ParkingSpaceAppraiseRequest request)
        {
            return await GetResult2(baseBusiness.SubmitParkingOrderAppraise, request);
        }



        /// <summary>
        /// 猫管家-管理员/操作员 车位工单 列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOrderModel>>> OAAdminGetParkingSpaceOrderList(GetOperatorOrderListRequest request)
        {
            return await GetResult2(hlService.OAAdminGetParkingSpaceOrderList, request);
        }
        /// <summary>
        /// 猫管家-管理员/操作员 车位工单 详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<ParkingSpaceOrderModel>> OAAdminGetParkingSpaceOrderDetail(GetParkingSpaceOrderStatusRequest request)
        {
            return await GetResult2(hlService.OAAdminGetParkingSpaceOrderDetail, request);
        }
        /// <summary>
        /// 猫管家-管理员 分派工单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OAAdminAssignOrder(OAAdminAssignOrderRequest request)
        {
            return await GetResult2( hlService.OAAdminAssignOrder,request);
        }

        /// <summary>
        /// 猫管家-管理员 获取商场操作员列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<List<ParkingSpaceOperatorModel>>> OAAdminGetOperatorList(ParkingSpaceRequest request)
        {
            var res = await hlService.OAAdminGetOperatorList(request);
            return res;

        }

        /// <summary>
        /// 猫管家-操作员 接单 到场 结单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> OAOperatorChangeOrderStatus(OperatorChangeOrderStatusRequest request)
        {
            return await GetResult2( hlService.OAOperatorChangeOrderStatus,request);
        }

        #endregion


        #region 恒隆 2.38	查询奖赏详细分类
        [HttpPost]
        [CheckUserToken]
        public async Task<GetRewardDetailTypeResponse> GetRewardDetailType(GetRewardDetailTypeRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetRewardDetailType(request);
            return res;
        }
        #endregion



        #region 恒隆 2.45.	查询会员交易明细
        [HttpPost]
        [CheckUserToken]
        public async Task<GetTransactionDetailResponse> GetTransactionDetail(GetTransactionDetailRequest request)
        {
            request.UID = UID;
            var res = await hlService.GetTransactionDetail(request);
            return res;
        }
        #endregion


        #region 刷 UserID 数据
        /// <summary>
        /// 获取物品详情
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<ResponseModel<bool>> UpdateMemberCarNoList(UpdateOrderRequest request)
        {
            return await hlService.UpdateMemberCarNoList(request);
        }

        #endregion

    }
}
