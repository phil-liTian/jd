package com.jd.mallcoo.cardvoucher.client.user.dto.response;

import lombok.Data;
import lombok.experimental.Accessors;

/**
 * 获取商场卡信息响应
 */
@Data
@Accessors(chain = true)
public class GetMallCardResponse {
    private Long cardId;
    private Long cardNo;
    private String cardName;
    private Integer bonus;
    private String status;
}