package com.jd.mallcoo.open.api.web.model.shop.v1;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

/**
 * 商家楼层模型
 * Shop Floor Model
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ShopFloor {

    /**
     * 楼层ID
     */
    @JsonProperty("FloorID")
    private Long floorID;

    /**
     * 所在楼层
     */
    @JsonProperty("FloorName")
    private String floorName;

    /**
     * 铺位号
     */
    @JsonProperty("DoorNo")
    private String doorNo;
}
