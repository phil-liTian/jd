package com.jd.mallcoo.custom.contract.dto.zhongzhou;

import io.swagger.annotations.ApiModelProperty;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:15
 */
public class CheckAndUpdateResponse {

    @ApiModelProperty(value = "卡样图片")
    private String cardPhoto;


    @ApiModelProperty(value = "当前卡级名称")
    private String cardTitle;

    @ApiModelProperty(value = "升级成功")
    private boolean upgradeSuccess;

    public String getCardPhoto() {
        return cardPhoto;
    }

    public void setCardPhoto(String cardPhoto) {
        this.cardPhoto = cardPhoto;
    }

    public String getCardTitle() {
        return cardTitle;
    }

    public void setCardTitle(String cardTitle) {
        this.cardTitle = cardTitle;
    }

    public boolean isUpgradeSuccess() {
        return upgradeSuccess;
    }

    public void setUpgradeSuccess(boolean upgradeSuccess) {
        this.upgradeSuccess = upgradeSuccess;
    }
}
