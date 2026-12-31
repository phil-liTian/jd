package com.jd.mallcoo.custom.mpcore.client.open.dto;

import java.util.List;

public class CouponPutInParam {
    /// <summary>
    /// 券投放信息
    /// </summary>
    public List<PutInInfo> PutInfoList;
    /// <summary>
    /// 商场ID
    /// </summary>
    public long MallID;
    /// <summary>
    /// 开发者ID
    /// </summary>
    public long DevID;
    /// <summary>
    /// 应用ID
    /// </summary>
    public String APPID;
    /// <summary>
    /// 应用名称
    /// </summary>
    public String APPName;
    /// <summary>
    /// 操作人ID
    /// </summary>
    public long OperatingID;
    /// <summary>
    /// 操作人名称
    /// </summary>
    public String OperatingName;
}
