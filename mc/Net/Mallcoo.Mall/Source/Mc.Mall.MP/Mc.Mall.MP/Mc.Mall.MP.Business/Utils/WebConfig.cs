using System.Configuration;

namespace Mc.Mall.MP.Business.Utils
{
    internal class WebConfig
    {
        private static string _EnvironmentType = ConfigurationManager.AppSettings[nameof(EnvironmentType)];


        /// <summary>
        /// 配置环境
        /// </summary>
        public static string EnvironmentType
        {
            get
            {
                return _EnvironmentType;
            }
        }
        /// <summary>
        /// 测试-t，预览发布-p，正式空字符串
        /// </summary>
        public static string EnvironmentDomainFlag
        {
            get
            {
                var flag = "-t";
                if (EnvironmentType == "1")
                {
                    flag = "-p";
                }
                else if (EnvironmentType == "2")
                {
                    flag = "";
                }
                return flag;
            }
        }

    }
}
