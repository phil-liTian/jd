package com.jd.mallcoo.mp.user.contract.auth;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.framework.validators.annotation.InList;
import lombok.Data;
import org.hibernate.validator.constraints.Range;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotBlank;
import java.time.temporal.ValueRange;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 18:14
 */
@Data
public class ModifyUserInfoRequest {

    /**
     * 参数类型 1：修改用户图像，2：用户真是姓名修改，3：用户手机号修改
     */
    @JsonProperty("ParaType")
    @InList({1,2,3})
    private int paraType ;

    /**
     * 参数值
     */
    @JsonProperty("ParaValue")
    @NotBlank
    private String paraValue ;

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @Min(1)
    private long userId ;
}
