using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Mall;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.Mall
{
    /// <summary>
    /// CountryCode
    /// </summary>
    public class CountryCodeRepo : CustomBaseRepository_Mongo<CountryCode, long>
    {

        public async Task<CountryCode> GetCountryCodeByCode(string code)
        {
            return await base.GetAsync(Filter.Where(x => x.Code == code));
        }

        public async Task InsertCountryCode(CountryCode model)
        {
            await InsertAsync(model);
        }

        public async Task UpdateCountryCode(CountryCode model)
        {
            await UpdateOneAsync(Filter.Where(o => o.ID == model.ID), model);
        }
    }
}
