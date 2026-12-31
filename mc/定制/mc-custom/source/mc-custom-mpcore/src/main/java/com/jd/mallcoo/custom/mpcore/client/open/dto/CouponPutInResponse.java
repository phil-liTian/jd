package com.jd.mallcoo.custom.mpcore.client.open.dto;

import java.util.List;

public class CouponPutInResponse {
    /// <summary>
    /// 券投放信息
    /// </summary>
    public List<PutInEntity> PutInEntites;

    public static class PutInEntity{
        /// <summary>
        /// 投放ID
        /// </summary>
        public long ID;

        public long CardVoucherRuleID;
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long PutInID;
    }
}
