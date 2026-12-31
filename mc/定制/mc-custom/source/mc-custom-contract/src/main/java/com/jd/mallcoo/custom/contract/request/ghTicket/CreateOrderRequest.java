package com.jd.mallcoo.custom.contract.request.ghTicket;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

public class CreateOrderRequest extends BaseUserIdRequest {

    /**
     * 产品编码
     */
    @ApiModelProperty(value = "产品编码")
    private String productCode;

    public String getProductCode() {
        return productCode;
    }

    public void setProductCode(String productCode) {
        this.productCode = productCode;
    }

    /**
     * 游玩日期
     */
    @ApiModelProperty(value = "游玩日期")
    private String useDate;

    /**
     * 场次名称
     */
    @ApiModelProperty(value = "场次名称")
    private String daypartName;

    /**
     * 场次开始时间(分时产品必传)
     */
    @ApiModelProperty(value = "场次开始时间(分时产品必传)")
    private String daypartStartTime;

    /**
     * 场次结束时间(分时产品必传)
     */
    @ApiModelProperty(value = "场次结束时间(分时产品必传)")
    private String daypartEndTime;

    /**
     * 预订数量
     */
    @ApiModelProperty(value = "预订数量")
    private int quantity;

    public String getUseDate() {
        return useDate;
    }

    public void setUseDate(String useDate) {
        this.useDate = useDate;
    }

    public String getDaypartName() {
        return daypartName;
    }

    public void setDaypartName(String daypartName) {
        this.daypartName = daypartName;
    }

    public String getDaypartStartTime() {
        return daypartStartTime;
    }

    public void setDaypartStartTime(String daypartStartTime) {
        this.daypartStartTime = daypartStartTime;
    }

    public String getDaypartEndTime() {
        return daypartEndTime;
    }

    public void setDaypartEndTime(String daypartEndTime) {
        this.daypartEndTime = daypartEndTime;
    }

    public int getQuantity() {
        return quantity;
    }

    public void setQuantity(int quantity) {
        this.quantity = quantity;
    }
}
