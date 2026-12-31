package com.jd.mallcoo.custom.mp.contract.response;

import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;
import org.hibernate.validator.constraints.Length;
import com.jd.mallcoo.custom.mp.contract.base.BaseDto;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 学生返回类
 *
 * @author mallcoo
 */
@ApiModel("用户返回类")
public class UserDto extends BaseDto {
    /**
     * 姓名
     */
    @Length(min = 1, max = 20)
    @ApiModelProperty(value = "姓名", required = true)
    private String name;

    /**
     * 分数
     */
    @NotNull
    @Min(0)
    @ApiModelProperty(value = "分数", required = true)
    private Long score;

    /**
     * 时间
     */
    @ApiModelProperty(value = "时间")
    private LocalDateTime time;

    /**
     * 是否是会员（用lombok时Boolean类型字段不要以is开头）
     */
    @NotNull
    @ApiModelProperty(value = "是否是会员")
    private Boolean vip;

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public Long getScore() {
        return score;
    }

    public void setScore(Long score) {
        this.score = score;
    }

    public LocalDateTime getTime() {
        return time;
    }

    public void setTime(LocalDateTime time) {
        this.time = time;
    }

    public Boolean getVip() {
        return vip;
    }

    public void setVip(Boolean vip) {
        this.vip = vip;
    }
}
