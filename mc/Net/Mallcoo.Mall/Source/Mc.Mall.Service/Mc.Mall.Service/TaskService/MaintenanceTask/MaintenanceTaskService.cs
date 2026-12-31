using Mc.Mall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.TaskService.MaintenanceTask
{
    public class MaintenanceTaskService
    {
        #region 仓储
        /// <summary>
        /// 维保仓储
        /// </summary>
        private static MaintenanceRepo maintenanceRepo
        {
            get
            {
                return MongoDB.Repository.RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }
        #endregion

        /// <summary>
        /// 执行方法
        /// </summary>
        public async static Task ExcuteJob()
        {
            //获取当前时间的天数
            var dayNumber= Mc.Util.TimeHelper.GetDaysNumber();
            //获取list数据
            var excuteList = await maintenanceRepo.GetList(executeTime: dayNumber);
            if(excuteList!=null && excuteList.Count > 0)
            {
                foreach(var item in excuteList)
                {
                    if(item.Status== Enum.MaintenanceStatus.Normal)
                    {
                        //如果是正常状态 则更改为已过期
                        await maintenanceRepo.ModifyNormal(entity: item, executeTime: dayNumber);
                    }
                    else if(item.Status== Enum.MaintenanceStatus.Delayed)
                    {
                        //如果是已延期则更改为已停用
                        await maintenanceRepo.ModifyDelayed(entity: item, executeTime: dayNumber);
                    }
                }
            }
        }




    }
}
