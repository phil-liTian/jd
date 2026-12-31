using Mc.CatCoupon.Entity;
using Mc.CatCoupon.Repository.Mongo;
using Mc.CatCoupon.Util;

namespace Mc.CatCoupon.API.Repository.TaskR
{
    [DependencyIoc(typeof(MallNewsMessageSendTaskRepositoryAsync))]
    public class  MallNewsMessageSendTaskRepositoryAsync : CatCouponBaseRepositoryAsync_Mongo<MallNewsMessageSendTask, long>
    {
        /// <summary>
        /// 新增待处理的任务
        /// </summary>
        /// <param name="task">待处理的任务实体</param>
        /// <returns></returns>
        public async Task Add(MallNewsMessageSendTask task)
        {
            await InsertAsync(task);
        }
    }
}
