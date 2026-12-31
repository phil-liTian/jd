package com.jd.mallcoo.mp.host.mp.contract.request.project;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 插入或更新集团业务池请求
 */
@Data
@Schema(description = "插入或更新集团业务池请求")
public class InsertUpdateGroupBusinessPoolRequest {

    @Schema(description = "业务池ID")
    @JsonProperty("BusinessPoolID")
    private Long businessPoolId;
    @Schema(description = "集团ID")
    @JsonProperty("GroupID")
    private long groupId;
    @Schema(description = "名称")
    @JsonProperty("Name")
    private String name;
    @Schema(description = "业务类型")
    @JsonProperty("BusinessType")
    private Integer businessType;
    @Schema(description = "私有CRM业务池ID")
    @JsonProperty("PrivateCRMBusinessPoolID")
    private Long privateCrmBusinessPoolId;
    @Schema(description = "ID列表")
    @JsonProperty("IDList")
    private List<Long> idList;
}
