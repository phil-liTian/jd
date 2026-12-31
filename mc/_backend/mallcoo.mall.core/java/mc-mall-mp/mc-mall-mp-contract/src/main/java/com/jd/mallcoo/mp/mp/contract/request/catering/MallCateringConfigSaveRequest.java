package com.jd.mallcoo.mp.mp.contract.request.catering;

import com.jd.mallcoo.mp.pojo.entity.restaurant.MallQueueConfig;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 保存商场餐饮配置请求DTO
 * 对应 RestaurantController.DoMallCateringConfigEdit
 *
 * @author mallcoo
 */
@Data
@Schema(description = "保存商场餐饮配置请求")
public class MallCateringConfigSaveRequest {

    @Schema(description = "提交数据")
    private MallQueueConfig postData;
}
