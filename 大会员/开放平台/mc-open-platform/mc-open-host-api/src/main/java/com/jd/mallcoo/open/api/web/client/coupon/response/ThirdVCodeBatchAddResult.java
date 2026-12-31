package com.jd.mallcoo.open.api.web.client.coupon.response;

import lombok.Data;
import java.util.List;

/**
 * 上传第三方券码批量添加结果
 */
@Data
public class ThirdVCodeBatchAddResult {
    private Integer sumCount;
    private Integer failureCount;
    private List<FailVCodeItem> failureList;
    private Integer successCount;
}