using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using ShoppingMall.Web.Util;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.TaskExport
{
    public static class TaskExportFactory
    {
        /// <summary>
        /// 需要调用的业务集合
        /// </summary>
        private readonly static List<ITaskExportBusiness> callList = ObjectFactory.GetInsByInterface<ITaskExportBusiness>();

        private static ConcurrentDictionary<DownLoadType, ITaskExportBusiness> callDic = new ConcurrentDictionary<DownLoadType, ITaskExportBusiness>();

        private static void Init()
        {
            if (callDic.Count > 0)
            {
                return;
            }

            foreach (ITaskExportBusiness call in callList)
            {
                callDic.TryAdd(call.GetDownLoadType(), call);
            }
        }


        public static async Task<JobResponse<string>> Call(DownLoadTask task)
        {
            Init();

            if (!callDic.ContainsKey(task.DownLoadType))
            {
                return JobResponse<string>.Bad(null, "未找到对应类型的处理程序");
            }

            return await callDic[task.DownLoadType].Export(task);
        }
    }
}
