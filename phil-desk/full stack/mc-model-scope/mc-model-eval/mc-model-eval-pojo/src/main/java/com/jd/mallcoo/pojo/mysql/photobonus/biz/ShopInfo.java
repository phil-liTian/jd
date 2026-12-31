package com.jd.mallcoo.pojo.mysql.photobonus.biz;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.fasterxml.jackson.annotation.JsonIgnoreProperties;

/** Doris 订单商户结果中评测集导入所需的字段。 */
@JsonIgnoreProperties(ignoreUnknown = true)
public class ShopInfo {
    @JsonProperty("shop_name")
    private String shopName;

    public String getShopName() { return shopName; }
    public void setShopName(String shopName) { this.shopName = shopName; }
}
