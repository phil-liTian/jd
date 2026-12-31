package com.jd.mallcoo.open.api.web.client.coupon.request;

import lombok.Data;

import java.util.List;

/**
 * 根据券码批量查询券状态请求
 */
@Data
public class GetBatchUseStateByVCodeRequest {
    private Long mallID;
    private List<String> vCodeList;
}