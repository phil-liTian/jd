using Raven.Rpc.IContractModel;

namespace Mc.ClientUser.MeiTuanOP.Client.DataContracts;

public class MeiTuanMemberUpdateRequest : RequestModel
{
    /// <summary>
    /// 商场ID
    /// </summary>
    /// <returns></returns>
    public long MallId { get; set; }

    /// <summary>
    /// 账号余额
    /// </summary>
    /// <returns></returns>
    public string AccountBalance { get; set; }

    /// <summary>
    /// 业务线来源
    /// 未知：-1，商场会员：9，休闲娱乐-亲子：10，足洗KTV：13，到综其他行业：14
    /// </summary>
    /// <returns></returns>
    public int BizCode { get; set; } = 9;
    
    /// <summary>
    /// 会员成长值
    /// </summary>
    /// <returns></returns>
    public string GrowthValue { get; set; }

    /// <summary>
    /// 会员等级
    /// 传参时传对应等级1、2、3、4、5...
    /// 注意：最低等级是1
    /// </summary>
    /// <returns></returns>
    public int Level { get; set; }

    /// <summary>
    /// 会员卡号
    /// </summary>
    /// <returns></returns>
    public string MemberCard { get; set; }

    /// <summary>
    /// 会员名称
    /// </summary>
    /// <returns></returns>
    public string Name { get; set; }

    /// <summary>
    /// 是否为新会员（true表示是，false表示否）
    /// </summary>
    /// <returns></returns>
    public bool NewMember { get; set; }

    /// <summary>
    /// 积分
    /// </summary>
    /// <returns></returns>
    public string Points { get; set; }

    /// <summary>
    /// 需要进行更新的字段
    /// 当前可更新字段["level","newMember"]
    /// </summary>
    /// <returns></returns>
    public List<string> UpdateFieldSet { get; set; } = new List<string>();
}

public class MeiTuanBonusUpdateTotalRequest : RequestModel
{
    /// <summary>
    /// 商场ID
    /// </summary>
    /// <returns></returns>
    public long MallId { get; set; }

    /// <summary>
    /// 三方会员卡号ID
    /// </summary>
    /// <returns></returns>
    public string OutCardNum { get; set; }

    /// <summary>
    /// 总积分
    /// </summary>
    /// <returns></returns>
    public string AllChannelPoints { get; set; }
}

public class MeiTuanBonusTransactionlRequest : RequestModel
{
    /// <summary>
    /// 商场ID
    /// </summary>
    /// <returns></returns>
    public long MallId { get; set; }

    /// <summary>
    /// 三方会员卡号ID
    /// </summary>
    /// <returns></returns>
    public string OutCardNum { get; set; }

    /// <summary>
    /// 积分事务类型（1-增加，2-扣减）
    /// </summary>
    public int TransactionType { get; set; }

    /// <summary>
    /// 积分数（正数，支持小数。按double解析）
    /// </summary>
    public string Points { get; set; }

    /// <summary>
    /// 积分事务ID
    /// </summary>
    public string TransactionId { get; set; }

    /// <summary>
    /// 事务是否成功
    /// </summary>
    public bool TransactionSuccess { get; set; } = true;

}