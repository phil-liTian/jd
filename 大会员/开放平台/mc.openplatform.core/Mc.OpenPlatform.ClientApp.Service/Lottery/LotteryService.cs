using Mc.OpenPlatform.ClientApp.Code;
using Mc.OpenPlatform.ClientApp.ContractModel;
using Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Lottery;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Service.Lottery
{
    public class LotteryService
    {
        /// <summary>
        /// 用户服务
        /// </summary>
        private static UserService userService = new UserService();

        /// <summary>
        /// 新增用户抽奖机会
        /// </summary>
        public async Task<APIResponse> AddChance(long mallID, AddChanceParam param)
        {
            var result = new APIResponse { Code = (int)ClientCode.Success, Message= ClientCode.Success.Description() };
            if (string.IsNullOrEmpty(param.Mobile) || param.BiID <= 0 || param.Count <= 0)
            {
                return ResponseBuilder.Create(ClientCode.LotteryParamError);
            }

            var user = await userService.GetUser(mallID, 2, param.Mobile.ToString());
            if (user == null)
            {
                return ResponseBuilder.Create(ClientCode.UserIsNull);
            }

            return result;
        }

        /// <summary>
        /// 扣减用户抽奖机会
        /// </summary>
        public async Task<APIResponse> ReduceChance(long mallID, ReduceUserChanceParam param)
        {
            var result = new APIResponse { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };
            if (string.IsNullOrEmpty(param.Mobile) || param.BiID <= 0 || param.Count <= 0)
            {
                return ResponseBuilder.Create(ClientCode.LotteryParamError);
            }

            var user = await userService.GetUser(mallID, 2, param.Mobile.ToString());
            if (user == null)
            {
                return ResponseBuilder.Create(ClientCode.UserIsNull);
            }

            return result;
        }

        /// <summary>
        /// 查询用户抽奖机会
        /// </summary>
        public async Task<APIResponse<GetUserChanceModel>> GetChance(long mallID, GetUserChanceParam param)
        {
            var result = new APIResponse<GetUserChanceModel> { Code = (int)ClientCode.Success, Message = ClientCode.Success.Description() };
            if (string.IsNullOrEmpty(param.Mobile) || param.BiID <= 0 )
            {
                return ResponseBuilder.Create<GetUserChanceModel>(ClientCode.LotteryParamError);
            }

            var user = await userService.GetUser(mallID, 2, param.Mobile.ToString());
            if (user == null)
            {
                return ResponseBuilder.Create<GetUserChanceModel>(ClientCode.UserIsNull);
            }

            result.Data = new GetUserChanceModel();
            return result;
        }

    }
}
