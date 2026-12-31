package com.jd.mallcoo.cardvoucher.clientapp.website.controller.api;

import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetRuleByPutIDsRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetRuleTemplateRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.GetRuleByPutIDsResponse;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.CouponRuleTemplateResponse;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.CouponRuleTemplateModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.model.GetRuleByPutIDsModel;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.GetRuleByPutIDsParam;
import com.jd.mallcoo.cardvoucher.clientapp.contractmodel.dto.v1.lapp.coupon.param.GetRuleTemplateParam;
import com.jd.mallcoo.cardvoucher.clientapp.service.lapp.NodeConvertService;
import com.jd.mallcoo.cardvoucher.common.enums.IntervalType;
import com.jd.mallcoo.cardvoucher.common.utils.ExpireTimeUtil;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import io.swagger.v3.oas.annotations.Operation;
import io.swagger.v3.oas.annotations.tags.Tag;
import lombok.extern.slf4j.Slf4j;
import com.jd.mallcoo.cardvoucher.clientapp.website.cache.ExpirableCaffeineCache;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.cache.Cache;
import org.springframework.cache.CacheManager;
import org.springframework.web.bind.annotation.PostMapping;
import org.springframework.web.bind.annotation.RequestBody;
import org.springframework.web.bind.annotation.RequestMapping;
import org.springframework.web.bind.annotation.RestController;

import java.math.BigInteger;
import java.nio.charset.StandardCharsets;
import java.security.MessageDigest;
import java.security.NoSuchAlgorithmException;
import java.time.LocalDateTime;
import java.util.List;

/**
 * 券规则 API
 * 对应C#: Mc.CardVoucher.ClientApp.WebSite.Areas.API.Controllers.CouponRuleController
 *
 * @author mallcoo
 */
@Slf4j
@RestController
@RequestMapping("api/couponrule/")
@Tag(name = "券规则", description = "券规则相关接口")
public class CouponRuleController extends BaseApiController {

    private static final String CACHE_KEY_PREFIX = "coupon:rule:";
    private static final String CACHE_NAME = "couponRuleCache";
    private static final long CACHE_EXPIRE_SECONDS = 5;

    @Autowired
    private CacheManager cacheManager;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private NodeConvertService nodeConvertService;

    /**
     * 获取投放的券规则基本信息列表
     * 对应C#: GetRuleByPutIDs
     *
     * @param request 请求参数
     * @return 券规则基本信息列表
     */
    @PostMapping("getRuleByPutIDs")
    @Operation(summary = "获取投放的券规则基本信息列表", description = "获取投放的券规则基本信息列表")
    public ResultVO<List<GetRuleByPutIDsModel>> getRuleByPutIDs(@RequestBody GetRuleByPutIDsParam request) {
        // 参数校验
        if (request == null || request.getPicmidList() == null || request.getPicmidList().isEmpty()) {
            ResultVO<List<GetRuleByPutIDsModel>> errorResponse = new ResultVO<>();
            errorResponse.code=(Code.ParameterError.getCode());
            errorResponse.msg=(Code.ParameterError.getDesc());
            return errorResponse;
        }

        // 构建缓存key
        String cacheKey = getGetRuleByPutIDsCacheKey(request.getPicmidList());

        // 从内存缓存获取
        Cache cache = cacheManager.getCache(CACHE_NAME);
        if (cache != null) {
            Cache.ValueWrapper cachedWrapper = cache.get(cacheKey);
            if (cachedWrapper != null) {
                @SuppressWarnings("unchecked")
                ResultVO<List<GetRuleByPutIDsModel>> cachedResponse =
                    (ResultVO<List<GetRuleByPutIDsModel>>) cachedWrapper.get();
                if (cachedResponse != null) {
                    log.debug("Cache hit for key: {}", cacheKey);
                    return cachedResponse;
                }
            }
        }

        // 调用券中心接口获取券规则列表
        GetRuleByPutIDsRequest param = new GetRuleByPutIDsRequest();
        param.Header = request.Header;
        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传递
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        // 设置券模板ID列表进行过滤
        param.setPicmidList(request.getPicmidList());

        CouponResult<List<GetRuleByPutIDsResponse>> res = couponClient.getRuleByPutIds(param);

        ResultVO<List<GetRuleByPutIDsModel>> response = new ResultVO<>();

        if (res == null || res.getCode() != Code.Success.getCode() || res.getData() == null || res.getData().isEmpty()) {
            response.code=(res.getCode());
            response.msg=res.getMessage();
            return response;
        }

        // 转换数据模型
        List<GetRuleByPutIDsModel> dataList = JsonUtil.parseObject(
                JsonUtil.serialize(res.getData()),
                new com.fasterxml.jackson.core.type.TypeReference<List<GetRuleByPutIDsModel>>() {});

        response.code=(Code.Success.getCode());
        response.msg=res.getMessage();
        response.data=(dataList);

        // 存入内存缓存（使用动态过期时间）
        if (cache != null) {
            LocalDateTime expireTime = ExpireTimeUtil.getNextExpireTime(5, IntervalType.Second);
            // 转换为ExpirableCaffeineCache以使用动态过期时间
            if (cache instanceof ExpirableCaffeineCache) {
                ((ExpirableCaffeineCache) cache).put(cacheKey, response, expireTime);
                log.debug("Cache put with dynamic expire time: {}, expireTime: {}", cacheKey, expireTime);
            } else {
                // 降级使用普通缓存
                cache.put(cacheKey, response);
                log.debug("Cache put without dynamic expire time: {}", cacheKey);
            }
        }

        return response;
    }

