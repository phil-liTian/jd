package com.jd.mallcoo.open.api.web.service.user;

import com.jd.mallcoo.open.api.web.client.memberpro.MemberProClient;
import com.jd.mallcoo.open.api.web.client.memberpro.request.GetInfoByUIDRequest;
import com.jd.mallcoo.open.api.web.client.memberpro.request.UploadDataRequest;
import com.jd.mallcoo.open.api.web.client.memberpro.response.GetInfoByUIDModel;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchModel;
import com.jd.mallcoo.open.api.web.client.user.request.GetUserBatchRequest;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.client.user.response.UserBatchModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.contract.openapi.pojo.BasicInfo;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.GetVipByMobileOrCardModel;
import com.jd.mallcoo.open.api.web.model.user.model.GetVipByOpenUserIDModel;
import com.jd.mallcoo.open.api.web.model.user.model.OpenUserModel;
import com.jd.mallcoo.open.api.web.model.user.param.GetVipByMobileOrCardParam;
import com.jd.mallcoo.open.api.web.model.user.param.GetVipByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.model.user.param.UploadRightByMobileOrCardNoParam;
import com.jd.mallcoo.open.api.web.model.user.param.UploadRightByOpenUserIDParam;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.context.request.RequestContextHolder;
import org.springframework.web.context.request.ServletRequestAttributes;

import javax.servlet.http.HttpServletRequest;
import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;
import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * VIP会员服务实现类
 * 付费会员相关服务
 *
 * @author converted from C#
 */
@Slf4j
@Service
public class VipService {

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private MemberProClient memberProClient;

    @Autowired
    private OAuthServiceV2 oauthService;

    /**
     * 获取BasicInfo
     */
    private BasicInfo getBasicInfo() {
        try {
            var basicInfoStr = (String) com.jd.mallcoo.trace.utility.MyThreadLocalHelper.get("BasicInfo");
            if (basicInfoStr == null || basicInfoStr.isEmpty()) {
                return null;
            }
            return com.jd.mallcoo.framework.utils.JsonUtil.parseObject(basicInfoStr, BasicInfo.class);
        } catch (Exception e) {
            log.error("获取BasicInfo失败", e);
            return null;
        }
    }

    /**
     * 根据手机号或会员卡号查询付费会员信息
     *
     * @param param 查询参数
     * @return 会员信息
     */
    
    public APIResponse<GetVipByMobileOrCardModel> getVipInfoByMobileOrCard(GetVipByMobileOrCardParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
            }

            Long mallID = basicInfo.getMallID();

            // 通过手机号或会员卡号查询用户ID
            Long userID = 0L;

            // 优先使用手机号查询
            if (param.getMobile() != null && !param.getMobile().isEmpty()) {
                userID = getUserIDByMobile(mallID, param.getMobile());
            }

            // 如果手机号查不到，再用会员卡号查询
            if (userID <= 0 && param.getMallCardNo() != null && !param.getMallCardNo().isEmpty()) {
                userID = getUserIDByCardNo(mallID, param.getMallCardNo());
            }

            if (userID <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
            }

