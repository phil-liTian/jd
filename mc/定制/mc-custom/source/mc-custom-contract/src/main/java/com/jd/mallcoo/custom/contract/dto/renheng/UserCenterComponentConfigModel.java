package com.jd.mallcoo.custom.contract.dto.renheng;

import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-13
 */
public class UserCenterComponentConfigModel {
    /**
     * icon
     */
    @ApiModelProperty(name = "icons",value = "Icon")
    private List<ImageTextInfoModel> icons;

    public List<ImageTextInfoModel> getIcons() {
        return icons;
    }

    public void setIcons(List<ImageTextInfoModel> icons) {
        this.icons = icons;
    }
}
