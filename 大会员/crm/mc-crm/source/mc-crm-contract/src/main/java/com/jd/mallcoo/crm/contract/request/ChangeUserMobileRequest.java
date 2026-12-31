package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotBlank;

/**
 * @author zzc
 */
public class ChangeUserMobileRequest {
    /**
     * 新手机号
     */
    @ApiModelProperty(value = "新手机号")
    @NotBlank
    public String mobile;

    @ApiModelProperty(value = "集团Id")
    public long groupId;
    /**
     * 项目Id
     */
    @ApiModelProperty(value = "项目Id")
    public long projectId;
    /**
     * 用户ID
     */
    @ApiModelProperty(value = "用户ID")
    public long userId;
    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    public String userRefId;
    /**
     * 修改人ID
     */
    @ApiModelProperty(value = "修改人ID")
    public long modifyUserId;
    /**
     * 修改人姓名
     */
    @ApiModelProperty(value = "修改人姓名")
    public String modifyUserName;
}
