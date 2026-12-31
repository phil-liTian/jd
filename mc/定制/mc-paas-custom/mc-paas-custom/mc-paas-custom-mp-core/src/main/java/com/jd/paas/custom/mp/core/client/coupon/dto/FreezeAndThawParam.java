package com.jd.paas.custom.mp.core.client.coupon.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

/**
 * @Author penghaiqing3
 * @Date 2025/2/12 16:49
 * @Desc TODO
 */
@Data
public class FreezeAndThawParam {

    /**
     * 项目ID【必填】
     */
    @ApiModelProperty(value = "项目ID", required = true)
    private long mallID;

    /**
     * 用户ID【选填（填则查询此用户下的，不填则不分用户）】
     */
    @ApiModelProperty(value = "用户ID")
    private long userID;

    /**
     * 事务ID【二者选其一】（发券时传入的事务ID[即：三级渠道ID]，一旦传入则代表当前事物下的券通通冻结或解冻，请谨慎操作）
     */
    @ApiModelProperty(value = "事务ID")
    private String bussinessID;

    /**
     * 券ID【二者选其一】（此字段优先级最高，一旦有值则只使用此字段并且忽略【事务ID】字段，请谨慎操作）
     */
    @ApiModelProperty(value = "券ID")
    private long couponID;

    /**
     * 是否冻结【必填】（true：冻结 false：解冻[恢复正常]）
     */
    @ApiModelProperty(value = "是否冻结", required = true)
    @JsonProperty("IsFreeze")
    private boolean isFreeze;

    /**
     * 变更渠道【必填】
     */
    @ApiModelProperty(value = "变更渠道", required = true)
    private int changeChannel;

    /**
     * 变更平台【必填】
     */
    @ApiModelProperty(value = "变更平台", required = true)
    private int changePlatform;

    /**
     * 变更人ID【必填】（如果是系统操作这里填写【1】）
     */
    @ApiModelProperty(value = "变更人ID", required = true)
    private long changePeopleID;

    /**
     * 变更人【必填】（如果是系统操作这里填写【团购系统、券系统...】）
     */
    @ApiModelProperty(value = "变更人", required = true)
    private String changePeople;
}
