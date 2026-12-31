using System;
using System.Collections.Generic;

namespace Mc.Custom.WeiXin
{
    public partial class McOpenApi
    {
        #region 初始化

        private static McOpenApi _instance = null;

        /// <summary>
        /// 接口地址
        /// </summary>
        private static string APIUrl { get; set; }

        #endregion

        #region 获取实例

        /// <summary>
        /// 获取实例
        /// </summary>
        public static McOpenApi GetInstance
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
        private McOpenApi(string apiUrl)
        {
            APIUrl = apiUrl;
        }

        #endregion

        #region 客户端初始化

        /// <summary>
        /// 客户端初始化
        /// </summary>
        /// <param name="apiUrl">接口地址【默认值为：https://openapi10.mallcoo.cn/】 </param>
        public static void Init(string apiUrl = "https://openapi10.mallcoo.cn/")
        {
            _instance = new McOpenApi(apiUrl);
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