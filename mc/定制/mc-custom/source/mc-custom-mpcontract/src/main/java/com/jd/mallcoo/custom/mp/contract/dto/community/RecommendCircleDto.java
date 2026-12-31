package com.jd.mallcoo.custom.mp.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonIgnore;
import com.fasterxml.jackson.annotation.JsonProperty;
import org.apache.commons.lang3.StringUtils;

public class RecommendCircleDto {
    /**
     * 塘ID
     */
    @JsonProperty(value = "Id")
    @JsonIgnore
    private Long id;
    /**
     * 塘ID
     */
    @JsonProperty(value = "Name")
    @JsonIgnore
    private String name;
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



    public void setName(String name) {
        this.name = name;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getCircleNo() {
        return circleNo;
    }

    public void setCircleNo(String circleNo) {
        this.circleNo = circleNo;
    }

    public long getCircleId() {
        if(circleId<=0&&id!=null){
            return  id;
        }
        return circleId;
    }

    public void setCircleId(long circleId) {
        this.circleId = circleId;
    }

    public String getCircleName() {
        if(StringUtils.isEmpty(circleName)&&!StringUtils.isEmpty(name)){
            return  name;
        }
        return circleName;
    }

    public void setCircleName(String circleName) {
        this.circleName = circleName;
    }
}
