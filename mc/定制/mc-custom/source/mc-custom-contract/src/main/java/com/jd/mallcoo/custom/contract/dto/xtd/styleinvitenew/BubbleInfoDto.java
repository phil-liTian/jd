package com.jd.mallcoo.custom.contract.dto.xtd.styleinvitenew;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ImageTextInfoDto;

/**
 * @author liuxiaoqing45
 * @date 2022-11-17
 */
public class BubbleInfoDto  extends ImageTextInfoDto {
    /**
     * 副标题
     */
    @JsonProperty(value = "SubTitle")
    private String subTitle;

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }
}