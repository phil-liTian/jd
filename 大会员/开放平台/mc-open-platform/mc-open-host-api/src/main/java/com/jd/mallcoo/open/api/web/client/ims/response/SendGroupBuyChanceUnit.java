package com.jd.mallcoo.open.api.web.client.ims.response;

import lombok.Data;

/**
 * 发送团购机会单元
 */
@Data
public class SendGroupBuyChanceUnit {
    private Long id;
    private String name;
    private String typeName;
    private String tagName;
    private Integer goodsNumber;
    private Integer gCount;
}