package com.jd.mallcoo.mp.pojo.entity;

import com.jd.mallcoo.mp.common.entity.IEntity;
import lombok.Data;
import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 省市区字典表
 */
@Data
@Document(collection = "ProvinceCityArea")
public class ProvinceCityArea implements IEntity<String> {

    /**
     * ID
     */
    @Id
    private String id;

    /**
     * 行政区划代号
     */
    @Field("Code")
    private Integer code;

    /**
     * 名称
     */
    @Field("Name")
    private String name;

    /**
     * 上级行政区划代号，省的上级为零
     */
    @Field("ParentCode")
    private Integer parentCode;

    /**
     * 商场ID (多商场使用一套用逗号隔开)
     */
    @Field("MallID")
    private String mallID;

    /**
     * 层级
     */
    @Field("Level")
    private String level;

    /**
     * 排序 默认都是0
     */
    @Field("Sort")
    private Integer sort;
}