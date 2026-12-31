package com.jd.mallcoo.invitelease.service.core.client.coupon.dto;

import java.util.List;

public class CancelVerifiModel {
    //
    // 摘要:
    //     撤销券操作结果集合
    public List<CouponInfo_CancelVerifi> CouponInfoList;

    public static class CouponInfo_CancelVerifi
    {
        //
        // 摘要:
        //     商场ID
        public long MallID;

        //
        // 摘要:
        //     用户ID
        public long UserID;

        //
        // 摘要:
        //     券码
        public String VCode;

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
        //     操作是否成功
        public boolean IsSuccess;

        //
        // 摘要:
        //     类型
        public Integer Code;

        //
        // 摘要:
        //     操作描述
        public String Msg;

        //
        // 摘要:
        //     券平台类别
        public Integer PlatformType;

    }
}
