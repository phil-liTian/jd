package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * 集团简单返回
 *
 * @author xyy
 * @date 2020-08-31
 */
@Data
public class MallGroupSimpleDTO {
   /**
    * 集团ID
    */
   private long id;

   /**
    * 集团名称
    */
   private String name;

   /**
    * 集团LOGO
    */
   private String logo;

   public MallGroupSimpleDTO() {
   }

   public MallGroupSimpleDTO(long id, String name, String logo) {
      this.id = id;
      this.name = name;
      this.logo = logo;
   }

   public MallGroupSimpleDTO(long id, String name) {
      this.id = id;
      this.name = name;
   }
}
