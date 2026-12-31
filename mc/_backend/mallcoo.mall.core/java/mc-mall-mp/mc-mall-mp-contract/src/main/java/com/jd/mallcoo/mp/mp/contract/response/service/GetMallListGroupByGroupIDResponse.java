package com.jd.mallcoo.mp.mp.contract.response.service;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 商场分组列表响应DTO
 * 对应 .NET ServiceController.GetMallListGroupByGoupID
 *
 * @author mallcoo
 */
@Data
@Schema(description = "商场分组列表响应")
public class GetMallListGroupByGroupIDResponse {

    @JsonProperty("Data")
    @Schema(description = "商场数据列表")
    private List<MallBaseInfoModel> data;

    @JsonProperty("Data2")
    @Schema(description = "分组数据列表")
    private List<GroupBaseInfoModel> data2;

    public GetMallListGroupByGroupIDResponse() {
    }

    /**
     * 商场基础信息模型
     */
    @Data
    @Schema(description = "商场基础信息")
    public static class MallBaseInfoModel {

        @JsonProperty("ID")
        @Schema(description = "商场ID")
        private Long id;

        @JsonProperty("Name")
        @Schema(description = "商场名称")
        private String name;

        @JsonProperty("GroupID")
        @Schema(description = "分组ID")
        private Long groupID;
    }

    /**
     * 分组基础信息模型
     */
    @Data
    @Schema(description = "分组基础信息")
    public static class GroupBaseInfoModel {

        @JsonProperty("ID")
        @Schema(description = "分组ID")
        private Long id;

        @JsonProperty("Name")
        @Schema(description = "分组名称")
        private String name;
    }
}
