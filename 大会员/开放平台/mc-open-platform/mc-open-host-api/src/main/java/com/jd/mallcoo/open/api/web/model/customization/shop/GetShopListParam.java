package com.jd.mallcoo.open.api.web.model.customization.shop;

import lombok.AllArgsConstructor;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;
import lombok.NoArgsConstructor;

import javax.validation.constraints.NotBlank;

/**
 * 获取商户列表参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class GetShopListParam {
    /**
     * 关键词
     */
    @NotBlank(message = "关键词不能为空")
    @JsonProperty("Keyword")
    private String keyword;
}
