package com.jd.mallcoo.custom.core.client.enterprisewx.dto;

/**
 * @author : penghaiqing3
 * @date : 2024/6/17 13:05
 * @desc : 文件描述
 */
public class TextCardDto {
    /**
     * 文本卡片消息的连接文字说明（不传的话默认是：详情）
     */
    private  String btntxt;

    /**
     * 描述
     */
    private String description;

    /**
     * 标题
     */
    private String title;

    /**
     * 跳转地址
     */
    private String url;

    public String getBtntxt() {
        return btntxt;
    }

    public void setBtntxt(String btntxt) {
        this.btntxt = btntxt;
    }

    public String getDescription() {
        return description;
    }

    public void setDescription(String description) {
        this.description = description;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }
}
