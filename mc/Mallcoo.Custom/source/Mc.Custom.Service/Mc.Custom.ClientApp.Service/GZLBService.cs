using Mc.ClientUser.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class GZLBService
    {
        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MVip.Contract.Model.GetBonusListModel>> GetBonusList(Custom.ClientApp.Service.ContractModel.GZLB.GetBonusListRequest request, long UID)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<Mc.MVip.Contract.Model.GetBonusListModel>();

            var mallCardReq = new ClientUser.Service.ContractModel.MallCardGetRequest() { MallID = request.MallID, UserID = UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);
            if (mallCardRes.Code != (int)Mall.Code.CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }
            var requestParam = new MVip.Contract.Param.GetBonusListParam
            {
                BonusListType = "0",
                MallID = request.MallID,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Query = mallCardRes.Data.RefID,
                QueryType = MVip.Code.Enum.QueryType.CardNo
            };
            DateTime now = DateTime.Now;
            requestParam.StartTime = new DateTime(now.Year, 1, 1);
            requestParam.EndTime = now;
            //月数过滤
            if (request.Months > 0)
            {
                DateTime startTime = now.AddMonths(0 - request.Months);
                //跨年设置开始时间为今年1月1日
                if (startTime.Year < now.Year)
                {
                    startTime = new DateTime(now.Year, 1, 1);
                }
                //设置起止时间
                requestParam.StartTime = startTime;
                requestParam.EndTime = now;
            }
            var result = await Task.Factory.StartNew(obj => { return MallCardHelper.MallCardOutSideHelper.QueryBonusList(obj as MVip.Contract.Param.GetBonusListParam); }, requestParam).ConfigureAwait(false);

            res.Data = result.Data;
            res.Code = result.Code;
            res.Message = result.Message;
            return res;
        }

        public async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>> QueryBonus(QueryTotalBonusRequest request)
        {
            var res = new Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<double>();
            //查询猫酷会员
            var mallCardReq = new MallCardGetRequest() { MallID = request.MallID, UserID = request.UID };
            var mallCardRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardReq);

            if (mallCardRes.Code != (int)CodeEnum.Success)
            {
                res.Code = mallCardRes.Code;
                res.Message = mallCardRes.Message;
                return res;
            }

            var result = await Task.Factory.StartNew(() =>
            MallCardOutSideHelper.QueryUserBonus(new MVip.Contract.Param.QueryMemberParam { MallID = request.MallID, Query = mallCardRes.Data.RefID, QueryType = MVip.Code.Enum.QueryType.CardNo })).ConfigureAwait(false);
            if (result.Code != 1)
            {
                res.Code = 0;
                res.Message = result.Message;
                return res;
            }

            res.Data = result.Data;
            return res;
        }
    }
}
