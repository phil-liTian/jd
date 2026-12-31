using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Models
{
    /// <summary>
    /// 返回蓝卡接口数据类
    /// </summary>
    public class BlueCardResponseParkingModel : ResponseModel
    {
        public string status { get; set; }
        public string memo { get; set; }
        public BlueCardResponseParkingModel() { }
    }
    /// <summary>
    /// 返回给蓝卡入场接口
    /// </summary>
    public class BlueCardResponseParkingEnterModel : BlueCardResponseParkingModel, ILogModel
    {
        public BlueCardResponseParkingEnterModel()
        {
            status = "success";
            memo = "上传入场记录成功";
        }

        public string GetLogTitle()
        {
            return "返回给蓝卡车辆入场接口结果";
        }
    }
    /// <summary>
    /// 返回给蓝卡出场接口
    /// </summary>
    public class BlueCardResponseParkingExitModel : BlueCardResponseParkingModel, ILogModel
    {
        public BlueCardResponseParkingExitModel()
        {
            status = "success";
            memo = "上传出场记录成功";
        }

        public string GetLogTitle()
        {
            return "返回给蓝卡车辆出场接口结果";
        }
    }
}