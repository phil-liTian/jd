using System;
using System.Threading.Tasks;
using Mc.Incentive.ClientApp.Code;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp;
using Mc.Incentive.ClientApp.ContractModel.DTO.V1.Lapp.Rule;

namespace Mc.Incentive.ClientApp.Service.SP_UserCenter
{
    /// <summary>
    /// 用户中心
    /// </summary>
    public class UserService
    {
        #region GetInstance
        private static readonly Lazy<UserService> _lazy = new Lazy<UserService>(() => { return new UserService(); });
        public static UserService GetInstance
        {
            get
            {
                return _lazy.Value;
            }
        }
        private UserService() { }
        #endregion

        /// <summary>
        /// 获取用户当前可用积分（实时或非实时）
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<LappResponse<double>> GetBonus(GetBonusParam request)
        {
            LappResponse<double> response = new LappResponse<double>();
            var mallCardRequest = new ClientUser.Service.ContractModel.MallCardGetRequest()
            {
                MallID = request.MallID,
                ISRealBonus = request.IsReal,
                UserID = request.UserID
            };
            var mallCardResponse = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetMallCardAsync(mallCardRequest);
            if (mallCardResponse.Code == (int)ClientCode.Success && mallCardResponse.Data != null)
            {
                response.Data = mallCardResponse.Data.Bonus;
            }
            return response;
        }
    }
}
