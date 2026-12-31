package com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.io.Serializable;

/**
 * 根据券模板ID获取商户参数
 */
@Data
public class GetShopByCVRIDParam implements Serializable {
    private static final long serialVersionUID = 1L;

    @Schema(description = "商场ID【选填】【传入后会在适用商场中匹配此商场并放到集合第一个】", required = false)
    private long MallID;

    @Schema(description = "券模板ID【必填】", required = true)
    private long CVRID;

}
