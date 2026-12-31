using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购商品仓储
    /// </summary>
    public interface IGoodsInfoRepository
    {
        /// <summary>
        /// 查询团购商品信息
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        Task<List<GoodsInfo>> GetGoodsInfosAsync(long tuanId);

        /// <summary>
        /// 同步查询查询团购商品信息
        /// </summary>
        /// <param name="tuanId"></param>
        /// <returns></returns>
        List<GoodsInfo> GetGoodsInfosSync(long tuanId);

        /// <summary>
        /// 获取所有的goods
        /// </summary>
        /// <param name="tuanIds"></param>
        /// <returns></returns>
        Task<List<GoodsInfo>> GetAllGoodsInfo(List<long> tuanIds);
    }
}
