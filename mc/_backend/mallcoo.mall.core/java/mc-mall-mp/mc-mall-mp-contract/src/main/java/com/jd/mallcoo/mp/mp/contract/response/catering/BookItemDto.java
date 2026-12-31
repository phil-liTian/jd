package com.jd.mallcoo.mp.mp.contract.response.catering;

import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.Date;

/**
 * 订座项DTO
 *
 * @author mallcoo
 */
@Data
@Schema(description = "订座项")
public class BookItemDto {

    @Schema(description = "订座ID")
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

    @Schema(description = "订座日期")
    private Date bookDate;

    @Schema(description = "订座时间")
    private String bookTime;

    @Schema(description = "人数")
    private Integer peopleCount;

    @Schema(description = "状态")
    private Integer status;

    @Schema(description = "状态描述")
    private String statusDesc;

    @Schema(description = "创建时间")
    private Date createTime;

    @Schema(description = "备注")
    private String remark;
}
