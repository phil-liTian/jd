package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

public class CancelByBusinessIDModel {
    //
    // 摘要:
    //     商场ID
    public long MallID;

    //
    // 摘要:
    //     事务ID
    public String BussinessID;

    //
    // 摘要:
    //     投放ID
    public String PICMID;

    //
    // 摘要:
    //     领券撤销返回状态
    public int Code;

    //
    // 摘要:
    //     领券撤销返回状态描述
    public String CodeMsg;

    //
    // 摘要:
    //     券ID
    public long CVIID;

    //
    // 摘要:
    //     券模板ID
    public long CVRID;

    //
    // 摘要:
    //     券码
    public String VCode;

    //
    // 摘要:
    //     券平台类别
    public int PlatformType;
}
