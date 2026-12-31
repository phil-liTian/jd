using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service
{
    public static class ConfigUtil
    {
        /// <summary>
        /// 设定订单过期时间，原为5分钟，现统一换成6分钟（现暂时改成5分钟，用来测试） by wulefu 2018-01-15
        /// </summary>
        public static readonly int ExpireMinutes = 6;

        public static readonly int EnvironmentType = string.IsNullOrEmpty(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]) ? 0 :
            int.Parse(Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"]);

        public static string APIURL = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["EnvironmentType"];

        public static string IsNotifyPark= Mallcoo.AspNetCore.ConfigurationManager.AppSettings["IsNotifyPark"];

        public static readonly int Invoice_ExpireMinutes = 20;//发票中心过期时间设置 20

        public static readonly int FixInfoDays = 2;

        public static readonly string RabbitMQ_Connection = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["RabbitMQ:Connection"];
        public const string RabbitMq_EnterOrExitNotify_RouteKey = "park.enterOrExitNotify";
        public const string RabbitMq_EnterOrExitNotify = "enterOrExitNotify"; 
        public const string RabbitMq_PayParkFee_RouteKey = "park.payParkFee";
        public const string RabbitMq_PayParkFee = "payParkFee";
        //public const string RabbitMq_PayOrder_RouteKey = "park.payOrder";
        //public const string RabbitMq_PayOrder = "payOrder";
        //public const string RabbitMq_ExitNotify_RouteKey = "park.exitNotify";
        //public const string RabbitMq_ExitNotify = "exitNotify";
        public const string RabbitMq_BindCar_RouteKey = "park.bindCar";
        public const string RabbitMq_BindCar = "bindCar";
        //public const string RabbitMq_UnBindCar_RouteKey = "park.unBindCar";
        //public const string RabbitMq_UnBindCar = "unBindCar";

        public static string ParkDiscountServiceURL = Mallcoo.AspNetCore.ConfigurationManager.AppSettings["ParkDiscountServiceUrl"]; 
    }

}
