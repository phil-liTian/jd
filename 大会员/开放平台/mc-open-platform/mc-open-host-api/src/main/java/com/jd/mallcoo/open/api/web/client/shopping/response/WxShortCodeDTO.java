package com.jd.mallcoo.open.api.web.client.shopping.response;

import lombok.Data;

/**
 * 微信太阳码DTO (API返回)
 */
@Data
public class WxShortCodeDTO {
    /**
     * 图片URL (base64格式)
     */
    private String imgUrl;
}