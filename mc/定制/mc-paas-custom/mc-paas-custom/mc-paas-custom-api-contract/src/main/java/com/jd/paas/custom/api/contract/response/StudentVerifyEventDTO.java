package com.jd.paas.custom.api.contract.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.io.Serializable;
import java.time.LocalDateTime;

@Data
public class StudentVerifyEventDTO implements Serializable {
    /**
     * 项目ID
     * 用于标识特定的项目或商户
     */
    @ApiModelProperty(value = "项目ID")
    private Long mallId;

    /**
     * 邀请人userId
     * 发起邀请的用户的唯一标识符
     */
    @ApiModelProperty(value = "邀请人userId")
    private Long inviteUserId;

    /**
     * 被邀请人userId
     * 接受邀请的用户的唯一标识符
     */
    @ApiModelProperty(value = "被邀请人userId")
    private Long beInvitedUserId;

    /**
     * 认证时间
     * 用户完成认证的具体时间点
     */
    @ApiModelProperty(value = "认证时间")
    private LocalDateTime authTime;

    /**
     * 认证来源
     * 表示认证的渠道或方式的数字代码
     * 具体含义需要参考相关文档或枚举定义
     */
    @ApiModelProperty(value = "认证来源")
    private int authSource;

    /**
     * 认证来源描述
     * 对认证来源的文字描述，便于理解
     */
    @ApiModelProperty(value = "认证来源描述")
    private String authSourceDesc;

    /**
     * 自定义参数
     * 可用于存储额外的、非标准的信息
     * 格式和内容根据具体需求而定
     */
    @ApiModelProperty(value = "自定义参数")
    private String customParam;

}
