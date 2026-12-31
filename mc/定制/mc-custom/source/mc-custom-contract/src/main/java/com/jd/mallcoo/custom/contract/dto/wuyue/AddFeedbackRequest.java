package com.jd.mallcoo.custom.contract.dto.wuyue;

import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import io.swagger.annotations.ApiModelProperty;

import java.util.List;

/**
 * @author : penghaiqing3
 * @date : 2023/4/25 14:56
 * @desc : 新增意见反馈
 */
public class AddFeedbackRequest extends BaseUserIdRequest {

    /**
     * 投诉反馈内容
     */
    @ApiModelProperty(value = "投诉反馈内容")
    private String content;

    /**
     * 上传图片
     */
    @ApiModelProperty(value = "投诉反馈内容")
    private List<String> photos;

    /**
     * 联系方式
     */
    @ApiModelProperty(value = "联系方式")
    private String contact;

    /**
     * 反馈意见类型(10 问题投诉,20 优化建议)
     */
    @ApiModelProperty(value = "反馈意见类型")
    private String backType = "10";

    public String getContent() {
        return content;
    }

    public void setContent(String content) {
        this.content = content;
    }

    public List<String> getPhotos() {
        return photos;
    }

    public void setPhotos(List<String> photos) {
        this.photos = photos;
    }

    public String getContact() {
        return contact;
    }

    public void setContact(String contact) {
        this.contact = contact;
    }

    public String getBackType() {
        return backType;
    }

    public void setBackType(String backType) {
        this.backType = backType;
    }
}
