using MallCoo.Framework.MongoDB;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class WeixinOpenConfigRepo : MallBaseRepositoryAsync_Mongo<GeneralEntity.WeixinOpenConfig, long>
    {
        /// <summary>
        /// 获取最后一条
        /// </summary>
        /// <param name="appid"></param>
        /// <param name="mid"></param>
        /// <returns></returns>
        public Task<GeneralEntity.WeixinOpenConfig> Get(string appid)
        {
            return base.GetAsync(filterExp: x => x.AppID == appid, sortExp: t => t.ID, sortType: SortType.Descending);
            //var cursor = GetList(x => x.AppID == appid, sortExp:t => new { t.ID },sortType: MongoDB.Repository.SortType.Descending, limit: 1);
            //long count = cursor.Count();
            //if (count > 0)
            //{
            //    return cursor.ToList().Last();
            //}

            //return null;
        }
    }
}
