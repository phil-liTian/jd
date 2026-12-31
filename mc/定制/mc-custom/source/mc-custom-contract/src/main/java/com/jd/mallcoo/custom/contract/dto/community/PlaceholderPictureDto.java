package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.contract.base.ImageTextInfoDto;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author liuxiaoqing45
 * @date 2022-12-06
 */
public class PlaceholderPictureDto {
     /**
      * 活动占位
      */
     @JsonProperty("ActivityPlaceholder")
     @ApiModelProperty(name = "ActivityPlaceholder", value = "活动占位")
     private ImageTextInfoDto activityPlaceholder;
     /**
      * 优惠占位
      */
     @JsonProperty("PromotionPlaceholder")
     @ApiModelProperty(name = "PromotionPlaceholder", value = "优惠占位")
     private ImageTextInfoDto promotionPlaceholder;

     /**
      * 团购占位
      */
     @JsonProperty("TuanPlaceholder")
     @ApiModelProperty(name = "TuanPlaceholder", value = "团购占位")
     private ImageTextInfoDto tuanPlaceholder;

     public ImageTextInfoDto getActivityPlaceholder() {
          return activityPlaceholder;
     }

     public void setActivityPlaceholder(ImageTextInfoDto activityPlaceholder) {
          this.activityPlaceholder = activityPlaceholder;
     }

     public ImageTextInfoDto getPromotionPlaceholder() {
          return promotionPlaceholder;
     }

     public void setPromotionPlaceholder(ImageTextInfoDto promotionPlaceholder) {
          this.promotionPlaceholder = promotionPlaceholder;
     }

     public ImageTextInfoDto getTuanPlaceholder() {
          return tuanPlaceholder;
     }

     public void setTuanPlaceholder(ImageTextInfoDto tuanPlaceholder) {
          this.tuanPlaceholder = tuanPlaceholder;
     }
}
