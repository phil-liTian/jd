package com.jd.paas.custom.mp.contract.response.dto.student;

import com.jd.paas.custom.mp.contract.base.BaseDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:24
 * @Desc 学生认证记录
 */
@ApiModel(value = "学生认证记录")
@Data
public class StudentVerifyRecordDto extends BaseDTO {
    /**
     * 项目ID
     */
    @ApiModelProperty(value = "项目ID")
    private Long mallId;

    /**
     * 认证记录编号
     */
    @ApiModelProperty(value = "认证记录编号")
    private String verifyNo;

    /**
     * 用户id
     */
    @ApiModelProperty(value = "用户id")
    private Long userId;

    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "会员手机号")
    private String mobile;

    /**
     * 会员卡号
     */
    @ApiModelProperty(value = "会员卡号")
    private String cardNo;

    /**
     * 认证来源 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证
     */
    @ApiModelProperty(value = "认证来源 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证")
    private int verifySource;

    /**
     * 认证来源描述 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证
     */
    @ApiModelProperty(value = "认证来源描述")
    private String verifySourceDesc;

    /**
     * 自定义参数 邀请人UID、带参码标识、操作人账号
     */
    @ApiModelProperty(value = "自定义参数 邀请人UID、带参码标识、操作人账号")
    private String customParam;

    /**
     * 操作类型 1:认证 2:删除
     */
    @ApiModelProperty(value = "操作类型 1:认证 2:删除")
    private Integer operatorType;;

    /**
     * 操作类型说明
     */
    @ApiModelProperty(value = "操作类型说明")
    private String operatorTypeDesc;;

    /**
     * 认证有效期-开始
     */
    @ApiModelProperty(value = "认证有效期-开始")
    private LocalDateTime startTime;

    /**
     * 认证有效期-结束
     */
    @ApiModelProperty(value = "认证有效期-结束")
    private LocalDateTime endTime;
}
