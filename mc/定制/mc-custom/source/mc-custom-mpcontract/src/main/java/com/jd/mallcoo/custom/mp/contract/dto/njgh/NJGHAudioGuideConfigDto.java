package com.jd.mallcoo.custom.mp.contract.dto.njgh;

/**
 * 南京光环来宾楼 - 语音讲解配置 DTO（后台管理，单个讲解点位）
 *
 * @author liuxiaoqing45
 */
public class NJGHAudioGuideConfigDto {

    /**
     * 讲解点位 ID（列表/详情返回）
     */
    private Long id;

    /**
     * 讲解点位名称
     */
    private String name;

    /**
     * 中文讲解配置
     */
    private LangItem zh;

    /**
     * 英文讲解配置
     */
    private LangItem en;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }

    public String getName() { return name; }
    public void setName(String name) { this.name = name; }

    public LangItem getZh() { return zh; }
    public void setZh(LangItem zh) { this.zh = zh; }

    public LangItem getEn() { return en; }
    public void setEn(LangItem en) { this.en = en; }

    /**
     * 单语言讲解配置
     */
    public static class LangItem {

        /** 富文本内容 */
        private String richTextContent;

        /** 视频号ID */
        private String videoId;

        /** 视频号 feedID */
        private String feedId;

        /** 视频号 feedToken */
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