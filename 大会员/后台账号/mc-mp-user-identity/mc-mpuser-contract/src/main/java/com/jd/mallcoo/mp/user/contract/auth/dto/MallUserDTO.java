package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import lombok.Data;

import javax.validation.constraints.NotBlank;
import javax.validation.constraints.NotEmpty;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/24 11:36
 */
@Data
public class MallUserDTO extends CMSUserDTO {
    /**
     * 登录名
     */
    @JsonProperty("Name")
    @NotBlank
    private String name;

    /**
     * 用户新增时传入值(仅限新增时使用)
     */
    @JsonProperty("UserAddPassword")
    @NotBlank
    private String userAddPassword;

    /**
     * 关联商场ID
     */
    @JsonProperty("MallIDList")
    @NotEmpty
    private List<Long> mallIDList;

}