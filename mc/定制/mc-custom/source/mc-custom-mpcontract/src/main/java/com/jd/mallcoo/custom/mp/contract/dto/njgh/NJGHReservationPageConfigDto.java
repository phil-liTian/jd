package com.jd.mallcoo.custom.mp.contract.dto.njgh;

import java.util.List;

/**
 * 南京光环来宾楼 - 参观预约页面级配置 DTO（B端查询返回）
 *
 * @author liuxiaoqing45
 */
public class NJGHReservationPageConfigDto {

    /** 配置ID */
    private Long id;
    /** 页面名称 */
    private String pageName;
    /** 轮播图URL列表 */
    private List<String> bannerUrls;
    /** 参观须知（多行文本） */
    private String visitNotice;
    /** 购票须知（多行文本） */
    private String purchaseNotice;
    /** 状态：1=启用，0=禁用 */
    private Integer status;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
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