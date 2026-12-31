using Mc.Tuan.Entity;
using Mc.Tuan.Entity.TaskModel;
using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    public interface IEnterpriseConfigRepository
    {
        Task<EnterpriseConfig> GetConfig(long mallId, long configId = 0, GoodsJoinType type = GoodsJoinType.None);
        /// <summary>
        /// 查询导出数据
        /// </summary>
        /// <param name="model"></param>
        /// <param name="pageIndex"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        Task<List<EnterpriseConfig>> GetConfigListByQueryModel(EnterpriseConfigQueryModel model, int pageIndex, int limit);


        /// <summary>
        /// 获取有效的全部团购企微配置
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageLocationType"></param>
        /// <returns></returns>
        Task<EnterpriseConfig> GetAllTuanConfig(long mallId, PageLocationType pageLocationType);

    }
}
