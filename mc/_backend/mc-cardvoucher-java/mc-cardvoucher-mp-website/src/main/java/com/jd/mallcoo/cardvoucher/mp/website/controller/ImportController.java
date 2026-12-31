package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.common.utils.Sanitizer;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultBuilder;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ImportThirdVCodeFailItem;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ImportThirdVCodeModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ImportVerifyShopIn;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ImportVerifyShopModel;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.ImportVerifyShopOut;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.MPPutInCouponInfoPageListItemDTO;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.FailVCode;
import com.jd.mallcoo.cardvoucher.dto.v1.openapi.entity.VCode;
import com.jd.mallcoo.cardvoucher.dto.v1.rule.param.ThirdVCodeBatchAddParam;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleV2Service;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CouponConfigService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.ThirdPartyVCodeService;
import com.jd.mallcoo.cardvoucher.mp.service.cms.CMSService;
import com.jd.mallcoo.cardvoucher.mp.service.sendcoupon.MPPutInCouponService;
import com.jd.mallcoo.cardvoucher.mp.service.util.ExcelUtil;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.mall.entity.Shop;
import com.jd.mallcoo.mall.enums.Status;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;
import org.springframework.web.multipart.MultipartFile;

import java.util.*;
import java.util.stream.Collectors;

import static com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil.getCurrentUser;

@RestController
@RequestMapping("/Import/")
@Tag(name = "数据导入")
public class ImportController extends BaseController {

    private static final Logger logger = LoggerFactory.getLogger(ImportController.class);

//    @Autowired
//    private ThirdPartyVCodeService tpvcService;
//
//    @Autowired
//    private CardVoucherRuleService cvrService;
//
//    @Autowired
//    private CouponConfigService ccService;

    @Autowired
    private MPPutInCouponService mppicService;

//    @Autowired
//    private CMSService cmsService;

    private String path = "upload";

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private CardVoucherRuleV2Service cvrV2Service;


