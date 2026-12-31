using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Business.ThirdPartyCenter
{
    /// <summary>
    /// 业务配置节点
    /// </summary>
    public static class BusinessSetting
    {
        /// <summary>
        /// 
        /// </summary>
        private static string EnvType = "";
        static BusinessSetting()
        {
            Initialize();
        }
        /// <summary>
        /// 初始化
        /// </summary>
        private static void Initialize()
        {
            // 环境变量
            string evt = System.Configuration.ConfigurationManager.AppSettings["EnvironmentType"];
            switch (evt)
            {
                case "0": // 测试preValue
                    EnvType = ".pre";
                    break;
                case "1": // 预生产环境peValue
                    EnvType = ".preprd";
                    break;
                case "2": // 生产环境prdValue
                    EnvType = ".prd";
                    break;
                default:
#if DEBUG
                    EnvType = ".pre";
                    break;
#else
                    throw new Exception("EnvironmentType环境类型变量错误");
#endif
            }

            //数据

            _settingDic = new Dictionary<string, SettingModel>();
            //_agentDic = new Dictionary<long, string>();
            string file = System.Web.HttpRuntime.AppDomainAppPath + "/BusinessSetting" + EnvType + ".json";
            if (!File.Exists(file))
            {
                return;
            }
            var content = File.ReadAllText(file);

            if (content != null)
            {
                JObject jo = JObject.Parse(content);
                var malllist = jo.Value<JArray>("MallList");
                foreach (var jt in malllist)
                { 
                    long mallID = 0;
                    JObject mall = (JObject)jt;
                    mallID = mall.Value<long>("MallID");
                    var modules = jo.Value<JArray>("Modules");
                    foreach (var mo in modules)
                    {
                        SettingModel sm = new SettingModel();
                        JObject jmo = (JObject)mo;
                        sm.Name = jmo.Value<string>("Name");
                        sm.Url = jmo.Value<string>("Url");
                        string key = mallID + sm.Name;
                        _settingDic.Add(key, sm);
                    }
                }
            }
        }

        private static Dictionary<string, SettingModel> _settingDic;
        public static Dictionary<string, SettingModel> SettingDic
        {
            get { return _settingDic; }
        }

        //private static Dictionary<long, string> _agentDic;
        //public static Dictionary<long, string> AgentDic
        //{
        //    get { return _agentDic; }
        //}



        public class SettingModel
        {
            #region 配置属性
            /// <summary>
            /// 业务名称
            /// </summary>
            public string Name { get; set; }
            /// <summary>
            /// 业务地址
            /// </summary>
            public string Url { get; set; }
            #endregion
        }
    }
}

