using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.McOpenAPI
{
    public partial class McOpenAPI10Client
    {
        #region 初始化

        private static McOpenAPI10Client _instance = null;

        /// <summary>
        /// 接口地址
        /// </summary>
        private static string APIUrl { get; set; }

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static McOpenAPI10Client GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        #endregion



        #region 构造函数

        /// <summary>
        /// 默认构造函数
        /// </summary>
        /// <param name="apiUrl">接口地址</param>
        private McOpenAPI10Client(string apiUrl)
        {
            APIUrl = apiUrl;
            serializerSettings = new Newtonsoft.Json.JsonSerializerSettings()
            {
                DateFormatString = "yyyy-MM-dd HH:mm:ss"
            };
        }

        #endregion

        #region 客户端初始化

        /// <summary>
        /// 客户端初始化
        /// </summary>
        /// <param name="apiUrl">接口地址/param>
        public static void Init(string apiUrl)
        {
            _instance = new McOpenAPI10Client(apiUrl);
        }

        ///// <summary>
        ///// 自动初始化
        ///// </summary>
        //static McOpenApi()
        //{
        //    Init();
        //}

        #endregion
    }
}