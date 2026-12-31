package com.jd.mallcoo.settlement.contract.ts.dto;

import java.time.LocalDateTime;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 业务信息Model
 */
@ApiModel("业务信息Model")
public class BusinessInfoModel {
    @ApiModelProperty(value = "主键ID", required = false)
    private long ID;

    @ApiModelProperty(value = "投放渠道ID", required = false)
    private long PICID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallId;

    @ApiModelProperty(value = "有效开始时间", required = false)
    private LocalDateTime BeginTime;

    @ApiModelProperty(value = "有效结束时间", required = false)
    private LocalDateTime EndTime;

    @ApiModelProperty(value = "价格", required = false)
    private double Price;

    @ApiModelProperty(value = "创建人", required = false)
    private String Create;

    @ApiModelProperty(value = "记录创建人ID", required = false)
    private long CreateID;

    @ApiModelProperty(value = "记录创建时间", required = false)
    private LocalDateTime CreateTime;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getPICID() {
        return PICID;
    }

    public void setPICID(long PICID) {
        this.PICID = PICID;
    }

    public long getMallId() {
        return MallId;
    }

    public void setMallId(long MallId) {
        this.MallId = MallId;
    }

    public LocalDateTime getBeginTime() {
        return BeginTime;
    }

    public void setBeginTime(LocalDateTime BeginTime) {
        this.BeginTime = BeginTime;
    }

    public LocalDateTime getEndTime() {
        return EndTime;
    }

    public void setEndTime(LocalDateTime EndTime) {
        this.EndTime = EndTime;
    }

    public double getPrice() {
        return Price;
    }

    public void setPrice(double Price) {
        this.Price = Price;
    }

    public String getCreate() {
        return Create;
    }

    public void setCreate(String Create) {
        this.Create = Create;
    }

    public long getCreateID() {
        return CreateID;
    }

    public void setCreateID(long CreateID) {
        this.CreateID = CreateID;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }
}
