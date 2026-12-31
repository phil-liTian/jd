package com.jd.mallcoo.custom.mp.contract.response.taikoo;

import com.jd.mallcoo.custom.mp.contract.response.huiju.CouponInformationModel;

/**
 * @Author penghaiqing3
 * @Date 2025/3/17 18:23
 * @Desc TODO
 */
public class TglCouponInformationModel extends CouponInformationModel {
    /**
     * 一级标题
     */
    private String title;
    /**
     * 二级标题
     */
    private String subTitle;

    /**
     * 券备注
     */
    private String remark;

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }
}
