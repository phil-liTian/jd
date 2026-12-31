package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

/**
 * 南京光环来宾楼 - 语音讲解配置（多条，每条对应一个讲解点位）
 * 每条记录包含点位名称 + 中文/英文两套内容
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHAudioGuideConfig")
public class NJGHAudioGuideConfig extends BaseIDEntity {

    /**
     * 讲解点位名称（后台管理用于识别该条讲解，不区分语言）
     */
    @Field("Name")
    private String name;

    /**
     * 中文讲解配置
     */
    @Field("Zh")
    private LangItem zh;

    /**
     * 英文讲解配置
     */
    @Field("En")
    private LangItem en;

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public LangItem getZh() { return zh; }
    public void setZh(LangItem zh) { this.zh = zh; }

    public LangItem getEn() { return en; }
    public void setEn(LangItem en) { this.en = en; }

    /**
     * 单语言讲解配置（内嵌子文档）
     */
    public static class LangItem {

        /**
         * 富文本内容
         */
        @Field("RichTextContent")
        private String richTextContent;

        /**
         * 视频号ID
         */
        @Field("VideoId")
        private String videoId;

        /**
         * 视频号 feedID
         */
        @Field("FeedId")
        private String feedId;

        /**
         * 视频号 feedToken
         */
        @Field("FeedToken")
        private String feedToken;

        public String getRichTextContent() { return richTextContent; }
        public void setRichTextContent(String richTextContent) { this.richTextContent = richTextContent; }

        public String getVideoId() { return videoId; }
        public void setVideoId(String videoId) { this.videoId = videoId; }

        public String getFeedId() { return feedId; }
        public void setFeedId(String feedId) { this.feedId = feedId; }

        public String getFeedToken() { return feedToken; }
        public void setFeedToken(String feedToken) { this.feedToken = feedToken; }
    }
}