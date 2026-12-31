package com.jd.mallcoo.crm.pojo;

import com.baomidou.mybatisplus.annotation.*;

import java.io.Serializable;
import java.time.LocalDateTime;

/**
 * 国际手机号代码
 */
@TableName("inter_mobile_code")
public class InterMobileCode implements Serializable {
    /**
     * 项目ID
     */
    @TableId(value = "id")
    private Long id;

    /**
     * 英文名称
     */
    @TableField("en_name")
    private String enName;

    /**
     * 名称(国家或地区)
     */
    @TableField("ch_name")
    private String name;

    /**
     *名称缩写(国际域名缩写)
     */
    @TableField("abbreviation_name")
    private String abbreviationName;

    /**
     *电话代码
     */
    @TableField("ccode")
    private String code;

    /**
     *时差
     */
    @TableField("time_difference")
    private String timeDifference;

    /**
     *排序
     */
    @TableField("sort")
    private int sort;

    public InterMobileCode() {
        this.sort=0;
    }

    public InterMobileCode(Long id, String enName, String name, String abbreviationName, String code, String timeDifference, int sort) {
        this.id = id;
        this.enName = enName;
        this.name = name;
        this.abbreviationName = abbreviationName;
        this.code = code;
        this.timeDifference = timeDifference;
        this.sort = sort;
    }

    public Long getId() {
        return id;
    }

    public void setId(Long id) {
        this.id = id;
    }

    public String getEnName() {
        return enName;
    }

    public void setEnName(String enName) {
        this.enName = enName;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getAbbreviationName() {
        return abbreviationName;
    }

    public void setAbbreviationName(String abbreviationName) {
        this.abbreviationName = abbreviationName;
    }

    public String getCode() {
        return code;
    }

    public void setCode(String code) {
        this.code = code;
    }

    public String getTimeDifference() {
        return timeDifference;
    }

    public void setTimeDifference(String timeDifference) {
        this.timeDifference = timeDifference;
    }

    public int getSort() {
        return sort;
    }

    public void setSort(int sort) {
        this.sort = sort;
    }
}
