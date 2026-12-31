using Mc.Content.Entity;
using Mc.Content.Entity.Sales;
using Mc.Content.Service.Code;
using Mc.Content.Service.ContractModel.Sales.Model;
using Mc.Content.Service.ContractModel.Sales.Params;
using Mc.Content.Service.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Service.Sales
{
    /// <summary>
    /// 销售数据服务
    /// </summary>
    public class SalesService
    {
        /// <summary>
        /// 仓储初始化
        /// </summary>
        private static SalesDataRepo salesDataRepo => RepositoryContainer.Resolve<SalesDataRepo>();
        /// <summary>
        /// 时间查询销售数据
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<SalesDataResponse> GetSalesDataByTime(GetSalesDataRequest request)
        {
            if (request == null || request.MallID <= 0 || request.StartTime == null || request.EndTime == null)
            {
                return new SalesDataResponse
                {
                    Code = CodeEnum.ParamsError.GetValue(),
                    Message = CodeEnum.ParamsError.GetDesc()
                };
            }
            var salesDatas = await salesDataRepo.GetSalesDataByTime(request.MallID, request.StartTime, request.EndTime);
            if (salesDatas == null)
            {
                return new SalesDataResponse
                {
                    Code = CodeEnum.DataIsNull.GetValue(),
                    Message = CodeEnum.DataIsNull.GetDesc()
                };
            }
            List<SalesDataModel> salesModelList = new List<SalesDataModel>();
            foreach (var data in salesDatas)
            {
                salesModelList.Add(TransformData(data));
            }
            return new SalesDataResponse
            {
                Code = CodeEnum.Success.GetValue(),
                Message = CodeEnum.Success.GetDesc(),
                Data = salesModelList
            };
        }

        /// <summary>
        /// 数据转换
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        private SalesDataModel TransformData(SalesData data)
        {
            return new SalesDataModel
            {
                ID = data.ID,
                Approver = data.Approver,
                ApproverID = data.ApproverID,
                ApproveStatus = data.ApproveStatus,
                ApproveTime = data.ApproveTime,
                CashType = data.CashType,
                CashTypeID = data.CashTypeID,
                CreateTime = data.CreateTime,
                Creator = data.Creator,
                CreatorID = data.CreatorID,
                IncomeAmount = data.IncomeAmount,
                IncomeCount = data.IncomeCount,
                IncomeDate = data.IncomeDate,
                MallID = data.MallID,
                MallName = data.MallName,
                Photos = data.Photos,
                Reason = data.Reason,
                Remark = data.Remark,
                ShopID = data.ShopID,
                ShopName = data.ShopName,
                Status = data.Status,
                UpdateTime = data.UpdateTime,
                Updator = data.Updator,
                UpdatorID = data.UpdatorID
            };
        }
    }
}
