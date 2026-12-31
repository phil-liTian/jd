package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.lapp.CouponPreviewModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpverification.MallVerificationRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.AddCardVoucherRequest;
import com.jd.mallcoo.cardvoucher.entity.couponcenter.CouponAffiliate;
import com.jd.mallcoo.cardvoucher.enums.Basic.*;
import com.jd.mallcoo.cardvoucher.common.utils.ExcelHelper;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultT;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.model.CardVoucherPageModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.PutInCouponManageParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.RuleEditVerifyModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.sysfunction.SysfunctionResModel;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.FailVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.param.CheckVCodeParam;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
import com.jd.mallcoo.cardvoucher.entity.info.ThirdPartyVCode;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRule;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.business.DataPermissionType;
import com.jd.mallcoo.cardvoucher.mp.business.PrivacyDataBusiness;
import com.jd.mallcoo.cardvoucher.mp.service.basic.*;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.common.RuleHandle;
import com.jd.mallcoo.cardvoucher.mp.service.use.UseCouponService;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.website.controllerpublic.CouponInfoPublic;
import com.jd.mallcoo.cardvoucher.mp.website.core.Pager;
import com.jd.mallcoo.cardvoucher.mp.website.util.RequestParamBinder;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.Parameter;
import io.swagger.v3.oas.annotations.tags.Tag;
import jakarta.servlet.http.HttpServletResponse;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;

import org.springframework.web.bind.annotation.*;

import java.io.IOException;
import java.nio.file.Files;
import java.nio.file.Path;
import java.nio.file.Paths;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.*;
import java.util.stream.Collectors;

import com.alibaba.fastjson.JSONObject;

@RestController
@RequestMapping("CardVoucher")
@Tag(name = "券及券模板管理")
public class CardVoucherController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(CardVoucherController.class);

    @Autowired
    private CardVoucherRuleService cvrService;

    @Autowired
    private PutInChannelService dcService;

    // PutInCouponManage 表已废弃，投放券管理服务整体注释。
    /*
    @Autowired
    private PutInCouponManageService picmService;
    */

    @Autowired
    private ThirdPartyVCodeService tdvService;

    @Autowired
    private CardVoucherInfoService cviService;

    @Autowired
    private CMSService cmsService;

    @Autowired
    private UserExportTaskService uetService;

    @Autowired
    private CouponConfigService ccService;

    @Autowired
    private CouponInfoPublic couponInfoPublic;

    @Autowired
    private UseChannelService useChannelService;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private UseCouponService useCouponService;

    @Value("${search_minute}")
    private String search_minute;

    @Value("${site_domain}")
    private String site_domain;

    @Autowired
    private PlatformService platformService;


