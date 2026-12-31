package com.jd.mallcoo.mall.pojo;

import com.jd.mallcoo.mongo.annotation.AutoIncKey;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 商场信息表
 *
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/14 16:16
 */
@Data
@Document(collection = "Mall")
public class Mall {

   /**
    * 主键
    */
   @Id
   @AutoIncKey(db = DBConsts.SP_MALL, sequenceTable = "_Sequence")
   private long id;

   /**
    * 名称
    */
   @Field("Name")
   private String name;

   /**
    * LOGO
    */
   @Field("Logo")
   private String logo;
   /**
    * 拼音
    */
   @Field("PinYin")
   private String pinYin;

   /**
    * 英文名称
    */
   @Field("ENName")
   private String enName;

   /**
    * 地址
    */
   @Field("Address")
   private String address;

   /**
    * 所在城市
    */
   @Field("City")
   private String city;

   /**
    * 联系电话
    */
   @Field("Telphone")
   private String telephone;

   /**
    * 联系方式
    */
   @Field("Contacts")
   private String contacts;

   @Field("Status")
   private int status;

   //region 集团组织结构
   /**
    * 集团ID
    */
   @Field("GroupID")
   private Long groupId;
   /**
    * 集团名称
    */
   @Field("GroupName")
   private String groupName;
   /**
    * 子集团ID
    */
   @Field("SubGroupID")
   private Long subGroupId;
   /**
    * 子集团名称
    */
   @Field("SubGroupName")
   private String subGroupName;


   //endregion
}
