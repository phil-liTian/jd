package com.jd.mallcoo.mp.common.client.opservice.dto.response;

import lombok.Data;

/**
 * 微信图文发布结果模型
 * 对应C#: Mc.OPService.Client.DTO.Response.WxArticlePublishModel
 */
@Data
public class WxArticlePublishModel {

    /**
     * 新增的永久素材的media_id（此字段为新版接口发布成功后的article_id）
     */
    private String mediaID;

    /**
     * 图文的永久链接
     */
    private String url;

    /**
     * 微信新增草稿接口返回的media_id（发布后就没有用了）
     */
    private String draftMediaID;

    /**
     * 微信图文素材发布任务的id（微信发布接口返回参数publish_id）
     */
    private String publishID;

    /**
     * 微信图文素材发布状态
     * 0:成功
     * 1:发布中
     * 2:原创失败
     * 3:常规失败
     * 4:平台审核不通过
     * 5:成功后用户删除所有文章
     * 6:成功后系统封禁所有文章
     */
    private Integer publishStatus;
}