//    @GetMapping("PutInChannelList")
//    @Operation(summary = "券投放渠道列表页面")
//    @CheckPermission(PermissionList.CV_PUT_IN_CHANNEL_LIST)
//    public String putInChannelList() {
//        return "CardVoucher/PutInChannelList";
//    }

    @GetMapping("VoucherDetailsList")
    @Operation(summary = "券明细列表页面")
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_LIST)
    public Result<Map<String, Object>> voucherDetailsList(@RequestParam long mallID) {
        Map<String, Object> map = new HashMap<>();
        map.put("PICList", dcService.getListBySendBusiness(mallID));
        map.put("UICList", useChannelService.getListByUseBusiness(mallID));
        long mgroupId = cmsService.getGroupIDByMall(mallID);
        map.put("mgroupID", mgroupId);
        try {
            map.put("MallListJson", JsonUtils.obj2String(cmsService.getMallBaseInfoList(mgroupId, 0)));
        } catch (Exception e) {
            map.put("MallListJson", "[]");
        }

        map.put("ptShowList", platformService.getPTObjShowByMall(mallID));
        return ResultBuilder.success(map);
    }

    @PostMapping("voucherDetailsListView")
    @Operation(summary = "券明细列表页面")
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_LIST)
    public Result<Map<String, Object>> voucherDetailsListView(@RequestBody VoucherDetailsListViewNoNumber param) throws Exception {
        Map<String, Object> map = new HashMap<>();
        var currentUser = AuthContextUtil.getCurrentUser();
        couponInfoPublic.handleSearchWhere(param);
        ResultT<List<CardVoucherInfo>> data = cviService.getPageWithOutPageNumber(param);
        long prevPageID = 0;
        long nextPageID = 0;
        if (data.getCode() == Code.Success.getCode() && data.getData().size() > 0) {
            for (CardVoucherInfo coupon : data.getData()) {
                //手机号处理
                if (StringUtils.isBlank(coupon.getMobile())) {
                    coupon.setMobile("---");
                    continue;
                }

                coupon.setMobile(PrivacyDataBusiness.replaceMobile(currentUser, coupon.getMobile(), DataPermissionType.QUERY));
            }

            prevPageID = data.getData().stream().mapToLong(CardVoucherInfo::getId).max().orElse(0L);
            nextPageID = data.getData().stream().mapToLong(CardVoucherInfo::getId).min().orElse(0L);

            List<Long> couponIDs = data.getData().stream().map(x -> x.getId()).toList();
            List<CouponAffiliate> affiliateList = cvrService.getPageAffiliateList(couponIDs);
            map.put("CVRuleList", affiliateList);
            map.put("PutInChannelList", dcService.getAllPutInChannel());
            map.put("UseChannelList", useChannelService.getAll());
            map.put("VerifiRuleList", cvrService.getVerifiRuleListByVersionIDs(data.getData()
                    .stream().map(x -> x.getVerifiRuleVersionID()).distinct().toList()));

            for (CardVoucherInfo coupon : data.getData()) {
                CouponAffiliate affiliate = affiliateList.stream().filter(x -> x.getCouponID() == coupon.getId()).findFirst().get();

                //券说明信息拼接
                coupon.setCouponDesc(CouponBusiness.generateCouponDesc(
                        CommonEnum.getEnum(affiliate.getType(), CardVoucherType.class),
                        affiliate.getDiscountAmount(),
                        affiliate.getInsteadMoney(),
                        affiliate.getInsteadTime(),
                        affiliate.getDeductible(),
                        affiliate.getReduceMoney(),
                        affiliate.getExchangeInfo(),
                        affiliate.getYouHuiInfo(),
                        affiliate.getDesc()
                ));
            }
        }


        map.put("VCodeShow", couponInfoPublic.getVCodeShow(param.getVCode()));
        //是否需要脱敏（不需要脱敏就要展示券码，否则还是以前的券码展示逻辑）
        if (!PrivacyDataBusiness.checkCouponVCode(currentUser, DataPermissionType.QUERY)) {
            map.put("VCodeShow", false);
        }
        map.put("List", data.getData());
        map.put("PrevPageID", prevPageID);
        map.put("NextPageID", nextPageID);
        var pager = new Pager().getJumperForAjaxNoNumber(param.getPageIndex(), param.getPageSize(), data.getCount()
                , String.valueOf(prevPageID), String.valueOf(nextPageID), "VDL.getList(%s,%s,%s)");
        map.put("pager", pager);
        return ResultBuilder.success(map);
    }


    /**
     * 券明细列表导出Excel
     *
     * @param param 查询参数
     */
    @CheckPermission(PermissionList.CV_VOUCHER_DETAILS_EXPORT)
    @PostMapping("/voucherdetailexport")
    public Result voucherDetailExport(@RequestBody VoucherDetailsListViewNoNumber param) throws Exception {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return ResultBuilder.success(couponInfoPublic.voucherDetailExport(param, currentUser.getId()));
    }


    @GetMapping("ThirdPartyVCodeList")
    @Operation(summary = "第三方券列表页面")
    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_LIST)
    public Result<Map<String, Object>> thirdPartyVCodeList(
            @RequestParam(required = false) String state,
            @RequestParam(required = false) String ruleNo) {
        Map<String, Object> map = new HashMap<>();
        map.put("State", state);
        map.put("RuleNO", ruleNo);
        return ResultBuilder.success(map);
    }


    /**
     * 第三方券列表视图
     */
    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_LIST)
    @PostMapping("/thirdpartyvcodelistview")
    public Result thirdPartyVCodeListView(@ModelAttribute ThirdPartyVCode tpv,
                                          @RequestParam("pageIndex") int pageIndex,
                                          @RequestParam("pageSize") int pageSize,
                                          jakarta.servlet.http.HttpServletRequest request) {
        // 使用统一工具类绑定参数
        RequestParamBinder.bind(request, tpv, "tpv");

        long mallID = tpv.getMallID();
        tpv.setMallID(mallID);
        Map<String, Object> mav = new HashMap<>();
        tpv = tpvCodeSearch(tpv);
        var data = tdvService.getThirdpVCList(tpv, null, null, pageSize, pageIndex);
        var thirdVcodeList = data.getData();
        List<ThirdPartyVCode> list = new ArrayList<>();
        if (data.getCode() == Code.Success.getCode() && data.getData() != null && data.getData().size() > 0) {
            var cviIDList = data.getData().stream().map(ThirdPartyVCode::getCardVoucherInfoID).collect(Collectors.toList());
            if (cviIDList != null && cviIDList.size() > 0) {
                mav.put("CVIList", cviService.getCVInfoList(cviIDList));
            }
            var cvrIDList = data.getData().stream().map(ThirdPartyVCode::getCardVoucherRuleID).collect(Collectors.toList());
            if (cvrIDList != null && cvrIDList.size() > 0) {
                mav.put("CVRList", cvrService.getListByIDList(cvrIDList));
            }
            // 券码模糊
            for (var item : thirdVcodeList) {
                if (item.getUseState() != UseCouponState.Used.getCode()) {
                    if (item.getVCode().length() > 1) {
                        if (tpv.getVCode() == null || tpv.getVCode().trim().length() == 0) {
                            var str1 = item.getVCode().substring(0, 1);
                            var str2 = item.getVCode().substring(item.getVCode().length() - 1);
                            item.setVCode(str1 + "*******" + str2);
                        }
                    }
                }
                list.add(item);
            }
        }
//        String pager = new Pager().getJumperForAjax(pageIndex, pageSize, data.getCount(), "TPVCL.getList({0})");
        mav.put("list", list);
        mav.put("pageIndex", pageIndex);
        mav.put("pageSize", pageSize);
        return ResultBuilder.success(mav);
    }

    /**
     * 第三方券导出
     *
     * @param tpv 第三方券VCode
     */
    @CheckPermission(PermissionList.CV_THIRD_PARTY_VCODE_LIST)
    @PostMapping("/thirdpartyvcodeexport")
    public Map<String, Object> thirdPartyVCodeExport(@ModelAttribute ThirdPartyVCode tpv, jakarta.servlet.http.HttpServletRequest request) {
        // 使用统一工具类绑定参数
        RequestParamBinder.bind(request, tpv, "tpv");

        long mallID = tpv.getMallID();
        Map<String, Object> result = new HashMap<>();
        tpv.setMallID(mallID);
        tpv = tpvCodeSearch(tpv);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser != null && currentUser.getId() > 0 && mallID > 0) {

            String minute = search_minute;
            if (isInt(minute)) {
                int _minute = Integer.parseInt(minute);
                JSONObject conditions = new JSONObject();

                // 拼接条件
                conditions.put("MallID", mallID);
                if (tpv.getVCode() != null && !tpv.getVCode().isEmpty()) {
                    conditions.put("VCode", tpv.getVCode());
                }
                if (tpv.getType() > 0) {
                    conditions.put("Type", tpv.getType());
                }
                if (tpv.getUseState() > 0) {
                    conditions.put("UseState", tpv.getUseState());
                }
                if (tpv.getCardVoucherRuleID() > 0) {
                    conditions.put("CVRID", tpv.getCardVoucherRuleID());
                }
                if (tpv.getRuleNo() != null && !tpv.getRuleNo().isEmpty()) {
                    conditions.put("RuleNo", tpv.getRuleNo());
                }
                if (tpv.getState() > 0) {
                    conditions.put("State", tpv.getState());
                }

                // 查询条件是否在限定时间内再次查询
                boolean flag = uetService.getByTimeSlot(currentUser.getId(), conditions.toJSONString(), _minute, ExportTaskType.ThirdPartyVCode);
                if (flag) {
                    result.put("success", true);
                    result.put("mess", _minute + "分钟内已下载过");
                } else {
                    UserExportTask entity = new UserExportTask();
                    entity.setQueryString(conditions.toJSONString());
                    entity.setMallID(mallID);
                    entity.setUid(currentUser.getId());
                    entity.setExportTaskType(ExportTaskType.ThirdPartyVCode.getCode());
                    entity.setStatus(ExportTaskStatus.Queue.getCode());
                    // 插入数据
                    uetService.taskInsert(entity);
                    result.put("success", true);
                    result.put("mess", "请等待一段时间后去下载页面下载");
                }
            } else {
                result.put("success", false);
                result.put("mess", "配置文件分钟设置错误,请联系管理员");
            }
        } else {
            result.put("success", false);
            result.put("mess", "查询条件错误");
        }
        return result;
    }


    /**
     * 第三方券列表查询条件处理
     *
     * @param tpv 第三方券参数
     */
    private ThirdPartyVCode tpvCodeSearch(ThirdPartyVCode tpv) {
        if (tpv == null) {
            return tpv;
        }

        if (tpv.getRuleNo() != null && !tpv.getRuleNo().trim().isEmpty()) {
            tpv.setCardVoucherRuleID(cvrService.getIDByRuleNo(tpv.getMallID(), tpv.getRuleNo()));
        }

        return tpv;
    }


    @GetMapping("CardVoucherList")

    @Operation(summary = "券模板列表页面")
