using Mc.Mall.Code;
using Mc.Park.Entity;
using Mc.Park.ThirdParty.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 基础车场
    /// </summary>
    public class BaseParkService : IParkService
    {
        /// <summary>
        /// 商场ID 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long PID { get; set; }
        ///// <summary>
        ///// 商场列表
        ///// </summary>
        //public List<long> MallIDList { get; set; }

        /// <summary>
        /// 接口配置
        /// </summary>
        public InterfaceConfig Config { get; set; }

        /// <summary>
        /// 停车加密密钥
        /// </summary>
        public string ParkEncryptKey { get; set; }

        /// <summary>
        /// 付费加密密钥
        /// </summary>
        public string ParkFeeEncryptKey { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        public string MerchantId { get; set; }

        /// <summary>
        /// 唯一标识Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 是否为正式环境
        /// </summary>
        public bool IsProduct { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public BaseParkService() {
            PID = 0;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="mid"></param>
        public BaseParkService(long mid, bool isProduct = false, long pid = 0)
        {
            MallID = mid;
            PID = pid;
            //MallIDList = new List<long>();
        }

        /// <summary>
        /// 执行Http调用
        /// </summary>
        /// <param name="method"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        public virtual async Task<ResponseModel<string>> InvokeMethod(string method, List<string> requestParams)
        {
            string err = string.Empty;
            ResponseModel<ParkExternCall> result = null;
            ResponseModel<string> res = new ResponseModel<string>();
            try
            {
                result = await HttpRequestUtil.SendRequest(MallID, method, requestParams, -1, IsProduct, pid: PID);
                if (result.Code == 1)
                {
                    res.Data = result.Data.Response;
                }
                else
                {
                    err = string.IsNullOrWhiteSpace(result.Message) ? result.Data.ExMessage : result.Message;
                }
            }
            catch (Exception ex)
            {
                err = string.Format("接口异常：{0}", ex.Message);
            }
            finally
            {
                HandleRes(err, res, result);
            }

            return res;
        }

        ///// <summary>
        ///// 获取停车场列表
        ///// </summary>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<List<ParkingInfo>>> GetParkingLotList()
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        ///// <summary>
        ///// 获取楼层列表
        ///// </summary>
        ///// <param name="parkId">默认为-1,查询所有停车场</param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<List<ParkingFloor>>> GetFloorList(int parkId = -1)
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        ///// <summary>
        ///// 获取区域列表
        ///// </summary>
        ///// <param name="parkId"></param>
        ///// <param name="floorId">楼层id 0：查询指定停车场的所有楼层 >0: 查询指定楼层</param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<List<ParkingArea>>> GetAreaList(int parkId = 1, int floorId = 0)
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        /// <summary>
        /// 获取车位状态
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId">楼层id 0：查询指定停车场的所有楼层 >0: 查询指定楼层 / 第三方楼层名称</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(int parkId = 1, string floorId = "-1")
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="parkId">车场ID(该参数为-1时,查询所有停车场)</param>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        ///// <summary>
        ///// 精确找车
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <param name="parkId"></param>
        ///// <param name="plateNo"></param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<CarLocInfo>> GetCarLocInfo(long mid, int parkId, string plateNo)
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        /// <summary>
        /// 模糊找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public virtual Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="mobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="cardID"></param>
        /// <returns></returns>
        public virtual Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1")
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<bool>> PayParkingFee(Entity.ParkFeeOrder order)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        #region 预定车位1.0
        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="parkId">车场编号</param>
        /// <param name="carPlaceNum">需要返回的空车位数</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<List<NoCarplaceList>>> GetCarPlaceList(string parkId = "-1", int carPlaceNum = 1)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="spaceNo">车位编号</param>
        /// <param name="plateNo">车牌号</param>
        /// <param name="beginTime">预约开始时间</param>
        /// <param name="endTime">预约结束时间</param>
        /// <param name="parkId">车场编号</param>
        /// <param name="userName">用户名</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<bool>> BookCarPlace(string spaceNo, string plateNo, string beginTime, string endTime, string parkId = "-1", string userName = "")
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }
        #endregion

        #region 预定车位（天河城定制）
        public virtual Task<ResponseModel<NoCarplaceList>> GetCarPlaceList(string plateNo, string parkId = "-1")
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        public virtual Task<ResponseModel<List<CarPlaceHistory>>> GetCarPlaceHistory(string plateNo, string parkId = "-1")
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        public virtual Task<ResponseModel<bool>> BookCarPlace(string orderNo)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }
        #endregion

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="startTime">预约开始时间</param>
        /// <param name="endTime">预约结束时间</param>
        /// <param name="parkId">车场编号</param>
        /// <returns></returns>
        public virtual Task<ResponseModel<ParkTrafficInfo>> GetTraffic(string parkId, string startTime, string endTime)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        ///// <summary>
        ///// 查询已绑定的车牌
        ///// </summary>
        ///// <param name="cardNo">会员卡号</param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<List<string>>> QueryPassport(string cardNo)
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        ///// <summary>
        ///// 绑定车牌
        ///// </summary>
        ///// <param name="cardNo">会员卡号</param>
        ///// <param name="plateNo">车牌号</param>
        ///// <param name="vipName">用户名</param>
        ///// <param name="desc">描述</param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<bool>> AddPassport(string cardNo, string plateNo, string vipName, string desc = "APP绑定")
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        ///// <summary>
        ///// 查询兑换码抵扣金额
        ///// </summary>
        ///// <param name="vCode"></param>
        ///// <returns></returns>
        //public virtual Task<ResponseModel<float>> ExchangeCode(string vCode)
        //{
        //    throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        //}

        /// <summary>
        /// 第三方支付平台（简单）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="phone"></param>
        /// <param name="notifyUrl"></param>
        /// <param name="pageUrl"></param>
        /// <returns></returns>
        public virtual Task<ResponseModel<string>> PayToWechat(ParkFeeOrder order, string phone, string notifyUrl, string pageUrl)
        {
            throw new CustomException(Code.CodeEnum.ThirdPartyIsNotSupport.GetValue(), Code.CodeEnum.ThirdPartyIsNotSupport.GetDesc());
        }

        /// <summary>
        /// 处理返回
        /// </summary>
        /// <param name="err"></param>
        /// <param name="res"></param>
        /// <param name="result"></param>
        public void HandleRes(string err, dynamic res, ResponseModel<ParkExternCall> result)
        {
            if (res.Code != Code.CodeEnum.ParkError.GetValue())
                res.Code = string.IsNullOrWhiteSpace(err) ? 1 : err.IndexOf("接口异常：") > -1 ? Code.CodeEnum.ResAnalysisError.GetValue() : Code.CodeEnum.FromResError.GetValue();
            res.Message = err.Replace("接口异常：", "");
            SetResExtention(res, result);
        }

        /// <summary>
        /// 设置返回扩展
        /// </summary>
        public void SetResExtention(dynamic res, ResponseModel<ParkExternCall> result)
        {
            if (result != null && result.Data != null)
            {
                res.Extension = new Raven.Rpc.IContractModel.KeyValue<string, string>[]
               {
                   new Raven.Rpc.IContractModel.KeyValue<string, string>("ResContentType", result.Data.ResContentType),
                   new Raven.Rpc.IContractModel.KeyValue<string, string>("ThirdPartyResponse", result.Data.Response),
                   new Raven.Rpc.IContractModel.KeyValue<string, string>("ThirdPartyRequestUrl", result.Data.Url),
                   new Raven.Rpc.IContractModel.KeyValue<string, string>("ThirdPartyRequestType", result.Data.RequestType),
                   new Raven.Rpc.IContractModel.KeyValue<string, string>("ThirdPartyRequestContent", result.Data.Request)
                }.ToList();
            }
        }

        #region 车牌处理
        /// <summary>
        /// 车牌处理(过滤车牌头)
        /// </summary>
        /// <param name="plateNo"></param>
        /// <returns></returns>
        public string DealPlateNo(string plateNo)
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < plateNo.Length; i++)
            {
                if (plateNo[i] < 0x4e00 || plateNo[i] > 0x9fa5)
                {
                    sb.Append(plateNo[i]);
                }
            }

            return sb.ToString();
        }
        #endregion

    }
}
