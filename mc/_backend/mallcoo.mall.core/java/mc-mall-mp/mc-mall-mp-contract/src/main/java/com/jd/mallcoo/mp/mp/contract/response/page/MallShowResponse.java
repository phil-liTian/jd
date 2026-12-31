package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.MallListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场展示响应DTO
 * 对应 mallShow 返回
 */
@Data
@Schema(description = "商场展示响应")
public class MallShowResponse {

    @Schema(description = "可选商场列表")
    private List<MallListItemDto> canSelMallList;

    @Schema(description = "已选商场ID列表")
    private List<Long> selectedMallIdList;
}
