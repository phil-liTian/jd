package com.jd.paas.custom.mp.contract.request.student;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.jd.paas.custom.mp.contract.base.BasePageRequest;
import io.swagger.annotations.ApiModelProperty;
import io.swagger.annotations.ApiOperation;
import lombok.Data;

import java.time.LocalDateTime;

/**
 * @Author penghaiqing3
 * @Date 2025/2/27 11:14
 * @Desc 认证记录查询
 */
@ApiOperation("认证记录查询")
@Data
public class VerifyRecordListRequest extends BasePageRequest {
    /**
     * 会员手机号
     */
    @ApiModelProperty(value = "会员手机号")
    private String mobile;

    /**
     * 卡号
     */
    @ApiModelProperty(value = "卡号")
    private String cardNo;

    /**
     * 认证来源 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证
     */
    @ApiModelProperty(value = "认证来源 1:主动认证 2:邀请认证 3:扫码认证 4:批量认证 5:客服认证")
    private Integer verifySource;

    /**
     * 自定义参数 邀请人UID、带参码标识、操作人账号
     */
    @ApiModelProperty(value = "自定义参数 邀请人UID、带参码标识、操作人账号")
    private String customParam;

    /**
     * 操作类型 1:认证 2:删除
     */
    @ApiModelProperty(value = "操作类型 1:认证 2:删除")
    private Integer operatorType;

    /**
     * 创建时间-开始
     */
    @ApiModelProperty(value = "创建时间-开始")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createStartTime;

    /**
     * 创建时间-结束
     */
    @ApiModelProperty(value = "创建时间-结束")
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss")
    private LocalDateTime createEndTime;
}
