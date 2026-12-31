package com.jd.mallcoo.invoicecenter.mp.contract.request;

/**
 * @author : penghaiqing3
 * @date : 2023/8/10 10:49
 * @desc : 文件描述
 */
public class RegionListRequest {
    /**
     * 层级
     */
    private Integer AreaLevel;

    /**
     * 父级ID
     */
    private Integer ParentID;

    public Integer getAreaLevel() {
        return AreaLevel;
    }

    public void setAreaLevel(Integer areaLevel) {
        AreaLevel = areaLevel;
    }

    public Integer getParentID() {
        return ParentID;
    }

    public void setParentID(Integer parentID) {
        ParentID = parentID;
    }
}
