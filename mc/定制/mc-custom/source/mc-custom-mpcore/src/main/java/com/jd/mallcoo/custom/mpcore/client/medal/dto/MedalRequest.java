package com.jd.mallcoo.custom.mpcore.client.medal.dto;

/**
 * @author liuxiaoqing45
 * @date 2023-07-04
 */
public class MedalRequest {
    private long id;

    private long mallID;

    private String mobile;

    /**
     * 勋章名称
     */
    private String name;

    private int pageIndex;

    private int pageSize;

    /**
     * 勋章状态0禁用，1启用，不传则或者小于0获取全部状态
     */
    private Integer status;

    /**
     * 勋章类型0-标准勋章/1-升降级勋章
     */
    private Integer type;

    public Integer getType() {
        return type;
    }

    public void setType(Integer type) {
        this.type = type;
    }

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public long getMallID() {
        return mallID;
    }

    public void setMallID(long mallID) {
        this.mallID = mallID;
    }

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public int getPageIndex() {
        return pageIndex;
    }

    public void setPageIndex(int pageIndex) {
        this.pageIndex = pageIndex;
    }

    public int getPageSize() {
        return pageSize;
    }

    public void setPageSize(int pageSize) {
        this.pageSize = pageSize;
    }

    public Integer getStatus() {
        return status;
    }

    public void setStatus(Integer status) {
        this.status = status;
    }
}
