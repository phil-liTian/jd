using Mc.Coupon.Weixin.Entity.WX;
using Mc.Coupon.Weixin.Enum.WxCoupon;
using Mc.Coupon.Weixin.Util;
using Mc.Coupon.Weixin.WebApi.Repository.Error;
using Mc.Coupon.Weixin.WebApi.Repository.WxCoupon;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Mc.Coupon.Weixin.WebApi.Service.V1
{
    public class CouponSuccessService
    {
        #region 仓储
        /// <summary>
        /// 券使用明细表仓储
        /// </summary>
        private static CouponUseDetailRepoAsync couponUseRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<CouponUseDetailRepoAsync>(); }
        }

        /// <summary>
        /// 错误日志
        /// </summary>
        private static ErrorLogRepositoryAsync errRepo
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ErrorLogRepositoryAsync>(); }
        }
        #endregion

        /// <summary>
        /// 将Datatable转换为实体集合
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        public async Task<List<CouponUseDetail>> GetCouponUseDetailList(long mallId, DataTable table)
        {
            //datatable不安全返回空，做失败处理
            if (table == null || table.Rows == null || table.Rows.Count == 0)
            {
                return null;
            }
            var list = new List<CouponUseDetail>();
            foreach (DataRow row in table.Rows)
            {
                var entity = await GetCouponUseDetail(mallId, row);
                if (entity != null)
                {
                    list.Add(entity);
                }
                else
                {
                    //有无法转换的行代表文件不安全，返回空，做失败处理
                    return null;
                }
            }
            return list;
        }
        /// <summary>
        /// 行内容转换为券核销明细实体
        /// </summary>
        /// <param name="row"></param>
        /// <returns></returns>
        private async Task<CouponUseDetail> GetCouponUseDetail(long mallId, DataRow row)
        {
            if (row == null)
                return null;
            var rowData = row.ItemArray;
            if (rowData == null || rowData.Length <= 0)
                return null;
            try
            {
                CouponUseDetail entity = new CouponUseDetail();
                entity.MallID = mallId;
                entity.StockId = rowData[0].ToString().RemoveStart("`");
                entity.CouponId = rowData[1].ToString().RemoveStart("`");
                entity.CouponDesc = rowData[2].ToString().RemoveStart("`");

                decimal couponAmount;
                if (!decimal.TryParse(rowData[3].ToString().RemoveStart("`"), out couponAmount))
                    return null;
                //将金额单位转换为分
                entity.CouponAmount = (long)(couponAmount * 100);

                decimal orderAmount;
                if (!decimal.TryParse(rowData[4].ToString().RemoveStart("`"), out orderAmount))
                    return null;
                //将金额单位转换为分
                entity.OrderAmount = (long)(orderAmount * 100);
                //根据金额的正负值判定明细类型
                if (entity.CouponAmount > 0)
                {
                    entity.TransactionType = CouponTransactionType.Pay;
                }
                else
                {
                    entity.TransactionType = CouponTransactionType.Refund;
                }
                //判定完毕将券金额变为正值
                entity.CouponAmount = Math.Abs(entity.CouponAmount);


                entity.TransactionId = rowData[6].ToString().RemoveStart("`");
                entity.TransactionTime = rowData[7].ToString().RemoveStart("`").ToDateTime();
                entity.ConsumeMchId = rowData[8].ToString().RemoveStart("`");

                entity.RefID = IdBuilder.CreateCouponUseRefID(entity.CouponId, entity.TransactionId, entity.CouponAmount, (int)entity.TransactionType, entity.TransactionTime);
                entity.SettlementExecuteStatus = ExecuteStatus.None;
                return entity;
            }
            catch (Exception ex)
            {
                var param = JsonConvert.SerializeObject(new { row });
                await errRepo.InsertExceptionLogAsync("StockBusiness.GetCouponUseDetail", "券核销数据从DataRow转换失败", ex, param);
                return null;
            }
        }

        public async Task BatchInsertAsync(List<CouponUseDetail> entityList)
        {
            await couponUseRepo.BatchInsert(entityList);
        }

        public async Task BatchDeleteAsync(string stockId, CouponTransactionType transactionType)
        {
            await couponUseRepo.BatchDeleteByStock(stockId, transactionType);
        }
    }
}