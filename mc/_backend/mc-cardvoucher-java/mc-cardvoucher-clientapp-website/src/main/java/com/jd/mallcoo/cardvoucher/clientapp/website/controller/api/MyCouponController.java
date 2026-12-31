package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;


import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCVRIDParam;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.param.GetShopByCouponIDParam;
import com.jd.mallcoo.cardvoucher.client.user.ClientUserClient;
import com.jd.mallcoo.cardvoucher.client.user.dto.request.GetAuthStatusByOauthIDRequest;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappResponse;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.LappResponseT;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetDetailByIDModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.*;

import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.mall.model.GetShopByCVRIDModel;
import com.jd.mallcoo.cardvoucher.coupon.model.NodeDto;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.MyCouponService;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.NodeConvertService;

import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.coupon.model.GetAboutCouponModel;
import com.jd.mallcoo.cardvoucher.coupon.model.GetMyCouponListModel;
import com.jd.mallcoo.cardvoucher.coupon.param.GetAboutCouponParam;
import com.jd.mallcoo.cardvoucher.coupon.param.GetMyCouponListParam;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jd.mallcoo.user.login.AuthenticationModeEnum;
import com.jd.mallcoo.user.login.UserLoginValidate;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 我的券包接口API
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.MyCouponController
 *
 * @author mallcoo
 */
@RestController
@RequestMapping("api/mycoupon")
@Tag(name = "我的券包", description = "我的券包相关接口")
public class MyCouponController extends BaseApiController {

    @Autowired
    private MyCouponService myCouponService;

    /*@Autowired
    private MallService mallService;*/

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private ClientUserClient clientUserClient;

    @Autowired
    private NodeConvertService nodeConvertService;

    @Value("${coupon.verdue.count:1}")
    private int couponVerdueCount;

    // ==================== 获取券明细 ====================

    /**
     * 根据券ID获取券明细信息（券详情页面适用）
     * 对应C#: GetDetailByID
     *
     * @param request 请求参数
     * @return 券明细信息
     */
    @PostMapping("getDetailByID")
    @Operation(summary = "根据券ID获取券明细信息", description = "根据券ID获取券明细信息（券详情页面适用）")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public LappResponseT<GetDetailByIDModel> getDetailByID(@RequestBody GetDetailByIDParam request) {
        Long userId = getUID();
        return myCouponService.getDetailByID(userId, request);
    }

    // ==================== 获取即将到期的券 ====================

    /**
     * 获取即将到期的券
     * 对应C#: GetAboutToExpireCoupon
     *
     * @param request 请求参数
     * @return 即将到期的券列表
     */
//    @PostMapping("getAboutToExpireCoupon")
//    @Operation(summary = "获取即将到期的券", description = "获取即将到期的券")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public LappResponseT<List<GetMyCouponListModel>> getAboutToExpireCoupon(@RequestBody GetMyCouponListParam request) {
//        Long userId = getUID();
//        request.setUserID(userId);
//        request.setOverdueTimeBegin(LocalDate.now().atStartOfDay());
//        request.setOverdueTimeEnd(LocalDate.now().atStartOfDay()
//                .plusDays(myCouponService.getCouponVerdueCount(request, couponVerdueCount)).minusSeconds(1));
//        request.setSearchType(1);
//
//        // 临时处理，限制页面大小
//        if (request.getPageSize() == 999) {
//            request.setPageSize(100);
//        }
//
//        CouponResult<List<GetMyCouponListModel>> myCouponListResponse = couponClient.getMyCouponList(request);
//
//        LappResponseT<List<GetMyCouponListModel>> response = new LappResponseT<>();
//        if (myCouponListResponse != null) {
//            response.setCode(myCouponListResponse.getCode());
//            response.setMessage(myCouponListResponse.getMessage());
//            response.setData(myCouponListResponse.getData());
//
//            // 临时将单张券的适用商户限制为最多5个
//            if (response.getData() != null && !response.getData().isEmpty()) {
//                for (GetMyCouponListModel coupon : response.getData()) {
//                    if (coupon.getJoinShopList() != null && coupon.getJoinShopList().size() > 5) {
//                        coupon.setJoinShopList(coupon.getJoinShopList().stream()
//                                .limit(5)
//                                .collect(Collectors.toList()));
//                    }
//                }
//            }
//        }
//
//        return response;
//    }

