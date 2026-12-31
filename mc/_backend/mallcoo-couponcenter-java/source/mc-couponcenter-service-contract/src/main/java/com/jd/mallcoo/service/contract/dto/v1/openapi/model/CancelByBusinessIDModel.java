package com.jd.mallcoo.service.contract.dto.v1.openapi.model;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

/**
 * 券领取撤销接口 返回处理结果
 */
@ApiModel("券领取撤销接口 返回处理结果")
public class CancelByBusinessIDModel {

    @ApiModelProperty(value = "商场ID", required = false)
    private long MallID;

    @ApiModelProperty(value = "事务ID", required = false)
    private String BussinessID;

    @ApiModelProperty(value = "投放ID", required = false)
    private String PICMID;

    @ApiModelProperty(value = "领券撤销返回状态（APIClientCode）", required = false)
    private int Code;

    @ApiModelProperty(value = "领券撤销返回状态描述", required = false)
    private String CodeMsg;

    @ApiModelProperty(value = "券ID", required = false)
    private long CVIID;

    @ApiModelProperty(value = "券模板ID", required = false)
    private long CVRID;

    @ApiModelProperty(value = "券码", required = false)
    private String VCode;

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getBussinessID() {
        return BussinessID;
    }

    public void setBussinessID(String bussinessID) {
        BussinessID = bussinessID;
    }

    public String getPICMID() {
        return PICMID;
    }

    public void setPICMID(String PICMID) {
        this.PICMID = PICMID;
    }

    public int getCode() {
        return Code;
    }

    public void setCode(int code) {
        Code = code;
    }

    public String getCodeMsg() {
        return CodeMsg;
    }

    public void setCodeMsg(String codeMsg) {
        CodeMsg = codeMsg;
    }

    public long getCVIID() {
        return CVIID;
    }

    public void setCVIID(long CVIID) {
        this.CVIID = CVIID;
    }

    public long getCVRID() {
        return CVRID;
    }

    public void setCVRID(long CVRID) {
        this.CVRID = CVRID;
    }

    public String getVCode() {
        return VCode;
    }

    public void setVCode(String VCode) {
        this.VCode = VCode;
    }
}
