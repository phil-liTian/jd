package com.jd.mallcoo.invoicecenter.mp.contract.response;

/**
 * @author : penghaiqing3
 * @date : 2023/8/10 10:47
 * @desc : 文件描述
 */
public class RegionDto {
    /**
     * 区域编码
     */
    private int AreaCode;

    /**
     * 区域名称
     */
    private String AreaName;

    /**
     * 父ID
     */
    private int ParentID;

    /**
     * 简称
     */
    private String ShortName;

    /**
     * 级别
     */
    private int AreaLevel;

    /**
     * 排序
     */
    private int Sort;

    /**
     * 地区编码
     */
    private String RegionCode;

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