//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    public Result<Map<String, Object>> cardVoucherList(@RequestParam long mallID) {
        Map<String, Object> map = new HashMap<>();
        map.put("Title", "券模板管理");
        map.put("mgroupID", cmsService.getGroupIDByMall(mallID));
        map.put("IsDistrib", cvrService.isDistribByMallID(mallID));
        return ResultBuilder.success(map);
    }

    @GetMapping("CardVoucherEdit")
    @Operation(summary = "券模板编辑页面")
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    public Result<Map<String, Object>> cardVoucherEdit(
            @RequestParam Long cvrid,
            @RequestParam Long mallID,
            @RequestParam Integer cvTypeID) {
        Map<String, Object> map = new HashMap<>();

        map.put("title", "券管理");
        var mallConfig = ccService.getMallConfig(mallID);
        var couponConfig = ccService.getByMallID(mallID);
        map.put("KLHX", false);
        if (mallConfig != null && couponConfig != null && mallConfig.getIsHasPasswordForVerify() && couponConfig.getTypeList().contains(cvTypeID)) {
            map.put("KLHX", true);
        }
        map.put("Type", cvTypeID);

        map.put("BSList", null);
        var mallList = cmsService.getMallBaseInfoList(0, mallID);
        map.put("Mall", mallList.isEmpty() ? null : mallList.get(0));
        try {
            map.put("MallList", JsonUtils.obj2String(mallList));
        } catch (Exception e) {
            map.put("MallList", "[]");
        }
        var shopList = cmsService.getShopVerifyAndHasPwd(0, mallID);
        try {
            map.put("ShopList", JsonUtils.obj2String(shopList));
        } catch (Exception e) {
            map.put("ShopList", "[]");
        }
        map.put("Data", null);
        // 判断是新增还是修改
        if (cvrid > 0) {
            var rs = cvrService.getByCVRIDAndMallID(cvrid, mallID, 0L, 0L);
            map.put("isPutIn", RuleHandle.isPutIn(rs.getData())); // 此处判断是否进行投放过
            map.put("CVRModel", rs.getData());
            try {
                map.put("Data", JsonUtils.obj2String(rs));
            } catch (Exception e) {
                map.put("Data", "{}");
            }
        }

        return ResultBuilder.success(map);
    }

