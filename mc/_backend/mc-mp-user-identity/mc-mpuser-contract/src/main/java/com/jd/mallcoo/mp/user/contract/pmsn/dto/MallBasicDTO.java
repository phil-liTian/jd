package com.jd.mallcoo.mp.user.contract.pmsn.dto;

import com.fasterxml.jackson.annotation.JsonProperty;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import lombok.Data;

import java.util.List;

/**
 * 商场层基础信息
 */
@Data
public class MallBasicDTO {
    /**
     * 用户信息
     */
    @JsonProperty("UserInfo")
    private CMSUserDTO userInfo;
    /**
     * 商场基础信息
     */
    @JsonProperty("MallInfo")
    private MallSimpleDTO mallInfo;
    /**
     * 商场待处理事项
     */
    @JsonProperty("MallToDoList")
    public List<MallTodoDTO> mallTodoList;
    /**
     * 客服地址
     */
    @JsonProperty("CustomerServiceUrl")
    private String customerServiceUrl;
}
