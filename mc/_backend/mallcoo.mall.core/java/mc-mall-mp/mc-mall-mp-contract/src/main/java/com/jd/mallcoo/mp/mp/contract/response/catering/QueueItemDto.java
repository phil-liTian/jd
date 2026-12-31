package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 排号项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "排号项")
public class QueueItemDto {

    @Schema(description = "排号ID")
    private Long id;

    @Schema(description = "商户ID")
    private Long shopID;

    @Schema(description = "商户名称")
    private String shopName;

    @Schema(description = "用户ID")
    private String userId;

    @Schema(description = "用户昵称")
    private String userName;

    @Schema(description = "手机号")
    private String mobile;

    @Schema(description = "排号号码")
    private String queueNo;

    @Schema(description = "排号类型")
    private Integer queueType;

    @Schema(description = "排号类型描述")
    private String queueTypeDesc;

    @Schema(description = "订单状态")
    private Integer orderStatus;

    @Schema(description = "订单状态描述")
    private String orderStatusDesc;

    @Schema(description = "VIP状态")
    private Integer vipStatus;

    @Schema(description = "VIP状态描述")
    private String vipStatusDesc;

    @Schema(description = "创建时间")
    private Date createTime;

    @Schema(description = "就餐人数")
    private Integer peopleCount;

    @Schema(description = "备注")
    private String remark;
}
