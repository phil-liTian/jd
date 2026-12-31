using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.Service
{
    public class MallService
    {
        public static List<MallInfoModel> GetAllMalls(List<long> mallIds)
        {
            var res = Mc.Mall.Client.APIClient.GetInstance.GetMallList(new Mc.Mall.Service.ContractModel.GetMallListRequest
            {
                MallIDList = mallIds
            });
            if (res.Code == 1 && res.Data != null)
            {
                return res.Data;
            }
            return new List<MallInfoModel>();
        }
    }
}
