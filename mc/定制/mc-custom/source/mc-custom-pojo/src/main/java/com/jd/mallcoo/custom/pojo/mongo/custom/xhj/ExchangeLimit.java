package com.jd.mallcoo.custom.pojo.mongo.custom.xhj;

import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025-06-20
 */
public class ExchangeLimit {
     /**
      * 次数
      */
     @Field("Number")
     private Long number;
     /**
      * 积分
      */
     @Field("Bonus")
     private Long bonus;

     public Long getNumber() {
          return number;
     }

     public void setNumber(Long number) {
          this.number = number;
     }

     public Long getBonus() {
          return bonus;
     }

     public void setBonus(Long bonus) {
          this.bonus = bonus;
     }
}
