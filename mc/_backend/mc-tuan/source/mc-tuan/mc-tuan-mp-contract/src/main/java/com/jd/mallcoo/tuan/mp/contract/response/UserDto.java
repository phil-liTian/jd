package com.jd.mallcoo.tuan.mp.contract.response;

import io.swagger.v3.oas.annotations.media.Schema;
import org.hibernate.validator.constraints.Length;
import com.jd.mallcoo.tuan.mp.contract.base.BaseDTO;

import jakarta.validation.constraints.Min;
import jakarta.validation.constraints.NotNull;
import java.time.LocalDateTime;

/**
 * 学生返回类
 *
 * @author mallcoo
 */
@Schema(description = "用户返回类")
public class UserDto extends BaseDTO {
    /**
     * 姓名
     */
    @Length(min = 1, max = 20)
    @Schema(description = "姓名", requiredMode = Schema.RequiredMode.REQUIRED)
    private String name;

    /**
     * 分数
     */
    @NotNull
    @Min(0)
    @Schema(description = "分数", requiredMode = Schema.RequiredMode.REQUIRED)
    private Long score;

    /**
     * 时间
     */
    @Schema(description = "时间")
    private LocalDateTime time;

    /**
     * 是否是会员（用lombok时Boolean类型字段不要以is开头）
     */
    @NotNull
    @Schema(description = "是否是会员")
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
