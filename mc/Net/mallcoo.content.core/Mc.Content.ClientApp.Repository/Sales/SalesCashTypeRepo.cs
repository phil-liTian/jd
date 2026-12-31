using Mc.Content.BaseRepository.Mongo;
using Mc.Content.ClientApp.Service.ContractModel;
using Mc.Content.Entity.Sales;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using MongoDB.Bson;
using Mc.Mall.Enum;
using Mc.Content.Enum;

/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/20 16:13:04
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.Content.ClientApp.Repository
{
    public class SalesCashTypeRepo : ContentBaseRepository_Mongo<SalesCashType, long>
    {
        public async Task<List<SalesCashType>> Get(long mallID)
        {
            return await GetListAsync(Filter.Where(m => m.Status == Mall.Enum.Status.Normal && m.MallID == mallID), Projection.Include(m => m.Name).Include(m => m.ID).Include(m => m.IsRequire), Sort.Descending(m => m.IsDefault));
        }
    }
}
