package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * 商户简单返回
 *
 * @author xyy
 * @date 2020-08-31
 */
@Data
public class ShopSimpleDTO {
   /**
    * 商户ID
    */
   private long id;

   /**
    * 所属商场
    */
   private long mallId;

   /**
    * 商户名称
    */
   private String name;

   /**
    * 商户LOGO
    */
   private String logo;

   /**
    * 商场状态
    */
   private int status;

   public ShopSimpleDTO() {
   }

   public ShopSimpleDTO(long id, long mallId, String name, String logo, int status) {
      this.id = id;
      this.mallId = mallId;
      this.name = name;
      this.logo = logo;
      this.status = status;
   }
}
