using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 多个商场公用同一个微信公众号
    /// </summary>
    public class WeixinShareAppRepo: MallSPBaseRepository_Mongo<WeixinShareApp,long>
    {
        /// <summary>
        /// 根据MIDList获取 list
        /// </summary>
        /// <param name="midList"></param>
        /// <returns></returns>
        public async Task<List<WeixinShareApp>> GetListByMallIDList(List<long> midList)
        {
            var filter = Filter.Where(x => midList.Contains(x.AppMallID) && x.Status == Enum.Status.Normal);
            return await GetListAsync(filter);
        }
    }
}
