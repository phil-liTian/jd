package com.jd.mallcoo.tuan.mp.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 付费会员卡级信息
 */
@Data
public class CardLevel {

    /**
     * ID
     */
    @JsonProperty("ID")
    private Long iD;

    /**
     * 卡级名称
     */
    @JsonProperty("CardLevelName")
    private String cardLevelName;
}
