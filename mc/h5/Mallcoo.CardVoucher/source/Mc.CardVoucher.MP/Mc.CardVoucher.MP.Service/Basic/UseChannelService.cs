using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Basic;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Service
{
    /// <summary>
    /// 核销业务渠道service
    /// </summary>
    public class UseChannelService
    {
        #region GetInstance
        private static Lazy<UseChannelService> _lazy = new Lazy<UseChannelService>(() => { return new UseChannelService(); });
        public static UseChannelService GetInstance => _lazy.Value;
        private UseChannelService() { }
        #endregion

        #region Init
        /// <summary>
        /// 核销业务 - 异步仓储
        /// </summary>
        private UseChannelRepositoryAsync useChannelRepAsync => RepositoryContainer.Resolve<UseChannelRepositoryAsync>();
        #endregion

        #region 获取核销业务渠道【核销业务专用】
        /// <summary>
        /// 获取核销业务渠道【核销业务专用】
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public async Task<List<UseChannel>> GetListByUseBusiness(long mallID)
        {
            return await useChannelRepAsync.GetListByUseBusiness(mallID);
        }
        #endregion

        #region 获取所有核销业务渠道
        /// <summary>
        /// 获取所有核销业务渠道
        /// </summary>
        /// <returns></returns>
        public async Task<List<UseChannel>> GetAll()
        {
            return await useChannelRepAsync.GetAll();
        }
        #endregion

        #region 获取核销业务渠道列表（分页）
        /// <summary>
        /// 核销业务渠道列表及配置分页
        /// </summary>
        /// <param name="useChannel"></param>
        /// <param name="pageSize"></param>
        /// <param name="pageIndex"></param>
        /// <returns></returns>
        public async Task<Tuple<long, List<UseChannel>>> GetPage(UseChannel useChannel, int pageSize, int pageIndex)
        {
            long count = await useChannelRepAsync.GetPageCount(useChannel);
            List<UseChannel> useChannelList = await useChannelRepAsync.GetPage(useChannel, pageSize, pageIndex);

            return new Tuple<long, List<UseChannel>>(count, useChannelList);
        }
        #endregion

        /// <summary>
        /// 获取ID对应的实体信息
        /// </summary>
        /// <param name="id">id</param>
        /// <returns></returns>
        public async Task<UseChannel> GetByID(long id)
        {
            return await useChannelRepAsync.GetByID(id);
        }

        #region 新增/修改 券核销渠道
        /// <summary>
        /// 新增/修改 券核销渠道
        /// </summary>
        /// <param name="uc"></param>
        /// <returns></returns>
        public async Task<UseChannel> AddOrUpdate(UseChannel uc)
        {
            if (uc.ID > 0)
            {
                await useChannelRepAsync.UpdateEntity(uc);
            }
            else
            {
                await useChannelRepAsync.Add(uc);
            }

            return uc;
        }
        #endregion
    }
}
