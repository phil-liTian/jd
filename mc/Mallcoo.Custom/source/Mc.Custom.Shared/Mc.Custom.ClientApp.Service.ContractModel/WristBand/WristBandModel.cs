using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WristBand
{
    /// <summary>
    /// 绑定手环
    /// </summary>
    public class BindWeChatUserRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手环ID
        /// </summary>
        public string BID { get; set; }

        /// <summary>
        /// 场馆
        /// </summary>
        public string Place { get; set; }
    }

    /// <summary>
    /// 通用请求
    /// </summary>
    public class WristBandBaseRequest : RequestModel
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 参数
        /// </summary>
        public string Param { get; set; }
    }

    /// <summary>
    /// 接口通用数据
    /// </summary>
    public class WristBandResModel<T>
    {
        /// <summary>
        /// 10000：成功  其余:失败
        /// </summary>
        public int code { get; set; }
        /// <summary>
        /// 提示信息
        /// </summary>
        public string msg { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public T data { get; set; }
    }


    public class UserModel
    {
        /// <summary>
        /// 手环ID
        /// </summary>
        public string bracelet_id { get; set; }
        /// <summary>
        /// openid
        /// </summary>
        public string openid { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string nickname { get; set; }

        /// <summary>
        /// 图像
        /// </summary>
        public string headimgurl { get; set; }
    }



    /// <summary>
    /// 某个游戏的得分
    /// </summary>
    public class SingleGameScoreResponse : ResponseModel<WristBandResModel<SingleGameScoreDataModel>>
    {

    }

    /// <summary>
    /// 单个游戏top10得分
    /// </summary>
    public class GameScoreTop10Response : ResponseModel<WristBandResModel<SingleGameScoreTop10Model>>
    {

    }

    

    /// <summary>
    /// top10 Model
    /// </summary>
    public class SingleGameScoreTop10Model
    {
        public SelfSort selfsort { get; set; }
        public List<SingleGameScoreDataModel> allsort { get; set; }
    }

    public class SelfSort
    {
        public int score { get; set; }
        public string nickname { get; set; }
        public string headimgurl { get; set; }
        public int sortnum { get; set; }
    }

    /// <summary>
    /// 获得单款游戏得分
    /// </summary>
    public class SingleGameScoreDataModel
    {
        /// <summary>
        /// 昵称
        /// </summary>
        public string nickname { get; set; }

        /// <summary>
        /// 图像
        /// </summary>
        public string headimgurl { get; set; }

        /// <summary>
        /// 游戏类别
        /// </summary>
        public string type { get; set; }

        public string gname { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string gamename
        {
            get
            {
                return this.gname;
                //return WristBandDict.GameTypeNameDict[this.type];
            }
        }

        /// <summary>
        /// 得分
        /// </summary>
        public int score { get; set; }
    }

    /// <summary>
    /// 游戏历史数据
    /// </summary>
    public class UserGameHistoryScoreResponse : ResponseModel<WristBandResModel<UserGameHistoryScoreModel>>
    {

    }

    /// <summary>
    /// 游戏历史数据
    /// </summary>
    public class UserGameHistoryScoreModel
    {
        public GameType[] type { get; set; }
        public UserModel info { get; set; }
    }

    public class GameType
    {
        public string name { get; set; }

        public string gname { get; set; }

        /// <summary>
        /// 游戏名称
        /// </summary>
        public string gamename
        {
            get
            {
                return this.gname;
                //return WristBandDict.GameTypeNameDict[this.name];
            }
        }
        public int now { get; set; }
        public int ago { get; set; }
    }


    /// <summary>
    /// 成就信息
    /// </summary>
    public class GamesTrophyResponse : ResponseModel<WristBandResModel<GamesTrophyResModel>>
    {

    }

    public class GamesTrophyResModel
    {
        public List<GamesTrophyModel> trophy { get; set; }

        public UserModel self { get; set; }
    }

    public class GamesTrophyModel
    {
        public string type { get; set; }

        public string trophy { get; set; }

        public int score { get; set; }

        public string gname { get; set; }

        public string name { get { return this.gname; } }

        public string icon { get; set; }
    }
}
