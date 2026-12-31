package com.jd.mallcoo.custom.contract.request.advertise;

import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

/**
 * @Description 广告投放项目管理新增/编辑入参
 * @Author qianbingshun.1
 * @Date 2026/1/5 11:27
 **/
public class AdvertisePMSaveRequest extends BaseMallIDRequest {

    private Long id;

    private String mallName;

    private String channel;

    private String cType;

    private String miniProgramAppId;

    private String miniProgramName;

    private Integer projectSharingRatio;

    private String openScreenAdvertiseCode;

    @Override
    public String validate() {
        if (getMallID() <= 0) {
            return "项目ID需大于0";
        }
        if (StringUtils.isBlank(mallName)) {
            return "项目名称不能为空";
        }
        if (StringUtils.isBlank(channel)) {
            return "广告渠道不能为空";
        }
        if (StringUtils.isBlank(cType)) {
            return "C端类型不能为空";
        }
        if (StringUtils.isBlank(miniProgramAppId)) {
            return "小程序appId不能为空";
        }
        if (StringUtils.isBlank(miniProgramName)) {
            return "小程序名称不能为空";
        }
        if (projectSharingRatio == null) {
            return "项目分成比例不能为空";
        }
        if (projectSharingRatio < 0 || projectSharingRatio > 100) {
            return "项目分成比例需在0-100之间";
        }

        return null;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getMallName() {
        return mallName;
    }

    public void setMallName(String mallName) {
        this.mallName = mallName;
    }

    public String getChannel() {
        return channel;
    }

    public void setChannel(String channel) {
        this.channel = channel;
    }

    public String getcType() {
        return cType;
    }

    public void setcType(String cType) {
        this.cType = cType;
    }

    public String getMiniProgramAppId() {
        return miniProgramAppId;
    }

    public void setMiniProgramAppId(String miniProgramAppId) {
        this.miniProgramAppId = miniProgramAppId;
    }

    public String getMiniProgramName() {
        return miniProgramName;
    }

    public void setMiniProgramName(String miniProgramName) {
        this.miniProgramName = miniProgramName;
    }

    public Integer getProjectSharingRatio() {
        return projectSharingRatio;
    }

    public void setProjectSharingRatio(Integer projectSharingRatio) {
        this.projectSharingRatio = projectSharingRatio;
    }

    public String getOpenScreenAdvertiseCode() {
        return openScreenAdvertiseCode;
    }

    public void setOpenScreenAdvertiseCode(String openScreenAdvertiseCode) {
        this.openScreenAdvertiseCode = openScreenAdvertiseCode;
    }

}
