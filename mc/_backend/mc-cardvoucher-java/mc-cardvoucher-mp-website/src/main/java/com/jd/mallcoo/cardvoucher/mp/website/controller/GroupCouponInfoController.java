package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.business.PrivacyDataBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.basic.*;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.website.controllerpublic.CouponInfoPublic;
import com.jd.mallcoo.cardvoucher.mp.website.core.Pager;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.HashMap;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 集团券明细Controller
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/GroupCouponInfo/")
@Tag(name = "集团券明细")
@Deprecated
public class GroupCouponInfoController extends BaseController {

//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private PutInChannelService dcService;
//
//    @Autowired
//    private CardVoucherInfoService cviService;
//
//    @Autowired
//    private CMSService cmsService;
//
//    @Autowired
//    private PlatformService platformService;
//
//    @Autowired
//    private UseChannelService useChannelService;
//
//    @Autowired
//    private CouponInfoPublic couponInfoPublic;
//
//    /**
//     * 券明细列表页面
//     *
//     * @return 页面基础数据
//     */
//    @GetMapping("VoucherDetailsList")
//    @Operation(summary = "券明细列表页面")
//    @CheckPermission(PermissionList.CV_GROUP_VOUCHER_DETAILS_LIST)
//    public Result voucherDetailsList(long mGroupID) {
//        // 获取投放渠道列表
//        PutInChannel pic = new PutInChannel();
//        var data = dcService.getPageList(pic, 100, 1);
//
//        // 获取商场列表
//        var mallList = cmsService.getMallBaseInfoList(mGroupID, 0);
//
//        // 获取平台列表
//        var ptShowList = platformService.getPTObjShowByMall(0);
//
//        // 构建返回结果
//        java.util.Map<String, Object> result = new java.util.HashMap<>();
//        result.put("PICList", data.getData());
//        result.put("MallList", mallList);
//        result.put("PTShowList", ptShowList);
//
//        return ResultBuilder.success(result);
//    }
//
//    /**
//     * 券明细列表分页查询
//     *
//     * @param param 查询参数
//     * @return 分页结果
//     */
//    @Operation(summary = "券明细列表分页查询")
//    @CheckPermission(PermissionList.CV_GROUP_VOUCHER_DETAILS_LIST)
//    @RequestMapping(value = "VoucherDetailsListView", method = {RequestMethod.GET, RequestMethod.POST})
//    public Result voucherDetailsListView(@RequestBody VoucherDetailsListViewNoNumber param) throws Exception {
//        // 处理搜索条件
//        couponInfoPublic.handleSearchWhere(param);
//
//        var data = cviService.getPageWithOutPageNumber(param);
//
//        long prevPageID = 0;
//        long nextPageID = 0;
//        Map<String, Object> map = new HashMap<>();
//        if (data.getCode() == Code.Success.getCode() && data.getData() != null && !data.getData().isEmpty()) {
//            // 敏感数据处理
//            for (CardVoucherInfo coupon : data.getData()) {
//                if (coupon.getMobile() == null || coupon.getMobile().isEmpty()) {
//                    coupon.setMobile("---");
//                    continue;
//                }
//                coupon.setMobile(PrivacyDataBusiness.replaceMobile(AuthContextUtil.getCurrentUser(), coupon.getMobile(), DataPermissionType.QUERY));
//            }
//
//            prevPageID = data.getData().stream().mapToLong(CardVoucherInfo::getId).max().orElse(0);
//            nextPageID = data.getData().stream().mapToLong(CardVoucherInfo::getId).min().orElse(0);
//
//            List<Long> couponIDs = data.getData().stream()
//                    .map(CardVoucherInfo::getId)
//                    .collect(Collectors.toList());
//
//            // 获取关联数据
//            var cvRuleList = cvrService.getPageAffiliateList(couponIDs);
//            var putInChannelList = dcService.getAllPutInChannel();
//            var useChannelList = useChannelService.getAll();
//            var verifiRuleList = cvrService.getVerifiRuleListByVersionIDs(
//                    data.getData().stream()
//                            .map(CardVoucherInfo::getVerifiRuleVersionID)
//                            .distinct()
//                            .collect(Collectors.toList()));
//
//            map.put("CVRuleList", cvRuleList);
//            map.put("PutInChannelList", putInChannelList);
//            map.put("UseChannelList", useChannelList);
//            map.put("VerifiRuleList", verifiRuleList);
//
//            for (CardVoucherInfo coupon : data.getData()) {
//                CouponAffiliate affiliate = cvRuleList.stream().filter(x -> x.getCouponID() == coupon.getId()).findFirst().get();
//
//                //券说明信息拼接
//                coupon.setCouponDesc(CouponBusiness.generateCouponDesc(
//                        CommonEnum.getEnum(affiliate.getType(), CardVoucherType.class),
//                        affiliate.getDiscountAmount(),
//                        affiliate.getInsteadMoney(),
//                        affiliate.getInsteadTime(),
//                        affiliate.getDeductible(),
//                        affiliate.getReduceMoney(),
//                        affiliate.getExchangeInfo(),
//                        affiliate.getYouHuiInfo(),
//                        affiliate.getDesc()
//                ));
//            }
//        }
//        var vCodeShow = couponInfoPublic.getVCodeShow(param.getVCode());
//        //是否需要脱敏（不需要脱敏就要展示券码，否则还是以前的券码展示逻辑）
//        if (!PrivacyDataBusiness.checkCouponVCode(AuthContextUtil.getCurrentUser(), DataPermissionType.QUERY)) {
//            vCodeShow = false;
//        }
//        map.put("List", data.getData());
//        map.put("PrevPageID", prevPageID);
//        map.put("NextPageID", nextPageID);
//        map.put("VCodeShow", vCodeShow);
//        map.put("PageIndex", param.getPageIndex());
//        map.put("PageSize", param.getPageSize());
//        map.put("IsGroup", 1);
//        var pager = new Pager().getJumperForAjaxNoNumber(param.getPageIndex(), param.getPageSize(), data.getCount()
//                , String.valueOf(prevPageID), String.valueOf(nextPageID), "VDL.getList(%s,%s,%s)");
//        map.put("pager", pager);
//
//        return ResultBuilder.success(map);
//    }
//
//    /**
//     * 券明细列表导出Excel
//     *
//     * @param param 导出参数
//     * @return 导出结果
//     */
//    @PostMapping("VoucherDetailExport")
//    @Operation(summary = "券明细列表导出Excel")
//    @CheckPermission(PermissionList.CV_GROUP_VOUCHER_DETAILS_EXPORT)
//    public Result<Map<String, Object>> voucherDetailExport(@RequestBody VoucherDetailsListViewNoNumber param) throws Exception {
//        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
//        Long userId = currentUser != null ? currentUser.getId() : 0L;
//        Map<String, Object> map = couponInfoPublic.voucherDetailExport(param, userId);
//        return ResultBuilder.success(map);
//    }
}
