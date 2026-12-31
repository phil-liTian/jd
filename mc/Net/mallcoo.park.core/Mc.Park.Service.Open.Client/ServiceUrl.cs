using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.Open.Client
{
    /// <summary>
    /// 接口地址
    /// </summary>
    internal class ServiceUrl
    {
        #region 开放接口
        /// <summary>
        /// 根据车牌获取车场用户
        /// </summary>
        internal const string GetParkUserByPlateNo = "ParkOpen/GetParkUserByPlateNo";

        /// <summary>
        /// 入场通知
        /// </summary>
        internal const string EnterInfoNotify = "ParkOpen/EnterInfoNotify";

        /// <summary>
        /// 寻车
        /// </summary>
        internal const string GetCarLocToOpen = "ParkOpen/GetCarLocToOpen";

        /// <summary>
        /// 查费
        /// </summary>
        internal const string GetParkFeeToOpen = "ParkOpen/GetParkFeeToOpen";

        /// <summary>
        /// 缴费代扣
        /// </summary>
        internal const string PayOrder = "ParkOpen/PayOrder";

        /// <summary>
        /// 出场通知
        /// </summary>
        internal const string ExitInfoNotify = "ParkOpen/ExitInfoNotify";

        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        internal const string GetMemberInfo = "ParkOpen/GetMemberInfo";

        /// <summary>
        /// 根据车牌获取会员信息
        /// </summary>
        internal const string GetMemberCardNo = "ParkOpen/GetMemberCardNo";

        /// <summary>
        /// 获取会员权益
        /// </summary>
        internal const string GetMemberRight = "ParkOpen/GetMemberRight";

        /// <summary>
        /// 核销会员权益
        /// </summary>
        internal const string UseMemberRight = "ParkOpen/UseMemberRight";

        /// <summary>
        /// 检查用户是否绑定该车牌
        /// </summary>
        internal const string CheckUserBindCar = "ParkOpen/CheckUserBindCar";

        /// 获取用户绑定的车牌
        /// </summary>
        internal const string GetUserBindCarList = "ParkOpen/GetUserBindCarList";

        /// <summary>
        /// 获取会员权益 (定制：仁恒置地)
        /// </summary>
        internal const string GetDzMemberRight = "DzDiscount/GetMemberRight";

        /// <summary>
        /// 核销会员权益 (定制：仁恒置地)
        /// </summary>
        internal const string UseDzMemberRight = "DzDiscount/UseMemberRight";

        /// <summary>
        /// 根据订单号查询订单详情
        /// </summary>
        internal const string OrderQuery = "ParkOpen/OrderQuery";
        #endregion
    }
}
