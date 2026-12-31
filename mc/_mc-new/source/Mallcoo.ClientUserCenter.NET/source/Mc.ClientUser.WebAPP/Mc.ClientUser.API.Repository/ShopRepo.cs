using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Mc.ClientUser.API.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;

namespace Mc.ClientUser.API.Repository
{
    public class ShopRepo: MallSPBaseRepository_Mongo<Mc.Mall.Entity.Shop, long>
    {

        public async Task<List<Shop>> GetShopList(long? mallId, string name)
        {
            List<FilterDefinition<Shop>> fieldlist = new List<FilterDefinition<Shop>>();
            if (mallId.HasValue)
            {
                fieldlist.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }
            if (!string.IsNullOrEmpty(name))
            {
                name= Regex.Escape(name);//fix:传入的name需要进行转义，否则会报错，比如传入含有\\,(,[等
                fieldlist.Add(Filter.Or(Filter.Regex(x => x.Name, new BsonRegularExpression(new Regex($"{name}", RegexOptions.IgnoreCase))),
                   Filter.Regex(x => x.PinYin, new BsonRegularExpression(new Regex($"{name}", RegexOptions.IgnoreCase))),
                   Filter.Regex(x => x.SecondaryName, new BsonRegularExpression(new Regex($"{name}", RegexOptions.IgnoreCase)))));
                //fieldlist.Add(Filter.Regex(x=>x.Name, new BsonRegularExpression(new Regex($"{name}",RegexOptions.IgnoreCase))));
                // fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.Contains(name.ToLower())), Filter.Where(x => x.Name.Contains(name.ToUpper()))));
                //fieldlist.Add(Filter.Or(Filter.Where(x => x.Name.Contains(name)), Filter.Where(x => x.PinYin.Contains(name)), Filter.Where(x => x.SearchNum.Contains(name))));
            }
            fieldlist.Add(Filter.Eq(x => x.Status, Status.Normal));
            var filter = Filter.And(fieldlist);
            var list = await GetListAsync(filter);
            return list;

        }

    }
}
