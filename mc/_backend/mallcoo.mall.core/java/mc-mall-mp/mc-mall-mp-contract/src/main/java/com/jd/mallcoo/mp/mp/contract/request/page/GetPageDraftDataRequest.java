package com.jd.mallcoo.mp.mp.contract.request.page;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 获取页面草稿数据请求DTO
 * 对应 getPageDraftData 方法参数
 * 前端 pageedit.js GetPageDraftData 发送大写 ID，故增加 setID 别名以兼容 @ModelAttribute 绑定
 */
@Data
@Schema(description = "获取页面草稿数据请求")
public class GetPageDraftDataRequest {

    @JsonProperty("ID")
    @Schema(description = "草稿ID", required = true)
    private Long id;

    @JsonProperty("PlatForm")
    @Schema(description = "平台类型", required = true)
    private Integer platForm;

    /**
     * 别名 setter：兼容前端大写 ID 入参（@ModelAttribute 按属性名大小写敏感绑定）
     */
    public void setID(Long id) {
        this.id = id;
    }
}
