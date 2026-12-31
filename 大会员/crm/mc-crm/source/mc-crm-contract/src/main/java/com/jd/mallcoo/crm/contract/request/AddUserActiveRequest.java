package com.jd.mallcoo.crm.contract.request;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;


/**
 * @author zzc
 */
@ApiModel(value = "用户激活记录")
public class AddUserActiveRequest {
    /**
     * 用户ID
     */
    @NotNull
    @ApiModelProperty(value = "用户ID")
    public Long userId;
    /**
     * 用户外部编号
     */
    @ApiModelProperty("用户外部编号")
    public String userRefId;
    /**
     * 激活项目ID
     */
    @ApiModelProperty(value = "激活项目ID")
    public Long projectId;
    /**
     * 激活时间
     */
    @ApiModelProperty(value = "激活时间")
    public LocalDateTime activeTime;
}
