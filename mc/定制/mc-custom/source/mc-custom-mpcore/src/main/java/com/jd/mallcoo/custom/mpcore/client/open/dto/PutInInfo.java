package com.jd.mallcoo.custom.mpcore.client.open.dto;

public class PutInInfo {
    /// <summary>
    /// 投放ID
    /// </summary>
    public long PICMID;

    /// <summary>
    /// 券规则ID
    /// </summary>
    public long CVRID;
    /// <summary>
    /// 卡券类型
    /// </summary>
    public int CouponType;
    /// <summary>
    /// 券名称
    /// </summary>
    public String CouponName;

    /// <summary>
    /// 券规则编号
    /// </summary>
    public String CouponRuleNo;

    /// <summary>
    /// 投放库存
    /// </summary>
    public int PutInStoreCount;

    /// <summary>
    /// 操作库存(库存增减)
    /// </summary>
    public int OperationCount;

    /// <summary>
    /// 每人最多领取数量（输入数字正整数）
    /// </summary>
    public int EPMaxGet;

    /// <summary>
    /// 是否开启每人无限领取
    /// </summary>
    public boolean IsEPMaxGetInfinite;

    /// <summary>
    /// 每日最多领取数量（输入数字正整数）
    /// </summary>
    public int EDMaxGet;

    /// <summary>
    /// 是否开启每日无限领取
    /// </summary>
    public boolean IsEDMaxGetInfinite;
}
