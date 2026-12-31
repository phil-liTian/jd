package com.jd.mallcoo.cardvoucher.mp.website.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

/**
 * 后台发券控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/MPSendCoupon/")
@Tag(name = "后台发券管理")
@Deprecated
public class MPSendCouponController extends BaseController {

//    /**
//     * 后台发券模板详情页面
//     *
//     * @param mppicrID 后台发券模板ID
//     * @param code     第三方关联ID
//     * @param name     后台发券任务的Name
//     * @param type     发券类型
//     * @return 页面视图
//     */
//    @GetMapping("Edit")
//    @Operation(summary = "后台发券模板详情页面")
//    public Object edit(
//            @RequestParam(required = false, defaultValue = "") String code,
//            @RequestParam(required = false, defaultValue = "MP") int type,
//            @RequestParam(required = false, defaultValue = "0") Long mppicrID,
//            @RequestParam(required = false, defaultValue = "") String name) {
//        if (mppicrID > 0) {
//            // 编辑后台发券
//            // ViewBag.Title = "编辑后台发券";
//        } else {
//            // 新增后台发券
//            // ViewBag.Title = "新增后台发券";
//
//            // 判断数据完整性
//            // 新增发券逻辑
//        }
//        return null;
//    }
}
