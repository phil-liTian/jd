package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.MallBaseInfoModel;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import com.fasterxml.jackson.databind.ObjectMapper;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 商户券模板控制器
 *
 * @author mallcoo
 */
@Slf4j
@RestController
@RequestMapping("/ShopRule/")
@Tag(name = "商户券模板管理")
@Deprecated
public class ShopRuleController extends BaseController {

//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private CMSService cmsService;
//
//    @Autowired
//    private ObjectMapper objectMapper;

//    /**
//     * 商户券模板查看页面
//     *
//     * @param cvrid   券模板ID
//     * @param cvTypeID 券类型ID
//     * @return 页面视图数据
//     */
//    @GetMapping("CardVoucherView")
//    @Operation(summary = "商户券模板查看页面")
//    public Object cardVoucherView(@RequestParam Long cvrid, @RequestParam Integer cvTypeID,@RequestParam Long mallID) {
//        Map<String, Object> viewData = new HashMap<>();
//        viewData.put("title", "券管理");
//        viewData.put("KLHX", false);
//        viewData.put("BSList", null);
//
//        try {
//            List<MallBaseInfoModel> mallList = cmsService.getMallBaseInfoList(0, mallID);
//            viewData.put("Mall", new MallBaseInfoModel());
//            viewData.put("MallList", objectMapper.writeValueAsString(mallList));
//
//            var shopList = cmsService.getShopVerifyAndHasPwd(0, mallID);
//            viewData.put("ShopList", objectMapper.writeValueAsString(shopList));
//
//            var rs = cvrService.getByCVRIDAndMallID(cvrid, mallID, 0,0);
//             viewData.put("isPutIn", RuleHandle.isPutIn(rs.getData()));
//            viewData.put("CVRModel", rs.getData());
//            viewData.put("Data", objectMapper.writeValueAsString(rs));
//
//            // 是否为查看（true：查看）
//            viewData.put("isInfo", true);
//
//        } catch (Exception e) {
//            log.error("获取商户券模板查看页面数据失败", e);
//            viewData.put("error", e.getMessage());
//        }
//
//        return viewData;
//    }
}
