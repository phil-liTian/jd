using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;
using Mc.CardVoucher.Enum;
using Mc.CardVoucher.MP.Repository.Log;

namespace Mc.CardVoucher.MP.Repository
{
    /// <summary>
    /// 小票二维码详情-异步仓储
    /// </summary>
    public class SmallTicketQrCodeInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SmallTicketQrCodeInfo, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(SmallTicketQrCodeInfo);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private static OperatingLogRepositoryAsync olra = new OperatingLogRepositoryAsync(); 

        #endregion

        #region 后台任务使用 

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(SmallTicketQrCodeInfo entity)
        {
            await this.InsertAsync(entity);
            await olra.Add(new OperatingLog() { ContentAfter = entity, ContentBefore = "", MallID = entity.MallID, OperatingID = entity.CreateID, OperatingName = entity.CreateName, OperatingTime = DateTime.Now, TableName = TableName, Type = Enum.LogType.Add });
        }
        #endregion 

        #region 根据投放IDList查询
        /// <summary>
        /// 根据投放IDList查询
        /// </summary>
        /// <param name="pointIDList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByPointIDList(List<long> pointIDList)
        {
            var filter = Filter.In(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointIDList);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<long> GetByPointID(long pointID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            return await base.CountAsync(filter: filter);
        }

        /// <summary>
        /// 查询最近一次生成的记录
        /// </summary>
        /// <param name="pointID">投放点ID</param>
        /// <param name="seconds">时间间隔(秒)</param>
        /// <returns></returns>
        public async Task<bool> GetCreateTimeByPointID(long pointID, DateTime time)
        {
            //var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID) & Filter.Lt(nameof(SmallTicketQrCodeInfo.CreateTime), time);
            //return await base.CountAsync(filter);

            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            var list = await base.GetListAsync(filter: filter, sort: Sort.Descending(nameof(SmallTicketQrCodeInfo.ID)), limit: 10);
            if(list!=null && list.Count>0)
            {
                var En = list[0];
                if(En.CreateTime<time)
                {
                    return true;
                }
            }
            return false;
        }


        #endregion

        #region 根据二维码表SmallTicketQrCode IDList查询
        /// <summary>
        /// 根据二维码表SmallTicketQrCode IDList查询
        /// </summary>
        /// <param name="pointIDList"></param>
        /// <returns></returns>
        //public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByTicketIDList(List<string> ticketIDList)
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByTicketIDList(List<long> ticketIDList)
        {
            var filter = Filter.In(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketIDList);
            var projection = Projection.Include(x => x.QrString).Include(x => x.DeliveryPointID).Include(x => x.SmallTicketQrCodeID).Include(x => x.MallID).Include(x => x.GenerateIndex).Include(x => x.IsGeneratePDF);
            return await base.GetListAsync(filter: filter, projection: projection);
        }

        /// <summary>
        /// 查询(禁用)
        /// </summary>
        /// <param name="ticketIDList"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> Get_ByTicketIDList(List<long> ticketIDList)
        {
            //var filter = Filter.In(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketIDList) & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            //FieldDefinition<TDocument, TField > field
            //var field = FieldDefinition(new SmallTicketQrCodeInfo(), nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID));
            var idList = (await base.GetCollection().DistinctAsync(field: x => x.SmallTicketQrCodeID, filter: o => ticketIDList.Contains(o.SmallTicketQrCodeID) && o.IsGeneratePDF == true)).ToList();
            if (idList != null && idList.Count > 0)
            {
                var filter = Filter.In(nameof(SmallTicketQrCodeInfo.ID), idList);
                return await base.GetListAsync(filter: filter);
            }
            else
            {
                return new List<SmallTicketQrCodeInfo>();
            }
        }

        /// <summary>
        /// 根据二维码表SmallTicketQrCode ID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<List<SmallTicketQrCodeInfo>> GetByTicketID(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID);
            return await base.GetListAsync(filter: filter);
        }

