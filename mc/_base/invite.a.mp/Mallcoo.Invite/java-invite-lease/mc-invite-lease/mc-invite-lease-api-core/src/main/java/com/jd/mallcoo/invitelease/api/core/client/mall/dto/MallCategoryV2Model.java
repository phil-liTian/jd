package com.jd.mallcoo.invitelease.api.core.client.mall.dto;

public class MallCategoryV2Model {
    /**
     *  父级业态ID(code)
     */
    public int ParentID ;
    /**
     *   父级业态名称
     */
    public String ParentName ;
    /**
     * 业态ID(code)
      */
    public int ID ;
    /**
     * 业态名称
      */
    public String Name ;
    /**
     * 图标
      */
    public String Icon ;
    /**
     *  排序
      */
    public int Order ;
    /**
     * 业态类型，默认:0或者null，餐饮:1
      */
    public Integer CategoryType ;
}
