using Mc.Custom.Entity;
using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// Icon
    /// </summary>
    public class IconBusiness
    {
        private static IconRepository iconRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<IconRepository>(); }
        }


        public static async Task<IconInfo> GetIconInfoById(long id)
        {
            return await iconRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }

        public static async Task Update(IconInfo model)
        {
            await iconRepository.UpdateOneAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(IconInfo model)
        {
            await iconRepository.InsertAsync(model);
        }

        public static async Task<Tuple<long, List<IconInfo>>> GetIconList(long mallId, Module? module, Status? status, string keyword, int pageIndex, int pageSize)
        {
            var filter = IconRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel);
            //if (module.HasValue)
            //{
            //    filter = IconRepository.Filter.And(filter, IconRepository.Filter.Where(e => e.Module == module));
            //}
            if (!string.IsNullOrEmpty(keyword))
            {
                filter = IconRepository.Filter.And(filter, IconRepository.Filter.Where(e => e.Name.Contains(keyword)));
            }
            if(status.HasValue)
            {
                filter = IconRepository.Filter.And(filter, IconRepository.Filter.Where(e => e.Status == status));
            }

            var count = await iconRepository.CountAsync(filter);
            var list = await iconRepository.GetListAsync(filter, sort: IconRepository.Sort.Descending(e => e.Order),limit:pageSize,skip:(pageIndex-1)*pageSize);
            return new Tuple<long, List<IconInfo>>(count, list);
        }

        public static async Task<bool> UpdateIconStatus(IconInfo keyword)
        {
            var filter = IconRepository.Filter.Where(e => e.ID == keyword.ID);
            var updator = Builders<IconInfo>.Update.Set(e => e.Status, keyword.Status)
                  .Set(e => e.IsDel, keyword.IsDel).Set(e => e.UpdateTime, keyword.UpdateTime)
                .Set(e => e.UpdatorID, keyword.UpdatorID).Set(e => e.Updator, keyword.Updator);
            return await iconRepository.FindOneAndUpdateAsync(filter, update: updator) != null;
        }
    }
}
