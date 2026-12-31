package com.jd.mallcoo.mp.host.mp.contract.response.project;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;
import java.util.Map;

/**
 * 集团业务池列表视图响应
 */
@Data
@Schema(description = "集团业务池列表视图响应")
public class GroupBusinessPoolListViewResponse {

    @Schema(description = "业务池列表")
    private List<BusinessPoolDto> list;

    @Schema(description = "商场字典")
    private Map<Long, String> mallDic;

    @Schema(description = "集团ID")
    private Long groupId;

    /**
     * 业务池DTO
     */
    @Data
    @Schema(description = "业务池信息")
    public static class BusinessPoolDto {
        @Schema(description = "ID")
        private Long id;

        @Schema(description = "名称")
        private String name;

        @Schema(description = "集团ID")
        private Long groupId;

        @Schema(description = "状态")
        private Integer status;
    }
}
