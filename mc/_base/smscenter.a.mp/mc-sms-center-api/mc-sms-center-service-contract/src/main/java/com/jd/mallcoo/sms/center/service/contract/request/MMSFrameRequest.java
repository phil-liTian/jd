package com.jd.mallcoo.sms.center.service.contract.request;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * @author lxq
 * @date 2023-06-02
 */
public class MMSFrameRequest {
    /**
     * 序号--彩信内容顺序
     * 1开始
     */
    @ApiModelProperty(value = "序号--彩信内容顺序;1开始",name = "IndexID")
    @JsonProperty("IndexID")
    private int indexId ;
    /**
     * 图片地址--完整路径
     */
    @ApiModelProperty(value = "图片地址--完整路径",name = "ImgUrl")
    @JsonProperty("ImgUrl")
    private String imgUrl ;
    /**
     * 音频地址--完整路径
     */
    @ApiModelProperty(value = "音频地址--完整路径",name = "VoiceUrl")
    @JsonProperty("VoiceUrl")
    private String voiceUrl ;
    /**
     * 视频地址--完整路径
     */
    @ApiModelProperty(value = "视频地址--完整路径",name = "VideoUrl")
    @JsonProperty("VideoUrl")
    private String videoUrl ;
    /**
     * 内容
     */
    @ApiModelProperty(value = "内容",name = "MessageContent")
    @JsonProperty("MessageContent")
    private String messageContent ;
    /**
     * 当前帧播放时长
     */
    @ApiModelProperty(value = "当前帧播放时长",name = "FramePlayTime")
    @JsonProperty("FramePlayTime")
    private int framePlayTime ;

    /**
     * 此帧内容排序0：图片在上；1：文字在上；2：仅图片，3：仅文字
     */
    @ApiModelProperty(value = "此帧内容排序0：图片在上；1：文字在上；2：仅图片，3：仅文字",name = "Position")
    @JsonProperty("Position")
    private String position ;
    /**
     * 备注字段
     */
    @ApiModelProperty(value = "备注字段",name = "Remark")
    @JsonProperty("Remark")
    private String remark ;
    /**
     *
     */
    @ApiModelProperty(value = "预留字段",name = "Other")
    @JsonProperty("Other")
    private String other ;

    public int getIndexId() {
        return indexId;
    }

    public void setIndexId(int indexId) {
        this.indexId = indexId;
    }

    public String getImgUrl() {
        return imgUrl;
    }

    public void setImgUrl(String imgUrl) {
        this.imgUrl = imgUrl;
    }

    public String getVoiceUrl() {
        return voiceUrl;
    }

    public void setVoiceUrl(String voiceUrl) {
        this.voiceUrl = voiceUrl;
    }

    public String getVideoUrl() {
        return videoUrl;
    }

    public void setVideoUrl(String videoUrl) {
        this.videoUrl = videoUrl;
    }

    public String getMessageContent() {
        return messageContent;
    }

    public void setMessageContent(String messageContent) {
        this.messageContent = messageContent;
    }

    public int getFramePlayTime() {
        return framePlayTime;
    }

    public void setFramePlayTime(int framePlayTime) {
        this.framePlayTime = framePlayTime;
    }

    public String getPosition() {
        return position;
    }

    public void setPosition(String position) {
        this.position = position;
    }

    public String getRemark() {
        return remark;
    }

    public void setRemark(String remark) {
        this.remark = remark;
    }

    public String getOther() {
        return other;
    }

    public void setOther(String other) {
        this.other = other;
    }
}
