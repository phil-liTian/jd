package com.jd.mallcoo.open.api.web.client.mall.request;

import lombok.Data;

/**
 * 创建商场申请工单请求
 */
@Data
public class MallApplicationRequest {
    private String mallName;
    private Long privateCRMMallID;
    private String mainID;
    private Long creatorID;
    private String creator;
}
