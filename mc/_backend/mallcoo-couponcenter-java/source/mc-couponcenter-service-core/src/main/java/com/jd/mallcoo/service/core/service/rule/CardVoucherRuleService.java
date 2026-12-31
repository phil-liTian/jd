package com.jd.mallcoo.service.core.service.rule;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.common.business.CouponBusiness;
import com.jd.mallcoo.common.business.NumberBusiness;
import com.jd.mallcoo.common.component.CouponApiUrl;
import com.jd.mallcoo.common.component.HttpCommon;
import com.jd.mallcoo.common.utils.JsonUtil;
import com.jd.mallcoo.enums.CommonEnum;
import com.jd.mallcoo.enums.State;
import com.jd.mallcoo.enums.basic.*;
import com.jd.mallcoo.pojo.rule.CouponRule;
import com.jd.mallcoo.service.contract.APIClientCode;
import com.jd.mallcoo.service.contract.APIResponse;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.entity.GetRules_Out;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.model.GetRulesModel;
import com.jd.mallcoo.service.contract.dto.v1.operatingcoupon.param.GetRulesParam;
import com.jd.mallcoo.service.contract.dto.v1.querycoupon.entity.JoinMallDto;
import com.jd.mallcoo.service.contract.dto.v1.rule.model.GetJoinShopByRulesModel;
import com.jd.mallcoo.service.contract.dto.v1.rule.param.GetJoinShopByRulesRequest;
import com.jd.mallcoo.service.core.objmapping.CouponMapping;
import com.jd.mallcoo.service.core.repository.rule.CouponRuleRepository;
import com.jd.mallcoo.service.inner.contract.v1.coupon.entity.InnerGetRules_Out;
import com.jd.mallcoo.service.inner.contract.v1.coupon.model.InnerGetRulesModel;
import com.jd.mallcoo.service.inner.contract.v1.rule.model.InnerRuleInfoModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.core.ParameterizedTypeReference;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 券模板 service
 */
@Service
public class CardVoucherRuleService {

    @Autowired
    private HttpCommon httpCommon;


    @Autowired
    private CouponRuleRepository couponRuleRep;

    @Autowired
    private GetRuleInfoService getRuleInfoService;

    /**
     * 获取可用的券模板
     */
    public APIResponse<GetRulesModel> getRules(GetRulesParam request) {
        APIResponse<GetRulesModel> response = new APIResponse<>();

        // 基础数据校验
        APIResponse checkResponse = checkRequest(request);
        if (checkResponse.getCode() != APIClientCode.Success.getCode()) {
            return response.setResponse(checkResponse);
        }

        try {
            String bodyString = httpCommon.modulInvoke(request.getPlatformType(), CouponApiUrl.GetRules_V1_Url, request);
            var modulResponse = JsonUtil.string2Obj(bodyString, new TypeReference<APIResponse<InnerGetRulesModel>>() {
            });
            disposeModelResponse(response, modulResponse, request.getMallID(), PlatformType.values()[request.getPlatformType()]);
        } catch (Exception ex) {
            response.setCode(APIClientCode.Failure.getCode());
            response.setMessage(ex.getMessage());
            return response;
        }

        return response;
    }

    /**
     * 入参校验
     */
    private APIResponse checkRequest(GetRulesParam request) {
        APIResponse response = new APIResponse();

        if (request == null || (request.getMallID() <= 0 && request.getGroupID() <= 0) || request.getBlevelType() <= 0) {
            return response.setResponse(APIClientCode.ParamError);
        }
        if (request.getMallID() > 0 && request.getGroupID() > 0) {
            return response.setResponse(APIClientCode.MallWithGroupError);
        }
        if (request.getShopID() > 0 && request.getMallID() <= 0) {
            return response.setResponse(APIClientCode.MallWithGroupError, "查询商户券时MallID必填");
        }

        if (request.getPlatformType() == PlatformType.None.getCode()) {
            request.setPlatformType(PlatformType.Mallcoo.getCode()); // 默认查询猫酷券平台数据
        }

        // 将券中心的RuleNo转为券模块的RuleNo
        request.setPlatformRuleNo(NumberBusiness.getPlatformRuleNo(request.getPlatformRuleNo(), PlatformType.values()[request.getPlatformType()]));

        // 仅获取可用的券模板
        request.setCardVoucherRuleStatus(State.Normal.getCode());

        return response;
    }

