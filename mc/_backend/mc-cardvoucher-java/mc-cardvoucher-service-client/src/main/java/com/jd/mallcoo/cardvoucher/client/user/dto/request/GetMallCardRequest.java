package com.jd.mallcoo.cardvoucher.client.user.dto.request;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场卡信息请求
 */
@Data
@Accessors(chain = true)
public class GetMallCardRequest {
    private Long mallId;
    private Long userId;
    private Long cardId;
}