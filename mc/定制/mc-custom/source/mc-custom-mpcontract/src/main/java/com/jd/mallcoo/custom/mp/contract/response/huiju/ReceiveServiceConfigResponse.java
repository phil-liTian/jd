package com.jd.mallcoo.custom.mp.contract.response.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;


/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class ReceiveServiceConfigResponse extends BaseDto {


    /**
     * 配置类型
     */
    @ApiModelProperty(value = "配置类型")
    private Integer type;

    /**
     * 协议
     */
    @ApiModelProperty(value = "协议")
    private String agreement;

    /**
     * 广告图片
     */
    @ApiModelProperty(value = "广告图片")
    private String photo;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String url;


    @ApiModelProperty(value = "打开链接 系统ID")
    private String sysID;


    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public String getAgreement() {
        return agreement;
    }

    public void setAgreement(String agreement) {
        this.agreement = agreement;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }
}