    /**
     * 接口返回值处理
     */
    private void disposeModelResponse(APIResponse<GetRulesModel> response, APIResponse<InnerGetRulesModel> modelResponse, long mallID, PlatformType platformType) {
        // 券模块调用失败
        if (modelResponse.getCode() != APIClientCode.Success.getCode() || modelResponse.getData() == null || modelResponse.getData().getCount() == 0) {
            response.setCode(modelResponse.getCode());
            response.setMessage(modelResponse.getMessage());
            return;
        }

        // 券模块调用成功，1.冗余券模板数据到券中心，2.拼接结果集
        response.setData(new GetRulesModel());
        response.getData().setCount(modelResponse.getData().getCount());
        for (InnerGetRules_Out item : modelResponse.getData().getGetRulesList()) {
            // 券所属方处理
            if (item.getLevelType() == LevelType.None.getCode()) {
                item.setLevelType(LevelType.Mall.getCode());
            }
            if (item.getCreateLevelType() == CreateLevelType.None.getCode()) {
                item.setCreateLevelType(CreateLevelType.OneSelf.getCode());
            }

            // 冗余券模板数据到券中心
            CouponRule ruleItem = saveCouponRule(mallID, item.getGroupID(), item.getShopID(), item.getID(), item.getRuleNo(), item.getName(), item.getSubtitle(), item.getType(), platformType, item.getLevelType(), item.getCreateLevelType());

            // 接口返回值拼接
            GetRules_Out rulesModel = CouponMapping.INSTANCE.mapGetRulesOut(item);
            rulesModel.setID(ruleItem.getId());
            rulesModel.setPlatformID(ruleItem.getPlatformID());
            rulesModel.setPlatformRuleNo(ruleItem.getPlatformRuleNo());
            rulesModel.setRuleNo(ruleItem.getRuleNo());
            rulesModel.setPlatformName(CommonEnum.getEnum(ruleItem.getPlatformType(),PlatformType.class).getDesc());
            rulesModel.setTypeName(CommonEnum.getEnum(item.getType(),CardVoucherType.class).getDesc());
            rulesModel.setWXCheckState(2);
            rulesModel.setStatuName("审核成功");

            // 适用商场处理
            if ((item.getJoinMallList() == null || item.getJoinMallList().isEmpty()) && item.getMallID() > 0) {
                item.setJoinMallList(List.of(new JoinMallDto(item.getMallID())));
            }

            // 商户处理
            if (item.getJoinShopList() != null && !item.getJoinShopList().isEmpty()) {
                rulesModel.setShopIDList(item.getJoinShopList().stream().map(x -> x.getID()).collect(Collectors.toList()));
                List<String> shopNameList = item.getJoinShopList().stream().map(x -> x.getName()).collect(Collectors.toList());
                rulesModel.setShopNameList(String.join(",", shopNameList));
            }

            rulesModel.setMallOrShopName(CouponBusiness.getVerificationDesc(CommonEnum.getEnum(item.getVerification(), VerificationType.class)));

            response.getData().getGetRulesList().add(rulesModel);
        }
    }

    /**
     * 保存券模板信息
     */
    private CouponRule saveCouponRule(long mallID, long groupID, long shopID, long platformID, String platformRuleNo,
                                      String name, String subtitle, Integer type, PlatformType platformType,
                                      Integer levelType, Integer createLevelType) {
        CouponRule ruleItem = new CouponRule();
        ruleItem.setGroupID(groupID);
        ruleItem.setMallID(mallID);
        ruleItem.setShopID(shopID);
        ruleItem.setPlatformID(platformID);
        ruleItem.setPlatformRuleNo(platformRuleNo);
        ruleItem.setRuleNo(NumberBusiness.getCenterRuleNo(platformRuleNo, platformType));
        ruleItem.setPlatformType(platformType.getCode());
        ruleItem.setLevelType(levelType);
        ruleItem.setCreateLevelType(createLevelType);
        ruleItem.setName(name);
        ruleItem.setSubtitle(subtitle);
        ruleItem.setType(type);

        return couponRuleRep.addOrUpdate(ruleItem);
    }

    /**
     * 获取一批指定券模板对应的适用商户
     */
    public APIResponse<List<GetJoinShopByRulesModel>> getJoinShopByRules(GetJoinShopByRulesRequest request) {
        APIResponse<List<GetJoinShopByRulesModel>> response = new APIResponse<>();
        
        // 基础入参校验
        if (request == null || request.getMallID() <= 0 || (request.getRuleNoList() == null && request.getRuleIDList() == null)) {
            return response.setResponse(APIClientCode.ParamError);
        }
        if ((request.getRuleNoList() == null || request.getRuleNoList().isEmpty()) && (request.getRuleIDList() == null || request.getRuleIDList().isEmpty())) {
            return response.setResponse(APIClientCode.ParamError);
        }
        if (request.getRuleIDList() != null && request.getRuleIDList().size() > 20) {
            return response.setResponse(APIClientCode.PageSizeOut, "最多一次获取 20 条，请勿超出");
        }
        if (request.getRuleNoList() != null && request.getRuleNoList().size() > 20) {
            return response.setResponse(APIClientCode.PageSizeOut, "最多一次获取 20 条，请勿超出");
        }

        // 获取对应的券中心的券模板数据
        List<CouponRule> couponRuleList = couponRuleRep.getListByIDsOrNos(request.getMallID(), request.getRuleIDList(), request.getRuleNoList());
        if (couponRuleList.isEmpty()) {
            return response.setResponse(APIClientCode.DataIsNull);
        }

        // 获取对应的渠道券模板数据
        List<InnerRuleInfoModel> innerRuleList = getRuleInfoService.getRuleListByIDs(couponRuleList,false);
        if (innerRuleList == null || innerRuleList.isEmpty()) {
            return response.setResponse(APIClientCode.DataIsNull);
        }

        // 拼接结果集
        List<GetJoinShopByRulesModel> modelList = new ArrayList<>();
        for (InnerRuleInfoModel innerRuleInfoModel : innerRuleList) {
            GetJoinShopByRulesModel model = new GetJoinShopByRulesModel();
            model.setRuleNo(innerRuleInfoModel.getRuleNo());
            model.setRuleID(innerRuleInfoModel.getRuleID());
            model.setVerification(innerRuleInfoModel.getVerification());
            model.setJoinMallList(innerRuleInfoModel.getJoinMallList());
            model.setJoinShopList(innerRuleInfoModel.getJoinShopList());
            modelList.add(model);
        }

        response.setData(modelList);
        return response;
    }
}
