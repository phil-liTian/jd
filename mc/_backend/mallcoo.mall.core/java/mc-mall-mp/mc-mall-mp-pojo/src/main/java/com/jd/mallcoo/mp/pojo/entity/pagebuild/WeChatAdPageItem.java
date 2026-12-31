package com.jd.mallcoo.mp.pojo.entity.pagebuild;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.common.enums.pagebuild.PageAsse;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 微信广告页面组件
 * 对应C#: WeChatAdPageItem
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "WeChatAdPageItem")
public class WeChatAdPageItem extends BasePageItem {

    public WeChatAdPageItem() {
        setPageAsse(PageAsse.WechatAd.getCode());
    }

    /**
     * 发布状态：0未发布，1已发布
     */
    @Field("PublishState")
    @JsonProperty("PublishState")
    private Integer publishState;

    /// <summary>
    /// 微信广告ID
    /// </summary>
    @Field("WeChatID")
    @JsonProperty("WeChatID")
    private String weChatId;
    /// <summary>
    /// 微信广告类型
    /// </summary>
    @Field("WechatAdType")
    @JsonProperty("WechatAdType")
    public int wechatAdType;
    /// <summary>
    /// 微信广告
    /// </summary>
}
