package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/22 11:32
 */
@Data
public class PermissionSiteDTO {

    /**
     * 站点Id
     */
    private Integer siteId;

    /**
     * 当前权限的子权限集合
     */
    private List<PermissionStructureDTO> group;
}
