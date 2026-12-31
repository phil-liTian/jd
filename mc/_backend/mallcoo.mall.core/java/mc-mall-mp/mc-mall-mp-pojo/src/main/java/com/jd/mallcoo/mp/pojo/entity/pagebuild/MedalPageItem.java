package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 勋章页面组件
 * 对应C#: MedalPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "MedalPageItem")
public class MedalPageItem extends BasePageItem {

    public MedalPageItem() {
        setPageAsse(PageAsse.Medal.getCode());
    }

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;
}
