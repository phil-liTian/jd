package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetRulesModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetRulesParam;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.PlatformType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.AutoCompleteSuggestService;
import com.jd.mallcoo.framework.utils.JsonUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 公共服务控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Service/")
@Tag(name = "公共服务")
@Deprecated
public class ServiceController extends BaseController {

//    @Autowired
//    private CMSService cmsService;
//
//    @Autowired
//    private AutoCompleteSuggestService autoCompleteSuggestService;
//
//    @Autowired
//    private CouponClient couponClient;

//    /**
//     * 根据ID查询商家
//     *
//     * @param mid 商场ID
//     * @return 商家列表
//     */
//    @GetMapping("GetShopList")
//    @Operation(summary = "根据ID查询商家")
//    public Result getShopList(@RequestParam Long mid) {
//        var shopList = cmsService.getShopVerificationData(mid);
//
//        if (shopList.getFirst() != null && shopList.getSecond() != null && shopList.getThird() != null) {
//            Map<String, Object> result = new HashMap<>();
//            result.put("success", true);
//            result.put("data", shopList.getFirst());
//            result.put("data2", shopList.getSecond());
//            result.put("haveCustCommercial", Boolean.parseBoolean(shopList.getThird().toString()));
//            return ResultBuilder.success(result);
//        } else {
//            return ResultBuilder.fail("无数据");
//        }
//    }

//    /**
//     * 生成二维码图片
//     *
//     * @param qr 二维码内容
//     * @param w  宽度
//     * @param h  高度
//     * @return 图片数据
//     */
//    @GetMapping("QrCode")
//    @Operation(summary = "生成二维码图片")
//    public byte[] qrCode(@RequestParam String qr, @RequestParam int w, @RequestParam int h) {
//        // TODO: 实现二维码生成
//        // return Web.Util.QRCode.createQrCodeImg(qr, w, h, ErrorCorrectionLevel.M);
//        return new byte[0];
//    }

//    /**
//     * 获取自动完成的提示内容
//     *
//     * @param mallID          商场ID
//     * @param fieldName       字段名
//     * @param fieldValue      字段值
//     * @param maxSelectSize   显示最长
//     * @param platformType    平台类型
//     * @param ruleType        券类型
//     * @param isOnlyValidData 是否仅获取有效可用的数据
//     * @param groupID         集团ID
//     * @param blevelType      所属方类别
//     * @return 自动完成建议列表
//     */
//    @PostMapping("AutoCompleteSuggestForCVR")
//    @Operation(summary = "获取自动完成的提示内容")
//    public Result autoCompleteSuggestForCVR(
//            @RequestParam Long mallID,
//            @RequestParam String fieldName,
//            @RequestParam String fieldValue,
//            @RequestParam int maxSelectSize,
//            @RequestParam(required = false) Integer platformType,
//            @RequestParam(defaultValue = "0") int ruleType,
//            @RequestParam(defaultValue = "false") boolean isOnlyValidData,
//            @RequestParam(defaultValue = "0") long groupID,
//            @RequestParam(defaultValue = "2") int blevelType) {
//
//        if (fieldName == null) fieldName = "";
//        if (fieldValue == null) fieldValue = "";
//
//        List<Map<String, Object>> resList = new ArrayList<>();
//
//        // 基础数据验证
//        if (!(maxSelectSize < 100 && maxSelectSize > 0)) {
//            return ResultBuilder.success(resList);
//        }
//
//        if (!"RuleNo".equals(fieldName) && !"Name".equals(fieldName)) {
//            return ResultBuilder.success(resList);
//        }
//
//        // 调用API获取券模板数据
//
//        // 创建参数对象
//        GetRulesParam param = new GetRulesParam();
//        param.setMallID(mallID);
//        param.setGroupID(groupID);
//        param.setPlatformType((platformType ==null ? PlatformType.Mallcoo.getCode() : platformType)); // 默认猫酷券
//        param.setName("Name".equals(fieldName) ? fieldValue : "");
//        param.setPlatformRuleNo("RuleNo".equals(fieldName) ? fieldValue : "");
//        param.setPageSize(10);
//        param.setIsOnlyValidData(isOnlyValidData);
//        param.setBlevelType(blevelType);
//
//// 设置规则类型
//        if (ruleType != CardVoucherType.None.getCode()) {
//            param.setType(String.valueOf(ruleType));
//        } else {
//            param.setType("1,2,3,4,5,7");
//        }
//
//// 调用API获取数据
//        CouponResult<GetRulesModel> res = couponClient.getRules(param);
//
//// 检查响应结果
//        if (res.getCode() == Code.Success.getCode() && res.getData() != null) {
//            // 使用Stream API转换数据
//            resList = res.getData().getGetRulesList().stream()
//                    .map(c -> {
//                        Map<String, Object> map = new HashMap<>();
//                        map.put("id", c.getId());
//                        map.put("ruleno", c.getRuleNo());
//                        map.put("name", c.getName());
//                        return map;
//                    })
//                    .collect(Collectors.toList());
//        }
//
//        // 加默认值
//        Map<String, Object> defaultItem = new HashMap<>();
//        defaultItem.put("id", -1);
//        defaultItem.put("ruleno", fieldValue);
//        defaultItem.put("name", fieldValue);
//        resList.add(0, defaultItem);
//
//        return ResultBuilder.success(resList);
//    }

//    /**
//     * 获取集团下所有的商场集合（包括子集团）
//     *
//     * @param groupID 集团ID
//     * @return 商场列表
//     */
//    @PostMapping("GetMallListVerify")
//    @Operation(summary = "获取集团下所有的商场集合")
//    public Result getMallListVerify(@RequestParam Long groupID) {
//        var mgData = cmsService.getMallListVerify(groupID);
//        Map<String, Object> result = new HashMap<>();
//        result.put("data", mgData);
//        return ResultBuilder.success(result);
//    }

//    /**
//     * 获取集团下所有商场基本信息（商场搜索条件用）
//     *
//     * @param groupID 集团ID
//     * @return 商场列表JSON
//     */
//    @PostMapping("GetMallSearch")
//    @Operation(summary = "获取集团下所有商场基本信息")
//    public Result getMallSearch(@RequestParam Long groupID) {
//        var mallList = cmsService.getMallBaseInfoList(groupID, 0);
//        String mallsJson = mallList != null ? JsonUtil.serialize(mallList) : "";
//
//        Map<String, Object> result = new HashMap<>();
//        result.put("model", mallsJson);
//        return ResultBuilder.success(result);
//    }

//    /**
//     * 券模板编号/名称自动补全
//     *
//     * @param mallID        商场ID
//     * @param fieldName     字段名
//     * @param fieldValue    字段值
//     * @param maxSelectSize 最大选择数
//     * @param platformType  平台类型
//     * @param groupID       集团ID
//     * @param blevelType    所属方类别
//     * @param shopID        商户ID
//     * @return 自动补全列表
//     */
//    @PostMapping("AutoCompleteSuggestForRuleAll")
//    @Operation(summary = "券模板编号/名称自动补全")
//    public Result autoCompleteSuggestForRuleAll(
//            @RequestParam Long mallID,
//            @RequestParam String fieldName,
//            @RequestParam String fieldValue,
//            @RequestParam int maxSelectSize,
//            @RequestParam(defaultValue = "0") int platformType,
//            @RequestParam(defaultValue = "0") long groupID,
//            @RequestParam(defaultValue = "Mall") int blevelType,
//            @RequestParam(defaultValue = "0") long shopID) {
//
//        if (fieldName == null) fieldName = "";
//        if (fieldValue == null) fieldValue = "";
//
//        String ruleNo = "RuleNo".equals(fieldName) ? fieldValue : "";
//        String name = "Name".equals(fieldName) ? fieldValue : "";
//
//        var data = autoCompleteSuggestService.autoCompleteSuggestForRuleAll(
//                mallID, ruleNo, name, platformType, groupID, blevelType, shopID);
//
//        List<Map<String, Object>> resList = data.stream()
//                .map(c -> {
//                    Map<String, Object> map = new HashMap<>();
//                    map.put("id", c.getId());
//                    map.put("ruleno", c.getRuleNo());
//                    map.put("name", c.getName());
//                    return map;
//                })
//                .collect(Collectors.toList());
//
//        // 加默认值
//        Map<String, Object> defaultItem = new HashMap<>();
//        defaultItem.put("id", -1);
//        defaultItem.put("ruleno", fieldValue);
//        defaultItem.put("name", fieldValue);
//        resList.add(0, defaultItem);
//
//        return ResultBuilder.success(resList);
//    }

//    /**
//     * 商户名自动补全
//     *
//     * @param mallID 商场ID
//     * @param name   商户名
//     * @return 商户列表
//     */
//    @PostMapping("AutoCompleteShop")
//    @Operation(summary = "商户名自动补全")
//    public Result autoCompleteShop(@RequestParam Long mallID, @RequestParam String name) {
//        var shopList = cmsService.autoCompleteShop(mallID, name, 10);
//
//        List<Map<String, Object>> resList = shopList.stream()
//                .map(shop -> {
//                    Map<String, Object> map = new HashMap<>();
//                    map.put("id", shop.getId());
//                    map.put("name", shop.getName());
//                    return map;
//                })
//                .collect(Collectors.toList());
//
//        return ResultBuilder.success(resList);
//    }
}
