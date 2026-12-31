package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * 权限返回类，含层级结构
 *
 * @author damon
 * @date 2020-08-19
 */
@Data
public class PermissionStructureDTO {

    /**
     * 权限id
     */
    private Long id;

    /**
     * 父级权限id
     */
    private Long parentId;

    /**
     * 权限名称
     */
    private String name;

    /**
     * 描述
     */
    private String desc;

    /**
     * 当前权限的子权限集合
     */
    private List<PermissionStructureDTO> children;
}