    // ==================== 获取非即将到期的券 ====================

    /**
     * 获取非即将到期的券
     * 对应C#: GetNotAboutToExpireCoupon
     *
     * @param request 请求参数
     * @return 非即将到期的券列表
     */
//    @PostMapping("getNotAboutToExpireCoupon")
//    @Operation(summary = "获取非即将到期的券", description = "获取非即将到期的券")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public LappResponseT<List<GetMyCouponListModel>> getNotAboutToExpireCoupon(@RequestBody GetMyCouponListParam request) {
//        Long userId = getUID();
//        request.setUserID(userId);
//        request.setSearchType(1);
//        request.setOverdueTimeBegin(LocalDate.now().atStartOfDay().plusDays(myCouponService.getCouponVerdueCount(request, couponVerdueCount)));
//
//        CouponResult<List<GetMyCouponListModel>> myCouponListResponse = couponClient.getMyCouponList(request);
//
//        LappResponseT<List<GetMyCouponListModel>> response = new LappResponseT<>();
//        if (myCouponListResponse != null) {
//            response.setCode(myCouponListResponse.getCode());
//            response.setMessage(myCouponListResponse.getMessage());
//            response.setData(myCouponListResponse.getData());
//        }
//
//        return response;
//    }

    // ==================== 我的券包列表查询 ====================

    /**
     * 我的券包列表查询（综合获取即将到期的券 + 获取非即将到期的券的分页）
     * 对应C#: GetAboutCoupon
     *
     * @param request 请求参数
     * @return 券包列表
     */
    @PostMapping("getAboutCoupon")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    @Operation(summary = "我的券包列表查询", description = "我的券包列表查询（综合获取即将到期的券+获取非即将到期的券的分页）")
    public LappResponseT<List<GetAboutCouponModel>> getAboutCoupon(@RequestBody GetAboutCouponParam request) {
        Long userId = getUID();
        request.setUserID(userId);
        return myCouponService.getAboutCoupon(request, couponVerdueCount);
    }

    // ==================== 获取分类下的券 ====================

    /**
     * 获取分类下的券
     * 对应C#: GetCouponByType
     *
     * @param request 请求参数
     * @return 分类下的券列表
     */
    @PostMapping("getCouponByType")
    @Operation(summary = "获取分类下的券", description = "获取分类下的券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public LappResponseT<List<GetAboutCouponModel>> getCouponByType(@RequestBody GetAboutCouponParam request) {
        Long userId = getUID();
        request.setUserID(userId);

        GetMyCouponListParam clientRequest = new GetMyCouponListParam();
        BeanUtils.copyProperties(request, clientRequest);

        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传入 NodeIDList
        clientRequest.setNodeIDList(
                nodeConvertService.toNodeIDList(Collections.singletonList(request.getMallID())));

        CouponResult<List<GetMyCouponListModel>> myCouponListResponse = couponClient.getMyCouponList(clientRequest);

        LappResponseT<List<GetAboutCouponModel>> response = new LappResponseT<>();
        if (myCouponListResponse != null) {
            response.setCode(myCouponListResponse.getCode());
            response.setMessage(myCouponListResponse.getMessage());
            response.setData(myCouponService.convertToAboutCouponModel(myCouponListResponse.getData()));
        }

        return response;
    }

    // ==================== 获取历史券 ====================

    /**
     * 获取历史券
     * 对应C#: GetHistoryCoupon
     *
     * @param request 请求参数
     * @return 历史券列表
     */
    @PostMapping("getHistoryCoupon")
    @Operation(summary = "获取历史券", description = "获取历史券")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public LappResponseT<List<GetAboutCouponModel>> getHistoryCoupon(@RequestBody GetAboutCouponParam request) {
        Long userId = getUID();
        request.setUserID(userId);

        if (request.getSearchType() == null || request.getSearchType() <= 0) {
            request.setSearchType(3);
        }

        GetMyCouponListParam clientRequest = new GetMyCouponListParam();
        BeanUtils.copyProperties(request, clientRequest);

        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传入 NodeIDList
        clientRequest.setNodeIDList(
                nodeConvertService.toNodeIDList(Collections.singletonList(request.getMallID())));

        CouponResult<List<GetMyCouponListModel>> myCouponListResponse = couponClient.getMyCouponList(clientRequest);

        LappResponseT<List<GetAboutCouponModel>> response = new LappResponseT<>();
        if (myCouponListResponse != null) {
            response.setCode(myCouponListResponse.getCode());
            response.setMessage(myCouponListResponse.getMessage());
            response.setData(myCouponService.convertToAboutCouponModel(myCouponListResponse.getData()));
        }

        return response;
    }

