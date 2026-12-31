using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Enum;
using Mc.CatCoupon.MP.Repository;
using Mc.CatCoupon.Util;
using Microsoft.Extensions.DependencyInjection;

namespace Mc.CatCoupon.MP.Service
{
    /// <summary>
    ///猫管家菜单
    /// </summary>
    [DependencyIoc(typeof(CatMenuService))]
    public class CatMenuService
    {
        /// <summary>
        /// 
        /// </summary>
        private CatMenuRespository catMenuRepAsync
        {
            get
            {
                return GlobalAppContext.ServiceProvider.GetRequiredService<CatMenuRespository>();
            }
        }
        

        /// <summary>
        /// 查询列表
        /// </summary>
        /// <param name="pageSize">页记录</param>
        /// <param name="pageIndex">页码</param>
        /// <returns></returns>
        public async Task<Tuple<List<CatMenu>, long>> GetPageList(long groupId, MenuType menuType, int pageSize = 10, int pageIndex = 1)
        {
            var result = await catMenuRepAsync.GetList_Async(groupId, menuType, pageIndex, pageSize);
            return result;
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Add(CatMenu entity)
        {
            await catMenuRepAsync.AddAsync(entity);
        }

        /// <summary>
        ///  新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Update(CatMenu entity)
        {
            await catMenuRepAsync.UpdateOne(entity);
        }


        /// <summary>
        ///  删除
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task Delete(long id, string updator)
        {
            await catMenuRepAsync.DelAsync(id, updator);
        }

        /// <summary>
        ///  获取某个菜单
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<CatMenu> GetMenu(long id)
        {
            var result = await catMenuRepAsync.GetByID(id);
            return result;
        }
    }
}
