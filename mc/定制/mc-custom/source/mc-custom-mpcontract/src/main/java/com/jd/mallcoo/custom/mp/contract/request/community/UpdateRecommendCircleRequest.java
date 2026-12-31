package com.jd.mallcoo.custom.mp.contract.request.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.community.RecommendCircleConfigDto;

import java.util.List;

public class UpdateRecommendCircleRequest extends BaseMallIDRequest {
    /**
     * 推荐塘标题
     */
    @JsonProperty(value = "RecommendCircleTitle")
    private String recommendCircleTitle;
    /**
     * 推荐塘
     */
    @JsonProperty(value = "RecommendCircle")
    private List<RecommendCircleConfigDto.RecommendCircleDto> recommendCircle;
    /**
     * 红塘榜
     */
    @JsonProperty(value = "RedCircleListTitle")
    private String redCircleListTitle;
    /**
     * 白塘榜
     */
    @JsonProperty(value = "WhiteCircleListTitle")
    private String whiteCircleListTitle;
    /**
     * 红榜和白榜是否开始人工推荐
     */
    @JsonProperty(value = "HasManualCircleList")
    private boolean hasManualCircleList;
    /**
     * 人工推荐
     */
    @JsonProperty(value = "ManualCircleList")
    private List<RecommendCircleConfigDto.RecommendCircleDto> manualCircleList;
    public static class RecommendCircleDto {
        /**
         * 类型
         * 1：大标签
         * 2：小标签
         * 3：人工推荐
         * 4：红塘榜
         * 5：白塘榜
         */
        @JsonProperty(value = "Type")
        private Integer type;
        /**
         * 塘ID
         */
        @JsonProperty(value = "CircleId")
        private long circleId;
        /**
         * 塘名称
         */
        @JsonProperty(value = "CircleName")
        private String circleName;
        /**
         * 塘编号
         */
        @JsonProperty(value = "CircleNo")
        private String circleNo;

        public Integer getType() {
            return type;
        }

        public void setType(Integer type) {
            this.type = type;
        }

        public String getCircleNo() {
            return circleNo;
        }

        public void setCircleNo(String circleNo) {
            this.circleNo = circleNo;
        }

        public void setCircleId(long circleId) {
            this.circleId = circleId;
        }


        public void setCircleName(String circleName) {
            this.circleName = circleName;
        }
    }

    public String getRecommendCircleTitle() {
        return recommendCircleTitle;
    }

    public void setRecommendCircleTitle(String recommendCircleTitle) {
        this.recommendCircleTitle = recommendCircleTitle;
    }

    public List<RecommendCircleConfigDto.RecommendCircleDto> getRecommendCircle() {
        return recommendCircle;
    }

    public void setRecommendCircle(List<RecommendCircleConfigDto.RecommendCircleDto> recommendCircle) {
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

    public boolean isHasManualCircleList() {
        return hasManualCircleList;
    }

    public void setHasManualCircleList(boolean hasManualCircleList) {
        this.hasManualCircleList = hasManualCircleList;
    }

    public List<RecommendCircleConfigDto.RecommendCircleDto> getManualCircleList() {
        return manualCircleList;
    }

    public void setManualCircleList(List<RecommendCircleConfigDto.RecommendCircleDto> manualCircleList) {
        this.manualCircleList = manualCircleList;
    }
}
