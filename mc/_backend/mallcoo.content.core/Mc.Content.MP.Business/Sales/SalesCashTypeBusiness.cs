using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.MP.Repository.Sales;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.MP.Business.Sales
{
    public class SalesCashTypeBusiness
    {
        public static readonly string Name = "现金";
        private static SalesCashTypeRepo repository
        {
            get
            {
                return RepositoryContainer.Resolve<SalesCashTypeRepo>();
            }
        }

        public static async Task<SalesCashType> GetAsync(long id)
        {
            return await repository.GetAsync(id);
        }

        public static async Task<List<SalesCashType>> GetAllListAsync(long mallID)
        {
            return await repository.GetAllListAsync(mallID);
        }

        public static async Task<SalesCashType> GetByNameAsync(long mallID, string name)
        {
            if (string.IsNullOrEmpty(name))
                return null;
            return await repository.GetByNameAsync(mallID, name);
        }

        public static async Task<bool> InsertAsync(SalesCashType model)
        {
            var count = await repository.GetCountAsync(model.MallID);
            if (count >= 10)
                throw new Exception("无法新增，最多仅能有10个分类");
            var entity = await GetByNameAsync(model.MallID, model.Name);
            if (entity != null)
                throw new Exception("类别名称已经存在");
            return await repository.InsertAsync(model);
        }

        public static async Task<bool> UpdateAsync(SalesCashType model)
        {
            var entity = await GetByNameAsync(model.MallID, model.Name);
            if (entity != null && entity.ID != model.ID)
                throw new Exception("类别名称已经存在");
            return await repository.UpdateAsync(model);
        }

        public static async Task<bool> ChangeStatusAsync(long id, Mall.Enum.Status status)
        {
            var entity = await GetAsync(id);
            if (entity != null && entity.IsDefault && !entity.Name.Equals(Name))
            {
                entity = await GetByNameAsync(entity.MallID, Name);
                entity.IsDefault = true;
                await UpdateAsync(entity);
            }
            return await repository.ChangeStatusAsync(id, status);
        }

        public static async Task<bool> SetDefaultAsync(long mallID, long id)
        {
            var list = await GetAllListAsync(mallID);
            if (list.Any())
            {
                foreach (var item in list)
                {
                    await repository.SetDefaultAsync(item.ID, false);
                }
            }
            return await repository.SetDefaultAsync(id, true);
        }

        public static async Task InitData(long mallID, long creatorID, string creator)
        {
            var list = await GetAllListAsync(mallID);
            if (list != null && list.Count() > 0)
                return;
            List<SalesCashType> modelList = new List<SalesCashType>();
            modelList.Add(new SalesCashType
            {
                Name = "现金",
                IsDefault = true,
            });
            modelList.Add(new SalesCashType
            {
                Name = "支付宝"
            });
            modelList.Add(new SalesCashType
            {
                Name = "微信支付"
            });
            foreach (var item in modelList)
            {
                item.MallID = mallID;
                item.CreatorID = item.UpdatorID = creatorID;
                item.Creator = item.Creator = creator;
                await InsertAsync(item);
            }
        }
    }
}
