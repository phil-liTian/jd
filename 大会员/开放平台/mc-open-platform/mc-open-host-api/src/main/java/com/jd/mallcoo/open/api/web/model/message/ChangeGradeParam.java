package com.jd.mallcoo.open.api.web.model.message;

import com.fasterxml.jackson.annotation.JsonFormat;
import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.AllArgsConstructor;
import lombok.Data;
import lombok.NoArgsConstructor;

import java.util.Date;

/**
 * 会员等级变更参数
 */
@Data
@NoArgsConstructor
@AllArgsConstructor
public class ChangeGradeParam {

    /**
     * 手机号
     */
    @JsonProperty("Mobile")
    private String mobile;

    /**
     * 会员卡号
     */
    @JsonProperty("MallCardNo")
    private String mallCardNo;

    /**
     * 当前等级
     */
    @JsonProperty("CurrentGrade")
    private String currentGrade;

    /**
     * 原先等级
     */
    @JsonProperty("OriginalGrade")
    private String originalGrade;

    /**
     * 变更时间
     */
    @JsonFormat(pattern = "yyyy-MM-dd HH:mm:ss", timezone = "GMT+8")
    @JsonProperty("ChangeTime")
    private Date changeTime;
}
