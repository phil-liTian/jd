using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.CardVoucher.ClientApp.Repository
{
    /// <summary>
    /// 小票二维码 详细信息
    /// </summary>
    public class SmallTicketQrCodeInfoRepo : Ext_CardVoucherBaseRepositoryAsync_Mongo<SmallTicketQrCodeInfo, string>
    {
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

        #region 使用小票二维码

        /// <summary>
        /// 使用小票二维码
        /// </summary>
        /// <param name="mid">商场ID</param>
        /// <param name="id">主键ID</param>
        /// <param name="uid">用户ID</param>
        /// <param name="thirdPartyID">第三方ID(暂时券与抽奖用到)</param>
        /// <returns></returns>
        public async Task<SmallTicketQrCodeInfo> Use(long mid, string id, long uid, string thirdPartyID)
        {
            //必须要是扫码过且未领取的
            var filter = Filter.Where(x => x.MallID == mid && x.ID == id && x.ScanCodeState == Enum.ScanCodeState.Scan && x.ReceiveState == Enum.ReceiveState.NotReceive);
            var update = Update.Set(nameof(SmallTicketQrCodeInfo.ReceiveUserID), uid).Set(nameof(SmallTicketQrCodeInfo.ReceiveState), Enum.ReceiveState.Receive)
                .Set(nameof(SmallTicketQrCodeInfo.ReceiveTime), DateTime.Now).Set(nameof(SmallTicketQrCodeInfo.ThirdPartyID), thirdPartyID);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }

        /// <summary>
        /// 立即领取时，获取当前要领取的小票二维码的数据（保证并发时不会重复领取）
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<SmallTicketQrCodeInfo> GetByID_Lock(long mid, string id)
        {
            var nowTime = DateTime.Now;

            //var update = Update.Set(nameof(SmallTicketQrCodeInfo.IsLock), true).Set(nameof(SmallTicketQrCodeInfo.LockTime), nowTime)
            //    .Set(nameof(SmallTicketQrCodeInfo.IdentityID), Guid.NewGuid().ToString());

            var update = Update.Set(nameof(SmallTicketQrCodeInfo.IsLock), true).Set(nameof(SmallTicketQrCodeInfo.LockTime), nowTime);

            var filter = Filter.Where(x => x.MallID == mid && x.ID == id && x.ScanCodeState == Enum.ScanCodeState.Scan
            && x.ReceiveState == Enum.ReceiveState.NotReceive && (!x.IsLock || (x.IsLock && x.LockTime <= nowTime.AddSeconds(-6))));
            
            return await base.FindOneAndUpdateAsync(filter, update);
        }

        #endregion
    }
}
