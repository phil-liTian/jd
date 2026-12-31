using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WristBand;
using Mc.ClientUser.Service.ContractModel;
using Mc.MallCardHelper;

namespace Mc.Custom.ClientApp.Service
{
    public class WristBandService
    {
        private const string Token = "P4YkjHKYloXReGxq06dQ";

        #region 手环数据逻辑
        /// <summary>
        /// 微信用户绑定手环
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<Mc.Custom.ClientApp.Service.ContractModel.ResponseModel<bool>> BindWeChatUser(BindWeChatUserRequest request, long uid)
        {
            // 查用户
            var userRes = await CheckUser(request.MallID,uid);
            if (!userRes.Item1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = userRes.Item2
                };
            }
            
            // 绑定
            var param = new List<string>() {
                Token,
                request.BID,
                userRes.Item3.WXOPenID,
                userRes.Item3.NickName,
                userRes.Item3.Avatar,
                request.Place,
                userRes.Item3.Mobile
            };
            var bindRes = await InvokeThirdMethod(request.MallID, "BindWeChatUser", param);
            if (!bindRes.Item1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = bindRes.Item2
                };
            }
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<UserModel>>(bindRes.Item2);
            return new ContractModel.ResponseModel<bool>
            {
                Code = bindResObj.code == 10000 ? 1 : 0,
                Message = bindResObj.msg
            };
        }

        /// <summary>
        /// 判断是否绑定手环
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<ContractModel.ResponseModel<bool>> CheckBindWeChatUser(BindWeChatUserRequest request, long uid)
        {
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = userRes.Item2
                };
            }

            // 绑定
            var param = new List<string>() {
                Token,
                userRes.Item3.WXOPenID,
            };
            var bindRes = await InvokeThirdMethod(request.MallID, "CheckBindWeChatUser", param);
            if (!bindRes.Item1)
            {
                return new ContractModel.ResponseModel<bool>
                {
                    Code = 0,
                    Message = bindRes.Item2
                };
            }
            var bindResObj = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<UserModel>>(bindRes.Item2);
            return new ContractModel.ResponseModel<bool>
            {
                Code = bindResObj.code == 10000 ? 1 : 0,
                Message = bindResObj.msg
            };
        }



        /// <summary>
        /// 单个游戏的分数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<SingleGameScoreResponse> SingleGameScore(WristBandBaseRequest request, long uid)
        {
            var response = new SingleGameScoreResponse();
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                response.Code = 0;
                response.Message = userRes.Item2;
                return response;
            }
            // 查分数
            var scoreRes = await InvokeThirdMethod(request.MallID, "GetGameScore", new List<string> { Token,userRes.Item3.WXOPenID, request.Param });
            if (!scoreRes.Item1)
            {
                response.Code = 0;
                response.Message = scoreRes.Item2;
                return response;
            }
            response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<SingleGameScoreDataModel>>(scoreRes.Item2);
            return response;
        }

        /// <summary>
        /// 成就信息
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<GamesTrophyResponse> GetGamesTrophy(WristBandBaseRequest request, long uid)
        {
            var response = new GamesTrophyResponse();
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                response.Code = 0;
                response.Message = userRes.Item2;
                return response;
            }
            // 查分数
            var scoreRes = await InvokeThirdMethod(request.MallID, "GetGamesTrophy", new List<string> { Token, userRes.Item3.WXOPenID, request.Param });
            if (!scoreRes.Item1)
            {
                response.Code = 0;
                response.Message = scoreRes.Item2;
                return response;
            }
            response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<GamesTrophyResModel>>(scoreRes.Item2);
            return response;
        }



        /// <summary>
        /// top10分数
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<GameScoreTop10Response> SingleGameTop10Score(WristBandBaseRequest request, long uid)
        {
            var response = new GameScoreTop10Response();
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                response.Code = 0;
                response.Message = userRes.Item2;
                return response;
            }
            // 查分数
            var scoreTopRes = await InvokeThirdMethod(request.MallID, "GetGameTopScore", new List<string> { Token,userRes.Item3.WXOPenID, request.Param });
            if (!scoreTopRes.Item1)
            {
                response.Code = 0;
                response.Message = scoreTopRes.Item2;
                return response;
            }
            response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<SingleGameScoreTop10Model>>(scoreTopRes.Item2);
            return response;
        }


        /// <summary>
        /// 所有游戏Top10 排名
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uID"></param>
        /// <returns></returns>
        public static async Task<GameScoreTop10Response> AllGameTop10Score(WristBandBaseRequest request, long uid)
        {
            var response = new GameScoreTop10Response();
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                response.Code = 0;
                response.Message = userRes.Item2;
                return response;
            }
            // 查分数
            var scoreTopRes = await InvokeThirdMethod(request.MallID, "GetAllGameTopScore", new List<string> { Token,userRes.Item3.WXOPenID, request.Param });
            if (!scoreTopRes.Item1)
            {
                response.Code = 0;
                response.Message = scoreTopRes.Item2;
                return response;
            }
            response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<SingleGameScoreTop10Model>>(scoreTopRes.Item2);
            return response;
        }

        /// <summary>
        /// 用户所有游戏历史记录
        /// </summary>
        /// <param name="request"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        public static async Task<UserGameHistoryScoreResponse> UserGameHistoryScore(WristBandBaseRequest request, long uid)
        {
            var response = new UserGameHistoryScoreResponse();
            // 查用户
            var userRes = await CheckUser(request.MallID, uid);
            if (!userRes.Item1)
            {
                response.Code = 0;
                response.Message = userRes.Item2;
                return response;
            }
            // 查纪录
            var scoreTopRes = await InvokeThirdMethod(request.MallID, "GetUserGameHistory", new List<string> { Token,userRes.Item3.WXOPenID, request.Param });
            if (!scoreTopRes.Item1)
            {
                response.Code = 0;
                response.Message = scoreTopRes.Item2;
                return response;
            }
            response.Data = Newtonsoft.Json.JsonConvert.DeserializeObject<WristBandResModel<UserGameHistoryScoreModel>>(scoreTopRes.Item2);
            return response;
        }
        #endregion

        #region Util方法
        /// <summary>
        /// 用户基础校验
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <returns></returns>
        private static async Task<Tuple<bool, string, UserCModelForOpen>> CheckUser(long mallID, long uid)
        {
            var userRes = await Mc.ClientUser.Service.Client.APIClient.GetInstance.GetUserForOpenAsync(new GetUserForOpenRequest {
                MallID =mallID,
                ISRealBonus = false,
                UID =uid
            });
            if (userRes.Code != 1)
            {
                return new Tuple<bool, string, UserCModelForOpen>(false, "用户已冻结或不存在,请咨询客服台", null);
            }
            //userRes.Data.WXOPenID = "o-eBKwBvdLmmnmGWvFqT3OGzdzqM";
            if (string.IsNullOrEmpty(userRes.Data.WXOPenID))
            {
                return new Tuple<bool, string, UserCModelForOpen>(false, "请先绑定手环,再查看", null);
            }
            return new Tuple<bool, string, UserCModelForOpen>(true, "",userRes.Data);
        }


        /// <summary>
        /// 第三方接口调用
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="method"></param>
        /// <param name="param"></param>
        /// <returns></returns>
        private static async Task<Tuple<bool, string>> InvokeThirdMethod(long mallID, string method, List<string> param)
        {
            // 测试商场(上线可删除)
           // mallID = 10246;
            var result = await Task.Factory.StartNew(() => MallCardOutSideHelper.Any(
                mallID, method, param)).ConfigureAwait(false);
            if (result.m != 1 || !result.d.IsSuccess)
            {
                var msg = !string.IsNullOrWhiteSpace(result._e) ? result._e : result.d.ExceptionMessage;
                return new Tuple<bool, string>(false, msg);
            }
            return new Tuple<bool, string>(true, result.d.Response);
        } 
        #endregion
    }
}
