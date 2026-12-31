package com.jd.mallcoo.custom.mp.contract.response.wuyue;

import com.jd.mallcoo.custom.mp.contract.base.BaseDto;
import com.jd.mallcoo.custom.mp.contract.response.cydyc.ImageFile;
import io.swagger.annotations.ApiModelProperty;

import java.time.LocalDateTime;
import java.util.List;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:20
 */
public class QryWYComponentConfigRes extends BaseDto {

    /*内容标题*/
    @ApiModelProperty(value = "内容标题")
    private String title;

    /*内容标题*/
    @ApiModelProperty(value = "内容副标题")
    private String subTitle;

    /*分类ID*/
    @ApiModelProperty(value = "组件类型")
    private Integer componentType;

    /*列表图片*/
    @ApiModelProperty(value = "标题图片")
    private String titleImg;

    /**
     * 更多打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String url;

    /**
     * 打开 链接
     */
    @ApiModelProperty(value = "打开 链接")
    private String sysID;

    /*创建时间*/
    @ApiModelProperty(value = "创建时间")
    private String createTimeStr;

    /*修改时间*/
    @ApiModelProperty(value = "修改时间")
    private String updateTimeStr;


    public String getTitle() {
        return title;
    }

    public void setTitle(String title) {
        this.title = title;
    }

    public String getSubTitle() {
        return subTitle;
    }

    public void setSubTitle(String subTitle) {
        this.subTitle = subTitle;
    }

    public Integer getComponentType() {
        return componentType;
    }

    public void setComponentType(Integer componentType) {
        this.componentType = componentType;
    }

    public String getTitleImg() {
        return titleImg;
    }

    public void setTitleImg(String titleImg) {
        this.titleImg = titleImg;
    }

    public String getUrl() {
        return url;
    }

    public void setUrl(String url) {
        this.url = url;
    }

    public String getSysID() {
        return sysID;
    }

    public void setSysID(String sysID) {
        this.sysID = sysID;
    }

    public String getCreateTimeStr() {
        return createTimeStr;
    }

    public void setCreateTimeStr(String createTimeStr) {
        this.createTimeStr = createTimeStr;
    }

    public String getUpdateTimeStr() {
        return updateTimeStr;
    }

    public void setUpdateTimeStr(String updateTimeStr) {
        this.updateTimeStr = updateTimeStr;
    }
}