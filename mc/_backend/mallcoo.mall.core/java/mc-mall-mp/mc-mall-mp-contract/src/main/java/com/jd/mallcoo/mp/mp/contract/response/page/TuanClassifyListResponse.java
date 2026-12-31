package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.TuanClassifyListItemDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 团购分类列表响应DTO
 */
@Data
@Schema(description = "团购分类列表响应")
public class TuanClassifyListResponse {
    
    @Schema(description = "分类列表")
    private List<TuanClassifyListItemDTO> classifyList;
}
