using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.API.HostCore.Util;
using Mc.Custom.Code;
using Mc.MallCardHelper;
using Mc.MallCardHelper.Entity;
using Mc.MVip.Contract.Model;
using Newtonsoft.Json;

namespace Mc.Custom.ClientApp.Service.Util
{
    public class FSE7ApiExtend
    {
        #region 查询车道等待车辆信息

        /// <summary>
        /// 查询车道等待车辆信息
        /// 查询车道当前是否有车辆识别后,未开闸完成进出的车牌信息和识别时间,
        /// 方便用于检测车道是否有识别到无牌车,正等待车主扫码实现车辆进出
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="laneNo">车道号（进出口车道编号）</param>
        /// <returns>查询结果</returns>
        public static async Task<ApiResult<HttpReturn>> QueryLaneVehicleInfoAsync(long mallId, string laneNo)
        {
            var requestData = new QueryLaneVehicleInfoRequest
            {
                LaneNo = laneNo
            };
            string jsonData = JsonConvert.SerializeObject(requestData);
            return await PostAsync(mallId, jsonData, "QueryLaneVehicleInfo");
        }

        #endregion

        #region 无牌车扫码通知

        /// <summary>
        /// 无牌车扫码通知
        /// 车道识别无牌车后,车主扫码后调用该接口,传入车牌号码和时间,
        /// 通知下发到停车场,车道识别的无牌车更新成此有牌车,生成进出信息,实现进出场业务
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="laneNo">车道号（进出口车道编号）</param>
        /// <param name="plate">车牌号码</param>
        /// <param name="scanDate">扫码时间,不传时默认为系统时间</param>
        /// <returns>通知结果</returns>
        public static async Task<ApiResult<HttpReturn>> NoPlateNotifyAsync(long mallId, string laneNo, string plate)
        {
            var requestData = new NoPlateNotifyRequest
            {
                LaneNo = laneNo,
                Plate = plate
            };
            string jsonData = JsonConvert.SerializeObject(requestData);
            return await PostAsync(mallId, jsonData, "NoPlateNotify");
        }

        #endregion

        #region 查询停车费

        /// <summary>
        /// 查询停车费
        /// 用于查询停车费，用户输入车牌号或者扫码后调用，以获取停车费信息。
        /// 同时在用户选择使用积分、券、商场补贴等不同优惠方式时候，将会重新调用，获取停车费账单信息
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="barcode">条形码（与车牌号二选一）,对应场内记录中的ParkingId</param>
        /// <param name="parkCode">线下停车场ID（可空，多个停车场时必填）</param>
        /// <returns>停车费信息</returns>
        public static async Task<ApiResult<HttpReturn>> GetParkingPaymentInfoAsync(long mallId, string barcode = null, string parkCode = null)
        {
            var requestData = new GetParkingPaymentInfoRequest
            {
                ParkId = parkCode,
                PlateNo = barcode,
                FreeMinutes = 0,
                FreeAmount = 0
            };
            string jsonData = JsonConvert.SerializeObject(requestData);
            return await PostAsync(mallId, jsonData, "GetParkingPaymentInfo");
        }

        #endregion

        #region 通用POST请求（带Bearer Token）

