package com.jd.mallcoo.mp.pojo.entity.weixin;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.pojo.entity.BaseCommonEntity;
import lombok.Data;
import lombok.EqualsAndHashCode;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 微信永久素材（不含图文素材）
 */
@Data
@EqualsAndHashCode(callSuper = true)
@Document(collection = "WeixinMaterial")
public class WeixinMaterial  extends BaseCommonEntity {

    /**
     * 标题
     */
    @Field("Title")
    @JsonProperty("Title")
    private String title;

    /**
     * 源素材url
     */
    @Field("SourceUrl")
    @JsonProperty("SourceUrl")
    private String sourceUrl;

    /**
     * 媒体文件类型，分别有图片（image）、语音（voice）、视频（video）和缩略图（thumb）
     */
    @Field("Type")
    @JsonProperty("Type")
    private String type;

    /**
     * 新增的永久素材的media_id
     */
    @Field("Media_id")
    @JsonProperty("Media_id")
    private String mediaId;

    /**
     * 新增的图片素材的图片URL（仅新增图片素材时会返回该字段）
     */
    @Field("Url")
    @JsonProperty("Url")
    private String url;
}
