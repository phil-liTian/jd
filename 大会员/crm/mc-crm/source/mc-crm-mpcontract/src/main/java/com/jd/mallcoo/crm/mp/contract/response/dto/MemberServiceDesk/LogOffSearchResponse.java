package com.jd.mallcoo.crm.mp.contract.response.dto.MemberServiceDesk;

import com.jd.mallcoo.crm.mp.contract.response.dto.UserLogoutHistoryDTO;
import com.jd.mallcoo.crm.pojo.UserLogoutHistory;
import io.swagger.annotations.ApiModel;
import io.swagger.annotations.ApiModelProperty;

import java.util.ArrayList;
import java.util.List;

/**
 * 注销日志查询 DTO
 * @author wangchongfei
 * @date 2024/04/24 11:45
 */
@ApiModel(value = "注销日志查询 DTO")
public class LogOffSearchResponse {
    /**
     * 用户注销日志
     */
    @ApiModelProperty("用户注销日志")
    private List<UserLogoutHistoryDTO> userLogoutHistoryDTOList;

    public LogOffSearchResponse() {
        this.userLogoutHistoryDTOList=new ArrayList<>();
    }

    public List<UserLogoutHistoryDTO> getUserLogoutHistoryDTOList() {
        return userLogoutHistoryDTOList;
    }

    public void setUserLogoutHistoryDTOList(List<UserLogoutHistoryDTO> userLogoutHistoryDTOList) {
        this.userLogoutHistoryDTOList = userLogoutHistoryDTOList;
    }
}
