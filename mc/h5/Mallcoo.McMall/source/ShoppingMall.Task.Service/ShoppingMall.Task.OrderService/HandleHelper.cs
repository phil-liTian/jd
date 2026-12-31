using ShoppingMall.Web.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.OrderService
{
    /// <summary>
    /// 所有继承Handle 抽象类 初始化 
    /// </summary>
    public static class HandleHelper
    {
        private static List<Handle> handles = null;
        
        /// <summary>
        /// 启动任务
        /// </summary>
        public static void Run()
        {
            handles = InstanceHelper.GetInstances<Handle>();
            handles.ForEach(x => { x.Run(); });
        }
        /// <summary>
        /// 停止任务
        /// </summary>
        public static void Stop()
        {
            ///防止发布的时候 服务已经停止 不做判断会报错
            if (handles==null||handles.Count==0) {
                handles = InstanceHelper.GetInstances<Handle>();
            }
            handles.ForEach(x => { x.Stop(); });
        }
    }
}
