using Mc.Custom.ClientApp.API.HostCore.Filter;
using Mc.Custom.ClientApp.Service;
using Mc.Custom.ClientApp.Service.ContractModel;
using Mc.Custom.ClientApp.Service.ContractModel.WristBand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;
/****
    *   1、获得用户单场馆玩游戏记录
    *       http://m-t.mallcoo.cn/api/custom/WristBand/UserGameHistoryScore 
    *       {"MallID":10181,"Param":"luneng"}
    *       Param:场馆名称 luneng/xiaojiang
    *   2、单场馆所有游戏top10
    *       http://m-t.mallcoo.cn/api/custom/WristBand/AllGameTop10Score
    *	    {"MallID":10181,"Param":"luneng"}
    *	    Param:场馆名称 luneng/xiaojiang
    *   3、单个游戏Top10
    *       http://m-t.mallcoo.cn/api/custom/WristBand/SingleGameTop10Score
    *	    {"MallID":10181,"Param":"water"}
    *	    Param:游戏名称 rock_climbing/table_tennis/3dski等等
    *   4、用户单个游戏得分
    *       http://m-t.mallcoo.cn/api/custom/WristBand/SingleGameScore
    *	    {"MallID":10181,"Param":"water"}
    *	    Param:游戏名称 rock_climbing/table_tennis/3dski等等
    *   5、手环绑定
    *       http://m-t.mallcoo.cn/api/custom/WristBand/BindWeChatUser
    *	    {"MallID":10181,"BID":"4444444"}
    *	    BID:手环ID
    *   6、是否绑定手环
    *       http://m-t.mallcoo.cn/api/custom/WristBand/CheckBindWeChatUser
    *	    {"MallID":10181}
    *	7、个人成就信息
    *	    http://m-t.mallcoo.cn/api/custom/WristBand/GetGamesTrophy
    *	    {"MallID":10181,"Param":"luneng"}
*****/
namespace Mc.Custom.ClientApp.API.HostCore.Controllers
{

    /// <summary>
    /// 智能手环定制
    /// </summary>
    public class WristBandController : BaseApiController
    {
        /// <summary>
        /// 判断是否绑定手环
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> CheckBindWeChatUser(BindWeChatUserRequest request)
        {
            return await WristBandService.CheckBindWeChatUser(request, UID);
        }

        /// <summary>
        /// 微信用户绑定手环
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<ResponseModel<bool>> BindWeChatUser(BindWeChatUserRequest request)
        {
            return await WristBandService.BindWeChatUser(request, UID);
        }

        /// <summary>
        /// 获得单款游戏得分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<SingleGameScoreResponse> SingleGameScore(WristBandBaseRequest request)
        {
            return await WristBandService.SingleGameScore(request, UID);
        }

        /// <summary>
        /// 获得单款游戏Top10得分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GameScoreTop10Response> SingleGameTop10Score(WristBandBaseRequest request)
        {
            return await WristBandService.SingleGameTop10Score(request, UID);
        }

        /// <summary>
        /// 所有游戏Top10得分
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GameScoreTop10Response> AllGameTop10Score(WristBandBaseRequest request)
        {
            return await WristBandService.AllGameTop10Score(request, UID);
        }

        /// <summary>
        /// 获得用户玩游戏记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<UserGameHistoryScoreResponse> UserGameHistoryScore(WristBandBaseRequest request)
        {
            return await WristBandService.UserGameHistoryScore(request, UID);
        }

        /// <summary>
        /// 个人游戏成就
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [CheckUserToken]
        public async Task<GamesTrophyResponse> GetGamesTrophy(WristBandBaseRequest request)
        {
            return await WristBandService.GetGamesTrophy(request, UID);
        }
    }
}
