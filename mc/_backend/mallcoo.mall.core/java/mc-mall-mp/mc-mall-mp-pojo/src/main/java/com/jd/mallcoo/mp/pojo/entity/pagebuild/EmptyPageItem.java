package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 空白页面组件
 * 对应C#: EmptyPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "EmptyPageItem")
public class EmptyPageItem extends BasePageItem {

    public EmptyPageItem() {
        setPageAsse(PageAsse.Empty.getCode());
    }

    /**
     * 高度
     */
    @Field("Height")
    @JsonProperty("Height")
    private Integer height;

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;
}
