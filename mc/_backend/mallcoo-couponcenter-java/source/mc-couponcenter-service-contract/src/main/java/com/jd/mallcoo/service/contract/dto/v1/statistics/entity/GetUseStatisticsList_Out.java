package com.jd.mallcoo.service.contract.dto.v1.statistics.entity;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

@ApiModel("获取券核销统计列表（分页，支持按照券名称来查询） 实体")
public class GetUseStatisticsList_Out {
    @ApiModelProperty(value="券模板名称", required=false)
    private long CVRID;

    @ApiModelProperty(value="券名称", required=false)
    private String Name;

    @ApiModelProperty(value="券副标题", required=false)
    private String SubTitle;

    @ApiModelProperty(value="券类型（枚举类型: CardVoucherType）", required=false)
    private int Type;

    public long getCVRID() { return CVRID; }
    public void setCVRID(long CVRID) { this.CVRID = CVRID; }

    public String getName() { return Name; }
    public void setName(String Name) { this.Name = Name; }

    public String getSubTitle() { return SubTitle; }
    public void setSubTitle(String SubTitle) { this.SubTitle = SubTitle; }

    public int getType() { return Type; }
    public void setType(int Type) { this.Type = Type; }
}