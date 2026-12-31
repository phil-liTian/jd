package com.jd.mallcoo.custom.contract.dto.xtd.greenintegral;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ImageTextInfoDto;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * 公约商户页面配置
 * @author liuxiaoqing45
 * @date 2022-08-10
 */
public class GreenConventionShopPageConfigDto {
    /**
     * 推荐位
     */
    @JsonProperty(value = "Recommend")
    @ApiModelProperty(value = "推荐位",name = "Recommend")
    private ImageTextInfoDto recommend;

    public ImageTextInfoDto getRecommend() {
        return recommend;
    }

    public void setRecommend(ImageTextInfoDto recommend) {
        this.recommend = recommend;
    }
}
