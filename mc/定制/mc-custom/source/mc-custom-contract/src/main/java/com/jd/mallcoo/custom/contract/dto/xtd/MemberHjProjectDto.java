package com.jd.mallcoo.custom.contract.dto.xtd;

/**
 * @author liuxiaoqing45
 * @date 2026-03-30
 */
public class MemberHjProjectDto {
    /**
     * crm的ProjectId
     */
    private  String  hjProjectId;


    /**
     * 会籍mallId
     */
    private  Long hjMallId;

    /**
     * 会籍mallId
     */
    private String hjProjectTime;

    public String getHjProjectId() {
        return hjProjectId;
    }

    public void setHjProjectId(String hjProjectId) {
        this.hjProjectId = hjProjectId;
    }

    public Long getHjMallId() {
        return hjMallId;
    }

    public void setHjMallId(Long hjMallId) {
        this.hjMallId = hjMallId;
    }

    public String getHjProjectTime() {
        return hjProjectTime;
    }

    public void setHjProjectTime(String hjProjectTime) {
        this.hjProjectTime = hjProjectTime;
    }
}
