package com.jd.mallcoo.custom.contract.response.ghTicket;

import io.swagger.annotations.ApiModelProperty;

public class ProductInfoResponse {

    /**
     * 产品编码
     */
    @ApiModelProperty(value = "产品编码")
    private String code;

    /**
     * 产品名称
     */
    @ApiModelProperty(value = "产品名称")
    private String name;

    /**
     * 票种类型 0基础票 1套票
     */
    @ApiModelProperty(value = "票种类型")
    private int ticketType;

    /**
     * 票种名称
     */
    @ApiModelProperty(value = "票种名称")
    private String ticketName;

    /**
     * 景区名称
     */
    @ApiModelProperty(value = "景区名称")
    private String scenicName;

    /**
     * 挂牌价
     */
    @ApiModelProperty(value = "挂牌价")
    private double listPrice;

    /**
     * 结算价
     */
    @ApiModelProperty(value = "结算价")
    private double settlePrice;


    /**
     * 是否免费：0否 1是
     */
    @ApiModelProperty(value = "是否免费")
    private int feeTicket;

    /**
     * 是否当日票 0否 1是
     */
    @ApiModelProperty(value = "是否当日票")
    private int isCurrentDate;

    /**
     * 是否分时库存 0否 1是
     */
    @ApiModelProperty(value = "是否分时库存")
    private int needDaypart;

    /**
     * 可售日期起
     */
    @ApiModelProperty(value = "可售日期起")
    private String saleDateStart;

    /**
     * 可售日期止
     */
    @ApiModelProperty(value = "可售日期止")
    private String saleDateEnd;

    /**
     * 备注
     */
    @ApiModelProperty(value = "备注")
    private String remark;

    /**
     * 创建时间
     */
    @ApiModelProperty(value = "创建时间")
    private String createTime;

    /**
     * 更新时间
     */
    @ApiModelProperty(value = "更新时间")
    private String updateTime;
    

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getTicketType() {
        return ticketType;
    }

    public void setTicketType(int ticketType) {
        this.ticketType = ticketType;
    }

    public String getTicketName() {
        return ticketName;
    }

    public void setTicketName(String ticketName) {
        this.ticketName = ticketName;
    }

    public String getScenicName() {
        return scenicName;
    }

    public void setScenicName(String scenicName) {
        this.scenicName = scenicName;
    }

    public double getListPrice() {
        return listPrice;
    }

    public void setListPrice(double listPrice) {
        this.listPrice = listPrice;
    }

    public double getSettlePrice() {
        return settlePrice;
    }

    public void setSettlePrice(double settlePrice) {
        this.settlePrice = settlePrice;
    }

    public int getFeeTicket() {
        return feeTicket;
    }

    public void setFeeTicket(int feeTicket) {
        this.feeTicket = feeTicket;
    }

    public int getIsCurrentDate() {
        return isCurrentDate;
    }

    public void setIsCurrentDate(int isCurrentDate) {
        this.isCurrentDate = isCurrentDate;
    }

    public int getNeedDaypart() {
        return needDaypart;
    }

    public void setNeedDaypart(int needDaypart) {
        this.needDaypart = needDaypart;
    }

    public String getSaleDateStart() {
        return saleDateStart;
    }

    public void setSaleDateStart(String saleDateStart) {
        this.saleDateStart = saleDateStart;
    }

    public String getSaleDateEnd() {
        return saleDateEnd;
    }

    public void setSaleDateEnd(String saleDateEnd) {
        this.saleDateEnd = saleDateEnd;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getCreateTime() {
        return createTime;
    }

    public void setCreateTime(String createTime) {
        this.createTime = createTime;
    }

    public String getUpdateTime() {
        return updateTime;
    }

    public void setUpdateTime(String updateTime) {
        this.updateTime = updateTime;
    }
}
