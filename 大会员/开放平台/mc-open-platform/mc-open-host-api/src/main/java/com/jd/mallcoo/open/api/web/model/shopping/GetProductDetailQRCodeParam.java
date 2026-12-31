package com.jd.mallcoo.open.api.web.model.shopping;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 获取商品二维码参数
 */
@Data
public class GetProductDetailQRCodeParam {
    /**
     * 微信小程序AppID
     */
    @JsonProperty("AppID")
    private String appID;

    /**
     * 商品ID
     */
    @JsonProperty("ProductID")
    private Long productID;

    /**
     * 属性值ID列表
     */
    @JsonProperty("PropertyValueIds")
    private String propertyValueIds;

    /**
     * 渠道编码
     */
    @JsonProperty("ChannelCode")
    private String channelCode;
}
