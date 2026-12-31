package com.jd.paas.custom.mp.contract.request.rental;

import com.jd.paas.custom.mp.contract.base.BaseMallIdRequest;
import com.jd.paas.custom.mp.contract.response.dto.ImageFileDto;
import io.swagger.annotations.ApiModelProperty;
import lombok.Data;

import javax.validation.constraints.NotNull;
import java.util.List;

@Data
public class SaveContentDetailRequest extends BaseMallIdRequest {

    /*ID*/
    @ApiModelProperty(value = "ID")
    private Long id;

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    /*内容标题*/
    @ApiModelProperty(value = "内容标题")
    private String title;

    /*分类ID*/
    @ApiModelProperty(value = "分类ID")
    @NotNull(message = "分类ID不能为空")
    private Integer configID;

    /*权重*/
    @ApiModelProperty(value = "权重")
    private Integer rank;

    /*展示开始时间*/
    @ApiModelProperty(value = "展示开始时间")
    private String startTime;

    /*展示结束时间*/
    @ApiModelProperty(value = "展示结束时间")
    private String endTime;

    /*展示开始时间*/
    @ApiModelProperty(value = "展示开始时间")
    private String startTimeStr;

    /*展示结束时间*/
    @ApiModelProperty(value = "展示结束时间")
    private String endTimeStr;

    /*字段一名称：*/
    @ApiModelProperty(value = "字段一名称")
    private String fieldOneName;

    /*字段一内容：*/
    @ApiModelProperty(value = "字段一内容")
    private String fieldOneContent;

    /*字段二名称：*/
    @ApiModelProperty(value = "字段二名称")
    private String fieldTwoName;

    /*字段二内容：*/
    @ApiModelProperty(value = "字段二内容")
    private String fieldTwoContent;

    /*字段三名称：*/
    @ApiModelProperty(value = "字段三名称")
    private String fieldThreeName;

    /*字段三内容：*/
    @ApiModelProperty(value = "字段三内容")
    private String fieldThreeContent;

    /*详情图片*/
    @ApiModelProperty(value = "详情图片")
    private String detailImage;

    /*列表图片*/
    @ApiModelProperty(value = "列表图片")
    private String listImage;

    /*详情图片*/
    @ApiModelProperty(value = "详情图片列表")
    private List<ImageFileDto> detailImageList;
}
