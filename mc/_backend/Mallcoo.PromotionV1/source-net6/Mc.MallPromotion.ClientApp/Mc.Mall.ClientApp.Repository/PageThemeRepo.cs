using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    public class PageThemeRepo : MallSPBaseRepository_Mongo<PageTheme, long>
    {
        public async Task<PageTheme> GetThemeCss(long mallID)
        {
            var filter = Filter.And(Filter.Eq(nameof(PageTheme.MallID), mallID), Filter.Eq(nameof(PageTheme.PublishState), 1), Filter.Eq(nameof(PageTheme.Status), Status.Normal));
            return await GetAsync(filter);
        }
    }
}
