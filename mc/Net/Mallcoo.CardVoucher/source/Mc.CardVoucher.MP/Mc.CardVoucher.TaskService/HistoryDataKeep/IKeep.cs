using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.TaskService.HistoryDataKeep
{
    interface IKeep
    {
        /// <summary>
        /// 开始处理
        /// </summary>
        /// <returns></returns>
        Task Doit();
    }

    /// <summary>
    /// 数据切割-历史数据留存
    /// </summary>
    interface IKeep<TEntity> : IKeep
    {
        /// <summary>
        /// 获取需要分割的数据集合
        /// </summary>
        /// <returns></returns>
        Task<List<TEntity>> GetList();

        /// <summary>
        /// 保存需要分割的数据集合到留存表中
        /// </summary>
        /// <param name="list"></param>
        /// <returns></returns>
        Task Keep(List<TEntity> list);

        /// <summary>
        /// 根据Key在原始表中去删除已经留存的数据
        /// </summary>
        /// <param name="keyList"></param>
        /// <returns></returns>
        Task Remove(List<TEntity> list);
    }
}
