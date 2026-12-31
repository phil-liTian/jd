
using Raven.Rpc.IContractModel;
namespace Mc.ClientUser.DouyinOP.Client.DataContracts;


public class DouyinMemberUpdateRequest : RequestModel
{
    /// <summary>
    /// 品牌商ID
    /// </summary>
    /// <returns></returns>
    public string AccountId { get; set; }


    /// <summary>
    /// 批量会员数据更新，batch size <= 5
    /// </summary>
    /// <returns></returns>
    public List<MemberInfoDto> Members { get; set; }


    public class MemberInfoDto
    {
        /// <summary>
        /// openId  必填！
        /// </summary>
        /// <returns></returns>
        public string OpenId { get; set; }

        /// <summary>
        /// 积分更新数量（积分数*100），若不传则对应的该条积分流水不会展示
        /// </summary>
        /// <returns></returns>
        public long PointsUpdateCent { get; set; }

        /// <summary>
        /// 用户最新积分（积分数量 ＊ 100) 必填！
        /// </summary>
        /// <returns></returns>
        public long PointsAccountCent { get; set; }

        /// <summary>
        /// 新的等级（1<=user_level<=10） 必填！
        /// </summary>
        /// <returns></returns>
        public int UserLevel { get; set; }

        /// <summary>
        /// 是否解绑会员。会员在商家侧注销时，需要向抖音本地同步该会员已解绑。
        /// unbind=true 该会员解绑，其他必填字段仍需填写，但是不会处理，只会解绑会员关系
        /// unbind = false（或不填写），认为是积分等级更新请求
        /// </summary>
        /// <returns></returns>
        public bool Unbind { get; set; }

        /// <summary>
        /// 其他必填字段仍需填写，但是不会处理，只会更新手机号
        /// </summary>
        /// <returns></returns>
        public string NewMobile { get; set; }

        /// <summary>
        /// 数据更新时间（秒时间戳） 必填！
        /// </summary>
        /// <returns></returns>
        public long UpdateTime { get; set; }

    }

}
