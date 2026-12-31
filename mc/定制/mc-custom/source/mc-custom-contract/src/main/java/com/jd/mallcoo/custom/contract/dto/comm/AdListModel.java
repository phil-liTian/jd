package com.jd.mallcoo.custom.contract.dto.comm;

/**
 * @Author penghaiqing3
 * @Date 2025/3/20 15:38
 * @Desc 广告位查询
 */
public class AdListModel {
    /**
    * 广告位id
     */
    private String adId;

    /**
     * 广告位名称
     */
    private String adName;

    /**
     * 广告位图片
     */
    private String adPic;

    /**
     * 广告位url
     */
    private String adUrl;

    public String getAdUrl() {
        return adUrl;
    }

    public void setAdUrl(String adUrl) {
        this.adUrl = adUrl;
    }

    public String getAdId() {
        return adId;
    }

    public void setAdId(String adId) {
        this.adId = adId;
    }

    public String getAdName() {
        return adName;
    }

    public void setAdName(String adName) {
        this.adName = adName;
    }

    public String getAdPic() {
        return adPic;
    }

    public void setAdPic(String adPic) {
        this.adPic = adPic;
    }
}