//    /**
//     * 卡券预览
//     *
//     * @param model 预览模型
//     */
////    @CheckPermission(PermissionList.CV_COUPON_EDIT)
//    @PostMapping("/couponpreview")
//
//    public String couponPreview(@RequestBody CouponPreviewModel model, @RequestParam long mallId) {
//        // 实体特殊字段处理
//        CardVoucherType voucherType = CommonEnum.getEnum(model.getTypeID(), CardVoucherType.class);
//        model.setTypeName(CouponBusiness.getTypeDesc(voucherType));
//        model.setDesc(CouponBusiness.generateCouponDesc(voucherType,
//                model.getDiscountAmount(), model.getInsteadMoney(), model.getInsteadTime(),
//                model.getDeductible(), model.getReduceMoney(), model.getExchangeInfo(),
//                model.getYouHuiInfo(), model.getDesc()));
//        model.setIndateType(model.getTypeID() == CardVoucherType.EntranceVoucher.getCode() ? IndateType.Empty.getCode() : model.getIndateType());
//        model.setExpDate(CouponBusiness.getUseSpanDsc(model.getIndateType(), model.getFixedDateBegin(),
//                model.getFixedDateEnd(), model.getDelayEffectiveDays(), model.getDelayEffectiveTime(),
//                model.getEffectiveDays(), model.getEffectiveTime(), model.getDateCycleType()));
//        if (model.getOverdueTime() == null || model.getOverdueTime().trim().isEmpty()) {
//            model.setOverdueTime(LocalDateTime.MIN.format(DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss")));
//        }
//        couponClient.getRuleTemplate()
//        // 调用远程服务获取预览结果
//        // 这里需要根据实际RPC调用方式实现
//        return cvrService.couponPreview(mallId, model);
//    }


    /**
     * 操作券模板库存
     *
     * @param id         券模板ID
     * @param mallID     商场ID
     * @param storeCount 库存
     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    @PostMapping("/operatingcouponrulestorecount")

    public Result operatingCouponRuleStoreCount(@RequestParam("id") long id,
                                                @RequestParam("mallID") long mallID,
                                                @RequestParam("storeCount") int storeCount) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var cvr = cvrService.operatingStoreCount(id, storeCount, mallID, 0, currentUser.getId(), currentUser.getName());
        Result result = new Result();
        result.setCode(cvr == null ? Code.Failure.getCode() : Code.Success.getCode());
        result.setMessage(cvr == null ? Code.Failure.getDesc() : Code.Success.getDesc());
        return result;
    }

    /**
     * 减少库存[减少第三方VCode的库存专用方法]
     *
     * @param id     券模板ID
     * @param mallID 商场ID
     * @param count  减少的数量
     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    @PostMapping("/lessenstorecount")
    public Result lessenStoreCount(@RequestParam("id") long id,
                                   @RequestParam("mallID") long mallID,
                                   @RequestParam("count") int count) {
        count = Math.abs(count);
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return cvrService.lessenStoreCount(id, count, mallID, currentUser.getId(), currentUser.getName());
    }

    /**
     * 券模板新增
     *
     * @param request 卡券模板信息实体
     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    @PostMapping("/cardvoucheradd")
    public Result cardVoucherAdd(@RequestBody AddCardVoucherRequest request,
                                 @RequestParam("mallID") long mallID) {
        CardVoucherRule cvr = request.getCvr();
        SysfunctionResModel sysResInfo = request.getSysResInfo();
        // 越权
        if (mallID != cvr.getMallID()) {
            return new Result(Code.Failure, "商场ID异常，无法新增");
        }
        // XSS验证
        if (!RuleHandle.xssValidate(cvr)) {
            return new Result(Code.Failure, "提交失败，请勿输入html标签或JS脚本！");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        cvr.setLevelType(LevelType.Mall.getCode());
        cvr.setCreateLevelType(CreateLevelType.OneSelf.getCode());
        return cvrService.add(cvr, 1, currentUser.getId(), currentUser.getName(), sysResInfo);
    }

    /**
     * 券模板复制
     *
     * @param id 卡券模板ID
     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    @PostMapping(value = "cardvouchercopy")
    public Result cardVoucherCopy(@RequestParam("id") long id, @RequestParam("mallId") long mallId) {

        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        // 获取选择的券模板数据
        Result<CardVoucherRule> cvrResult = cvrService.getByCVRIDAndMallID(id, mallId, 0L, 0L);
        if (cvrResult.getCode() != Code.Success.getCode()) {
            return cvrResult;
        }

        CardVoucherRule cvr = cvrResult.getData();

        cvr.setLevelType(LevelType.Mall.getCode());
        cvr.setCreateLevelType(CreateLevelType.OneSelf.getCode());
        return cvrService.add(cvr, 1, currentUser.getId(), currentUser.getName(), null);
    }

    /**
     * 券模板确认时的数据转换
     *
     * @param cvr 新增/编辑 的券模板信息
     */
    @PostMapping("/ruleeditverifymapper")
    public RuleEditVerifyModel ruleEditVerifyMapper(@RequestBody CardVoucherRule cvr) {
        return RuleHandle.ruleInfoToShow(cvr);
    }

    @PostMapping("CardVoucherModify")

    @Operation(summary = "券模板修改")
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    public Result cardVoucherModify(
            @RequestBody AddCardVoucherRequest request,
            @RequestParam("mallID") long mallID) {
        CardVoucherRule cvr = request.getCvr();
        SysfunctionResModel sysResInfo = request.getSysResInfo();
        if (mallID != (cvr.getMallID())) {
            return ResultBuilder.fail(Code.Failure.getCode(), "商场ID异常，无法修改");
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return cvrService.modify(cvr, request.isJoinShopApply(), currentUser.getId(), currentUser.getName(), request.getSysResInfo());
    }

    @PostMapping("CardVoucherDelete")

    @Operation(summary = "券模板删除")
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    public Result cardVoucherDelete(@RequestParam Long id, @RequestParam Long mallID) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return cvrService.deleteCouponRule(id, currentUser.getId(), currentUser.getName(), mallID);
    }

    @PostMapping("CardVoucherPage")
    @Operation(summary = "模板分页查询")
