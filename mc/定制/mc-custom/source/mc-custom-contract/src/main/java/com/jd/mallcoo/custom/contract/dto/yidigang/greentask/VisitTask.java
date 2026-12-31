package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * @author liuxiaoqing45
 * @date 2025/10/24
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

    /**
     * 奖励
     */
    private VisitTaskReward reward;

    public VisitTaskReward getReward() {
        return reward;
    }

    public void setReward(VisitTaskReward reward) {
        this.reward = reward;
    }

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
    public static class VisitTaskReward {


        private Long recipient;

        public Long getRecipient() {
            return recipient;
        }

        public void setRecipient(Long recipient) {
            this.recipient = recipient;
        }
    }
}
