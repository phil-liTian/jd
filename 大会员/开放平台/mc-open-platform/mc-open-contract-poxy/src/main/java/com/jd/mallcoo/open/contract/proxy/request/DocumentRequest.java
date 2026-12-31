package com.jd.mallcoo.open.contract.proxy.request;

public class DocumentRequest {

    // 文档id
    private Long id;
    // 标题（接口名）
    private String title;
    // 内容
    private String content;
    // 更新人名称
    private String user;
    // 预览状态：如果文档平台该文档处于预览状态，则该文档隐藏不可见，只有接口点击上线时才会从预览状态改成草稿状态
    private Boolean ispreview;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public String getUser() {
        return user;
    }

    public void setUser(String user) {
        this.user = user;
    }

    public Boolean getIspreview() {
        return ispreview;
    }

    public void setIspreview(Boolean ispreview) {
        this.ispreview = ispreview;
    }
}
