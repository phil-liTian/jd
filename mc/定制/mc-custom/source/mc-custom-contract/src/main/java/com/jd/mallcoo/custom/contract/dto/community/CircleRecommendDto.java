package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;
import retrofit2.http.Field;

import java.util.List;

/**
 * @author liuxiaoqing
 * @date 2022-12-26
 * @description
 */
public class CircleRecommendDto
{
    /**
     * 推荐塘标题
     */
    @JsonProperty(value = "RecommendCircleTitle")
    @ApiModelProperty(name = "RecommendCircleTitle",value = "推荐塘标题")
    private String recommendCircleTitle;
    /**
     * 推荐塘
     */
    @JsonProperty(value = "RecommendCircle")
    @ApiModelProperty(name = "RecommendCircle",value = "推荐塘")
    private List<CommunityCircleDto> recommendCircle;
    /**
     * 红塘榜
     */
    @JsonProperty(value = "RedCircleListTitle")
    @ApiModelProperty(name = "RedCircleListTitle",value = "红塘榜标题")
    private String redCircleListTitle;
    /**
     * 白塘榜
     */
    @JsonProperty(value = "WhiteCircleListTitle")
    @ApiModelProperty(name = "WhiteCircleListTitle",value = "白塘榜标题")
    private String whiteCircleListTitle;
    /**
     * 红塘榜
     */
    @JsonProperty(value = "RedCircleList")
    @ApiModelProperty(name = "RedCircleList",value = "红塘榜")
    private List<CommunityCircleDto> redCircleList;

    /**
     * 红塘榜
     */
    @JsonProperty(value = "WhiteCircleList")
    @ApiModelProperty(name = "WhiteCircleList",value = "红塘榜")
    private List<CommunityCircleDto> whiteCircleList;

    public String getRecommendCircleTitle() {
        return recommendCircleTitle;
    }

    public void setRecommendCircleTitle(String recommendCircleTitle) {
        this.recommendCircleTitle = recommendCircleTitle;
    }

    public List<CommunityCircleDto> getRecommendCircle() {
        return recommendCircle;
    }

    public void setRecommendCircle(List<CommunityCircleDto> recommendCircle) {
        this.recommendCircle = recommendCircle;
    }

    public String getRedCircleListTitle() {
        return redCircleListTitle;
    }

    public void setRedCircleListTitle(String redCircleListTitle) {
        this.redCircleListTitle = redCircleListTitle;
    }

    public String getWhiteCircleListTitle() {
        return whiteCircleListTitle;
    }

    public void setWhiteCircleListTitle(String whiteCircleListTitle) {
        this.whiteCircleListTitle = whiteCircleListTitle;
    }

    public List<CommunityCircleDto> getRedCircleList() {
        return redCircleList;
    }

    public void setRedCircleList(List<CommunityCircleDto> redCircleList) {
        this.redCircleList = redCircleList;
    }

    public List<CommunityCircleDto> getWhiteCircleList() {
        return whiteCircleList;
    }

    public void setWhiteCircleList(List<CommunityCircleDto> whiteCircleList) {
        this.whiteCircleList = whiteCircleList;
    }
}
