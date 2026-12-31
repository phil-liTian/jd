package com.jd.mallcoo.mp.host.mp.contract.response.custompage;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 显示商场分组模型
 * 对应 C#: ShowGroupMallModel
 */
@Data
@Schema(description = "显示商场分组模型")
public class ShowGroupMallModel {
    
    @JsonProperty("GroupID")
    @Schema(description = "分组ID")
    private Long groupID;
    
    @Schema(description = "分组名称")
    private String groupName;
    
    @Schema(description = "商场模型列表")
    private List<GroupMallModel> groupMallModelList;
}
