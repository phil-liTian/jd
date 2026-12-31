package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.custom.mp.contract.base.BaseEntityDto;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import org.apache.commons.lang3.StringUtils;

import java.util.List;

public class RecommendCircleConfigDto extends BaseEntityDto {
    /**
     * 推荐塘标题
     */
    @JsonProperty(value = "RecommendCircleTitle")
    private String recommendCircleTitle;
    /**
     * 推荐塘
     */
    @JsonProperty(value = "RecommendCircle")
    private List<RecommendCircleDto> recommendCircle;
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
    private List<RecommendCircleDto> manualCircleList;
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

        public long getCircleId() {
            return circleId;
        }

        public String getCircleName() {
            return circleName;
        }
    }

    public String getRecommendCircleTitle() {
        return recommendCircleTitle;
    }

    public void setRecommendCircleTitle(String recommendCircleTitle) {
        this.recommendCircleTitle = recommendCircleTitle;
    }

    public List<RecommendCircleDto> getRecommendCircle() {
        return recommendCircle;
    }

    public void setRecommendCircle(List<RecommendCircleDto> recommendCircle) {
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

    public List<RecommendCircleDto> getManualCircleList() {
        return manualCircleList;
    }

    public void setManualCircleList(List<RecommendCircleDto> manualCircleList) {
        this.manualCircleList = manualCircleList;
    }
}
