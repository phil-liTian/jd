package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import lombok.Data;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/28 17:38
 */
@Data
public class OrganizationProjectOneLevelDTO {

   /**
    * 组织id
    */
   private Long id;

   /**
    * 组织编号
    */
   private Long code;

   /**
    * 组织编号
    */
   private Long parentId;

   /**
    * 组织名称
    */
   private String name;

   /**
    * 组织描述
    */
   private String desc;

   /**
    * 是否叶子节点
    */
   private Boolean leaf;

   /**
    * 组织类型 1 集团（根节点） 2 组织   3 项目
    */
   private int orgType;
   /**
    * 禁用属性
    */
   private boolean disabled;

   /**
    * 子节点数量
    */
   private Integer childCount;

}
