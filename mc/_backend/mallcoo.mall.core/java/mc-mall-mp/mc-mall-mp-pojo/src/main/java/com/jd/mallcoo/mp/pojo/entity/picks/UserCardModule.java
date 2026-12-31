package com.jd.mallcoo.mp.pojo.entity.picks;

import com.jd.mallcoo.mp.pojo.entity.pagebuild.BasePageItem;

import lombok.Data;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 会员卡
 */
@Data
public class UserCardModule extends UCBasePageItem {

    /**
     * 会员卡样式
     */
    @Field("UserCardStyle")
    private Integer userCardStyle;
}