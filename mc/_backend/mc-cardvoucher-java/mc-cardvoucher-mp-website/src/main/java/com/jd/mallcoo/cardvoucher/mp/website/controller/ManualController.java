package com.jd.mallcoo.cardvoucher.mp.website.controller;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.cardvoucher.common.utils.JsonUtils;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.manual.CouponInvalidIn;
import com.jd.mallcoo.cardvoucher.entity.tools.ModelConvertHelper;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.website.PermissionList;
import com.jd.mallcoo.cardvoucher.mp.service.util.ExcelUtil;
import com.jd.mallcoo.cardvoucher.mp.service.manual.CouponService;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;
import org.springframework.web.multipart.MultipartFile;

import java.util.List;

/**
 * 手动处理数据控制器
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("/Manual/")
@Tag(name = "手动处理管理")
@Deprecated
public class ManualController extends BaseController {

//    @Autowired
//    private CouponService couponService;

//    /**
//     * 券批量作废
//     *
//     * @return 页面视图
//     */
//    @GetMapping("CouponInvalid")
//    @Operation(summary = "券批量作废页面")
//    @CheckPermission(PermissionList.CV_MANUAL_COUPON_INVALID)
//    public Object couponInvalid() {
//        return null;
//    }
//
//    /**
//     * 券批量作废操作
//     *
//     * @param fileData 文件数据
//     * @return 操作结果
//     */
//    @PostMapping("CouponInvalidUpload")
//    @Operation(summary = "券批量作废操作")
//    @CheckPermission(PermissionList.CV_MANUAL_COUPON_INVALID)
//    public Result couponInvalidUpload(@RequestParam("FileData") MultipartFile fileData, long mallId) throws Exception {
//        // 上传Excel文件类型校验
//        Result excelTypeCheckResult = ExcelUtil.excelTypeCheck(fileData);
//        if (excelTypeCheckResult.getCode() != Code.Success.getCode()) {
//            if (excelTypeCheckResult.getCode() == Code.FileNotSpecifiedFormat.getCode()) {
//                excelTypeCheckResult.setMessage("上传的文件格式有误，需第一列为‘VCode’的excel文件");
//            }
//            return excelTypeCheckResult;
//        }
//
//        // 保存文件并读取Excel
//        var mapList = ExcelUtil.convertDataTable(fileData, "upload/CouponInvalid");
//        List<CouponInvalidIn> list = JsonUtils.string2Obj(JsonUtils.obj2String(mapList), new TypeReference<List<CouponInvalidIn>>() {
//        });// 读取Excel中的VCode列表
//
//        List<String> vcodeList = list.stream().map(t -> t.getVCode()).toList();
//        var currentUser = AuthContextUtil.getCurrentUser();
//        // 作废券
//        Result response = couponService.couponInvalid(mallId, vcodeList, currentUser.getId(), currentUser.getName());
//
//        Result result = new Result();
//        result.setCode(response.getCode() == Code.Success.getCode() ? Code.Success.getCode() : Code.ParameterError.getCode());
//        result.setMessage(response.getMessage());
//        return result;
//    }


}
