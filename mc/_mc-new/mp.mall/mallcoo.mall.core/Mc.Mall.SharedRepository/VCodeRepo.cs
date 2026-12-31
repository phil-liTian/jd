using Mc.Mall.Enum;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class VCodeRepo : VCodeBaseRepository_Mongo<GeneralEntity.VCodeInfo, string>
    {
        public async Task Add(string vCode, string keyword, int type, MobileType scene, long mallId, bool result = true, int tryCount = 0)
        {
            await InsertAsync(new GeneralEntity.VCodeInfo() { VCode = vCode, KeyWord = keyword, Type = type, Scene = scene, MallID = mallId, Result = result, TryCount = tryCount });
        }

        //public async Task<GeneralEntity.VCodeInfo> QueryCS(string vCode, string keyword, int type, MobileType scene, long mallId)
        //{
        //    var filter = Filter.And(Filter.Where(v => v.KeyWord.Equals(keyword) && v.Type == type && v.Scene == scene && v.MallID == mallId && v.ExpiredTime >= DateTime.Now && !v.IsVerified && v.TryCount < 5 && v.Result), Builders<GeneralEntity.VCodeInfo>.Filter.Regex(v => v.VCode, new BsonRegularExpression(vCode, "i"))); ;
        //    return await GetAsync(filter);
        //}

        public async Task<GeneralEntity.VCodeInfo> Query(string keyword, int type, MobileType scene, long mallId)
        {
            var filter = Filter.Where(v => v.KeyWord.Equals(keyword) && v.Type == type && v.Scene == scene && v.MallID == mallId && v.Result); ;

            return await GetAsync(filter, null, Sort.Descending(v => v.CreateTime),readPreference:ReadPreference.PrimaryPreferred);
        }

        public async Task UpdateTryCountAndStatus(string id, bool passedVerification = false)
        {
            var update = Builders<GeneralEntity.VCodeInfo>.Update.Inc(v => v.TryCount, 1);
            if (passedVerification)
            {
                var updateIsVerified = Builders<GeneralEntity.VCodeInfo>.Update.Set(v => v.IsVerified, true);
                update = Builders<GeneralEntity.VCodeInfo>.Update.Combine(update, updateIsVerified);
            }
            var filter = Filter.Where(v => v.ID.Equals(id));

            await base.UpdateOneAsync(filter, update,writeConcern:WriteConcern.W1);
        }

        public async Task<GeneralEntity.VCodeInfo> GetByKeyword(string keyword)
        {
            var filter = Filter.Where(v => v.KeyWord.Equals(keyword) && v.Result); ;

            return await GetAsync(filter);
        }
    }
}
