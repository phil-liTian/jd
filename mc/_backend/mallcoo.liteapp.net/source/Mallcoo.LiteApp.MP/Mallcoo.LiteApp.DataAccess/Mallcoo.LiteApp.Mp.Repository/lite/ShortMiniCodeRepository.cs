using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Business.Text;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Mp.Repository.lite
{

    [DependencyIoc(typeof(ShortMiniCodeRepository))]
    public  class ShortMiniCodeRepository : LiteAppBaseRepository_Mongo<ShortMiniCode, long>
    {
        /// <summary>
        /// 查询或者添加小程序短码
        /// </summary>
        /// <param name="shortMiniCode"></param>
        /// <returns></returns>
        public async Task<ShortMiniCode> AddShortMiniCode(ShortMiniCode shortMiniCode)
        {
            string hash = TextUtil.HashText(shortMiniCode.OrignText ?? "" + shortMiniCode.MallId.ToString());
            //先进行数据查询，如果可以查询出来直接返回，否则进行插入新数据
            var filter = Filter.Eq(nameof(ShortMiniCode.Hash), hash)
                & Filter.Eq(nameof(ShortMiniCode.MallId), shortMiniCode.MallId);
            var miniCodes = await this.GetListAsync(filter);
            if (miniCodes != null && miniCodes.Count > 0 && miniCodes.Any(l => l.OrignText == shortMiniCode.OrignText))
            {
                return miniCodes.First(l => l.OrignText == shortMiniCode.OrignText);
            }
            //插入新数据，FindOneAndUpdate不支持ID为long的
            shortMiniCode.CreateTime = DateTime.Now;
            shortMiniCode.Hash = hash;
            await this.InsertAsync(shortMiniCode);
            return shortMiniCode;
        }
    }
}
