package com.jd.mallcoo.mp.mp.contract.response.page;

import com.jd.mallcoo.mp.mp.contract.dto.page.ContentCategoryListItemDto;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 内容分类响应DTO
 * 对应 getContentCategory 返回
 */
@Data
@Schema(description = "内容分类响应")
public class ContentCategoryResponse {

    @Schema(description = "分类列表")
    private List<ContentCategoryListItemDto> categories;
}
