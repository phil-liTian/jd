package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.contract.dto.PermissionDTO;
import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 11:28
 */
@Data
public class CMSUserDetailDTO extends CMSUserDTO {

    /**
     * 用户权限点
     */
    @JsonProperty("PermissionList")
    private List<PermissionDTO> permissionList;

    /**
     * 子集团名称
     */
    @JsonProperty("SubGroupName")
    private String subGroupName;


}
