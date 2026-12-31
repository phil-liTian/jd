using Mc.Custom.ClientApp.Service.ContractModel.TnWy;
using Mc.Mall.Code;
using Mc.MallCardHelper;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service
{
    public class TnWyService
    {
        /// <summary>
        /// 获取智能卫生间列表
        /// </summary>
        public async Task<IntelligentToiletListResponse> IntelligentToiletListMethod(IntelligentToiletRequest request)
        {
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetIntelligentToilet",
            })).ConfigureAwait(false);


            if (member.Code == -1)
            {
                return new IntelligentToiletListResponse { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (member.Code != (int)CodeEnum.Success)
            {
                return new IntelligentToiletListResponse { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
            string jsonret = member.Data;
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<IntelligentToiletModel>>(jsonret);

            if (member.Code != 1)
            {
                return new IntelligentToiletListResponse()
                {
                    Code = 0,
                    Message = "未查到有效数据!"
                };
            }

            return new IntelligentToiletListResponse { Code = 1, Data = bindResObj, Message = member.Message };
        }

        public async Task<IntelligentToiletListResponseNew> IntelligentToiletListMethodNew(IntelligentToiletRequest request)
        {
            var member = await Task.Factory.StartNew(() => MallCardOutSideHelper.AnyMallCard(new MVip.Contract.Param.AnyParam
            {
                MallID = request.MallID,
                Method = "GetIntelligentToilet",
            })).ConfigureAwait(false);


            if (member.Code == -1)
            {
                return new IntelligentToiletListResponseNew { Code = (int)CodeEnum.TimeOut, Message = "服务繁忙，请稍后重试" };
            }

            if (member.Code != (int)CodeEnum.Success)
            {
                return new IntelligentToiletListResponseNew { Code = (int)CodeEnum.Error, Message = member.Message.Contains("接口被禁用") ? "服务繁忙，请稍后重试" : member.Message };
            }
            string jsonret = member.Data;
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<List<IntelligentToiletModel>>(jsonret);
            var list = bindResObj.OrderBy(r => r.floor).GroupBy(r => r.floor);
            List<IntelligentToiletDate> intelligentToilets = new List<IntelligentToiletDate>();
            foreach (var item in list)
            {
                IntelligentToiletDate toiletDate = new IntelligentToiletDate();
                toiletDate.floor = item.Key;
                toiletDate.Toilets = item.Where(r => r.floor == item.Key).ToList();
                intelligentToilets.Add(toiletDate);
            }

            if (member.Code != 1)
            {
                return new IntelligentToiletListResponseNew()
                {
                    Code = 0,
                    Message = "未查到有效数据!"
                };
            }

            return new IntelligentToiletListResponseNew { Code = 1, Data = intelligentToilets, Message = member.Message };
        }
    }
}
