package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import com.jd.mallcoo.crm.mp.contract.response.dto.MemberDTO;
import com.jd.mallcoo.crm.mp.contract.response.dto.UserDTO;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.LinkedHashMap;
import java.util.List;

/**
 * 用户会员查询 DTO
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "用户会员查询 DTO")
public class MemberSearchResponse {
    /**
     * 会员客服台配置
     */
    @ApiModelProperty("会员客服台配置")
    private MemberServiceDeskConfigDto config;

    /**
     * 用户
     */
    @ApiModelProperty("用户")
    private UserDTO user;

    /**
     * 会员
     */
    @ApiModelProperty("会员")
    private MemberDTO member;

    /**
     * 用户资料
     */
    @ApiModelProperty("用户资料")
    private List<MSDUserInfoViewModel> userInfoList;

    public MemberServiceDeskConfigDto getConfig() {
        return config;
    }

    public void setConfig(MemberServiceDeskConfigDto config) {
        this.config = config;
    }

    public UserDTO getUser() {
        return user;
    }

    public void setUser(UserDTO user) {
        this.user = user;
    }

    public MemberDTO getMember() {
        return member;
    }

    public void setMember(MemberDTO member) {
        this.member = member;
    }

    public List<MSDUserInfoViewModel> getUserInfoList() {
        return userInfoList;
    }

    public void setUserInfoList(List<MSDUserInfoViewModel> userInfoList) {
        this.userInfoList = userInfoList;
    }
}
