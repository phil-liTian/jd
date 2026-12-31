package com.jd.mallcoo.custom.contract.response.cztd;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class GetMerchantPositionDetailResponse extends GetMerchantPositionResponse {

    //
    // 摘要:
    //     简介
    private String desc;
    //
    // 摘要:
    //     Logo
    private String logo ;
    //
    // 摘要:
    //     商户、品牌宣传图片(头图)
    private String photo ;

    public String getDesc() {
        return desc;
    }

    public void setDesc(String desc) {
        this.desc = desc;
    }

    public String getLogo() {
        return logo;
    }

    public void setLogo(String logo) {
        this.logo = logo;
    }

    public String getPhoto() {
        return photo;
    }

    public void setPhoto(String photo) {
        this.photo = photo;
    }


}