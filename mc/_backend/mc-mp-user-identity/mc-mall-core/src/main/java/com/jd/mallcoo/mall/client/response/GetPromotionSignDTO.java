package com.jd.mallcoo.mall.client.response;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

@Data
public class GetPromotionSignDTO {

   private Long count;

   private Long activityId;

   public GetPromotionSignDTO() {
   }

   public GetPromotionSignDTO(Long count, Long activityId) {
      this.count = count;
      this.activityId = activityId;
   }

   public Long getCount() {
      return count;
   }

   public void setCount(Long count) {
      this.count = count;
   }

   public Long getActivityId() {
      return activityId;
   }

   public void setActivityId(Long activityId) {
      this.activityId = activityId;
   }
}
