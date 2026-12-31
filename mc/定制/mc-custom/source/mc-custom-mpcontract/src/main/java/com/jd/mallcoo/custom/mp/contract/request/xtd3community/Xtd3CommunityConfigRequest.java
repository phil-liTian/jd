package com.jd.mallcoo.custom.mp.contract.request.xtd3community;

import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;

/**
 * 新天地V3 MP 社区认证配置 新建/编辑请求
 */
public class Xtd3CommunityConfigRequest extends BaseMallIDRequest {

    /** 配置ID（编辑时传，新建不传） */
    private Long id;

    /** 卡片类型：poster=海报 nearbyOffice=周边办公认证 */
    private String type;

    /** 卡片图片 718×240 */
    private String image;

    /** 系统功能ID（poster 跳转用） */
    private String sysfunctionID;

    /** 跳转类型：0=系统功能 2=自定义链接 */
    private int cmsType;

    /** 自定义跳转链接（CmsType=2 时用） */
    private String url;

    public Long getId() { return id; }
    public void setId(Long id) { this.id = id; }
    public String getType() { return type; }
    public void setType(String type) { this.type = type; }
    public String getImage() { return image; }
    public void setImage(String image) { this.image = image; }
    public String getSysfunctionID() { return sysfunctionID; }
    public void setSysfunctionID(String sysfunctionID) { this.sysfunctionID = sysfunctionID; }
    public int getCmsType() { return cmsType; }
    public void setCmsType(int cmsType) { this.cmsType = cmsType; }
    public String getUrl() { return url; }
    public void setUrl(String url) { this.url = url; }
}
