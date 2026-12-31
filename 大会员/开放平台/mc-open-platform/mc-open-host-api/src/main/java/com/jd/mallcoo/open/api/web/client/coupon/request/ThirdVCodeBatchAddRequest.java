package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 上传第三方券码请求
 */
@Data
public class ThirdVCodeBatchAddRequest {
    private Long mallID;
    private String cardVoucherRuleNo;
    private List<VCodeItem> vCodeList;
}