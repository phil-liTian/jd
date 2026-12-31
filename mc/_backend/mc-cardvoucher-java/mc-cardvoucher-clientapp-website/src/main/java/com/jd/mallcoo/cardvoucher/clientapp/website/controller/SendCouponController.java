//package com.jd.mallcoo.cardvoucher.clientapp.website.controller;
//
//import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
//import com.jd.mallcoo.cardvoucher.clientcode.enums.APIClientCode;
//import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
//import com.jd.mallcoo.cardvoucher.dto.v1.operatingcoupon.model.GetCardVoucherRuleBySCIIDModel;
//import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetCardVoucherRuleBySCIIDParam;
//import com.jd.mallcoo.cardvoucher.enums.Client.Code;
//import com.jd.mallcoo.rpc.rest.entity.ResultVO;
//import com.jd.mallcoo.user.login.AuthenticationModeEnum;
//import com.jd.mallcoo.user.login.UserLoginValidate;
//import io.swagger.v3.oas.annotations.Operation;
//import io.swagger.v3.oas.annotations.Parameter;
//import io.swagger.v3.oas.annotations.tags.Tag;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Controller;
//import org.springframework.web.bind.annotation.GetMapping;
//import org.springframework.web.bind.annotation.RequestMapping;
//import org.springframework.web.bind.annotation.RequestParam;
//import org.springframework.web.bind.annotation.RestController;
//
///**
// * 发券页面控制器
// * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Controllers.SendCouponController
// *
// * @author mallcoo
// */
//@RestController
//@RequestMapping("sendcoupon/")
//@Tag(name = "发券页面", description = "发券页面")
//public class SendCouponController extends BaseController {
//
//
//    @Autowired
//    private CouponClient couponClient;
//
//    /**
//     * 发券页面
//     * 对应C#: SendCouponController.Send()
//     *
//     * @param id   券规则ID
//     * @param type 类型
//     * @return 页面视图
//     */
//    @GetMapping("send")
//    @Operation(summary = "发券页面", description = "发券页面")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public ResultVO<GetCardVoucherRuleBySCIIDModel> send(
//            @RequestParam(value = "id", required = false)
//            @Parameter(description = "券规则ID") String id,
//            @RequestParam(value = "type", required = false, defaultValue = "1")
//            @Parameter(description = "类型") Integer type) {
//        //  调用CouponAPIClient获取券规则信息
//        // 1. 创建GetCardVoucherRuleBySCIIDParam
//        // 2. 设置SCIID = id, Type = type
//        // 3. 调用couponClient.getCardVoucherRuleBySCIID(param)
//        // 4. 处理错误情况：ParamError、DataError、CouponReceive
//        // 5. 将结果添加到Model (jsonData, data)
//        ResultVO<GetCardVoucherRuleBySCIIDModel> res = new ResultVO<>();
//        GetCardVoucherRuleBySCIIDParam param = new GetCardVoucherRuleBySCIIDParam();
//        param.setSCIID(id);
//        param.setType(type);
//
//        try {
//            CouponResult<GetCardVoucherRuleBySCIIDModel> result = couponClient.getCardVoucherRuleBySCIID(param);
//            if (result.getCode() == APIClientCode.ParamError.getCode()) {
//                res.code = Code.ParameterError.getCode();
//                res.msg = "数据不存在";
//                return res;
//            }
//
//            if (result.getCode() == APIClientCode.DataError.getCode()) {
//                res.code = Code.ParameterError.getCode();
//                res.msg = result.getMessage();
//                return res;
//            }
//
//            if (result.getCode() == APIClientCode.CouponReceive.getCode()) {
//                res.code = Code.CouponReceive.getCode();
//                res.msg = "亲，这张券已经被领取过了哦";
//                return res;
//            }
//        } catch (Exception e) {
//            res.code=(Code.Failure.getCode());
//            res.msg =(e.getMessage());
//        }
//        return res;
//    }
//}
