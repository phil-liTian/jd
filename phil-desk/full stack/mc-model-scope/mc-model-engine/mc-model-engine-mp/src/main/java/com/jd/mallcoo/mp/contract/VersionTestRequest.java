package com.jd.mallcoo.mp.contract;

import io.swagger.v3.oas.annotations.media.Schema;
import jakarta.validation.constraints.NotBlank;
import jakarta.validation.constraints.NotNull;

/**
 * 版本测试请求
 *
 * @author mallcoo
 */
public class VersionTestRequest {

    @NotNull(message = "版本ID不能为空")
    @Schema(description = "模型版本ID")
    private Long modelVersionId;

    @NotBlank(message = "测试图片URL不能为空")
    @Schema(description = "测试图片 URL")
    private String imageUrl;

    public Long getModelVersionId() {
        return modelVersionId;
    }

    public void setModelVersionId(Long modelVersionId) {
        this.modelVersionId = modelVersionId;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }
}