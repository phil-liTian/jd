using Mc.CatCoupon.Entity;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    ///猫管家菜单分组
    /// </summary>
    [DependencyIoc(typeof(CatMenuGroupService))]
    public class CatMenuGroupService
    {
        /// <summary>
        /// 
        /// </summary>
        private CatMenuGroupRespository catMenuGroupRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatMenuGroupRespository>();
            }
        }
        

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="pageSize">页记录</param>
        /// <param name="pageIndex">页码</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatMenuGroup>, long>> GetPageList(int pageSize = 10, int pageIndex = 1)
        {
            var result = await catMenuGroupRepAsync.GetList_Async(pageIndex, pageSize);
            return result;
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(CatMenuGroup entity)
        {
            await catMenuGroupRepAsync.AddAsync(entity);
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Update(CatMenuGroup entity)
        {
            await catMenuGroupRepAsync.UpdateOne(entity);
        }


        /// <summary>
        ///  删除
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Delete(long id, string updator)
        {
            await catMenuGroupRepAsync.DelAsync(id, updator);
        }

        /// <summary>
        ///  获取某个菜单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<CatMenuGroup> GetMenuGroup(long id)
        {
            var result = await catMenuGroupRepAsync.GetByID(id);
            return result;
        }

        public async Task<List<CatMenuGroup>> GetList()
        {
            return await catMenuGroupRepAsync.GetList();
        }
    }
}
