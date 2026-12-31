package com.jd.mallcoo.mp.mp.contract.response.basic;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

/**
 * 树形结构数据DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "树形结构数据")
public class TreeData {

    @JsonProperty("id")
    @Schema(description = "节点ID")
    private Long id;

    @JsonProperty("pId")
    @Schema(description = "父节点ID")
    private Long parentId;

    @JsonProperty("name")
    @Schema(description = "节点名称")
    private String name;

    @JsonProperty("open")
    @Schema(description = "是否展开")
    private Boolean open;

    @JsonProperty("isParent")
    @Schema(description = "是否父节点")
    private Boolean isParent;

    @JsonProperty("Code")
    @Schema(description = "编码")
    private String code;

    public static TreeData of(Long id, Long parentId, String name, Boolean open, Boolean isParent, String code) {
        TreeData data = new TreeData();
        data.setId(id);
        data.setParentId(parentId);
        data.setName(name);
        data.setOpen(open);
        data.setIsParent(isParent);
        data.setCode(code);
        return data;
    }
}
