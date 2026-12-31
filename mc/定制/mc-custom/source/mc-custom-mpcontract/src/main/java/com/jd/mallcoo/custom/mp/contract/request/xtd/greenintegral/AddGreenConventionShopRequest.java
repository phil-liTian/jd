package com.jd.mallcoo.custom.mp.contract.request.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-08-17
 */
public class AddGreenConventionShopRequest extends BaseMallIDRequest {
     /**
      * 商户ID合集
      */
     @JsonProperty("ShopIds")
     private List<Long> shopIds;

     public List<Long> getShopIds() {
          return shopIds;
     }

     public void setShopIds(List<Long> shopIds) {
          this.shopIds = shopIds;
     }
}
