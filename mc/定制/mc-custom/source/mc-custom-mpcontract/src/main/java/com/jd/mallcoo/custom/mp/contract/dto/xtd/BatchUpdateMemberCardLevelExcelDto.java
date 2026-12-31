package com.jd.mallcoo.custom.mp.contract.dto.xtd;

import com.jd.mallcoo.custom.common.annotations.ExcelAttribute;

/**
 * @author liuxiaoqing45
 * @date 2022-04-24
 */
public class BatchUpdateMemberCardLevelExcelDto {
    /**
     * 手机号
     */
    @ExcelAttribute(order =0,headerName = "手机号")
    private String mobile;
    /**
     * 标签ID
     */
    @ExcelAttribute(order =2,headerName = "标签ID")
    private String tagId;
    /**
     * 卡级ID
     */
    @ExcelAttribute(order =1,headerName = "卡级ID")
    private String memberCardConfigId;

    public String getMobile() {
        return mobile;
    }

    public void setMobile(String mobile) {
        this.mobile = mobile;
    }

    public String getTagId() {
        return tagId;
    }

    public void setTagId(String tagId) {
        this.tagId = tagId;
    }

    public String getMemberCardConfigId() {
        return memberCardConfigId;
    }

    public void setMemberCardConfigId(String memberCardConfigId) {
        this.memberCardConfigId = memberCardConfigId;
    }
}