    // ==================== 删除券 ====================

//    /**
//     * 删除券
//     * 对应C#: DeleteCoupon
//     *
//     * @param id  券ID
//     * @param mid 商场ID
//     * @return 删除结果
//     */
//    @PostMapping("deleteCoupon")
//    @Operation(summary = "删除券", description = "删除券")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public LappResponseT<Object> deleteCoupon(
//            @RequestParam("id") Long id,
//            @RequestParam("mid") Long mid) {
//
//        LappResponseT<Object> rm = new LappResponseT<>();
//        rm.setCode(Code.Failure.getCode());
//        rm.setMessage("券不支持删除功能");
//        return rm;
//    }

    // ==================== 获取业态与商户信息 ====================

    /**
     * 获取业态与商户信息（根据券ID）
     * 对应C#: GetShopByCouponID
     *
     * @param couponID 券ID
     * @param mallID   商场ID
     * @param dataType 数据类别
     * @return 业态与商户信息列表
     */
    @PostMapping("getShopByCouponID")
    @Operation(summary = "获取业态与商户信息（根据券ID）", description = "获取业态与商户信息（根据券ID）")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public LappResponse<List<GetShopByCVRIDModel>> getShopByCouponID(
            @RequestParam("couponID") Long couponID,
            @RequestParam(value = "mallID", required = false, defaultValue = "0") Long mallID,
            @RequestParam(value = "dataType", required = false, defaultValue = "0") Integer dataType) {


        GetShopByCouponIDParam request = new GetShopByCouponIDParam();
        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传递
        request.setNodeID(nodeConvertService.toNodeID(mallID));
        request.setDataType(dataType);

        request.setCouponID(couponID);

        CouponResult<List<com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetShopByCVRIDModel>> response = couponClient.getShopByCouponID(request);
        //适用商户集合去重
        LappResponse<List<GetShopByCVRIDModel>> res = new LappResponse<>();
        res.setCode(response.getCode());
        res.setMessage(response.getMessage());
        res.setData(response.getData() == null ? null : response.getData().stream()
                .map(this::toClientModel)
                .collect(Collectors.toList()));
        return res;
    }

    /**
     * 将 coupon-service 回参模型转换为客户端展示模型
     *
     * @param source coupon-service 回参
     * @return 客户端展示模型
     */
    private GetShopByCVRIDModel toClientModel(com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetShopByCVRIDModel source) {
        GetShopByCVRIDModel target = new GetShopByCVRIDModel();
        target.setUseNodeList(toNodeDtoList(source.getUseNodeList()));
        return target;
    }

    /**
     * 将 coupon-service 节点集合转换为客户端节点集合
     *
     * @param source coupon-service 节点集合
     * @return 客户端节点集合
     */
    private List<NodeDto> toNodeDtoList(List<com.jd.mallcoo.cardvoucher.client.coupon.dto.response.NodeDto> source) {
        if (source == null) {
            return null;
        }
        return source.stream().map(node -> {
            NodeDto dto = new NodeDto();
            dto.setNodeID(node.getNodeId());
            dto.setNodeName(node.getNodeName());
            dto.setNodeType(node.getNodeType());
            dto.setNodeNameDesc(node.getNodeNameDesc());
            return dto;
        }).collect(Collectors.toList());
    }

