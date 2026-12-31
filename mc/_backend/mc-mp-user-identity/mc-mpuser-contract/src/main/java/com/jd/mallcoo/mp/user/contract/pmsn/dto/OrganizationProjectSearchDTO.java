package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/28 18:37
 */
@Data
public class OrganizationProjectSearchDTO {
    /**
     * 组织id
     */
    private Long id;
    /**
     * 组织编号
     */
    private Long code;

    /**
     * 组织编号
     */
    private Long groupId;

    /**
     * 组织名称
     */
    private String name;

    /**
     * 组织描述
     */
    private String desc;

    /**
     * 是否叶子节点
     */
    private Boolean leaf;
}