            // 查询付费会员信息
            return getVipInfo(mallID, userID, null);
        } catch (Exception ex) {
            log.error("VipService.getVipInfoByMobileOrCard error: ", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "系统异常");
        }
    }

    /**
     * 根据OpenUserID查询付费会员信息
     *
     * @param param 查询参数
     * @return 会员信息
     */
    
    public APIResponse<GetVipByOpenUserIDModel> getByOpenUserID(GetVipByOpenUserIDParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
            }

            Long mallID = basicInfo.getMallID();

            if (param.getOpenUserID() == null || param.getOpenUserID().isEmpty()) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "OpenUserID不能为空");
            }

            // 通过OpenUserID获取用户信息
            OpenUserModel openUser = oauthService.getOpenUserByOpenUserID(param.getOpenUserID()).join();
            if (openUser == null || openUser.getUserID() == null || openUser.getUserID() <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
            }

            Long userID = openUser.getUserID();

            // 查询付费会员信息
            APIResponse<GetVipByMobileOrCardModel> vipResult = getVipInfo(mallID, userID, null);
            if (vipResult.getCode() != 1 || vipResult.getData() == null) {
                return ResponseBuilder.create(ClientCode.fromCode(vipResult.getCode()), vipResult.getMessage());
            }

            // 转换为GetVipByOpenUserIDModel
            GetVipByOpenUserIDModel model = new GetVipByOpenUserIDModel();
            model.setOpenUserID(param.getOpenUserID());
            model.setMemberPlusStatus(vipResult.getData().getMemberPlusStatus());
            model.setMemberPlusLevelID(vipResult.getData().getMemberPlusLevelID());
            model.setMemberPlusLevelName(vipResult.getData().getMemberPlusLevelName());
            model.setFirstBuyTime(vipResult.getData().getFirstBuyTime());
            model.setEnableTime(vipResult.getData().getEnableTime());
            model.setExpireTime(vipResult.getData().getExpireTime());
            model.setCurEnableTime(vipResult.getData().getCurEnableTime());
            model.setCurExpireTime(vipResult.getData().getCurExpireTime());

            return ResponseBuilder.create(ClientCode.SUCCESS, model);
        } catch (Exception ex) {
            log.error("VipService.getByOpenUserID error: ", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "系统异常");
        }
    }

    /**
     * 根据OpenUserID上传付费会员权益发放记录
     *
     * @param param 上传参数
     * @return 处理结果
     */
    
    public APIResponse<Void> uploadRightByOpenUserID(UploadRightByOpenUserIDParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
            }

            Long mallID = basicInfo.getMallID();

            if (param.getOpenUserID() == null || param.getOpenUserID().isEmpty()) {
                return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "OpenUserID不能为空");
            }

            // 通过OpenUserID获取用户信息
            OpenUserModel openUser = oauthService.getOpenUserByOpenUserID(param.getOpenUserID()).join();
            if (openUser == null || openUser.getUserID() == null || openUser.getUserID() <= 0) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
            }

            Long userID = openUser.getUserID();

            // 处理发放内容URL解码
            String grantContent = "";
            if (param.getGrantContent() != null && !param.getGrantContent().isEmpty()) {
                try {
                    grantContent = URLDecoder.decode(param.getGrantContent(), StandardCharsets.UTF_8.name());
                } catch (Exception e) {
                    grantContent = param.getGrantContent();
                }
            }

            // 调用付费会员接口上传权益发放记录
            return uploadRight(param.getTransID(), param.getGrantChannel(), param.getGrantType(),
                    param.getPrivilegeID(), grantContent, param.getCost(), param.getGrantTime(),
                    userID, mallID);
        } catch (Exception ex) {
            log.error("VipService.uploadRightByOpenUserID error: ", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "系统异常");
        }
    }

    /**
     * 根据手机号或会员卡号上传付费会员权益发放记录
     *
     * @param param 上传参数
     * @return 处理结果
     */
    
    public APIResponse<Void> uploadRightByMobileOrCardNo(UploadRightByMobileOrCardNoParam param) {
        try {
            BasicInfo basicInfo = getBasicInfo();
            if (basicInfo == null) {
                return ResponseBuilder.create(ClientCode.ERROR, "无法获取基础信息");
            }

            Long mallID = basicInfo.getMallID();

            // 通过手机号或会员卡号查询用户ID
            Long userID = 0L;

            // 优先使用手机号查询
            if (param.getMobile() != null && !param.getMobile().isEmpty()) {
                userID = getUserIDByMobile(mallID, param.getMobile());
                if (userID <= 0) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
                }
            }

            // 如果手机号未提供或查不到，再用会员卡号查询
            if (userID <= 0) {
                if (param.getMallCardNo() != null && !param.getMallCardNo().isEmpty()) {
                    userID = getUserIDByCardNo(mallID, param.getMallCardNo());
                    if (userID <= 0) {
                        return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
                    }
                } else {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "用户不存在");
                }
            }

            // 处理发放内容URL解码
            String grantContent = "";
            if (param.getGrantContent() != null && !param.getGrantContent().isEmpty()) {
                try {
                    grantContent = URLDecoder.decode(param.getGrantContent(), StandardCharsets.UTF_8.name());
                } catch (Exception e) {
                    grantContent = param.getGrantContent();
                }
            }

            // 调用付费会员接口上传权益发放记录
            return uploadRight(param.getTransID(), param.getGrantChannel(), param.getGrantType(),
                    param.getPrivilegeID(), grantContent, param.getCost(), param.getGrantTime(),
                    userID, mallID);
        } catch (Exception ex) {
            log.error("VipService.uploadRightByMobileOrCardNo error: ", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "系统异常");
        }
    }

    // ========== 内部辅助方法 ==========

    /**
     * 通过手机号获取用户ID
     */
    private Long getUserIDByMobile(Long mallID, String mobile) {
        try {
            List<GetUserBatchModel> getList = new ArrayList<>();
            GetUserBatchModel batchModel = new GetUserBatchModel();
            batchModel.setMallID(mallID);
            batchModel.setParaType(2); // 2:手机号
            batchModel.setParaValue(mobile);
            batchModel.setRefID("mobile");
            getList.add(batchModel);

            GetUserBatchRequest request = new GetUserBatchRequest();
            request.setGetList(getList);

            UserBatchModel response = userApiClient.getUserBatch(request);

            if (response != null && response.getUserBatchDic() != null
                    && response.getUserBatchDic().containsKey("mobile")) {
                UserBatchCModel cModel = response.getUserBatchDic().get("mobile");
                if (cModel != null && cModel.getUID() != null) {
                    return cModel.getUID();
                }
            }
            return 0L;
        } catch (Exception e) {
            log.error("通过手机号获取用户ID异常", e);
            return 0L;
        }
    }

    /**
     * 通过会员卡号获取用户ID
     */
    private Long getUserIDByCardNo(Long mallID, String cardNo) {
        try {
            List<GetUserBatchModel> getList = new ArrayList<>();
            GetUserBatchModel batchModel = new GetUserBatchModel();
            batchModel.setMallID(mallID);
            batchModel.setParaType(3); // 3:会员卡号
            batchModel.setParaValue(cardNo);
            batchModel.setRefID("cardNo");
            getList.add(batchModel);

            GetUserBatchRequest request = new GetUserBatchRequest();
            request.setGetList(getList);

            UserBatchModel response = userApiClient.getUserBatch(request);

            if (response != null && response.getUserBatchDic() != null
                    && response.getUserBatchDic().containsKey("cardNo")) {
                UserBatchCModel cModel = response.getUserBatchDic().get("cardNo");
                if (cModel != null && cModel.getUID() != null) {
                    return cModel.getUID();
                }
            }
            return 0L;
        } catch (Exception e) {
            log.error("通过会员卡号获取用户ID异常", e);
            return 0L;
        }
    }

    /**
     * 查询付费会员信息
     */
    private APIResponse<GetVipByMobileOrCardModel> getVipInfo(Long mallID, Long userID, String openUserID) {
        try {
            // 调用付费会员服务API查询会员信息
            GetInfoByUIDRequest request = new GetInfoByUIDRequest();
            request.setMallID(mallID);
            request.setUserID(userID);

            GetInfoByUIDModel data = memberProClient.getInfoByUID(request);

            GetVipByMobileOrCardModel model = new GetVipByMobileOrCardModel();

            if (data != null) {
                // 付费会员状态: 0=Never, 1=Active, 2=Expired, 3=Frozen
                model.setMemberPlusStatus(data.getMemberPlusStatus() != null ? data.getMemberPlusStatus() : 0);
                model.setMemberPlusLevelID(data.getCardLevelID());
                model.setMemberPlusLevelName(data.getCardLevelName());
                model.setEnableTime(data.getEnableTime());
                model.setExpireTime(data.getExpireTime());
            }

            return ResponseBuilder.create(ClientCode.SUCCESS, model);
        } catch (Exception ex) {
            log.error("查询付费会员信息异常", ex);
            return ResponseBuilder.create(ClientCode.ERROR, "查询付费会员信息失败");
        }
    }

    /**
     * 上传权益发放记录
     */
    private APIResponse<Void> uploadRight(String transID, Integer grantChannel, Integer grantType,
                                          Integer privilegeID, String grantContent, Double cost,
                                          LocalDateTime grantTime, Long userID, Long mallID) {
        try {
            // 调用付费会员服务API上传权益发放记录
            UploadDataRequest request = new UploadDataRequest();
            request.setRequestID(transID);
            request.setMallID(mallID);
            request.setUserID(userID);
            request.setGrantChannel(grantChannel);
            request.setGrantType(grantType);
            if (privilegeID != null) {
                request.setPrivilegeID(privilegeID.longValue());
            }
            request.setGrantContent(grantContent);
            request.setCost(cost);
            request.setGrantTime(grantTime != null ? grantTime : LocalDateTime.now());

            Boolean success = memberProClient.privilegeRecordUploadData(request);
            if (success) {
                return ResponseBuilder.create(ClientCode.SUCCESS);
            } else {
                return ResponseBuilder.create(ClientCode.ERROR, "上传权益记录失败");
            }
        } catch (Exception ex) {
            log.error("上传权益发放记录异常", ex);
            return ResponseBuilder.create(ClientCode.OVERTIME, "权益记录调用超时");
        }
    }
}
