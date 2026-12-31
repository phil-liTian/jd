package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

/**
 * 角色条目 DTO
 */
@Data
public class RoleItemDTO {

    /**
     * 角色ID
     */
    @JsonProperty("RoleID")
    private Long roleID;

    /**
     * 角色名称
     */
    @JsonProperty("RoleName")
    private String roleName;

    /**
     * 角色类型
     *
     * <p>枚举类型: RoleType</p>
     * <p>枚举值: 1-集团角色, 2-商场角色</p>
     */
    @JsonProperty("RoleType")
    private Integer roleType;
}