    /**
     * 获取业态与商户信息（根据券模板ID）
     * 对应C#: GetShopByCVRID
     *
     * @param cvrID  券模板ID
     * @param mallID 商场ID
     * @return 业态与商户信息列表
     */
    @PostMapping("getShopByCVRID")
    @Operation(summary = "获取业态与商户信息（根据券模板ID）", description = "获取业态与商户信息（根据券模板ID）")
    public LappResponse<List<GetShopByCVRIDModel>> getShopByCVRID(
            @RequestParam("cvrID") Long cvrID,
            @RequestParam(value = "mallID", required = false, defaultValue = "0") Long mallID) {
        GetShopByCVRIDParam param = new GetShopByCVRIDParam();
        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传递
        param.setNodeID(nodeConvertService.toNodeID(mallID));
        param.setCVRID(cvrID);

        CouponResult<List<com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetShopByCVRIDModel>> response = couponClient.getShopByCVRID(param);
        LappResponse<List<GetShopByCVRIDModel>> res = new LappResponse<>();
        res.setCode(response.getCode());
        res.setMessage(response.getMessage());
        res.setData(response.getData() == null ? null : response.getData().stream()
                .map(this::toClientModel)
                .collect(Collectors.toList()));
        return res;
    }

    // ==================== 口令核销 ====================

//    /**
//     * 口令核销
//     * 对应C#: PasswordVerification
//     *
//     * @param cpvm 口令核销参数
//     * @return 核销结果
//     */
//    @PostMapping("passwordVerification")
//    @Operation(summary = "口令核销", description = "口令核销")
//    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
//    public ResultVO<String> passwordVerification(@RequestBody CouponPwdVerifyParam cpvm) {
//        ResultVO<String> rm = new ResultVO<>();
//
//        if (cpvm == null || isNullOrWhiteSpace(cpvm.getVcode()) || isNullOrWhiteSpace(cpvm.getPwd())) {
//            rm.code = (Code.ParameterError.getCode());
//            rm.msg = (Code.ParameterError.getDesc());
//            return rm;
//        }
//
//
//        GetMallResponse mall = mallService.get(cpvm.getMallID());
//        if (mall == null) {
//            rm.code = (Code.ParameterError.getCode());
//            rm.msg = (Code.ParameterError.getDesc());
//            return rm;
//        }
//        // 判断当前登录者的手机号码是否通过验证
//        Long userId = getUID();
//        if (getMobileNumberAuth(cpvm.getMallID(), userId)) {
//            PasswordUseParam param = new PasswordUseParam();
//            param.setMallID(cpvm.getMallID());
//            param.setMallName(mall.getData().getName());
//            param.setUserID(userId);
//            param.setVCode(cpvm.getVcode());
//            param.setPassword(cpvm.getPwd());
//            param.setChangeChannel(CouponChangeChannelV2.PassWord.getCode());
//            param.setChangePlatform(covertChannel(cpvm.getChangeChannel()));
//
//            CouponResult<PasswordUseResponse> res = couponClient.passwordUse(param);
//            rm.code = res.getCode() == Code.Failure.getCode() ? 0 : res.getCode();
//            rm.msg = res.getMessage();
//            return rm;
//        } else {
//            rm.code = (Code.MobileNotEmpty.getCode());
//            rm.msg = (Code.MobileNotEmpty.getDesc());
//        }
//
//        return rm;
//    }
//
//    /**
//     * 转换变更渠道
//     *
//     * @param channel 渠道代码
//     * @return 变更平台
//     */
//    private Integer covertChannel(int channel) {
//        // CouponChangePlatformV2: Android=1, IOS=2, Web=3, WinFrom=4, WiXin=5, Other=7
//        switch (channel) {
//            case 1:
//                return CouponChangePlatformV2.Android.getCode(); // Android
//            case 2:
//                return CouponChangePlatformV2.IOS.getCode(); // IOS
//            case 3:
//                return CouponChangePlatformV2.Web.getCode(); // Web
//            case 4:
//                return CouponChangePlatformV2.WinFrom.getCode(); // WinFrom
//            case 5:
//                return CouponChangePlatformV2.WiXin.getCode(); // WiXin
//            case 6:
//                return CouponChangePlatformV2.Web.getCode(); // Web
//            case 7:
//                return CouponChangePlatformV2.Other.getCode(); // Other
//            default:
//                return CouponChangePlatformV2.Android.getCode(); // Android
//        }
//    }

    // ==================== 获取用户手机号码是否通过验证 ====================

    /**
     * 获取用户手机号码是否通过验证
     *
     * @param mallID 商场ID
     * @param userID 用户ID
     * @return 是否通过验证
     */
    private boolean getMobileNumberAuth(Long mallID, Long userID) {
        GetAuthStatusByOauthIDRequest request = new GetAuthStatusByOauthIDRequest();
        request.setMallID(mallID);
        request.setUserID(userID);
        ResultVO<Integer> res = clientUserClient.getAuthStatusByOauthID(request);
        if (res.code.equals(Code.Success.getCode())) {
            return res.data != null && res.data.equals(1);
        }
        return false;
    }

