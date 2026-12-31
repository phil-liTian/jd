using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Service.ContractModel.Sales.Params;
using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Sales.Model;

namespace Mc.OpenPlatform.ClientApp.Service.Sales
{
    /// <summary>
    /// 销售数据 单日30次
    /// </summary>
    public class SalesService
    {
        public async Task<APIResponse<List<SalesDataModel>>> GetSalesDataByTime(long mallID, DateTime? StartTime, DateTime? EndTime)
        {
            var result = new APIResponse<List<SalesDataModel>>();
            try {
                var salesList = await Mc.Content.Service.Client.APIClient.GetInstance.GetSalesDataByTime(new GetSalesDataRequest()
                {
                    MallID = mallID,
                    StartTime = StartTime,
                    EndTime = EndTime
                });

                if (salesList.Code != (int)ClientCode.Success || salesList.Data == null)
                {
                    result.Code = salesList.Code;
                    result.Message = salesList.Message;
                    return result;
                }
                result.Code = (int)ClientCode.Success;
                result.Message = ClientCode.Success.Description();
                result.Data = salesList.Data.Select(x => new SalesDataModel
                {
                    ID = x.ID,
                    IncomeDate = x.IncomeDate,
                    IncomeAmount = x.IncomeAmount,
                    IncomeCount = x.IncomeCount,
                    CashTypeID = x.CashTypeID,
                    CashType = x.CashType,
                    ShopID = x.ShopID,
                    ShopName = x.ShopName,
                    Photos =x.Photos,
                    Status = x.Status,
                    ApproveStatus =x.ApproveStatus,
                    CreatorID =x.CreatorID,
                    Creator =x.Creator,
                    CreateTime =x.CreateTime,
                    ApproveTime =x.ApproveTime,
                    ApproverID= x.ApproverID,
                    Approver = x.Approver,
                    Reason =x.Reason,
                    Remark =x.Remark,
                    UpdatorID =x.UpdatorID,
                    Updator = x.Updator,
                    UpdateTime = x.UpdateTime

                }).ToList();

                return result;

            } catch (Exception e) {

                result.Code = (int)ClientCode.Fail;
                result.Message = ClientCode.Fail.Description();
                return result;
            }
            

        }

    }
}
