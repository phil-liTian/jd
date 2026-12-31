package com.jd.mallcoo.mp.mp.contract.request.catering;

import com.jd.mallcoo.mp.pojo.entity.restaurant.ShopCateringConfig;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存订座配置请求DTO
 * 对应 RestaurantController.DoShopBookConfigEdit
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存订座配置请求")
public class DoShopBookConfigEditRequest {

    @Schema(description = "提交数据（JSON格式）", example = "{}")
    private ShopCateringConfig postData;
}
