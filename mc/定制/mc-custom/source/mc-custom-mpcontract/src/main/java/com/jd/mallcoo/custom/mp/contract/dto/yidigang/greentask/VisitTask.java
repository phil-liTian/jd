package com.jd.mallcoo.custom.mp.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;

/**
 * @author liuxiaoqing45
 * @date 2025/10/23
 */
public class VisitTask extends BaseGreenTask{
    /**
     * 链接
     */
    private LinkConfig linkUrl;
    /**
     * 没人限制
     */
    private  Integer limitPerson;

    /**
     * 每人每日
     */
    private  Integer limitPersonByDay;

    public LinkConfig getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(LinkConfig linkUrl) {
        this.linkUrl = linkUrl;
    }

    public Integer getLimitPerson() {
        return limitPerson;
    }

    public void setLimitPerson(Integer limitPerson) {
        this.limitPerson = limitPerson;
    }

    public Integer getLimitPersonByDay() {
        return limitPersonByDay;
    }

    public void setLimitPersonByDay(Integer limitPersonByDay) {
        this.limitPersonByDay = limitPersonByDay;
    }
}
