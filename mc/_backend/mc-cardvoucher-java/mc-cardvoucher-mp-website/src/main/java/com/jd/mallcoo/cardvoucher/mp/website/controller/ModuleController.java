package com.jd.mallcoo.cardvoucher.mp.website.controller;

import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.stereotype.Controller;
import org.springframework.ui.Model;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;

/**
 * 模块控制器
 *
 * @author mallcoo
 */
@Controller
@RequestMapping("/Module")
@Tag(name = "模块")
public class ModuleController {

//    /**
//     * 首页
//     *
//     * @return 首页视图
//     */
//    @GetMapping("/Index")
//    @Operation(summary = "模块首页")
//    public String index() {
//        return "module/index";
//    }
//
//    /**
//     * 商户展示
//     *
//     * @return 商户展示视图
//     */
//    @GetMapping("/ShopShow")
//    @Operation(summary = "商户展示")
//    public String shopShow() {
//        return "module/shopshow";
//    }
//
//    /**
//     * 核销商场
//     *
//     * @param mgroupId 商场组ID
//     * @param model    模型
//     * @return 商场展示视图
//     */
//    @GetMapping("/MallShow")
//    @Operation(summary = "核销商场")
//    public String mallShow(@RequestParam(name = "mgroupID", defaultValue = "0") Long mgroupId, Model model) {
//        model.addAttribute("mgroupID", mgroupId);
//        return "module/mallshow";
//    }
}
