package com.jd.mallcoo.custom.mp.contract.dto.tianhuan.greenactive;


import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.mp.contract.base.ICustomValidate;
import com.jd.mallcoo.custom.mp.contract.base.LinkConfig;
import com.jd.mallcoo.custom.mp.contract.dto.comm.SaveTemplateModuleRequest;

public class ActiveBase implements ICustomValidate {
    /**
     * 状态
     * 1:启用
     * 2：禁用
     */

    private Boolean status;
    /**
     * 任务图片链接
     */

    private String imgUrl;
    /**
     * 任务跳转链接
     */

    private LinkConfig linkUrl;
    /**
     * 任务说明
     */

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

    protected String validateV2() {
        if (StrUtil.isBlank(imgUrl)) {
            return "图片不能为空";
        }
        if (linkUrl == null || !StrUtil.isBlank(linkUrl.validate())) {
            return "请选择任务链接";
        }
        if (StrUtil.isBlank(explain)) {
            return "说明不能为空";
        }
        return null;
    }

    @Override
    public String validate() {
        if (status == null) {
            return "启用状态错误";
        }
        if(status){
            return validateV2();
        }
        return null;
    }
}
