package com.jd.mallcoo.custom.mpcore.client.user.dto;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-04-23
 */
public class AddMemberTagRequest {
    /**
     * mallId
     */
    private long mallID;
    /**
     * 手机号
     */
    private String mobile ;
    /**
     * 标签ID
     */
    private List<Long> memberTagIDList ;
    /**
     * 备注
     */
    private String remark ;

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

    public List<Long> getMemberTagIDList() {
        return memberTagIDList;
    }

    public void setMemberTagIDList(List<Long> memberTagIDList) {
        this.memberTagIDList = memberTagIDList;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
