package com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 通过发券ID查询券模板信息 返回值
 */
@ApiModel("通过发券ID查询券模板信息 返回值")
public class GetCardVoucherRuleBySCIIDModel {

    @ApiModelProperty(value = "卡券模板ID", required = false)
    private long ID;

    @ApiModelProperty(value = "投放券模板ID", required = false)
    private long PICMID;

    @ApiModelProperty(value = "券名称(标题)", required = false)
    private String Name;

    @ApiModelProperty(value = "副标题", required = false)
    private String Subtitle;

    @ApiModelProperty(value = "类型", required = false)
    private int Type;

    @ApiModelProperty(value = "类型简称", required = false)
    private String TypeName;

    @ApiModelProperty(value = "简介", required = false)
    private String Desc;

    @ApiModelProperty(value = "使用时段", required = false)
    private String PartTime;

    @ApiModelProperty(value = "客服电话", required = false)
    private String ConsumerHotline;

    @ApiModelProperty(value = "使用须知", required = false)
    private String UseDesc;

    @ApiModelProperty(value = "核销方（1:不用核销 2：商场 3：商家）", required = false)
    private int Verification;

    @ApiModelProperty(value = "有效期描述", required = false)
    private String ValidityPeriod;

    public long getID() {
        return ID;
    }

    public void setID(long ID) {
        this.ID = ID;
    }

    public long getPICMID() {
        return PICMID;
    }

    public void setPICMID(long PICMID) {
        this.PICMID = PICMID;
    }

    public String getName() {
        return Name;
    }

    public void setName(String Name) {
        this.Name = Name;
    }

    public String getSubtitle() {
        return Subtitle;
    }

    public void setSubtitle(String Subtitle) {
        this.Subtitle = Subtitle;
    }

    public int getType() {
        return Type;
    }

    public void setType(int Type) {
        this.Type = Type;
    }

    public String getTypeName() {
        return TypeName;
    }

    public void setTypeName(String TypeName) {
        this.TypeName = TypeName;
    }

    public String getDesc() {
        return Desc;
    }

    public void setDesc(String Desc) {
        this.Desc = Desc;
    }

    public String getPartTime() {
        return PartTime;
    }

    public void setPartTime(String PartTime) {
        this.PartTime = PartTime;
    }

    public String getConsumerHotline() {
        return ConsumerHotline;
    }

    public void setConsumerHotline(String ConsumerHotline) {
        this.ConsumerHotline = ConsumerHotline;
    }

    public String getUseDesc() {
        return UseDesc;
    }

    public void setUseDesc(String UseDesc) {
        this.UseDesc = UseDesc;
    }

    public int getVerification() {
        return Verification;
    }

    public void setVerification(int Verification) {
        this.Verification = Verification;
    }

    public String getValidityPeriod() {
        return ValidityPeriod;
    }

    public void setValidityPeriod(String ValidityPeriod) {
        this.ValidityPeriod = ValidityPeriod;
    }
}
