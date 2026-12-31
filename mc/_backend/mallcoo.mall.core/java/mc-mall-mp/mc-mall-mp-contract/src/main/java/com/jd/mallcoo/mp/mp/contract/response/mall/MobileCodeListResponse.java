package com.jd.mallcoo.mp.mp.contract.response.mall;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 手机区号列表响应DTO
 * 对应 .NET MallController.MobileCodeList 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "手机区号列表响应")
public class MobileCodeListResponse {

    @Schema(description = "区号列表")
    private List<InternationalMobileCodeDto> data;

    @Schema(description = "已选择的区号")
    private String selData;
}
