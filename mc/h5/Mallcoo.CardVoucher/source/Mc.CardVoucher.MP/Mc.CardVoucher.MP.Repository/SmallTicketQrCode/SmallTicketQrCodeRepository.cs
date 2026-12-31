using Mc.CardVoucher.Entity;
using Mc.CardVoucher.MP.Repository.Log;
using Mc.CardVoucher.Repository.Mongo;
using MongoDB.Driver;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 小票二维码-异步仓储
    /// </summary>
    public class SmallTicketQrCodeRepositoryAsync : CardVoucherBaseRepositoryAsync_Mongo<SmallTicketQrCode, long>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(SmallTicketQrCode);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olra
        {
            get { return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>(); }
        }

        #endregion


        #region 二维码新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert(Mc.CardVoucher.Entity.SmallTicketQrCode entity, long id, string name)
        {
            await olra.Add(new OperatingLog() { ContentAfter = entity, ContentBefore = "", MallID = entity.MallID, OperatingID = id, OperatingName = name, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Add });

            await base.InsertAsync(entity);
            //if (!string.IsNullOrEmpty(entity.ID))
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        #endregion

        #region 修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Modify(Mc.CardVoucher.Entity.SmallTicketQrCode entity, long uid, string uName)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), entity.ID);

            var update = Update.Set(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ReplyTitle), entity.ReplyTitle).Set(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ReplyDesc), entity.ReplyDesc).Set(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ReplyImg), entity.ReplyImg);

            var findEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);

            var contentBefore = await base.GetAsync(filter);
            await olra.Add(new OperatingLog() { ContentAfter = findEntity, ContentBefore = contentBefore, MallID = entity.MallID, OperatingID = uid, OperatingName = uName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Add });

            return findEntity != null;
        }

        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putID">投放ID</param>
        /// <returns></returns>
        public async Task<bool> ModifyPutID(long id, long putID)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), id);
            var update = Update.Set(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.PutInCouponManageID), putID);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }

        /// <summary>
        /// 设置模版
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ModifyTempContent(long id, TemplateContent tempEntity)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), id);
            var update = Update.Set(nameof(Entity.SmallTicketQrCode.TemplateContent), tempEntity);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion

        #region 物理删除
        /// <summary>
        /// 物理删除
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DelTicket(long id)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), id);
            return (await base.FindOneAndDeleteAsync(filter: filter)) != null;
        }
        #endregion

        #region 逻辑删除 改状态
        /// <summary>
        /// 逻辑删除 改状态
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> UpdateStatus(long id)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), id);
            var update = Update.Set(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.State), Mc.CardVoucher.Enum.State.Deleted);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }

        #endregion 

        #region 查询
        /// <summary>
        /// 根据ID查询
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Mc.CardVoucher.Entity.SmallTicketQrCode> GetByID(long id)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), id);
            return await base.GetAsync(filter: filter);
        }

        /// <summary>
        /// 根据IDList查询
        /// </summary>
        /// <param name="idlist"></param>
        /// <returns></returns>
        public async Task<List<Mc.CardVoucher.Entity.SmallTicketQrCode>> GetByIDList(List<long> idlist)
        {
            var filter = Filter.In(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), idlist);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="stqCode"></param>
        /// <param name="idList"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<Mc.CardVoucher.Entity.SmallTicketQrCode>, long>> GetList(Mc.CardVoucher.Entity.SmallTicketQrCode stqCode, List<long> idList, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.MallID), stqCode.MallID) & Filter.Eq(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.State), Enum.State.Normal);
            if (!string.IsNullOrEmpty(stqCode.Name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(stqCode.Name));
            }
            if (idList != null && idList.Count > 0)
            {
                filter = filter & Filter.In(nameof(Mc.CardVoucher.Entity.SmallTicketQrCode.ID), idList);
            }
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, limit: limit, skip: skip, sort: Sort.Descending(x => x.ID));
            return new Tuple<List<Mc.CardVoucher.Entity.SmallTicketQrCode>, long>(list, count);
        }

        #endregion
    }


    public class SmallTicketQrCodeRepository_Sync : CardVoucherBaseRepository_Mongo<Entity.SmallTicketQrCode, long>
    {

    }
}
