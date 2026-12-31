package com.jd.mallcoo.open.api.web.model.shop.v1.param;

import com.jd.mallcoo.open.api.web.model.shop.v1.UpdateShopModel;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.List;

/**
 * 更新商家列表参数
 * Update Shop List Parameter
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class UpdateShopListParam {

    /**
     * 商家列表
     */
    @JsonProperty("ShopList")
    private List<UpdateShopModel> shopList;
}