    /**
     * 导入第三方VCode
     *
     * @param cvrid 券模板ID
     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
    @PostMapping("/importthirdvcode")
    @Operation(summary = "导入第三方券码")
    public BizResult<ImportThirdVCodeModel> importThirdVCode(@RequestParam("cvrid") long cvrid,
                                                             @RequestParam("ruleno") String ruleNo,
                                                             @RequestParam("Filedata") MultipartFile file) {
        CMSUserDTO currentUser = getCurrentUser();
        if (currentUser == null) {
            return BizResultUtil.fail(Code.NotLogin.getCode(), Code.NotLogin.getDesc());
        }

        var excelTypeCheckResult = ExcelUtil.excelTypeCheck(file);
        if (excelTypeCheckResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(excelTypeCheckResult.getCode(), excelTypeCheckResult.getMessage());
        }

        path += "/ThirdVCode";
        var dt = ExcelUtil.convertDataTable(file, path);

        if (dt == null || dt.isEmpty()) {
            return BizResultUtil.fail(Code.FileNotEmpty.getCode(), Code.FileNotEmpty.getDesc());
        }
        List<VCode> vCodeList = JsonUtils.string2Obj(JsonUtils.obj2String(dt), new TypeReference<List<VCode>>() {
        });

        int sumCount = 0;
        int failCount = 0;
        List<FailVCode> failList = new ArrayList<>();
        int successCount = 0;

        int maxCount = 200;
        var thirdVCodeAddRequest = new ThirdVCodeBatchAddParam();
        thirdVCodeAddRequest.setCardVoucherRuleID(cvrid);
        thirdVCodeAddRequest.setNodeIDList(currentUser.getOrgIdList());
        thirdVCodeAddRequest.setOperateID(currentUser.getId());
        thirdVCodeAddRequest.setOperateName(currentUser.getName());
        thirdVCodeAddRequest.setVCodeList(new ArrayList<>());

        int index = 0;
        try {
            for (var vCodeItem : vCodeList) {
                com.jd.mallcoo.cardvoucher.dto.v1.rule.entity.VCode vCodeDTO = new com.jd.mallcoo.cardvoucher.dto.v1.rule.entity.VCode();
                vCodeDTO.setCode(vCodeItem.getCode());
                thirdVCodeAddRequest.getVCodeList().add(vCodeDTO);
                index++;

                if ((index > 0 && index % maxCount == 0) || index == vCodeList.size()) {
                    var thirdVCodeAddResponse = couponClient.thirdVCodeBatchAdd(thirdVCodeAddRequest);
                    thirdVCodeAddRequest.setVCodeList(new ArrayList<>());

                    if (thirdVCodeAddResponse.getCode() == Code.Success.getCode()) {
                        sumCount += thirdVCodeAddResponse.getData().getSumCount();
                        failCount += thirdVCodeAddResponse.getData().getFailureCount();
                        if (thirdVCodeAddResponse.getData().getFailureList() != null) {
                            failList.addAll(thirdVCodeAddResponse.getData().getFailureList());
                        }
                        successCount += thirdVCodeAddResponse.getData().getSuccessCount();
                    } else {
                        if (sumCount == 0) {
                            return BizResultUtil.fail(thirdVCodeAddResponse.getCode(), thirdVCodeAddResponse.getMessage());
                        }
                    }
                }
            }
        } catch (Exception ex) {
            logger.error("导入第三方券码异常", ex);
            return BizResultUtil.fail(Code.Unknown.getCode(), "导入数据异常，请确认Excel内容符合规范后重新导入");
        }

        for (var fail : failList) {
            if (fail.getVCode() == null || CouponBusiness.vCodeFormatCheck(fail.getVCode().getCode())) {
                continue;
            }
            fail.getVCode().setCode(Sanitizer.getSafeHtml(fail.getVCode().getCode()));
        }

        ImportThirdVCodeModel model = new ImportThirdVCodeModel();
        model.setFailList(toImportFailItems(failList));
        model.setSumCount(sumCount);
        model.setRepeatCount(0);
        model.setFailCount(failCount);
        model.setSuccessCount(successCount);

        // 有导入成功的券码即视为券模板库存变更，写入变更通知任务
        if (successCount > 0) {
            cvrV2Service.notifyThirdVCodeImported(cvrid);
        }
        return BizResultUtil.success(model);
    }

    private static List<ImportThirdVCodeFailItem> toImportFailItems(List<FailVCode> failList) {
        List<ImportThirdVCodeFailItem> items = new ArrayList<>(failList.size());
        for (FailVCode fail : failList) {
            ImportThirdVCodeFailItem item = new ImportThirdVCodeFailItem();
            if (fail.getVCode() != null) {
                ImportThirdVCodeFailItem.VCodeItem vCodeItem = new ImportThirdVCodeFailItem.VCodeItem();
                vCodeItem.setCode(fail.getVCode().getCode());
                item.setVCode(vCodeItem);
            }
            item.setMessage(fail.getMessage());
            items.add(item);
        }
        return items;
    }


    /**
     * 导入后台发券用户信息
     *
     * @param title    后台发券标题
     * @param nodeID   组织架构节点ID
     * @param desc     备注
     * @param mppicrID 后台发券模板ID
     */
    @CheckPermission(PermissionList.CV_MP_PUT_IN_COUPON_EDIT)
    @PostMapping("/importmpputincouponuserinfo")
    public MPResponse<List<MPPutInCouponInfoPageListItemDTO>> importMPPutInCouponUserInfo(
            @RequestParam("title") String title,
            @RequestParam long nodeID,
            @RequestParam(value = "desc", required = false) String desc,
            @RequestParam(value = "mppicrID", defaultValue = "0") long mppicrID,
            @RequestParam("Filedata") MultipartFile file) {
        return mppicService.importMPPutInCouponUserInfo(title, nodeID, desc, mppicrID, file);
    }

//    /**
//     * 导入核销商户
//     *
//     * @param mallID 商场ID
//     */
//    @CheckPermission(PermissionList.CV_COUPON_EDIT)
//    @PostMapping("/importverifyshop")
//    @Operation(summary = "导入核销商户")
//    public Result<ImportVerifyShopModel> importVerifyShop(@RequestParam("mallID") long mallID,
//                                                          @RequestParam("Filedata") MultipartFile file) {
//        // 上传Excel文件类型校验
//        var excelTypeCheckResult = ExcelUtil.excelTypeCheck(file);
//        if (excelTypeCheckResult.getCode() != Code.Success.getCode()) {
//            if (excelTypeCheckResult.getCode() == Code.FileNotSpecifiedFormat.getCode()) {
//                excelTypeCheckResult.setMessage("上传的文件格式有误，需第一列为\"ID\"的excel文件");
//            }
//            return new Result<>(excelTypeCheckResult.getCode(), excelTypeCheckResult.getMessage());
//        }
//
//        path += "/VerifyShop";
//
//        List<Map<String, Object>> dt = ExcelUtil.convertDataTable(file, path);
//        // 在excel中的当前行数
//        int index = 2;
//        // 注：商户列表中导出有双头（故意做的），此处兼容掉
//        if (dt != null && !dt.isEmpty() && dt.get(0).containsKey("ID") &&
//                dt.get(0).get("ID").toString().toUpperCase().equals("ID")) {
//            dt.remove(0);
//            index += 1;
//        }
//
//        if (dt == null || dt.isEmpty()) {
//            return ResultBuilder.success(Code.Success.getDesc(), new ImportVerifyShopModel());
//        }
//
//        // 将DataTable转换成指定的集合对象
//        List<ImportVerifyShopIn> verifyShopIDList = new ArrayList<>();
//        try {
//            for (var row : dt) {
//                String columnName = "ID";
//                Object value = row.get("ID");
//                // 不能为空（-1 表示 空值）
//                if (value == null || value.toString().trim().isEmpty()) {
//                    verifyShopIDList.add(new ImportVerifyShopIn(-1L));
//                    continue;
//                }
//                long id = 0;
//                try {
//                    id = Long.parseLong(value.toString());
//                } catch (NumberFormatException e) {
//                    return new Result<>(Code.ParameterError.getCode(),
//                            String.format("第 %d 行的\"%s\"：%s 格式错误", index, columnName, value));
//                }
//
//                verifyShopIDList.add(new ImportVerifyShopIn(id));
//                index++;
//            }
//        } catch (Exception e) {
//            return new Result<>(Code.ParameterError.getCode(), "上传的文件格式有误，需第一列为\"ID\"的excel文件");
//        }
//
//        // 导入结果集合
//        ImportVerifyShopModel verifyShopModel = new ImportVerifyShopModel();
//        verifyShopModel.setSuccVerifyShopList(new ArrayList<>(verifyShopIDList.size()));
//        verifyShopModel.setFailVerifyShopList(new ArrayList<>(verifyShopIDList.size()));
//
//        // 获取上传商户ID集合对应的商户信息
//        var shopList = cmsService.getShopListByIDs(verifyShopIDList.stream()
//                .map(ImportVerifyShopIn::getId)
//                .collect(Collectors.toList()));
//        Map<Long, Shop> shopDic = shopList.stream()
//                .collect(Collectors.toMap(Shop::getId, x -> x, (a, b) -> a));
//
//        for (var verifyShopID : verifyShopIDList) {
//            Shop shop = shopDic.get(verifyShopID.getId());
//
//            // 商户状态判断
//            if (shop == null || shop.getStatus() == Status.Deleted.getCode()) {
//                verifyShopModel.getFailVerifyShopList().add(
//                        new ImportVerifyShopOut(verifyShopID.getId(), "商户不存在或已删除"));
//                continue;
//            }
//            if (shop.getStatus() == Status.Freezed.getCode()) {
//                verifyShopModel.getFailVerifyShopList().add(
//                        new ImportVerifyShopOut(verifyShopID.getId(), "商户已冻结"));
//                continue;
//            }
//
//            // 商户所属方判断
//            if (shop.getMallID() != mallID) {
//                verifyShopModel.getFailVerifyShopList().add(
//                        new ImportVerifyShopOut(verifyShopID.getId(), "商场中未找到此商户"));
//                continue;
//            }
//
//            // 重复判断
//            var verifyShop = verifyShopModel.getSuccVerifyShopList().stream()
//                    .filter(x -> x.getShopID() == verifyShopID.getId())
//                    .findFirst()
//                    .orElse(null);
//            if (verifyShop != null) {
//                verifyShopModel.getFailVerifyShopList().add(
//                        new ImportVerifyShopOut(verifyShopID.getId(), "商户重复，已合并"));
//                continue;
//            }
//
//            verifyShopModel.getSuccVerifyShopList().add(
//                    new ImportVerifyShopOut(shop.getMallID(), verifyShopID.getId(), shop.getName(), "成功"));
//        }
//
//        // 总数量
//        verifyShopModel.setSumCount(verifyShopIDList.size());
//        // 失败的数量
//        verifyShopModel.setFailCount(verifyShopModel.getFailVerifyShopList().size());
//        // 导入成功的数量
//        verifyShopModel.setSuccessCount(verifyShopModel.getSuccVerifyShopList().size());
//
//        return ResultBuilder.success(Code.Success.getDesc(), verifyShopModel);
//    }

//    public static class ImportVerifyShopModel {
//        private List<ImportVerifyShopOut> Succ_VerifyShopList;
//        private List<ImportVerifyShopOut> Fail_VerifyShopList;
//        private Integer SumCount;
//        private Integer FailCount;
//        private Integer SuccessCount;
//
//        public List<ImportVerifyShopOut> getSucc_VerifyShopList() { return Succ_VerifyShopList; }
//        public void setSucc_VerifyShopList(List<ImportVerifyShopOut> succ_VerifyShopList) { Succ_VerifyShopList = succ_VerifyShopList; }
//        public List<ImportVerifyShopOut> getFail_VerifyShopList() { return Fail_VerifyShopList; }
//        public void setFail_VerifyShopList(List<ImportVerifyShopOut> fail_VerifyShopList) { Fail_VerifyShopList = fail_VerifyShopList; }
//        public Integer getSumCount() { return SumCount; }
//        public void setSumCount(Integer sumCount) { SumCount = sumCount; }
//        public Integer getFailCount() { return FailCount; }
//        public void setFailCount(Integer failCount) { FailCount = failCount; }
//        public Integer getSuccessCount() { return SuccessCount; }
//        public void setSuccessCount(Integer successCount) { SuccessCount = successCount; }
//    }

//    public static class ImportVerifyShopOut {
//        private Long MallID;
//        private Long ShopID;
//        private String ShopName;
//        private String Message;
//
//        public Long getMallID() { return MallID; }
//        public void setMallID(Long mallID) { MallID = mallID; }
//        public Long getShopID() { return ShopID; }
//        public void setShopID(Long shopID) { ShopID = shopID; }
//        public String getShopName() { return ShopName; }
//        public void setShopName(String shopName) { ShopName = shopName; }
//        public String getMessage() { return Message; }
//        public void setMessage(String message) { Message = message; }
//    }
}
