package com.jd.mallcoo.mp.mp.contract.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;
import java.util.List;

/**
 * 集团业务池请求
 */
@Data
@Schema(description = "集团业务池请求")
public class GroupBusinessPoolRequest {

    @JsonProperty("BusinessPoolID")
    @Schema(description = "业务池ID")
    private Long businessPoolID;

    @JsonProperty("GroupID")
    @Schema(description = "集团ID")
    private Long groupID;

    @JsonProperty("Name")
    @Schema(description = "名称")
    private String name;

    /**
     * <p>枚举类型: BusinessType</p>
     */
    @JsonProperty("BusinessType")
    @Schema(description = "业务类型")
    private Integer businessType;

    @JsonProperty("PrivateCRMBusinessPoolID")
    @Schema(description = "私有CRM业务池ID")
    private Long privateCRMBusinessPoolID;

    @JsonProperty("IDList")
    @Schema(description = "ID列表")
    private List<Long> idList;
}
