package com.jd.mallcoo.custom.pojo.mongo.custom.tianhuan.greenactive;

import com.jd.mallcoo.custom.pojo.mongo.common.LinkConfig;
import org.springframework.data.mongodb.core.mapping.Field;

public class ActiveBase {
    /**
     * 状态
     * 1:启用
     * 2：禁用
     */
    @Field("Status")
    private Boolean status;
    /**
     * 任务图片链接
     */
    @Field("ImgUrl")
    private String imgUrl;
    /**
     * 任务跳转链接
     */
    @Field("LinkUrl")
    private LinkConfig linkUrl;
    /**
     * 任务说明
     */
    @Field("Explain")
    private String explain;

    public String getExplain() {
        return explain;
    }

    public void setExplain(String explain) {
        this.explain = explain;
    }

    public Boolean getStatus() {
        return status;
    }

    public void setStatus(Boolean status) {
        this.status = status;
    }

    public String getImgUrl() {
        return imgUrl;
    }

    public void setImgUrl(String imgUrl) {
        this.imgUrl = imgUrl;
    }

    public LinkConfig getLinkUrl() {
        return linkUrl;
    }

    public void setLinkUrl(LinkConfig linkUrl) {
        this.linkUrl = linkUrl;
    }
}
