package com.jd.mallcoo.service.contract.dto.v1.statistics.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

@ApiModel("券发放统计明细（分页，每日发放明细） 实体")
public class GetDetailSendStatisticsList_Out {
    @ApiModelProperty(value="券ID", required=false)
    private long CouponID;

    @ApiModelProperty(value="券模板ID", required=false)
    private long CVRID;

    @ApiModelProperty(value="券名称", required=false)
    private String Name;

    @ApiModelProperty(value="券副标题", required=false)
    private String SubTitle;

    @ApiModelProperty(value="发券时间", required=false)
    private LocalDateTime CreateTime;

    @ApiModelProperty(value="用户昵称", required=false)
    private String NickName;

    @ApiModelProperty(value="券类别（枚举类型: CardVoucherType）", required=false)
    private int Type;

    public long getCouponID() { return CouponID; }
    public void setCouponID(long CouponID) { this.CouponID = CouponID; }

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getSubTitle() { return SubTitle; }
    public void setSubTitle(String SubTitle) { this.SubTitle = SubTitle; }

    public LocalDateTime getCreateTime() { return CreateTime; }
    public void setCreateTime(LocalDateTime CreateTime) { this.CreateTime = CreateTime; }

    public String getNickName() { return NickName; }
    public void setNickName(String NickName) { this.NickName = NickName; }

    public int getType() { return Type; }
    public void setType(int Type) { this.Type = Type; }
}