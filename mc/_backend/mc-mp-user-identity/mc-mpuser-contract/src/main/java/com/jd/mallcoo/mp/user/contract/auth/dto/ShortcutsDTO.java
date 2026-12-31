package com.jd.mallcoo.mp.user.contract.auth.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import lombok.Data;

import javax.validation.constraints.Min;
import javax.validation.constraints.NotNull;
import java.util.List;

/**
 * @Author: JIANGTAIZHOU
 * @Date: 2020/8/25 15:20
 */
@Data
public class ShortcutsDTO {

    /**
     * 用户ID
     */
    @JsonProperty("UserID")
    @NotNull
    @Min(1)
    private Long userId ;

    /**
     * 快捷功能
     */
    @JsonProperty("Shortcuts")
    private List<String> shortcuts ;

    /**
     * 快捷功能Url地址
     */
    @JsonProperty("ShortcutsUrl")
    private List<String> shortcutsUrl ;
}
