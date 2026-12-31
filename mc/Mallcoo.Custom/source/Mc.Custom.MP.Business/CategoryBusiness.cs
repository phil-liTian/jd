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
    /// 分类
    /// </summary>
    public class CategoryBusiness
    {
        private static CategoryRepository categoryRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CategoryRepository>(); }
        }


        public static async Task<Category> GetFoucsPhotoById(long id)
        {
            return await categoryRepository.GetAsync(e=>e.ID == id && !e.IsDel);
        }

        public static async Task Update(Category model)
        {
            await categoryRepository.UpdateOneAsync(e=>e.ID == model.ID, model);
        }

        public static async Task Insert(Category model)
        {
            await categoryRepository.InsertAsync(model);
        }

        /// <summary>
        /// 父分类
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<List<Category>> ParentCategoryList(long mallID)
        {
            return await categoryRepository.GetListAsync(e=>e.MallID == mallID && e.ParentID ==0 && !e.IsDel);
        }

        public static async Task<Tuple<long,List<Category>>> GetCategoryList(long mallId, Status? status, string name, long? parentId, int pageIndex, int pageSize)
        {
            var filter = CategoryRepository.Filter.Where(e => e.MallID == mallId && !e.IsDel);
            if(status.HasValue)
            {
                filter = CategoryRepository.Filter.And(filter, CategoryRepository.Filter.Where(e => e.Status == status));
            }
            if(!string.IsNullOrEmpty(name))
            {
                filter = CategoryRepository.Filter.And(filter, CategoryRepository.Filter.Where(e => e.Name.Contains(name)));
            }
            if (parentId.HasValue&& parentId.Value>0)
            {
                filter = CategoryRepository.Filter.And(filter, CategoryRepository.Filter.Where(e => e.ParentID == parentId));
            }
            var count = await categoryRepository.CountAsync(filter);
            var list = await categoryRepository.GetListAsync(filter,sort: CategoryRepository.Sort.Descending(e=>e.Order));
            return new Tuple<long, List<Category>>(count,list);
        }

        public static async Task<bool> UpdateCategoryStatus(Category category)
        {
            var filter = CategoryRepository.Filter.Where(e => e.ID == category.ID);
            var updator = Builders<Category>.Update.Set(e=>e.Status, category.Status)
                .Set(e => e.IsDel, category.IsDel).Set(e => e.UpdateTime, category.UpdateTime)
                .Set(e => e.UpdatorID, category.UpdatorID).Set(e => e.Updator, category.Updator);
               return await categoryRepository.FindOneAndUpdateAsync(filter, update: updator) !=null;
        }
    }
}
