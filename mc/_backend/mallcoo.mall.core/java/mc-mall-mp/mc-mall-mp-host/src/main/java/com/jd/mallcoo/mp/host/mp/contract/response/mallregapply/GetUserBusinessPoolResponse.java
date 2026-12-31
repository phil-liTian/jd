package com.jd.mallcoo.mp.host.mp.contract.response.mallregapply;

import com.jd.mallcoo.mp.pojo.entity.UserBusinessPool;
import io.swagger.v3.oas.annotations.media.Schema;
import lombok.Data;

import java.util.List;

/**
 * 获取集团会员积分池列表响应DTO
 * 对应 MallRegApplyController.getUserBusinessPoolByGroupID 返回数据
 *
 * @author mallcoo
 */
@Data
@Schema(description = "获取集团会员积分池列表响应")
public class GetUserBusinessPoolResponse {

    @Schema(description = "是否成功")
    private Boolean success;

    @Schema(description = "用户积分池列表")
    private List<UserBusinessPool> userBusinessPoolList;

    @Schema(description = "错误信息")
    private String err;

    public static GetUserBusinessPoolResponse success(List<UserBusinessPool> userBusinessPoolList) {
        GetUserBusinessPoolResponse response = new GetUserBusinessPoolResponse();
        response.setSuccess(true);
        response.setUserBusinessPoolList(userBusinessPoolList);
        response.setErr("");
        return response;
    }

    public static GetUserBusinessPoolResponse fail(String err) {
        GetUserBusinessPoolResponse response = new GetUserBusinessPoolResponse();
        response.setSuccess(false);
        response.setUserBusinessPoolList(null);
        response.setErr(err);
        return response;
    }
}
