using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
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
    /// 发券信息表-异步仓储
    /// </summary>
    public class SendCouponInfoRepositoryAsync : Ext_CardVoucherBaseRepositoryAsync_Mongo<SendCouponInfo, string>
    {
        #region 初始化

        /// <summary>
        /// 表名
        /// </summary>
        private const string TableName = nameof(SendCouponInfo);

        /// <summary>
        /// 日志记录-异步仓储
        /// </summary>
        private OperatingLogRepositoryAsync olRepAsync
        {
            get
            {
                return RepositoryContainer.Resolve<OperatingLogRepositoryAsync>();
            }
        }

        #endregion

        #region 新增

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="sci">发券信息实体</param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task Add(SendCouponInfo sci)
        {
            await this.InsertAsync(sci, writeConcern: WriteConcern.Acknowledged);
            //新增日志
            await olRepAsync.Add(new OperatingLog() { ContentAfter = sci, MallID = sci.MallID, OperatingID = sci.CreateID, OperatingName = sci.CreateName, OperatingTime = sci.CreateTime, TableName = TableName, Type = Enum.LogType.Add });
        }

        #endregion

        #region 通过ID查询发券信息

        /// <summary>
        /// 通过ID查询发券信息
        /// </summary>
        /// <param name="id">发券ID</param>
        /// <returns></returns>
        public Task<SendCouponInfo> GetByID(string id)
        {
            return this.GetAsync(id);
        }

        #endregion

        #region 通过[微信带参二维码唯一ID]查询发券信息

        /// <summary>
        /// 通过[微信带参二维码唯一ID]查询发券信息
        /// </summary>
        /// <param name="qrID">微信带参二维码唯一ID</param>
        /// <param name="mallID">商场ID</param>
        /// <returns>发券ID与扫描状态</returns>
        public Task<SendCouponInfo> GetByQrIDAndMallID(string qrID, long mallID)
        {
            return this.GetAsync(x => x.MallID == mallID && x.QrID == qrID, y => new { y.ID, y.ScanCodeState });
        }

        #endregion

        #region 通过[创建人ID+商场ID]查询未扫描的发券信息

        /// <summary>
        /// 通过[创建人ID+商场ID+投放ID]查询未扫描的发券信息
        /// </summary>
        /// <param name="createID">当前登录猫管家账号的人的ID</param>
        /// <param name="mallID">商场ID</param>
        /// <param name="picmID">投放ID</param>
        /// <returns></returns>
        public Task<SendCouponInfo> GetByCreateIDAndMallIDAndPICMID(long createID, long mallID, long picmID)
        {
            return this.GetAsync(x => x.MallID == mallID && x.CreateID == createID && x.PutInCouponManageID == picmID && x.ScanCodeState == ScanCodeState.NotScan);
        }

        #endregion

        #region 修改扫码状态

        /// <summary>
        /// 修改扫码状态
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="scanCodeState">扫码状态</param>
        /// <returns></returns>
        public System.Threading.Tasks.Task ModifyScanCodeState(string id, ScanCodeState scanCodeState)
        {
            var update = Update.Set(nameof(SendCouponInfo.ScanCodeState), scanCodeState);
            return this.UpdateOneAsync(x => x.ID == id, update);
        }

        #endregion

        #region 修改领取状态为已领取

        /// <summary>
        /// 修改领取状态为已领取
        /// </summary>
        /// <param name="id">ID</param>
        /// <param name="cviid">券ID</param>
        /// <param name="receiveState">领取状态</param> 
        /// <returns></returns>
        public Task<SendCouponInfo> ModifyReceiveState(string id, long cviid = 0, ReceiveState receiveState = ReceiveState.Receive)
        {
            var update = Update.Set(nameof(SendCouponInfo.ReceiveState), receiveState);
            if (cviid > 0)
            {
                update = update.Set(nameof(CardVoucherInfo.CVIID), cviid);
            }
            return this.FindOneAndUpdateAsync(x => x.ID == id, update: update, writeConcern: WriteConcern.Acknowledged);
        }

        #endregion

        #region 通过券ID集合获取发券信息集合

        /// <summary>
        /// 通过券ID集合获取发券信息集合
        /// </summary>
        /// <param name="idList">券ID集合</param>
        /// <returns></returns>
        public Task<List<SendCouponInfo>> GetList(List<long> idList)
        {
            return this.GetListAsync(p => idList.Contains(p.CardVoucherInfoID));
        }

        #endregion
    }
}
