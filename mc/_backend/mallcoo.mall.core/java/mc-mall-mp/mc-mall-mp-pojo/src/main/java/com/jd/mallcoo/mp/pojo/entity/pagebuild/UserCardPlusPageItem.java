package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 付费会员卡页面组件
 * 对应C#: UserCardPlusPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "UserCardPlusPageItem")
public class UserCardPlusPageItem extends BasePageItem {

    public UserCardPlusPageItem() {
        setPageAsse(PageAsse.UC_UserCardPlus.getCode());
    }

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;
}
