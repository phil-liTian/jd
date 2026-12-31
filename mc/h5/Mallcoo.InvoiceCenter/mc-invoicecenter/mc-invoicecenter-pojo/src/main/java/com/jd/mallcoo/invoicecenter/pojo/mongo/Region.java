package com.jd.mallcoo.invoicecenter.pojo.mongo;

import org.springframework.data.annotation.Id;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author : penghaiqing3
 * @date : 2023/7/26 16:01
 * @desc : 省市区
 */
@Document(collection = "Region")
public class Region {
    /**
     * 主键
     */
    @Id
    private String id;

    /**
     * 区域编码
     */
    @Field("AreaCode")
    private int AreaCode;

    /**
     * 区域名称
     */
    @Field("AreaName")
    private String AreaName;

    /**
     * 父ID
     */
    @Field("ParentID")
    private int ParentID;

    /**
     * 简称
     */
    @Field("ShortName")
    private String ShortName;

    /**
     * 级别
     */
    @Field("AreaLevel")
    private int AreaLevel;

    /**
     * 排序
     */
    @Field("Sort")
    private int Sort;

    /**
     * 地区编码
     */
    @Field("RegionCode")
    private String RegionCode;

    public String getId() {
        return id;
    }

    public void setId(String id) {
        this.id = id;
    }

    public int getAreaCode() {
        return AreaCode;
    }

    public void setAreaCode(int areaCode) {
        AreaCode = areaCode;
    }

    public String getAreaName() {
        return AreaName;
    }

    public void setAreaName(String areaName) {
        AreaName = areaName;
    }

    public int getParentID() {
        return ParentID;
    }

    public void setParentID(int parentID) {
        ParentID = parentID;
    }

    public String getShortName() {
        return ShortName;
    }

    public void setShortName(String shortName) {
        ShortName = shortName;
    }

    public int getAreaLevel() {
        return AreaLevel;
    }

    public void setAreaLevel(int areaLevel) {
        AreaLevel = areaLevel;
    }

    public int getSort() {
        return Sort;
    }

    public void setSort(int sort) {
        Sort = sort;
    }

    public String getRegionCode() {
        return RegionCode;
    }

    public void setRegionCode(String regionCode) {
        RegionCode = regionCode;
    }
}
