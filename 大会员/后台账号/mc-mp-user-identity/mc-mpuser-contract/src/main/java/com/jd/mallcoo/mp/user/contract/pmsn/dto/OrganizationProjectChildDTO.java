package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/10/15 11:09
 */
@Data
public class OrganizationProjectChildDTO {

    /**
     * 组织编号
     */
    private Long code;
    /**
     * 组织名称
     */
    private String name;
    /**
     * 父级组织名称
     */
    private String parentName;
}
