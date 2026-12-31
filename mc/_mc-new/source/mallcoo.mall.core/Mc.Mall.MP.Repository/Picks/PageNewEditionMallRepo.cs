using Mc.Mall.Entity.Picks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    public class PageNewEditionMallRepo : MallSPBaseRepository_Mongo<PageNewEditionMall, long>
    {
        #region 查询商场在表中是否存在
        /// <summary>
        /// 查询商场在表中是否存在
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<bool> GetByMallID(long mallID)
        {
            var filter = Filter.Eq(nameof(PageNewEditionMall.MallID),mallID);
            var findEn = await base.GetAsync(filter: filter);
            if(findEn!=null && findEn.ID>0)
            {
                return true;
            }
            return false;
        }

        #endregion

        #region  插入数据

        public async Task<Tuple<bool,string>>  ModifyUpGrade(long mallID)
        {
            PageNewEditionMall entity = new PageNewEditionMall();
            entity.MallID = mallID;

            var filter = Filter.Eq(nameof(PageNewEditionMall.MallID), mallID);
            var findEn = await base.GetAsync(filter: filter);
            if(findEn!=null)
            {
                return new Tuple<bool, string>(false, "已经升级过了,请进入新版微页面");
            }
            await base.InsertAsync(entity: entity);

            return new Tuple<bool, string>(true, "");
        }



        #endregion


    }
}
