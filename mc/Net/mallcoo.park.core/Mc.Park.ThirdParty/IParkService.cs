
using Mc.Park.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.ThirdParty
{
    /// <summary>
    /// 三方服务接口
    /// </summary>
    public interface IParkService
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        long MallID { get; set; }

        ///// <summary>
        ///// 商场列表
        ///// </summary>
        //List<long> MallIDList { get; set; }

        /// <summary>
        /// 接口配置
        /// </summary>
        InterfaceConfig Config { get; set; }

        /// <summary>
        /// 停车加密密钥
        /// </summary>
        string ParkEncryptKey { get; set; }

        /// <summary>
        /// 付费加密密钥
        /// </summary>
        string ParkFeeEncryptKey { get; set; }

        /// <summary>
        /// 商户编号
        /// </summary>
        string MerchantId { get; set; }

        /// <summary>
        /// 唯一标识Token
        /// </summary>
        string Token { get; set; }

        /// <summary>
        /// 是否为正式环境
        /// </summary>
        bool IsProduct { get; set; }

        /// <summary>
        /// 执行Http调用
        /// </summary>
        /// <param name="method"></param>
        /// <param name="requestParams"></param>
        /// <returns></returns>
        Task<ResponseModel<string>> InvokeMethod(string method, List<string> requestParams);

        ///// <summary>
        ///// 获取停车场列表
        ///// </summary>
        ///// <returns></returns>
        //Task<ResponseModel<List<ParkingInfo>>> GetParkingLotList();

        ///// <summary>
        ///// 获取楼层列表
        ///// </summary>
        ///// <param name="parkId">默认为-1,查询所有停车场</param>
        ///// <returns></returns>
        //Task<ResponseModel<List<ParkingFloor>>> GetFloorList(int parkId = -1);

        ///// <summary>
        ///// 获取区域列表
        ///// </summary>
        ///// <param name="parkId"></param>
        ///// <param name="floorId">楼层id 0：查询指定停车场的所有楼层 >0: 查询指定楼层</param>
        ///// <returns></returns>
        //Task<ResponseModel<List<ParkingArea>>> GetAreaList(int parkId = 1, int floorId = 0);

        #region 车位预定（天河城定制）
        /// <summary>
        /// 获取历史预约车位记录
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        Task<ResponseModel<List<CarPlaceHistory>>> GetCarPlaceHistory(string plateNo, string parkId = "-1");

        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="parkId"></param>
        /// <returns></returns>
        Task<ResponseModel<NoCarplaceList>> GetCarPlaceList(string plateNo, string parkId = "-1");

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="orderNo"></param>
        /// <returns></returns>
        Task<ResponseModel<bool>> BookCarPlace(string orderNo);
        #endregion

        #region 车位预定1.0
        /// <summary>
        /// 获取推荐的空车位列表
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="carPlaceNum"></param>
        /// <returns></returns>
        Task<ResponseModel<List<NoCarplaceList>>> GetCarPlaceList(string parkId = "-1", int carPlaceNum = 1);

        /// <summary>
        /// 车位预定
        /// </summary>
        /// <param name="spaceNo"></param>
        /// <param name="plateNo"></param>
        /// <param name="beginTime"></param>
        /// <param name="endTime"></param>
        /// <param name="parkId"></param>
        /// <param name="userName"></param>
        /// <returns></returns>
        Task<ResponseModel<bool>> BookCarPlace(string spaceNo, string plateNo, string beginTime, string endTime, string parkId = "-1", string userName = "");
        #endregion

        /// <summary>
        /// 获取车位状态
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="floorId">楼层id 0：查询指定停车场的所有楼层 >0: 查询指定楼层 / 第三方楼层名称</param>
        /// <returns></returns>
        Task<ResponseModel<List<ParkingSpaceStatus>>> GetSpaceInfo(int parkId = 1, string floorId = "-1");

        /// <summary>
        /// 获取空余车位数
        /// </summary>
        /// <param name="parkId">车场ID(该参数为-1时,查询所有停车场)</param>
        /// <param name="floorId">楼层ID ( >0: 查询指定楼层的空余车位数0：查询所有楼层的空余车位数(分组)-1：不使用楼层作为条件来分组显示；)</param>
        /// <param name="areaId">分区ID ( >0：查询指定区域的空余车位数0：查询所有区域的空余车位数(分组)-1：不使用区域作为条件来分组显示；)</param>
        /// <returns></returns>
        Task<ResponseModel<List<FreeSpaceNumInfo>>> GetFreeSpaceNum(string parkId = "-1", int floorId = -1, int areaId = -1);

        ///// <summary>
        ///// 精确找车
        ///// </summary>
        ///// <param name="mid"></param>
        ///// <param name="parkId"></param>
        ///// <param name="plateNo"></param>
        ///// <returns></returns>
        //Task<ResponseModel<CarLocInfo>> GetCarLocInfo(long mid, int parkId, string plateNo);

        /// <summary>
        /// 模糊找车
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        Task<ResponseModel<List<CarLocInfo>>> GetCarLocInfoList(string parkId, string plateNo, int pageIndex = 1, int pageSize = 4);

        /// <summary>
        /// 查询停车费
        /// </summary>
        /// <param name="plateNo"></param>
        /// <param name="cardNo"></param>
        /// <param name="memberMobile"></param>
        /// <param name="freeMinutes"></param>
        /// <param name="freeAmount"></param>
        /// <param name="memberCardID"></param>
        /// <returns></returns>
        Task<ResponseModel<ParkingFeeInfo>> GetParkingPaymentInfo(string plateNo, string barcode, string cardNo, string memberCardID = "", string memberCardNo = "", string memberMobile = "", int freeMinutes = 0, double freeAmount = 0, string couponId = "", string parkId = "-1");

        /// <summary>
        /// 支付停车费
        /// </summary>
        /// <param name="order">订单</param>
        /// <returns></returns>
        Task<ResponseModel<bool>> PayParkingFee(Entity.ParkFeeOrder order);

        /// <summary>
        /// 车场流量
        /// </summary>
        /// <param name="parkId"></param>
        /// <param name="startTime"></param>
        /// <param name="endTime"></param>
        /// <returns></returns>
        Task<ResponseModel<ParkTrafficInfo>> GetTraffic(string parkId, string startTime, string endTime);

        ///// <summary>
        ///// 查询已绑定的车牌
        ///// </summary>
        ///// <param name="cardNo">会员卡号</param>
        ///// <returns></returns>
        //Task<ResponseModel<List<string>>> QueryPassport(string cardNo);

        ///// <summary>
        ///// 绑定车牌
        ///// </summary>
        ///// <param name="cardNo">会员卡号</param>
        ///// <param name="plateNo">车牌号</param>
        ///// <param name="vipName">用户名</param>
        ///// <param name="desc">描述</param>
        ///// <returns></returns>
        //Task<ResponseModel<bool>> AddPassport(string cardNo, string plateNo, string vipName, string desc = "APP绑定");

        ///// <summary>
        ///// 查询兑换码抵扣金额
        ///// </summary>
        ///// <param name="vCode"></param>
        ///// <returns></returns>
        //Task<ResponseModel<float>> ExchangeCode(string vCode);

        /// <summary>
        /// 第三方支付平台（停简单）
        /// </summary>
        /// <param name="order"></param>
        /// <param name="phone"></param>
        /// <param name="notifyUrl"></param>
        /// <param name="pageUrl"></param>
        /// <returns></returns>
        Task<ResponseModel<string>> PayToWechat(Entity.ParkFeeOrder order, string phone, string notifyUrl, string pageUrl);
    }
}
