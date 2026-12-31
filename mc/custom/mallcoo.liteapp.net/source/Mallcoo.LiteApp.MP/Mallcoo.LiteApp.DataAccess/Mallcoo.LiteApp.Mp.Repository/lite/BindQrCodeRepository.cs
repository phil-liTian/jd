using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity.ShortCode;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess.lite
{
    /// <summary>
    /// 绑定二维码
    /// </summary>
    [DependencyIoc(typeof(BindQrCodeRepository))]
    public class BindQrCodeRepository : LiteAppBaseRepository_Mongo<BindQrCode, long>
    {
        /// <summary>
        /// 获取小程序列表
        /// </summary>
        /// <param name="appId"></param>
        /// <returns></returns>
        public async Task<List<BindQrCode>> GetBindQrCodes(string appId, bool isDelete = false)
        {
            var filter = Filter.Eq(nameof(BindQrCode.AppId), appId);
            if (!isDelete)
            {
                filter = filter & Filter.Eq(nameof(BindQrCode.IsDel), isDelete);
            }
            return await this.GetListAsync(filter);
        }

        /// <summary>
        /// 移除配置
        /// </summary>
        /// <param name="appId"></param>
        /// <param name="routeGroup"></param>
        /// <returns></returns>
        public async Task RemoveRouteGroup(string appId, string routeGroup)
        {
            var filter = Filter.Eq(nameof(BindQrCode.AppId), appId)
                & Filter.Eq(nameof(BindQrCode.RouteGroup), routeGroup);
            var update = Update.Set(nameof(BindQrCode.IsDel), true)
                .Set(nameof(BindQrCode.LastUpdateTime), DateTime.Now);
            await this.UpdateManyAsync(filter, update);
        }

        /// <summary>
        /// 创建关联小程序二维码
        /// </summary>
        /// <param name="bindQrCode"></param>
        /// <returns></returns>
        public async Task AddBindQrCode(BindQrCode bindQrCode)
        {
            await this.InsertAsync(bindQrCode);
        }
    }
}
