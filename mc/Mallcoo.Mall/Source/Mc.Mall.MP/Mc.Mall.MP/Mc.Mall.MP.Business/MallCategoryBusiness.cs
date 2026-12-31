using Mc.Mall.Entity;
using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class MallCategoryBusiness
    {
        private static MallCategoryRepo mallCategoryRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallCategoryRepo>();
            }
        }
        public static async Task<List<MallCategory>> GetList(long mallId, int parentId = 0)
        {
            List<MallCategory> list = await mallCategoryRepo.GetListAsync(t => t.MallID == mallId && t.ParentID == parentId);
            return list;
        }
    }
}
