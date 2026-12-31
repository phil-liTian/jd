using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.GHHL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class MemberCarNoRepository : CustomBaseRepository_Mongo<MemberCarNo, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public MemberCarNoRepository() : base()
        {

        }
        #endregion

        /// <summary>
        /// 获取会员绑定车牌号列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyWorld"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<List<MemberCarNo>, long>> GetCarNoListAsync(long mallID, string mobile, string carNo, int pageIndex, int pageSize )
        {
            var filter = Filter.Where(o => o.MallID == mallID && o.IsDel == false);
            if (!string.IsNullOrEmpty(mobile))
            {
                filter = Filter.And(filter, Filter.Where(x => x.Mobile == mobile));
            }
            if (!string.IsNullOrEmpty(carNo))
            {
                filter = Filter.And(filter, Filter.Where(x => x.CarNoList.Any(e => e.Contains(carNo))));
            }
            var count = await base.CountAsync(filter);
            var sort = Sort.Descending(x => x.UpdateTime);
            var list = await base.GetListAsync(filter, null, sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<List<MemberCarNo>, long>(list, count);
        }

    }
}
