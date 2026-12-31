package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 南京光环来宾楼 - 保存语音讲解点位请求（新增/编辑合并，按 id 判空区分）
 *
 * @author liuxiaoqing45
 */
public class SaveNJGHAudioGuideConfigRequest extends BaseMallIDRequest {

    /**
     * 讲解点位 ID（新增留空，编辑必填）
     */
    private Long id;

    /**
     * 讲解点位名称（必填）
     */
    private String name;

    /**
     * 中文讲解内容（必填）
     */
    private LangItem zh;

    /**
     * 英文讲解内容（必填）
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
     * 单语言讲解入参
     */
    public static class LangItem {

        /**
         * 富文本内容
         */
        private String richTextContent;

        /**
         * 视频号ID
         */
        private String videoId;

        /**
         * 视频号 feedID
         */
        private String feedId;

        /**
         * 视频号 feedToken
         */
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