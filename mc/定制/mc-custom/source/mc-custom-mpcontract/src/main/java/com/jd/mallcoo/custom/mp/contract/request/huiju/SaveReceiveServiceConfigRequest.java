package com.jd.mallcoo.custom.mp.contract.request.huiju;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.response.huiju.AggregationItemModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

public class SaveReceiveServiceConfigRequest extends BaseMallIDRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /*类型*/
    @ApiModelProperty(value = "类型")
    private Integer type;

    /*内容标题*/
    @ApiModelProperty(value = "协议")
    private String agreement;

    @ApiModelProperty(value = "广告图片")
    private String photo;

    @ApiModelProperty(value = "跳转地址")
    private String url;

    @ApiModelProperty(value = "跳转地址系统ID")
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
