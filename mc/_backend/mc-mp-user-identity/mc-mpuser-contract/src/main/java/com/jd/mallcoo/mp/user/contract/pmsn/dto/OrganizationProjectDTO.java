package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/27 14:18
 */
@Data
public class OrganizationProjectDTO {

    /**
     * 组织编号
     */
    private Long code;

    /**
     * 组织名称
     */
    private String name;

    /**
     * 组织描述
     */
    private String desc;

    /**
     * 子项目
     */
    private List<OrganizationProjectDTO> children;
}
