package com.jd.mallcoo.open.api.web.model.customization.ydyun;

import lombok.Data;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.NoArgsConstructor;
import lombok.AllArgsConstructor;

/**
 * 添加身体数据参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class AddBodyDataParam {

    /**
     * 魔镜ID
     */
    @JsonProperty("MirrorID")
    private String mirrorID;

    /**
     * 体重(kg)
     */
    @JsonProperty("Weight")
    private Double weight;

    /**
     * 身高(cm)
     */
    @JsonProperty("Height")
    private Double height;

    /**
     * BMI指数
     */
    @JsonProperty("Bmi")
    private Double bmi;

    /**
     * 体脂率(%)
     */
    @JsonProperty("BodyFat")
    private Double bodyFat;

    /**
     * 肌肉量(kg)
     */
    @JsonProperty("Muscle")
    private Double muscle;

    /**
     * 内脏脂肪等级
     */
    @JsonProperty("VisceralFat")
    private Double visceralFat;

    /**
     * 基础代谢(kcal)
     */
    @JsonProperty("BasalMetabolism")
    private Double basalMetabolism;

    /**
     * 身体年龄
     */
    @JsonProperty("BodyAge")
    private Double bodyAge;

    /**
     * 测试时间
     */
    @JsonProperty("TestTime")
    private String testTime;
}
