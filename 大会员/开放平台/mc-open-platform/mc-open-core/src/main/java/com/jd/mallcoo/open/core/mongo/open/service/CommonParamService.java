package com.jd.mallcoo.open.core.mongo.open.service;

import com.fasterxml.jackson.databind.JsonNode;
import com.jd.mallcoo.open.common.exception.BizException;
import com.jd.mallcoo.open.contract.openapi.pojo.ApiParamSim;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.contract.proxy.client.Mall2ServiceApi;
import com.jd.mallcoo.open.contract.proxy.request.GetShopInfoRequest;
import com.jd.mallcoo.open.repository.open.ext.OpenUserRepository;
import com.jd.mallcoo.open.repository.open.ext.ThirdPartyShopCodeRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.StringUtils;

import java.text.MessageFormat;
import java.util.Optional;

/**
 * 开放平台特殊公共参数处理
 */
@Service
public class CommonParamService {

    private static final String CommonPrefix = "Common_";

    // 猫酷商户编号，根据 McShopID+CrmShopID+DevShopID获取ShopId
    private static final String CommonShopID = "Common_ShopID";

    // 用户在当前【开发者账号+项目（集团）】下的唯一标识
    private static final String CommonOpenUserID = "Common_OpenUserID";

    // 该商户在猫酷系统中的唯一编号
    private static final String McShopID = "McShopID";

    // 该商户在商场CRM系统中的唯一编号
    private static final String CrmShopID = "CrmShopID";

    // 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统
    private static final String DevShopID = "DevShopID";

    // 用户在当前【开发者账号+项目（集团）】下的唯一标识(相当于用户ID)
    private static final String OpenUserID = "OpenUserID";

    @Autowired
    private Mall2ServiceApi mallService;

    @Autowired
    private ThirdPartyShopCodeRepository thirdPartyShopCodeRepository;

    @Autowired
    private OpenUserRepository openUserRepository;

    /**
     * 公共参数转换，用于请求参数
     */
    public Object convertCommonParam(ApiParamSim apiParamSim, JsonNode jsonNode, BasicInfo basicInfo) {

        if (apiParamSim.getIsPublic() && apiParamSim.getName().equals(CommonShopID)) {
            var mcShopId = Optional.ofNullable(jsonNode.get(McShopID)).map(JsonNode::longValue).orElse(null);
            var crmShopId = Optional.ofNullable(jsonNode.get(CrmShopID)).map(JsonNode::textValue).orElse(null);
            var devShopId = Optional.ofNullable(jsonNode.get(DevShopID)).map(JsonNode::textValue).orElse(null);
            var shopId = getShopId(basicInfo, mcShopId, crmShopId, devShopId, apiParamSim.getIsRequire());
            return shopId;
        } else if (apiParamSim.getIsPublic() && apiParamSim.getName().equals(CommonOpenUserID)) {
            var openUserId = Optional.ofNullable(jsonNode.get(OpenUserID)).map(JsonNode::textValue).orElse(null);
            if (apiParamSim.getIsRequire()&&openUserId==null){
                throw new BizException(BizCodeEnum.REQUEIRD_PARAM_ERROR.getCode(),OpenUserID+"参数类型不正确");
            }
            var userId = getUserIdByOpenUserId(openUserId);
            return userId;
        }

        return null;
    }

    /**
     * 校验配置的参数是否是Common_公共参数
     */
    public boolean checkIsCommonParam(ApiParamSim apiParamSim) {

        String name = apiParamSim.getName();
        return apiParamSim.getIsPublic() && name.startsWith(CommonPrefix);
    }

    /**
     * 调用 mall2.service的/shop/getShopInfo 接口查询商家id
     *
     * @param mcShopId  该商户在猫酷系统中的唯一编号
     * @param crmShopId 该商户在商场CRM系统中的唯一编号
     * @param devShopId 该商户在本开发者中的唯一编号，若使用此编号，则需提前将商户对应编号导入猫酷系统
     */
    private Long getShopId(BasicInfo basicInfo, Long mcShopId, String crmShopId, String devShopId, boolean isRequire) {

        var mallId = basicInfo.getMallID();
        var devId = basicInfo.getDevID();
        Long shopId = null;

        if ((mcShopId != null && mcShopId > 0L) || !StringUtils.isEmpty(crmShopId)) {

            var getShopInfoRequest = new GetShopInfoRequest();
            getShopInfoRequest.setMallId(basicInfo.getMallID());
            getShopInfoRequest.setShopId(mcShopId > 0L ? mcShopId : null);
            getShopInfoRequest.setShopCode(crmShopId);
            // 是否忽略状态 true表示查回所有状态的，包含冻结的
            getShopInfoRequest.setIsIgoredStatus(true);

            var result = mallService.getShopInfo(getShopInfoRequest);

            if (result == null) {
                throw new BizException(BizCodeEnum.ERROR);
            }

            if (result.code != 1) {
                throw new BizException(result.code, result.msg);
            }

            if (result.data.bizCode != 1) {
                throw new BizException(result.data.bizCode, result.data.msg);
            }

            var shopInfo = result.data.data;
            shopId = shopInfo.getShopId();

            // 商家状态 删除|-1,冻结|0,正常|1
            if (shopInfo.getStatus() == -1) {
                shopId = null;
            } else if (shopInfo.getStatus() != 1) {
                throw new BizException(0, "商家已冻结");
            }

        } else if (devShopId != null && devId != null) {
            // 根据 devShopId 查询商家id
            var thirdParty = thirdPartyShopCodeRepository.getByMallIdAndDevIdAndThirdPartyCode(mallId, devId, devShopId);
            if (thirdParty != null) {
                shopId = thirdParty.getShopId();
            }
        }

        if (shopId == null && isRequire) {
            throw new BizException(0, "未找到对应商家");
        }

        return shopId;

    }

    /**
     * 根据 openUserId 查询 UserID
     */
    private Long getUserIdByOpenUserId(String openUserId) {

        if (StringUtils.isEmpty(openUserId)) {
            return null;
        }

        var openUser = openUserRepository.getByOpenUserId(openUserId);
        if (openUser == null || openUser.getUserId() == null) {
            throw new BizException(0, MessageFormat.format("用户不存在({0})", openUserId));
        }

        return openUser.getUserId();
    }

    /**
     * 根据 userid 查询 OpenUserID
     */
    private String getOpenUserIdByUserId(Long userId) {

        if (userId == null || userId == 0L) {
            return null;
        }

        var openUser = openUserRepository.getByUserId(userId);
        if (openUser == null || StringUtils.isEmpty(openUser.getOpenUserId())) {
            throw new BizException(0, MessageFormat.format("用户不存在({0})", userId));
        }

        return openUser.getOpenUserId();
    }

    /**
     * 公共参数转换，用于返回参数
     */
    public Object changeCommonParam(ApiParamSim apiParamSim, JsonNode jsonNode, BasicInfo basicInfo) {

        if (apiParamSim.getIsPublic() && apiParamSim.getName().equals(CommonOpenUserID)) {
            var userId = Optional.ofNullable(jsonNode.longValue()).orElse(null);
            var openUserId = getOpenUserIdByUserId(userId);
            return openUserId;
        }

        return null;
    }

}
