package com.jd.mallcoo.open.api.web.client.user.request;

import lombok.Data;

/**
 * 检查消费积分或满赠请求
 */
@Data
public class ConsBonusFullGiftRequest {
    private SerialNumberWeak serialNumberWeak;
}