package com.jd.mallcoo.custom.pojo.mongo.custom.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/10/23
 */
public class VisitTask extends BaseGreenTask {

    /**
     * 链接
     */
    @Field("LinkUrl")
    private LinkConfig linkUrl;
    /**
     * 没人限制
     */
    @Field("LimitPerson")
    private  Integer limitPerson;

    /**
     * 每人每日
     */
    @Field("LimitPersonByDay")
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
