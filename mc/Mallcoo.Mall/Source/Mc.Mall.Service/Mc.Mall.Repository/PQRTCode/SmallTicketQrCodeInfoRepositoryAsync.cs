using Mc.Mall.Entity;
using Mc.Mall.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Repository
{
    /// <summary>
    /// 小票二维码详细
    /// </summary>
    public class SmallTicketQrCodeInfoRepositoryAsync : MallSPBaseRepository_Mongo<SmallTicketQrCodeInfo, string>
    {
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

        #region 获取小票二维码 详情
        /// <summary>
        /// 获取小票二维码 详情
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="id">主键ID</param>
        /// <returns></returns>
        public async Task<SmallTicketQrCodeInfo> GetInfo(long mid, string id)
        {
            //必须要是扫码过且未领取的
            var filter = Filter.Where(x => x.MallID == mid && x.ID == id && x.ScanCodeState == Enum.ScanCodeState.Scan && x.ReceiveState == Enum.ReceiveState.NotReceive);
            var projection = Projection.Include(nameof(SmallTicketQrCodeInfo.ID)).Include(nameof(SmallTicketQrCodeInfo.SmallTicketQrCodeID))
                .Include(nameof(SmallTicketQrCodeInfo.ThirdPartyID));
            return await base.GetAsync(filter: filter, projection: projection);
        }
        #endregion

        #region 更新小票二维码的领取状态

        /// <summary>
        /// 更新领取信息[接口专用]
        /// </summary>
        /// <param name="id">小票二维码详情ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="scanCodeState">扫码状态</param>
        /// <param name="receiveState">领券状态</param>
        /// <returns></returns>
        public Task<SmallTicketQrCodeInfo> UpdateReceiveInfo(string id, long uid, ScanCodeState scanCodeState, ReceiveState receiveState)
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
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveUserID), uid)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveState), receiveState)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveTime), DateTime.Now)
                .Set(nameof(SmallTicketQrCodeInfo.ScanCodeState), scanCodeState);

            return this.FindOneAndUpdateAsync(filter, update);
        }

        /// <summary>
        /// 更改第三方ID
        /// </summary>
        /// <param name="id"></param>
        /// <param name="thirdPartyID"></param>
        /// <returns></returns>
        public Task ModifyThirdPartyID(string id,string thirdPartyID)
        {
            var filter = Filter.Eq(nameof(SmallTicketQrCodeInfo.ID), id);
            var update = Update
                .Set(nameof(SmallTicketQrCodeInfo.ThirdPartyID), thirdPartyID);
            return this.FindOneAndUpdateAsync(filter, update);
        }

        #endregion

    }
}
