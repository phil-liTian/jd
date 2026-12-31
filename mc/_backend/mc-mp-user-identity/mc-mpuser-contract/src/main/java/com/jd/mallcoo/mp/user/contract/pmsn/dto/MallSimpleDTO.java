package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * 商场简单返回
 *
 * @author xyy
 * @date 2020-08-28
 */
@Data
public class MallSimpleDTO {
   /**
    * 商场ID
    */
   private long id;

   /**
    * 所属集团ID
    */
   private long groupId;

   /**
    * 商场名称
    */
   private String name;

   /**
    * 商场英文名称
    */
   private String enName;

   /**
    * 商场LOGO
    */
   private String logo;
   /**
    * 所属城市
    */
   private String city;

   public MallSimpleDTO() {
   }

   public MallSimpleDTO(long id, long groupId, String name, String enName, String logo, String city) {
      this.id = id;
      this.groupId = groupId;
      this.name = name;
      this.enName = enName;
      this.logo = logo;
      this.city = city;
   }

}