//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    public MPResponse cardVoucherPage(
            @ModelAttribute CardVoucherRule cvr,
            @RequestParam(name = "pageIndex") Integer pageIndex,
            @RequestParam(name = "pageSize") Integer pageSize,
            @RequestParam(name = "isPWDVer", defaultValue = "false") Boolean isPWDVer,
            @RequestParam(name = "isThirdVCode", defaultValue = "false") Boolean isThirdVCode,
            @RequestParam(name = "blevelType", defaultValue = "2") int blevelType,
            @RequestParam(name = "isStock", defaultValue = "false") Boolean isStock,
            @RequestParam(name = "mallId") long mallId,
            @RequestParam(name = "createTimeBegin", required = false) LocalDateTime createTimeBegin,
            @RequestParam(name = "createTimeEnd", required = false) LocalDateTime createTimeEnd,
            @RequestParam(name = "updateTimeBegin", required = false) LocalDateTime updateTimeBegin,
            @RequestParam(name = "updateTimeEnd", required = false) LocalDateTime updateTimeEnd,
            jakarta.servlet.http.HttpServletRequest request) {

        // 使用统一工具类绑定参数
        RequestParamBinder.bind(request, cvr, "cvr");
        cvr.setMallID(mallId);
        cvr.setState(State.Normal.getCode());

        LocalDateTime endTime = createTimeEnd;
        if (endTime != null) {
            endTime = endTime.toLocalDate().atTime(23, 59, 59);
        }

        LocalDateTime updateEnd = updateTimeEnd;
        if (updateEnd != null) {
            updateEnd = updateEnd.toLocalDate().atTime(23, 59, 59);
        }

        MPResponse<List<CardVoucherPageModel>> data = cvrService.getPageList3(cvr,
                createTimeBegin,
                endTime,
                null,
                pageSize, pageIndex, 0L, isStock, isPWDVer, isThirdVCode, blevelType,
                updateTimeBegin,
                updateEnd);

        return data;
    }

    @GetMapping("CardVoucherVerification")

    @Operation(summary = "券核销页面")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
    public Result<Map<String, Object>> cardVoucherVerification(@RequestParam long mallId, @RequestParam(defaultValue = "0") long shopId) {
        Map<String, Object> map = new HashMap<>();
        map.put("ShopID", shopId);
        map.put("mgroupID", cmsService.getGroupIDByMall(mallId));
        return ResultBuilder.success(map);
    }

    /**
     * 校验VCode
     *
     * @param vcode 券码
     */
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
    @PostMapping("/checkvcode")

    public Map<String, Object> checkVCode(@RequestParam("vcode") String vcode, @RequestParam long mallId, @RequestParam(defaultValue = "0") long shopId) {
        Map<String, Object> result = new HashMap<>();
        var param = new CheckVCodeParam();
        param.setMallID(mallId);
        param.setVCode(vcode);
        var responseM = couponClient.checkVCode(param);

        if (responseM.getCode() == Code.Success.getCode()) {
            if (shopId > 0 && responseM.getData().getVerification() == VerificationType.MallVerification.getCode()) {
                result.put("code", false);
                result.put("mess", "此券只能在商场核销");
                return result;
            }

            if (shopId > 0 && responseM.getData().getVerification() == VerificationType.ShopVerification.getCode()
                    && !responseM.getData().getShopInfo().stream().anyMatch(o -> o.getShopID() == shopId)) {
                result.put("code", false);
                result.put("mess", "此券不能在本商户核销");
                return result;
            }

            result.put("code", true);
            result.put("data", responseM.getData());
        } else {
            result.put("code", false);
            result.put("mess", responseM.getMessage());
        }
        return result;
    }

    @PostMapping("ShopVerification")

    @Operation(summary = "商户核销")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
    public Map<String, Object> shopVerification(
            @RequestParam Long operatorShopID,
            @RequestParam(defaultValue = "0") long shopID,
            @RequestParam(defaultValue = "0") long mallID,
            @RequestBody List<String> vcodeList) {
        Map<String, Object> result = new HashMap<>();
        if (shopID > 0 && !operatorShopID.equals(shopID)) {
            result.put("code", false);
            result.put("mess", "此券不能在本商户核销");
            return result;
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var response = useCouponService.shopVerification(mallID, operatorShopID, vcodeList,
                currentUser.getId(), currentUser.getName());
        result.put("code", response.getCode() == Code.Success.getCode());
        result.put("data", response.getData());
        result.put("mess", response.getMessage());
        return result;
    }

    @PostMapping("MallVerification")
    @Operation(summary = "商场核销")
    @CheckPermission(PermissionList.CV_CARD_VOUCHER_VERIFICATION)
    public Map<String, Object> mallVerification(@RequestBody MallVerificationRequest request) {
        Map<String, Object> result = new HashMap<>();
        long operatorMallID = request.getOperatorMallID();
        long shopID = request.getShopID();
        long mallID = request.getMallID();
        List<String> vcodeList = request.getVcodeList();
        if (shopID > 0) {
            result.put("code", false);
            result.put("mess", "此券只能在商场核销");
            return result;
        }
        if (operatorMallID != mallID) {
            result.put("code", false);
            result.put("mess", "传入商场异常");
            return result;
        }
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        var response = useCouponService.shopVerification(mallID, 0L, vcodeList,
                currentUser.getId(), currentUser.getName());
        result.put("code", response.getCode() == Code.Success.getCode());
        result.put("data", response.getData());
        result.put("mess", response.getMessage());
        return result;
    }

    /**
     * 下载导入错误数据
     *
     * @param vclist 错误数据JSON
     */
//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    @PostMapping("/errlistexport")
    public void errListExport(@RequestParam("vclist") String vclist, HttpServletResponse response) throws IOException {
        if (vclist != null && !vclist.isEmpty()) {
            List<FailVCode> list = JsonUtil.parseObject(vclist, new TypeReference<List<FailVCode>>() {
            });
            var title = "导入错误列表";
            // 导出Excel文件
            String fileName = String.format("%s(%s)", title, LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMddHHmmss"))) + ".xls";

            String folder = LocalDateTime.now().format(DateTimeFormatter.ofPattern("yyyyMMdd"));
            String fileAddress = "/ExportErrorList/" + folder + "/";

            // 创建目录
            Path dirPath = Paths.get(fileAddress);
            if (!Files.exists(dirPath)) {
                Files.createDirectories(dirPath);
            }

            // 导出Excel
            Path filePath = Paths.get(fileAddress, fileName);
            ExcelHelper.exportExcel(errListExportDataTable(list), filePath.toString());

            // 返回下载地址
            response.getWriter().write(site_domain + "/ExportErrorList/" + folder + "/" + fileName);
        } else {
            response.getWriter().write("<script>alert('没有可以导出的数据')</script>");
        }
    }

    /**
     * 返回DataTable数据
     *
     * @param list 错误数据列表
     * @return 数据表
     */
    private List<Map<String, Object>> errListExportDataTable(List<FailVCode> list) {
        List<Map<String, Object>> table = new ArrayList<>();
        for (var item : list) {
            Map<String, Object> row = new LinkedHashMap<>();
            row.put("导入券码", item.getVCode().getCode());
            row.put("错误原因", item.getMessage());
            table.add(row);
        }
        return table;
    }

    /**
     * 卡券投放情况展示页面
     */
//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    @GetMapping("/cardvoucherputinchannel")

    public Result cardVoucherPutInChannel(@RequestParam long mallId) {
        Map<String, Object> mav = new HashMap<>();
        var putinChannel = dcService.getListBySendBusiness(mallId);
        putinChannel.add(0, new PutInChannel(0L, "全部"));
        mav.put("slPutInChannel", putinChannel);

        mav.put("ptShowList", platformService.getPTObjShowByMall(mallId));

        mav.put("mgroupID", cmsService.getGroupIDByMall(mallId));

        mav.put("title", "券库存投放渠道");
        return ResultBuilder.success(mav);
    }

    private boolean isInt(String value) {
        return value != null && value.matches("^[+-]?\\d*$");
    }


    // PutInCouponManage 表已废弃，卡券投放分页/导出接口整体注释。
    /*
//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    @PostMapping("/cardvoucherputinpage")
    public MPResponse cardVoucherPutInPage(@RequestBody PutInCouponManageParam putinCM) {
        var data = picmService.getPageList(putinCM);
        return data;
    }

//    @CheckPermission(PermissionList.CV_COUPON_LIST)
    @PostMapping("/cardvoucherputinchannelexport")
    public Map<String, Object> cardVoucherPutInChannelExport(@RequestBody PutInCouponManageParam putinCM) {
        Map<String, Object> result = new HashMap<>();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        Result exportResult = picmService.cardVoucherPutInChannelExport(putinCM, Integer.parseInt(search_minute), currentUser.getId());
        result.put("success", exportResult.getCode() == Code.Success.getCode());
        result.put("mess", exportResult.getMessage());
        return result;
    }
    */
}