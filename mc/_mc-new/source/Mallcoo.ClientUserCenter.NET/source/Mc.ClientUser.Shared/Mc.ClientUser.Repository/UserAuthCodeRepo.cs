using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    using M = UserAuthCode;
    public class UserAuthCodeRepo : ClientUserBaseRepository_Mongo<M, long>
    {
        public async Task<M> CreateAsync(long mallID, string mobile)
        {
            var model = new M()
            {
                MallID = mallID,
                Mobile = mobile,
                AuthCode = Guid.NewGuid().ToString("N"),
                ExpiredTime = DateTime.Now.AddMinutes(15)
            };
            await InsertAsync(model, WriteConcern.Acknowledged);
            return model;
        }

        public async Task<M> GetAsync(long mallID, string authCode)
            => await GetAsync(x => x.MallID == mallID && x.AuthCode == authCode, readPreference: ReadPreference.PrimaryPreferred);

        public async Task<M> UsedAsync(long mallID, string authCode)
        {
            var model = await FindOneAndUpdateAsync(x =>
                    x.MallID == mallID &&
                    x.AuthCode == authCode &&
                    x.Status == Status.Normal &&
                    x.ExpiredTime >= DateTime.Now,
                Update.Set(x => x.Status, Status.Deleted)
                    .Set(x => x.UsedTime, DateTime.Now)
                    .Set(x => x.UpdateTime, DateTime.Now), writeConcern: WriteConcern.Acknowledged);
            return model;
        }
    }
}