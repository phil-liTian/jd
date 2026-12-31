package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 角色分组实体
 */
@Data
public class RoleGroupDTO {
    /**
     * 通用角色
     */
    private List<RoleCheckDto> currencyRole;
    /**
     * 集团角色
     */
    private Map<String, List<RoleCheckDto>> mallGroupRole;

    /**
     * 商场角色
     */
    private Map<String, List<RoleCheckDto>> mallRole;


    public RoleGroupDTO() {
        this.currencyRole = new ArrayList<>();
        this.mallRole = new HashMap<>();
        this.mallGroupRole = new HashMap<>();
    }
}
