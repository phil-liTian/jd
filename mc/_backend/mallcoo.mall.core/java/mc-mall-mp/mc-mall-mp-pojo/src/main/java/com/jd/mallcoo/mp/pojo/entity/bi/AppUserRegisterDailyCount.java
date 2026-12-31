package com.jd.mallcoo.mp.pojo.entity.bi;

import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户注册日统计
 *
 * @author mallcoo
 */
@Data
@EqualsAndHashCode(callSuper = true)
public class AppUserRegisterDailyCount extends BaseBiEntity {

    /**
     * 净关注用户数(新)
     */
    @Field("WXCount")
    private Integer wxCount;

    /**
     * 净关注用户数(旧)
     */
    @Field("NetFollowCount")
    private Integer netFollowCount;

    /**
     * 新增粉丝数
     */
    @Field("FollowCount")
    private Integer followCount;

    /**
     * Type
     */
    @Field("Type")
    private Integer type;

    public Integer getWXCount() {
        return wxCount;
    }

    public void setWXCount(Integer wxCount) {
        this.wxCount = wxCount;
    }
}
