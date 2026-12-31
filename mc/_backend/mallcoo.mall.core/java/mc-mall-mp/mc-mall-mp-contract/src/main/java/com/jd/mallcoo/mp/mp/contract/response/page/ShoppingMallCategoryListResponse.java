package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.ShoppingMallCategoryListItemDTO;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场品类列表响应DTO
 */
@Data
@Schema(description = "商场品类列表响应")
public class ShoppingMallCategoryListResponse {
    
    @Schema(description = "品类列表")
    private List<ShoppingMallCategoryListItemDTO> categoryList;
}
