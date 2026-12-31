using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    /// <summary>
    /// 猫酷接口返回类
    /// </summary>
    public class MallcooResponseParkingModel : ResponseModelWithMessage
    {

    }
    public class MallcooResponseParkingEnterModel : MallcooResponseParkingModel, ILogModel
    {
        public string GetLogTitle()
        {
            return "猫酷开放平台车辆入场接口返回结果";
        }
    }
    public class MallcooResponseParkingExitModel : MallcooResponseParkingModel, ILogModel
    {
        public string GetLogTitle()
        {
            return "猫酷开放平台车辆出场接口返回结果";
        }
    }
}