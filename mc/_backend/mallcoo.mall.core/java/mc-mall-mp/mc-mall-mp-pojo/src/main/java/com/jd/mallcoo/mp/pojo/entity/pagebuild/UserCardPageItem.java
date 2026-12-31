package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 用户会员卡页面组件
 * 对应C#: UserCardPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserCardPageItem")
public class UserCardPageItem extends BasePageItem {

    /**
     * 会员卡样式（1大图、2小图标）
     */
    @Field("UserCardStyle")
    @JsonProperty("UserCardStyle")
    private Integer UserCardStyle;

    public UserCardPageItem()
    {
        setPageAsse(PageAsse.UC_UserCard.getCode());
    }
}
