package com.jd.mallcoo.service.inner.contract.v1.taskz.model;

import java.time.LocalDateTime;
import java.util.List;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("商户关联业务关系MQ消息体Model")
public class ShopRelationMqModel {

    @ApiModelProperty(value = "唯一ID", required = false)
    private String ID;

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "券模板编号", required = false)
    private String CVRNo;

    @ApiModelProperty(value = "投放ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "第三方ID（投放时传入的一级渠道ID）【删除投放时无值】", required = false)
    private String ThirdPartyID;

    @ApiModelProperty(value = "对应的商户ID集合【删除投放时无值】", required = false)
    private List<Long> ShopIDList;

    @ApiModelProperty(value = "渠道ID（投放时传入的PutInChannelID）", required = false)
    private long PutInChannelID;

    @ApiModelProperty(value = "操作类型（1：删除，2：修改）", required = false)
    private int OperateType;

    @ApiModelProperty(value = "创建时间", required = false)
    private LocalDateTime CreateTime;

    public String getID() {
        return ID;
    }

    public void setID(String ID) {
        this.ID = ID;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long MallID) {
        this.MallID = MallID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public String getCVRNo() {
        return CVRNo;
    }

    public void setCVRNo(String CVRNo) {
        this.CVRNo = CVRNo;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public String getThirdPartyID() {
        return ThirdPartyID;
    }

    public void setThirdPartyID(String ThirdPartyID) {
        this.ThirdPartyID = ThirdPartyID;
    }

    public List<Long> getShopIDList() {
        return ShopIDList;
    }

    public void setShopIDList(List<Long> ShopIDList) {
        this.ShopIDList = ShopIDList;
    }

    public long getPutInChannelID() {
        return PutInChannelID;
    }

    public void setPutInChannelID(long PutInChannelID) {
        this.PutInChannelID = PutInChannelID;
    }

    public int getOperateType() {
        return OperateType;
    }

    public void setOperateType(int OperateType) {
        this.OperateType = OperateType;
    }

    public LocalDateTime getCreateTime() {
        return CreateTime;
    }

    public void setCreateTime(LocalDateTime CreateTime) {
        this.CreateTime = CreateTime;
    }
}
