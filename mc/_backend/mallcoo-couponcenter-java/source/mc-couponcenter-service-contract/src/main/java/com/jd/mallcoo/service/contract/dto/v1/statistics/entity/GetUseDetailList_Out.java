package com.jd.mallcoo.service.contract.dto.v1.statistics.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import java.time.LocalDateTime;

@ApiModel("核销明细列表 分页，按核销时间倒叙排列 实体")
public class GetUseDetailList_Out {
    @ApiModelProperty(value="券模板ID", required=false)
    private long CVRID;

    @ApiModelProperty(value="券名称", required=false)
    private String Name;

    @ApiModelProperty(value="券副标题", required=false)
    private String SubTitle;

    @ApiModelProperty(value="券码", required=false)
    private String VCode;

    @ApiModelProperty(value="核销时间", required=false)
    private LocalDateTime VeriTime;

    @ApiModelProperty(value="用户手机号", required=false)
    private String Mobile;

    @ApiModelProperty(value="券类型（枚举类型: CardVoucherType）", required=false)
    private int Type;

    @ApiModelProperty(value="核销人名称【如果核销渠道为开放平台，则这里存储的将是开发者名称】", required=false)
    private String OperatorName;

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getSubTitle() { return SubTitle; }
    public void setSubTitle(String SubTitle) { this.SubTitle = SubTitle; }

    public String getVCode() { return VCode; }
    public void setVCode(String VCode) { this.VCode = VCode; }

    public LocalDateTime getVeriTime() { return VeriTime; }
    public void setVeriTime(LocalDateTime VeriTime) { this.VeriTime = VeriTime; }

    public String getMobile() { return Mobile; }
    public void setMobile(String Mobile) { this.Mobile = Mobile; }

    public int getType() { return Type; }
    public void setType(int Type) { this.Type = Type; }

    public String getOperatorName() { return OperatorName; }
    public void setOperatorName(String OperatorName) { this.OperatorName = OperatorName; }
}