        /// <summary>
        /// 判断数据是否存在
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<bool> GetByTicketID_IsDL(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID);
            return (await base.CountAsync(filter: filter,limit:2))>0;            
        }

        /// <summary>
        /// 返回已生存的数量与已打印的数量
        /// </summary>
        /// <param name="dpID"></param>
        /// <returns></returns>
        public async Task<Tuple<long, long>> GetByDPIDAIsGeneTrue(long dpID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), dpID) ;
            var filter1 = filter & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            long count = await base.CountAsync(filter: filter);
            long count1 = await base.CountAsync(filter: filter1);
            return new Tuple<long, long>(count, count1);
        }

        /// <summary>
        /// 通过小票ID查询是否已经生成
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async Task<Tuple<long,bool>> GetByTicketIDIsDown(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID) & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            long count = await base.CountAsync(filter: filter, limit: 2);
            return new Tuple<long, bool>(ticketID, (count > 0));
        }
        
        /// <summary>
        /// 根据二维码表SmallTicketQrCode IDdiyige查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<SmallTicketQrCodeInfo> GetOneByTicketID(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID) & Filter.Eq(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            return await base.GetAsync(filter: filter);
        }


        #endregion

        #region 根据IDList修改是否已经生成PDF
        /// <summary>
        /// 根据IDList修改是否已经生成PDF
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public async Task<bool> ModifyIsGeneratePDF(List<string> idList)
        {
            var filter = Filter.In(nameof(SmallTicketQrCodeInfo.ID), idList);
            var update = Update.Set(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            return (await base.UpdateManyAsync(filter: filter, update: update)) != null;
        }

        #endregion 

        #endregion



        #region 更新领取信息[接口专用]

        /// <summary>
        /// 更新领取信息[接口专用]
        /// </summary>
        /// <param name="id">小票二维码详情ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="thirdPartyID">第三方ID【券ID、优惠ID、抽奖ID...】</param>
        /// <param name="scanCodeState">扫码状态</param>
        /// <param name="receiveState">领券状态</param>
        /// <returns></returns>
        public Task<SmallTicketQrCodeInfo> UpdateReceiveInfo(string id, long uid, string thirdPartyID, ScanCodeState scanCodeState, ReceiveState receiveState)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.ID), id);

            switch (receiveState)
            {
                case ReceiveState.NotReceive:
                    filter = Filter.And(filter, Filter.Eq(nameof(SmallTicketQrCodeInfo.ReceiveState), ReceiveState.Receive));
                    break;
                case ReceiveState.Receive:
                    filter = Filter.And(filter, Filter.Eq(nameof(SmallTicketQrCodeInfo.ReceiveState), ReceiveState.NotReceive));
                    break;
            }

            var update = Update
                .Set(nameof(SmallTicketQrCodeInfo.ThirdPartyID), thirdPartyID)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveUserID), uid)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveState), receiveState)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveTime), DateTime.Now)
                .Set(nameof(SmallTicketQrCodeInfo.ScanCodeState), scanCodeState);

            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

        #region 更新扫码状态

        /// <summary>
        /// 更新扫码状态
        /// </summary>
        /// <param name="id">小票二维码详情ID</param>
        /// <param name="scanCodeState">扫码状态</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task UpdateScanCodeState(string id, ScanCodeState scanCodeState)
        {
            var filter = Filter.And(Filter.Eq(nameof(SmallTicketQrCodeInfo.ID), id));
            var update = Update.Set(nameof(SmallTicketQrCodeInfo.ScanCodeState), scanCodeState);
            return this.UpdateOneAsync(filter, update);
        }

        #endregion

        #region 通过ID查询小票二维码详情

        /// <summary>
        /// 通过ID查询小票二维码详情
        /// </summary>
        /// <param name="id">小票二维码详情ID</param>
        /// <returns></returns>
        public Task<SmallTicketQrCodeInfo> Select(string id)
        {
            return this.GetAsync(id);
        }

        #endregion

        #region 通过[微信带参二维码唯一ID+商场ID]查询

        /// <summary>
        /// 通过[微信带参二维码唯一ID+商场ID]查询
        /// </summary>
        /// <param name="qrID">微信带参二维码唯一ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns></returns>
        public Task<SmallTicketQrCodeInfo> GetByQrIDAndMallID(string qrID, long mallID)
        {
            var filter = Filter.And(
                Filter.Eq(nameof(SmallTicketQrCodeInfo.QrID), qrID),
                Filter.Eq(nameof(SmallTicketQrCodeInfo.MallID), mallID));
            return this.GetAsync(filter);
        }

        #endregion
    }


    /// <summary>
    /// 小票二维码详情-异步仓储
    /// </summary>
    public class SmallTicketQrCodeInfoRepositorySync : Ext_CardVoucherBaseRepository_Mongo<SmallTicketQrCodeInfo, string>
    {
        /// <summary>
        /// 根据投放ID查询
        /// </summary>
        /// <param name="pointID"></param>
        /// <returns></returns>
        public long GetByPointID_Sync(long pointID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.DeliveryPointID), pointID);
            return base.Count(filter: filter);
        }

        /// <summary>
        /// 根据小票ID查询
        /// </summary>
        /// <param name="ticketID"></param>
        /// <returns></returns>
        public List<SmallTicketQrCodeInfo> GetByTicketID_Sync(long ticketID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID), ticketID);
            return base.GetList(filter: filter);
        }

        /// <summary>
        /// 把下载的数据变为一下载
        /// </summary>
        /// <param name="idList"></param>
        /// <returns></returns>
        public bool ModifyIsGeneratePDF_Sync(List<string> idList)
        {
            var filter = Filter.In(nameof(SmallTicketQrCodeInfo.ID), idList);
            var update = Update.Set(nameof(SmallTicketQrCodeInfo.IsGeneratePDF), true);
            return base.UpdateMany(filter: filter, update: update) != null;
        }

    }

}
