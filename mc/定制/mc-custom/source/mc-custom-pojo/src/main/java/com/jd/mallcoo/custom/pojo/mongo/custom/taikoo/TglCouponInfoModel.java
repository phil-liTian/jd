package com.jd.mallcoo.custom.pojo.mongo.custom.taikoo;

import com.jd.mallcoo.custom.pojo.mongo.custom.hj.CouponInfoModel;

/**
 * @Author penghaiqing3
 * @Date 2025/3/17 18:17
 * @Desc 太古里券信息
 */
public class TglCouponInfoModel extends CouponInfoModel {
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
