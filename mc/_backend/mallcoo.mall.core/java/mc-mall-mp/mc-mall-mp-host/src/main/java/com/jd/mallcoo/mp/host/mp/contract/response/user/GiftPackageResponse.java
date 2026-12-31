package com.jd.mallcoo.mp.host.mp.contract.response.user;

import com.jd.mallcoo.mp.mp.contract.response.user.GiftPackageDTO;
import com.jd.mallcoo.mp.mp.contract.response.user.PromotionDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 新人大礼包响应
 */
@Data
@Schema(description = "新人大礼包响应")
public class GiftPackageResponse {

    @Schema(description = "礼包信息")
    private GiftPackageDTO giftPackage;

    @Schema(description = "关联优惠活动")
    private PromotionDTO promotion;

    @Schema(description = "商场ID")
    private Long mallID;

    @Schema(description = "礼包类型")
    private Integer giftPackageType;
}
