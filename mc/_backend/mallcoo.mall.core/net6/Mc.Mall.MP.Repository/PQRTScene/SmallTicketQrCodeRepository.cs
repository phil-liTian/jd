using Mc.Mall.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Repository
{
    /// <summary>
    /// 小票二维码-异步仓储
    /// </summary>
    public class SmallTicketQrCodeRepository : MallSPBaseRepository_Mongo<SmallTicketQrCode, long>
    {
        #region 二维码新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Insert_SmallTicketQrCode(SmallTicketQrCode entity, long id, string name)
        {
            //await olra.Add(new OperatingLog() { ContentAfter = entity, ContentBefore = "", MallID = entity.MallID, OperatingID = id, OperatingName = name, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Add });

            await base.InsertAsync(entity);
            //if (!string.IsNullOrEmpty(entity.ID))
            if (entity.ID > 0)
                return true;
            else
                return false;
        }

        #endregion

        #region 删除
        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="id"></param>
        /// <param name="isDel">是否物理删除(true:物理删除；false:逻辑删除)</param>
        /// <returns></returns>
        public async Task<bool> DelTicket(long id, bool isDel = true)
        {
            if (isDel)
            {
                var filter = Filter.Eq(nameof(SmallTicketQrCode.ID), id);
                return (await base.FindOneAndDeleteAsync(filter: filter)) != null;
            }
            else
            {
                var filter = Filter.Eq(nameof(SmallTicketQrCode.ID), id);
                var update = Update.Set(nameof(SmallTicketQrCode.State), Enum.State.Deleted);
                return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
            }
        }
        #endregion

        #region 编辑修改
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Modify_SmallTickQrCode(SmallTicketQrCode entity, long uid, string uName)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCode.ID), entity.ID);
            if (entity.MessageType == 2)
            {
                var update = Update.Set(nameof(SmallTicketQrCode.ReplyTitle), entity.ReplyTitle).Set(nameof(SmallTicketQrCode.ReplyImg), entity.ReplyImg);
                var findEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return findEntity != null;
            }
            else if (entity.MessageType == 3)
            {
                var update = Update.Set(nameof(SmallTicketQrCode.ReplyDesc), entity.ReplyDesc);
                var findEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return findEntity != null;
            }
            else
            {
                var update = Update.Set(nameof(SmallTicketQrCode.ReplyTitle), entity.ReplyTitle).Set(nameof(SmallTicketQrCode.ReplyDesc), entity.ReplyDesc).Set(nameof(SmallTicketQrCode.ReplyImg), entity.ReplyImg);
                var findEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);
                return findEntity != null;
            }
            //var update = Update.Set(nameof(SmallTicketQrCode.ReplyTitle), entity.ReplyTitle).Set(nameof(SmallTicketQrCode.ReplyDesc), entity.ReplyDesc).Set(nameof(SmallTicketQrCode.ReplyImg), entity.ReplyImg);

            //var findEntity = await base.FindOneAndUpdateAsync(filter: filter, update: update);

            ////var contentBefore = await base.GetAsync(filter);
            ////await olra.Add(new OperatingLog() { ContentAfter = findEntity, ContentBefore = contentBefore, MallID = entity.MallID, OperatingID = uid, OperatingName = uName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Add });

            //return findEntity != null;
        }
        #endregion

        #region 修改投放ID
        /// <summary>
        /// 修改投放ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="putID">投放ID</param>
        /// <returns></returns>
        public async Task<bool> ModifyPutID(long id, long putID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCode.ID), id);
            var update = Update.Set(nameof(SmallTicketQrCode.PutInCouponManageID), putID);
            var findEn = await base.FindOneAndUpdateAsync(filter: filter, update: update);
            return findEn != null;
        }
        #endregion

        #region 通过ID查询
        /// <summary>
        /// 通过ID查询
        /// </summary>
        /// <param name="id">ID</param>
        /// <returns></returns>
        public async Task<SmallTicketQrCode> GetByID(long id)
        {
            return await base.GetAsync(id: id);
        }
        #endregion

        #region 查询数据
        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="stqCode"></param>
        /// <param name="idList"></param>
        /// <param name="skip"></param>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<Tuple<List<SmallTicketQrCode>, long>> GetList(SmallTicketQrCode stqCode, List<long> idList, int skip = 0, int limit = 10)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCode.MallID), stqCode.MallID) & Filter.Eq(nameof(SmallTicketQrCode.State), Enum.State.Normal);
            if (!string.IsNullOrEmpty(stqCode.Name))
            {
                filter = filter & Filter.Where(x => x.Name.Contains(stqCode.Name));
            }
            if (idList != null && idList.Count > 0)
            {
                filter = filter & Filter.In(nameof(SmallTicketQrCode.ID), idList);
            }
            long count = await base.CountAsync(filter: filter);
            var list = await base.GetListAsync(filter: filter, limit: limit, skip: skip, sort: Sort.Descending(x => x.ID));
            return new Tuple<List<SmallTicketQrCode>, long>(list, count);
        }
        #endregion

        #region 设置模板
        /// <summary>
        /// 设置模版
        /// </summary>
        /// <returns></returns>
        public async Task<bool> ModifyTempContent(long id, TemplateContent tempEntity)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCode.ID), id);
            var update = Update.Set(nameof(SmallTicketQrCode.TemplateContent), tempEntity);
            return (await base.FindOneAndUpdateAsync(filter: filter, update: update)) != null;
        }
        #endregion

    }
}
