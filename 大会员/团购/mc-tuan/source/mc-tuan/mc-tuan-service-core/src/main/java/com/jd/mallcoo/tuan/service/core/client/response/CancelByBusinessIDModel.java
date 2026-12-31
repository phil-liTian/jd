package com.jd.mallcoo.tuan.service.core.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.v3.oas.annotations.media.Schema;

/**
 * 券作废接口 返回处理结果
 */
public class CancelByBusinessIDModel {

    @Schema(description = "商场ID")
    @JsonProperty("MallID")
    private long mallId;

    @Schema(description = "事务ID")
    @JsonProperty("BussinessID")
    private String businessId;

    @Schema(description = "投放ID")
    @JsonProperty("PICMID")
    private String picmId;

    @Schema(description = "领券撤销返回状态")
    @JsonProperty("Code")
    private Integer code;

    @Schema(description = "领券撤销返回状态描述")
    @JsonProperty("CodeMsg")
    private String codeMsg;

    @Schema(description = "券ID")
    @JsonProperty("CVIID")
    private long cviid;

    @Schema(description = "券模板ID")
    @JsonProperty("CVRID")
    private long cvrid;

    @Schema(description = "券码")
    @JsonProperty("VCode")
    private String vCode;

    @Schema(description = "券平台类别")
    @JsonProperty("PlatformType")
    private Integer platformType;

    public long getMallId() {
        return mallId;
    }

    public void setMallId(long mallId) {
        this.mallId = mallId;
    }

    public String getBusinessId() {
        return businessId;
    }

    public void setBusinessId(String businessId) {
        this.businessId = businessId;
    }

    public String getPicmId() {
        return picmId;
    }

    public void setPicmId(String picmId) {
        this.picmId = picmId;
    }

    public Integer getCode() {
        return code;
    }

    public void setCode(Integer code) {
        this.code = code;
    }

    public String getCodeMsg() {
        return codeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        this.codeMsg = codeMsg;
    }

    public long getCviid() {
        return cviid;
    }

    public void setCviid(long cviid) {
        this.cviid = cviid;
    }

    public long getCvrid() {
        return cvrid;
    }

    public void setCvrid(long cvrid) {
        this.cvrid = cvrid;
    }

    public String getVCode() {
        return vCode;
    }

    public void setVCode(String vCode) {
        this.vCode = vCode;
    }

    public Integer getPlatformType() {
        return platformType;
    }

    public void setPlatformType(Integer platformType) {
        this.platformType = platformType;
    }
}