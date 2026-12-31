package com.jd.mallcoo.open.api.web.client.memberpro.request;

import lombok.Data;

/**
 * 冻结/解冻请求
 */
@Data
public class FreezeRequest {
    /**
     * 商场ID
     */
    private Long mallID;

    /**
     * 用户ID
     */
    private Long userID;

    /**
     * 是否冻结 true:冻结 false:解冻
     */
    private Boolean isFreeze;

    /**
     * 操作原因
     */
    private String reason;
}