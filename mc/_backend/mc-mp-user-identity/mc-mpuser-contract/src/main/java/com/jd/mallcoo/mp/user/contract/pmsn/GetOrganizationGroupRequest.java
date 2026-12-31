package com.jd.mallcoo.mp.user.contract.pmsn;

import lombok.Data;

import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/9/27 14:22
 */
@Data
public class GetOrganizationGroupRequest {

   /**
    * 集团Id
    */
   private Long groupId;
   /**
    * 组织Code
    */
   private List<Long> orgIds;

   /**
    * 组织类型 1 集团  2 项目组  3 项目
    */
   private int orgType;
   /**
    * 关键字
    */
   private String keyword;
}
