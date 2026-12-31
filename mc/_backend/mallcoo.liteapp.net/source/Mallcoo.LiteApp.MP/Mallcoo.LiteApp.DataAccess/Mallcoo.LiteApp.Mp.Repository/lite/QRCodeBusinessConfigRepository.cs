using Mallcoo.LiteApp.Business.Ioc;
using Mallcoo.LiteApp.Entity;
using Mallcoo.LiteApp.Repository.Mongo;
using MongoDB.Driver;

namespace Mallcoo.LiteApp.DataAccess
{
    [DependencyIoc(typeof(QRCodeBusinessConfigRepository))]
    public class QRCodeBusinessConfigRepository : LiteAppBaseRepository_Mongo<QRCodeBusinessConfig, string>
    {
        /// <summary>
        /// 获取二维码配置列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<QRCodeBusinessConfig>, long>> GetPageList(int pageIndex, int PageSize)
        {
            var filter = Filter.Eq(nameof(QRCodeBusinessConfig.IsDel), false);
            var skip = (pageIndex - 1) * PageSize;
            var limit = PageSize;
            var sort = Sort.Descending(nameof(QRCodeBusinessConfig.CreateTime));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<QRCodeBusinessConfig>, long>(list, totalCount);
        }


        /// <summary>
        /// 添加二维码域名配置规则
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task AddOne(QRCodeBusinessConfig config)
        {
            await this.InsertAsync(config);
        }


        /// <summary>
        /// 修改二维码域名配置规则
        /// </summary>
        /// <param name="template"></param>
        /// <returns></returns>
        public async Task UpdateOne(QRCodeBusinessConfig config)
        {
            var filter = Filter.Eq(nameof(QRCodeBusinessConfig.ID), config.ID);
            await this.UpdateOneAsync(filter, config);
        }


        /// <summary>
        /// 获取二维码域名配置规则
        /// </summary>
        /// <returns></returns>
        public async Task<QRCodeBusinessConfig> GetOne(string ID)
        {
            var filter = Filter.Eq(nameof(QRCodeBusinessConfig.ID), ID)
                & Filter.Eq(nameof(QRCodeBusinessConfig.IsDel), false);
            var result = await this.GetAsync(filter);
            return result;
        }

        /// <summary>
        /// 移除二维码域名配置规则
        /// </summary>
        /// <returns></returns>
        public async Task DeleteQrCodeConfig(string ID, string userName)
        {
            var filter = Filter.Eq(nameof(QRCodeBusinessConfig.ID), ID);
            var update = Update.Set(nameof(QRCodeBusinessConfig.IsDel), true)
                 .Set(nameof(QRCodeBusinessConfig.LastUpdateTime), DateTime.Now)
                .Set(nameof(QRCodeBusinessConfig.Updator), userName);
            await this.UpdateOneAsync(filter, update);
        }


        /// <summary>
        /// 获取普通二维码域名配置列表
        /// </summary>
        /// <param name="pageIndex"></param>
        /// <param name="PageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<QRCodeBusinessConfig>, long>> GetQRCodeList(int pageIndex, int PageSize)
        {
            var filter = Filter.Eq(nameof(QRCodeBusinessConfig.IsDel), false);
            var skip = (pageIndex - 1) * PageSize;
            var limit = PageSize;
            var sort = Sort.Descending(nameof(QRCodeBusinessConfig.ID));
            var list = await this.GetListAsync(filter, null, sort, limit, skip);
            long totalCount = await this.CountAsync(filter);
            return new Tuple<List<QRCodeBusinessConfig>, long>(list, totalCount);
        }
    }
}