        /// <summary>
        /// 通用POST请求（带Bearer Token Authorization）
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <param name="url">请求路径</param>
        /// <param name="requestData">请求JSON字符串</param>
        /// <param name="method">方法标识</param>
        /// <returns>响应结果</returns>
        public static async Task<ApiResult<HttpReturn>> PostAsync(long mallId, string requestData, string method)
        {
            // 先获取access_token
            string accessToken = await GetAccessTokenAsync(mallId);
            if (string.IsNullOrEmpty(accessToken)) {
                return new ApiResult<HttpReturn> {
                    Code = 0,
                    Message = "获取Token失败"
                };
            }
            return await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = mallId,
                Method = method,
                Args = new List<string> { $"Bearer {accessToken}" , requestData }
            });
        }

        #endregion

        #region 获取Token辅助方法
        /// <summary>
        /// 获取access_token
        /// </summary>
        /// <param name="mallId">商场ID</param>
        /// <returns>access_token</returns>
        private static async Task<string> GetAccessTokenAsync(long mallId)
        {
            var tokenResult = await MallCardOutSideHelper.AnyAsync(new MVip.Contract.Param.AnyParam
            {
                MallID = mallId,
                Method = "GetJSToken",
                Args = new List<string> { mallId.ToString() }
            });

            if (tokenResult.Code == 1 && tokenResult.Data != null && !string.IsNullOrEmpty(tokenResult.Data.Response))
            {
                var tokenResponse = JsonConvert.DeserializeObject<GetJSTokenResponse>(tokenResult.Data.Response);
                if (tokenResponse != null && tokenResponse.ResultCode == 0 && !string.IsNullOrEmpty(tokenResponse.Token))
                {
                    return tokenResponse.Token;
                }
            }
            return "X_jYpfinDVCXyRz65scYKFWMg2Ev0fyCgmPSpMoB5vPlJqSLz7OEjTaUCiI3gaPJ32hY99I5TR-j1cov9LI5IiVHRFlfNecJdBVoe-lK8pGHUFELUcV-mXaUeAFt-X8HaxfpiVL4IJiFJ3Yb0lpB4s8otMq5JN_nP2l2J5f6TMzdcqPhTq93biRNhMD7B7JrsFeYR52AvjkKrSwo97lfxA";
        }

        #endregion
    }

    #region 查询车道等待车辆信息请求/响应模型

    /// <summary>
    /// 查询车道等待车辆信息请求参数
    /// </summary>
    public class QueryLaneVehicleInfoRequest
    {
        /// <summary>
        /// 车道号（进出口车道编号）
        /// </summary>
        [JsonProperty("laneNo")]
        public string LaneNo { get; set; }
    }

    /// <summary>
    /// 查询车道等待车辆信息响应结果
    /// </summary>
    public class QueryLaneVehicleInfoResponse
    {
        /// <summary>
        /// 响应代码（0：正常/有车,1:错误/无车）
        /// </summary>
        [JsonProperty("resCode")]
        public int ResCode { get; set; }

        /// <summary>
        /// 响应消息(错误消息)
        /// </summary>
        [JsonProperty("resMsg")]
        public string ResMsg { get; set; }

        /// <summary>
        /// 车牌号码(带有'无'字,就是识别到无牌车)
        /// </summary>
        [JsonProperty("plate")]
        public string Plate { get; set; }

        /// <summary>
        /// 识别时间 格式:2026-05-14 09:11:18
        /// </summary>
        [JsonProperty("time")]
        public DateTime? Time { get; set; }
    }

    #endregion

    #region 无牌车扫码通知请求/响应模型

    /// <summary>
    /// 无牌车扫码通知请求参数
    /// </summary>
    public class NoPlateNotifyRequest
    {
        /// <summary>
        /// 车道号（进出口车道编号）
        /// </summary>
        [JsonProperty("laneNo")]
        public string LaneNo { get; set; }

        /// <summary>
        /// 车牌号码
        /// </summary>
        [JsonProperty("plate")]
        public string Plate { get; set; }
    }

    /// <summary>
    /// 无牌车扫码通知响应结果
    /// </summary>
    public class NoPlateNotifyResponse
    {
        /// <summary>
        /// 响应代码（0：成功,1:失败）
        /// </summary>
        [JsonProperty("resCode")]
        public int ResCode { get; set; }

        /// <summary>
        /// 响应消息(错误消息)
        /// </summary>
        [JsonProperty("resMsg")]
        public string ResMsg { get; set; }
    }

    #endregion

    #region 查询停车费请求/响应模型

    /// <summary>
    /// 查询停车费请求参数
    /// </summary>
    public class GetParkingPaymentInfoRequest
    {
        /// <summary>
        /// 线下停车场ID（可空，多个停车场时必填）
        /// </summary>
        [JsonProperty("parkId")]
        public string ParkId { get; set; }

        /// <summary>
        /// 车牌号（与条形码二选一）
        /// </summary>
        [JsonProperty("plateNo")]
        public string PlateNo { get; set; }

        /// <summary>
        /// 条形码（与车牌号二选一）,对应场内记录中的ParkingId
        /// </summary>
        [JsonProperty("barcode")]
        public string Barcode { get; set; }

        /// <summary>
        /// 免费时长（分钟）,时长抵扣
        /// </summary>
        [JsonProperty("freeMinutes")]
        public int? FreeMinutes { get; set; }

        /// <summary>
        /// 免费金额（单位:分）,金额抵扣
        /// </summary>
        [JsonProperty("freeAmount")]
        public double? FreeAmount { get; set; }
    }

    /// <summary>
    /// 查询停车费响应结果
    /// </summary>
    public class GetParkingPaymentInfoResponse
    {
        /// <summary>
        /// 响应代码（0：正常,1:错误）
        /// </summary>
        [JsonProperty("resCode")]
        public int ResCode { get; set; }

        /// <summary>
        /// 响应消息(错误消息)
        /// </summary>
        [JsonProperty("resMsg")]
        public string ResMsg { get; set; }

        /// <summary>
        /// 车场交易编号(入场记录ParkingId,与缴费接口关联参数)
        /// </summary>
        [JsonProperty("feeId")]
        public string FeeId { get; set; }

        /// <summary>
        /// 入场时间(yyyy-MM-dd HH:mm:ss)
        /// </summary>
        [JsonProperty("entryTime")]
        public string EntryTime { get; set; }

        /// <summary>
        /// 停车时长（分钟）
        /// </summary>
        [JsonProperty("parkingMinutes")]
        public int ParkingMinutes { get; set; }

        /// <summary>
        /// 总金额（单位:分）——停车费总金额
        /// </summary>
        [JsonProperty("totalAmount")]
        public double TotalAmount { get; set; }

        /// <summary>
        /// 本次应付金额（单位:分）——用户需要再付金额
        /// </summary>
        [JsonProperty("unPayAmount")]
        public double UnPayAmount { get; set; }

        /// <summary>
        /// 优惠总金额（单位:分）,即线上优惠总金额
        /// </summary>
        [JsonProperty("deductionAmount")]
        public double DeductionAmount { get; set; }

        /// <summary>
        /// 已经支付过的金额（单位:分）,即线上已支付+线下已支付+线下优惠金额
        /// </summary>
        [JsonProperty("paidAmount")]
        public double PaidAmount { get; set; }

        /// <summary>
        /// 线下优惠描述（可空）
        /// </summary>
        [JsonProperty("offlineDeduction")]
        public string OfflineDeduction { get; set; }
    }

    #endregion

    #region 获取Token请求/响应模型

    /// <summary>
    /// 获取JSToken请求参数
    /// </summary>
    public class GetJSTokenRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        [JsonProperty("MallID")]
        public long MallID { get; set; }
    }

    /// <summary>
    /// 获取JSToken响应结果
    /// </summary>
    public class GetJSTokenResponse
    {
        /// <summary>
        /// Token
        /// </summary>
        [JsonProperty("token")]
        public string Token { get; set; }

        /// <summary>
        /// 响应代码（0：成功）
        /// </summary>
        [JsonProperty("resultCode")]
        public int ResultCode { get; set; }

        /// <summary>
        /// 响应消息
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }
    }

    #endregion
}