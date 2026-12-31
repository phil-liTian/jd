//package com.jd.mallcoo.cardvoucher.clientapp.website.controller;
//
//import io.swagger.v3.oas.annotations.Operation;
//import io.swagger.v3.oas.annotations.Parameter;
//import io.swagger.v3.oas.annotations.tags.Tag;
//import org.springframework.stereotype.Controller;
//import org.springframework.ui.Model;
//import org.springframework.web.bind.annotation.GetMapping;
//import org.springframework.web.bind.annotation.RequestMapping;
//import org.springframework.web.bind.annotation.RequestParam;
//
///**
// * 券转赠页面控制器
// * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Controllers.DonationController
// * @author mallcoo
// */
//@Controller
//@RequestMapping("donation/")
//@Tag(name = "券转赠页面", description = "券转赠页面")
//public class DonationController extends BaseController {
//
////    /**
////     * 领取转赠页面
////     * 对应C#: DonationController.Receive()
////     * @param donationNo 转赠标识编号
////     * @param model Spring MVC Model
////     * @return 页面视图
////     */
////    @GetMapping("receive")
////    @Operation(summary = "领取转赠页面", description = "领取转赠页面")
////    public String receive(
////            @RequestParam(value = "donationNo", required = false)
////            @Parameter(description = "转赠标识编号") String donationNo,
////            Model model) {
////        //  实现页面逻辑
////        // 1. 验证donationNo
////        // 2. 获取转赠信息
////        // 3. 将数据添加到Model
////        model.addAttribute("donationNo", donationNo);
////        return "donation/receive";
////    }
//}
