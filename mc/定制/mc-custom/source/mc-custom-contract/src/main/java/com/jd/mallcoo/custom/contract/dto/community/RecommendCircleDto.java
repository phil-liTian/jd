package com.jd.mallcoo.custom.contract.dto.community;

import com.fasterxml.jackson.annotation.JsonProperty;
import io.swagger.annotations.ApiModelProperty;

/**
 * 推荐塘
 * @author liuxiaoqing45
 * @date 2022-09-17
 */
public class RecommendCircleDto {
    @JsonProperty("Id")
    @ApiModelProperty(name = "Id",value = "主键ID")
    private long id;
    /**
     * 名称
     */
    @JsonProperty(value = "Name")
    @ApiModelProperty(name = "Name",value = "塘")
    private String name;
    /**
     *塘主昵称
     */
    @JsonProperty(value = "NickName")
    @ApiModelProperty(name = "NickName",value = "塘主昵称")
    private String nickName;

    /**
     * 塘主头像
     */
    @JsonProperty(value = "Avatar")
    @ApiModelProperty(name = "Avatar",value = "塘主头像")
    private String avatar;

    /**
     * 背景图
     */
    @JsonProperty(value = "Background")
    @ApiModelProperty(name = "Background",value = "塘背景图")
    private String background;

    public long getId() {
        return id;
    }

    public void setId(long id) {
        this.id = id;
    }

    public String getName() {
        return name;
    }

    public void setName(String name) {
        this.name = name;
    }

    public String getNickName() {
        return nickName;
    }

    public void setNickName(String nickName) {
        this.nickName = nickName;
    }

    public String getAvatar() {
        return avatar;
    }

    public void setAvatar(String avatar) {
        this.avatar = avatar;
    }

    public String getBackground() {
        return background;
    }

    public void setBackground(String background) {
        this.background = background;
    }
}
