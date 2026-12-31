using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace OuterApi.Services
{
    public partial class BlueCardService
    {
        private static BlueCardService _instance = null;
        public static BlueCardService GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行BlueCardService.Init初始化方法");
                }
                return _instance;
            }
        }
        static BlueCardService()
        {
            Init();
        }
        public static void Init()
        {
            _instance = new BlueCardService();
        }
    }
}