    /**
     * 获取券规则模板要展示的数据
     * 对应C#: GetRuleTemplate
     *
     * @param request 请求参数
     * @return 券规则模板数据
     */
    @PostMapping("getRuleTemplate")
    @Operation(summary = "获取券规则模板要展示的数据", description = "获取券规则模板要展示的数据")
    public ResultVO<CouponRuleTemplateModel> getRuleTemplate(@RequestBody GetRuleTemplateParam request) {
        ResultVO<CouponRuleTemplateModel> response = new ResultVO<>();

        // 需要从券中心获取数据并转换
        // 1. 根据 RuleID 或 PICMID 查询券模板详情
        // 2. 获取商户列表信息（JoinShopList）
        // 3. 对商户列表进行去重处理
        GetRuleTemplateRequest param=new GetRuleTemplateRequest();
        param.Header=request.Header;
        // MallID 已废弃，先经组织架构服务转换为 NodeID 后传递
        param.setNodeID(nodeConvertService.toNodeID(request.getMallID()));
        param.setRuleID(request.getRuleID());
        param.setPicmid(request.getPicmid());

        CouponResult<CouponRuleTemplateResponse> res= couponClient.getRuleTemplate(param);
        response.code=res.getCode();
        response.msg=res.getMessage();
        response.data = res.getData() == null ? null
                : JsonUtil.parseObject(JsonUtil.serialize(res.getData()), CouponRuleTemplateModel.class);
        if (response.data!= null && response.data.getJoinShopList() != null && response.data.getJoinShopList().size() > 1)
        {
            response.data.setJoinShopList(
                    response.data.getJoinShopList().stream()
                            .collect(java.util.stream.Collectors.toMap(
                                    x -> x.getId(),  // 假设JoinShop有getID()方法
                                    x -> x,
                                    (oldValue, newValue) -> oldValue  // 保留第一个，去重
                            ))
                            .values()
                            .stream()
                            .collect(java.util.stream.Collectors.toList())
            );
        }
        return response;
    }

    /**
     * 获取投放的券规则基本信息列表的缓存key
     *
     * @param picmIDList 投放ID列表
     * @return 缓存key
     */
    private String getGetRuleByPutIDsCacheKey(List<Long> picmIDList) {
        String requestStr = JsonUtil.serialize(picmIDList);
        return CACHE_KEY_PREFIX + "putids:" + calculateMD5(requestStr);
    }

    /**
     * 计算MD5
     *
     * @param input 输入字符串
     * @return MD5值
     */
    private String calculateMD5(String input) {
        try {
            MessageDigest md = MessageDigest.getInstance("MD5");
            byte[] digest = md.digest(input.getBytes(StandardCharsets.UTF_8));
            BigInteger no = new BigInteger(1, digest);
            StringBuilder hashText = new StringBuilder(no.toString(16));
            while (hashText.length() < 32) {
                hashText.insert(0, "0");
            }
            return hashText.toString();
        } catch (NoSuchAlgorithmException e) {
            log.error("MD5 calculation failed", e);
            return String.valueOf(input.hashCode());
        }
    }




}
