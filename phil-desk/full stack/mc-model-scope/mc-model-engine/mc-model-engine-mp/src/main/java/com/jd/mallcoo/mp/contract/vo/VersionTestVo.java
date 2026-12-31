package com.jd.mallcoo.mp.contract.vo;

import io.swagger.v3.oas.annotations.media.Schema;

import java.util.List;

/**
 * 版本测试结果
 *
 * @author mallcoo
 */
@Schema(description = "版本测试结果")
public class VersionTestVo {

    @Schema(description = "整笔识别状态 1-成功 2-部分成功 3-失败")
    private Integer status;

    @Schema(description = "测试订单号（用于追踪落库数据）")
    private String orderNo;

    @Schema(description = "提示信息")
    private String message;

    @Schema(description = "字段级识别结果")
    private List<VersionTestField> fields;

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }

    public String getOrderNo() {
        return orderNo;
    }

    public void setOrderNo(String orderNo) {
        this.orderNo = orderNo;
    }

    public String getMessage() {
        return message;
    }

    public void setMessage(String message) {
        this.message = message;
    }

    public List<VersionTestField> getFields() {
        return fields;
    }

    public void setFields(List<VersionTestField> fields) {
        this.fields = fields;
    }
}