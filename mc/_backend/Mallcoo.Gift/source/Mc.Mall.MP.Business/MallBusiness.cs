using Mc.ClientUser.Service.ContractModel;
using MongoDB.Repository;

namespace Mc.Mall.MP.Business
{
    public class MallBusiness
    {
        /// <summary>
        /// 获取商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static MallCModel GetMall(long mallID)
        {
            var mallRes =Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMall(new ClientUser.Service.ContractModel.MallGetRequest {
                ID = mallID
            });
            return mallRes.Data;
        }
    }
}
