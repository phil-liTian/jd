package com.jd.mallcoo.crm.mp.export;

import com.alibaba.excel.annotation.ExcelProperty;

/**
 * @Author: GYH
 * @Date: 2020/11/25 17:15
 */
public class MemberGroupExport extends MemberProjectExport {
    /**
     * 开卡项目Id
     */
    @ExcelProperty("开卡项目Id")
    private String projectId;
    /**
     * 会员池Id
     */
    @ExcelProperty("会员池Id")
    private String memberPoolId;
    /**
     * 会员池名称
     */
    @ExcelProperty("会员池名称")
    private String memberPoolName;

    public String getProjectId() {
        return projectId;
    }

    public void setProjectId(String projectId) {
        this.projectId = projectId;
    }

    public String getMemberPoolId() {
        return memberPoolId;
    }

    public void setMemberPoolId(String memberPoolId) {
        this.memberPoolId = memberPoolId;
    }

    public String getMemberPoolName() {
        return memberPoolName;
    }

    public void setMemberPoolName(String memberPoolName) {
        this.memberPoolName = memberPoolName;
    }
}
