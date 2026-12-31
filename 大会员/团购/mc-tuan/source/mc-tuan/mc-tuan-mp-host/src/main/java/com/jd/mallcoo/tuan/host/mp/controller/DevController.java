package com.jd.mallcoo.tuan.host.mp.controller;

import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.tuan.common.enums.CodeEnum;
import com.jd.mallcoo.tuan.common.utils.ResultVOUtil;
import com.jd.mallcoo.tuan.host.mp.Permission;
import com.jd.mallcoo.tuan.mp.core.client.TuanApiClient;
import com.jd.mallcoo.tuan.common.utils.ResponseModel;
import com.jd.mallcoo.tuan.mp.core.client.response.SendCouponModel;
import io.swagger.v3.oas.annotations.Operation;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

@RestController
@RequestMapping("Dev/")
public class DevController extends BaseController {

    @Autowired
    private TuanApiClient tuanApiClient;

    @GetMapping("ReDeliveryCoupon")
    @Operation(summary = "重新发送优惠券")
    @CheckPermission(Permission.tuan_Edit)
    public ResultVO<Void> reDeliveryCoupon(@RequestParam(value = "id", required = false) String id) {
        try {
            if (id == null || id.isEmpty()) {
                return ResultVOUtil.fail("参数有误,id不能为空！");
            }
            Map<String, Object> request = new HashMap<>();
            request.put("orderId", id);

            ResponseModel<List<SendCouponModel>> couponResult = tuanApiClient.reDeliveryCoupon(request);
            if (couponResult != null && couponResult.getCode() == 1) {
                if (couponResult.getData() != null && !couponResult.getData().isEmpty()) {
                    for (var item : couponResult.getData()) {
                        Map<String, Object> requestItem = new HashMap<>();

                        requestItem.put("vcode", item.getVCode());
                        requestItem.put("cvrID", item.getCvrId());
                        requestItem.put("mallId", item.getMallId());

                        ResponseModel<?> itemResult = tuanApiClient.updateCouponReceiveState(requestItem);

                        if (itemResult == null || itemResult.getCode() != CodeEnum.SUCCESS.getCode()) {
                            return ResultVOUtil.fail("更新券领取状态失败，" + (itemResult != null ? itemResult.getMessage() : ""));
                        }
                    }
                } else {
                    return ResultVOUtil.fail("重新发券失败，" + couponResult.getMessage());
                }
            }
        } catch (Exception ex) {
            return ResultVOUtil.fail("重新发券异常，" + ex.getMessage());
        }
        return ResultVOUtil.fail("发券成功");
    }
}