    /**
     * 检查用户是否验证手机号
     * 对应C#: CheckMobileAuth
     *
     * @param request 请求参数
     * @return 是否验证
     */
    @PostMapping("checkMobileAuth")
    @Operation(summary = "检查用户是否验证手机号", description = "检查用户是否验证手机号")
    @UserLoginValidate(authenticationMode = AuthenticationModeEnum.ALWAYS)
    public LappResponseT<Boolean> checkMobileAuth(@RequestBody CheckMobileAuthParam request) {
        LappResponseT<Boolean> response = new LappResponseT<>();
        response.setCode(Code.Success.getCode());

        Long userId = getUID();
        boolean check = getMobileNumberAuth(request.getMallID(), userId);
        response.setData(check);

        return response;
    }

    // ==================== 领取全部券结果页 用户基本信息 ====================

    // ==================== 电子印章核销 ====================

//    /**
//     * 电子印章核销
//     * 对应C#: ElectronicSealUse
//     *
//     * @param request 请求参数
//     * @return 核销结果
//     */
//    @PostMapping("electronicSealUse")
//    @Operation(summary = "电子印章核销", description = "电子印章核销API")
//    public ResultVO<ElectronicSealUseModel> electronicSealUse(@RequestBody ElectronicSealUseParam request) {
//        ResultVO<ElectronicSealUseModel> response = new ResultVO<>();
//
//        // 基础参数校验
//        if (request == null || request.getMallID() == null || request.getMallID() <= 0
//                || request.getUseInfoList() == null || request.getUseInfoList().isEmpty()) {
//            response.setCode(Code.ParameterError.getCode());
//            response.setMsg(Code.ParameterError.getDesc());
//            return response;
//        }
//
//        Long userId = getUID();
//        request.setUserID(userId);
//
//        // 获取要核销的券所属的核销方
//        VerificationType verification = myCouponService.getVerifiByVCode(
//                request.getMallID(), userId, request.getUseInfoList().get(0).getVCode());
//
//        //  调用电子印章接口验证
//        // 1. 创建AssignStampRequest
//        // 2. 调用echossService.assignStamp(assignRequest)
//        // 3. 验证响应结果
//
//        // 商场和商户基础信息获取及校验
//        //  调用mallService获取商场信息
//        //  调用mallService获取商户名称
//
//        //  调用核销接口
//        // 1. 创建UseCouponParam
//        // 2. 调用couponClient.use(useRequest)
//        // 3. 处理响应结果
//
//        return response;
//    }

//    /**
//     * 将卡券的核销方转换为使用的电子印章的所属方
//     *
//     * @param verification 核销方类型
//     * @return 电子印章类型
//     */
//    private Integer verify2EchossType(VerificationType verification) {
//        // EchossType: SPM=商场核销, DPS=商户核销
//        if (verification == VerificationType.MallVerification) {
//            return 1; // SPM
//        } else if (verification == VerificationType.ShopVerification) {
//            return 2; // DPS
//        }
//        return 0;
//    }

    // ==================== 获取用户最新获得的一批券模板名称 ====================

//    /**
//     * 获取用户最新获得的一批券模板名称
//     * 对应C#: GetMyCouponLatestRuleList
//     * 后接的而接口先不处理
//     * @param request 请求参数
//     * @return 券模板名称列表
//     */
//    @PostMapping("getMyCouponLatestRuleList")
//    @Operation(summary = "获取用户最新获得的一批券模板名称", description = "获取用户最新获得的一批券模板名称")
//    public Object getMyCouponLatestRuleList(@RequestBody GetMyCouponLatestRuleListParam request) {
//        Long userId = getUID();
//        request.setUserID(userId);
//
//        //  调用myCouponService获取最新券模板列表
//         return myCouponService.getMyCouponLatestRuleList(request);
//    }

    // ==================== 辅助方法 ====================

//    /**
//     * 检查字符串是否为空或空白
//     *
//     * @param str 字符串
//     * @return 是否为空或空白
//     */
//    private boolean isNullOrWhiteSpace(String str) {
//        return str == null || str.trim().isEmpty();
//    }
}
