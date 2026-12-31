package com.jd.mallcoo.mp.mp.contract.request.todo;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 待处理事项编辑请求DTO
 */
@Data
@Schema(description = "待处理事项编辑请求")
public class TodoDoEditRequest {

    @Schema(description = "提交数据")
    @JsonProperty("postData")
    private TodoData postData;

    @Schema(description = "是否相似代码")
    @JsonProperty("similarCode")
    private Boolean similarCode;

    @Schema(description = "是否相似名称")
    @JsonProperty("similarName")
    private Boolean similarName;

    @Data
    @Schema(description = "待处理事项数据")
    public static class TodoData {

        @Schema(description = "ID")
        @JsonProperty("ID")
        private Long id;

        @Schema(description = "编码")
        @JsonProperty("Code")
        private String code;

        @Schema(description = "原编码")
        @JsonProperty("OldCode")
        private String oldCode;

        @Schema(description = "名称")
        @JsonProperty("Name")
        private String name;

        @Schema(description = "原名称")
        @JsonProperty("OldName")
        private String oldName;

        @Schema(description = "描述")
        @JsonProperty("Desc")
        private String desc;

        @Schema(description = "跳转链接")
        @JsonProperty("Url")
        private String url;
    }
}