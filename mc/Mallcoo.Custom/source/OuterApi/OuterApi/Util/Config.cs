using System.Configuration;

namespace OuterApi.Util
{
    /// <summary>
    /// 配置类
    /// </summary>
    public static class Config
    {
        public static readonly string SystemID = "Custom_OuterApi";
        public static readonly string SystemName = "定制OuterApi";
        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return ConfigurationManager.AppSettings["EnvironmentType"];
            }
        }
        public static string LogPath
        {
            get { return ConfigurationManager.AppSettings["LogPath"]; }
        }
        public static string MallcooEnterUrl
        {
            get { return ConfigurationManager.AppSettings["MallcooEnter"]; }
        }
        public static string MallcooExitUrl
        {
            get { return ConfigurationManager.AppSettings["MallcooExit"]; }
        }
        public static string AppID
        {
            get { return ConfigurationManager.AppSettings["AppID"]; }
        }
        public static string PublicKey
        {
            get { return ConfigurationManager.AppSettings["PublicKey"]; }
        }
        public static string PrivateKey
        {
            get { return ConfigurationManager.AppSettings["PrivateKey"]; }
        }
        public static string APIUrl
        {
            get { return ConfigurationManager.AppSettings["APIUrl"]; }
        }
        public static string Outer_API
        {
            get { return ConfigurationManager.AppSettings["Outer_API"]; }
        }
        public static string Custom_API
        {
            get { return ConfigurationManager.AppSettings["Custom_API"]; }
        }
        public static string UserCenterService
        {
            get { return ConfigurationManager.AppSettings["UserCenterService"]; }
        }
        public static string OpService
        {
            get { return ConfigurationManager.AppSettings["OpService"]; }
        }
        public static string TracingLogKafkaBroker
        {
            get
            {
                return ConfigurationManager.AppSettings["TracingLogKafkaBroker"];
            }
        }

        public static string MC_OpenPlatform_API
        {
            get
            {
                return ConfigurationManager.AppSettings["MC_OpenPlatform_API"];
            }
        }

        public static string WeBank_API
        {
            get
            {
                return ConfigurationManager.AppSettings["WeBank_API"];
            }
        }

        public static string Mall_Service
        {
            get
            {
                return ConfigurationManager.AppSettings["Mall_Service"];
            }
        }

        public static string CardVoucherService
        {
            get
            {
                return ConfigurationManager.AppSettings["CardVoucherService"];
            }
        }

        public static string BI_OpenAPI
        {
            get
            {
                return ConfigurationManager.AppSettings["BI_OpenAPI"];
            }
        }

        public static string CustomV3_Service
        {
            get
            {
                return ConfigurationManager.AppSettings["CustomV3_Service"];
            }
        }

        public static string IMSSend
        {
            get
            {
                return ConfigurationManager.AppSettings["IMSSend"];
            }
        }

        public static string Invoicecenter_Api
        {
            get
            {
                return ConfigurationManager.AppSettings["InvoicecenterApi"];
            }
        }


        public static string GetEnvValue(string testvalue, string productvalue, string simulationvalue = "")
        {
            if (EnvironmentType == "0")
            {
                return testvalue;
            }
            else if (productvalue == "2")
            {
                return productvalue;
            }
            else
            {
                return simulationvalue;
            }
        }
    }
}