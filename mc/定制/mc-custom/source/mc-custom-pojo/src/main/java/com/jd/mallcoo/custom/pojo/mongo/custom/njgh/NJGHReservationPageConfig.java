package com.jd.mallcoo.custom.pojo.mongo.custom.njgh;

import com.jd.mallcoo.custom.pojo.mongo.base.BaseIDEntity;
import org.springframework.data.mongodb.core.mapping.Document;
import org.springframework.data.mongodb.core.mapping.Field;

import java.util.List;

/**
 * 南京光环来宾楼 - 参观预约页面级配置（单文档，每 mallId 一条）
 *
 * @author liuxiaoqing45
 */
@Document(collection = "NJGHReservationPageConfig")
public class NJGHReservationPageConfig extends BaseIDEntity {

    /**
     * 页面名称
     */
    @Field("PageName")
    private String pageName;

    /**
     * 轮播图 URL 列表
     */
    @Field("BannerUrls")
    private List<String> bannerUrls;

    /**
     * 参观须知（多行文本）
     */
    @Field("VisitNotice")
    private String visitNotice;

    /**
     * 购票须知（多行文本）
     */
    @Field("PurchaseNotice")
    private String purchaseNotice;

    /**
     * 状态：1=启用，0=禁用
     */
    @Field("Status")
    private Integer status;

    public String getPageName() { return pageName; }
    public void setPageName(String pageName) { this.pageName = pageName; }

    public List<String> getBannerUrls() { return bannerUrls; }
    public void setBannerUrls(List<String> bannerUrls) { this.bannerUrls = bannerUrls; }

    public String getVisitNotice() { return visitNotice; }
    public void setVisitNotice(String visitNotice) { this.visitNotice = visitNotice; }

    public String getPurchaseNotice() { return purchaseNotice; }
    public void setPurchaseNotice(String purchaseNotice) { this.purchaseNotice = purchaseNotice; }

    public Integer getStatus() { return status; }
    public void setStatus(Integer status) { this.status = status; }
}