package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.date.DateTime;
import cn.hutool.core.date.LocalDateTimeUtil;
import com.alibaba.fastjson.JSON;
import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUserLogin;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardModel;
import com.jd.mallcoo.custom.contract.dto.wuyue.*;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.custom.dto.CustomBaseResponse;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigDto;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.mall.MallClient;
import com.jd.mallcoo.custom.core.client.mall.dto.*;
import com.jd.mallcoo.custom.core.client.thirdapi.response.AnyResponse;
import com.jd.mallcoo.custom.core.client.thirdapi.response.ApiResult;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue.MemberSystemBaseOutput;
import com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue.MobilePhonesQueryModel;
import com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue.WyOAAccessTokenModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.wuyue.WYComponentConfigRepository;
import com.jd.mallcoo.custom.core.repository.mongo.wuyue.WYLoginUserRecordRepository;
import com.jd.mallcoo.custom.core.repository.mongo.wuyue.WYLoginUserSyncRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYLoginUserRecord;
import com.jd.mallcoo.custom.pojo.mongo.custom.wuyue.WYLoginUserSync;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * @author liupeng
 * @date 2022/1/7, 0007 16:05
 */
@Service
public class WYService extends ServiceBase {

    @Autowired
    private WYComponentConfigRepository wyComponentConfigRepository;

    @Autowired
    private WYLoginUserSyncRepository wyLoginUserSyncRepository;

    @Autowired
    private WYLoginUserRecordRepository wyLoginUserRecordRepository;

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private MallClient mallClient;

    @Autowired
    private CustomClient customClient;

    @Autowired
    private TrdHttpClient trdHttpClient;

    @Autowired
    private ThirdApi thirdApi;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private AsyncService asyncService;

    public WYComponentConfigResponse getComponentConfigByType(WYComponentConfigRequest request) {
        var config = wyComponentConfigRepository.getComponentConfigByType(request.getMallID(), request.getComponentType());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        WYComponentConfigResponse result = ModelConverterUtil.toVo(config, WYComponentConfigResponse.class);
        return result;
    }

    public List<WYComponentConfigResponse> getComponentConfigByMallID(WYComponentConfigRequest request) {
        var config = wyComponentConfigRepository.getComponentConfigList(request.getMallID());
        if (config == null) {
            throw new BizException(0, "未找到配置信息");
        }
        List<WYComponentConfigResponse> result = ModelConverterUtil.toVos(config, WYComponentConfigResponse.class);
        return result;
    }

    /**
     * 吾悦员工卡设置
     *
     * @param request
     * @return
     */
    public BizResult employeeSet(MQOpenOrBindingMallCardModel request) {
        String wy_cache_key = "WYMalls_MallIDList";
        List<Long> mids = (List<Long>) redisTemplate.get(wy_cache_key);
        if (mids == null) {
            mids = new ArrayList<>();
            CustomBaseResponse<GetMallExtentionConfigDto> getMallExtentionConfigDtoCustomBaseResponse = customClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000L, wy_cache_key));
            if (getMallExtentionConfigDtoCustomBaseResponse.getCode() != 1 || getMallExtentionConfigDtoCustomBaseResponse.getData() == null) {
                return new BizResult<>();
            }
            List<Long> cnf_mids = Arrays.stream(getMallExtentionConfigDtoCustomBaseResponse.getData().getConfigValue().split(",")).map(e -> Long.parseLong(e))
                    .collect(Collectors.toList());
            mids.addAll(cnf_mids);
            // 集团商场
            getMallExtentionConfigDtoCustomBaseResponse = customClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(10000L, wy_cache_key + "_GroupID"));
            if (getMallExtentionConfigDtoCustomBaseResponse.getCode() == 1 && getMallExtentionConfigDtoCustomBaseResponse.getData() != null) {
                String configValue = getMallExtentionConfigDtoCustomBaseResponse.getData().getConfigValue();
                if (StringUtils.isNotBlank(configValue)) {
                    GetMallInfoListRequest getMallInfoListRequest = new GetMallInfoListRequest();
                    getMallInfoListRequest.setGroupID(Long.parseLong(configValue));
                    ResponseModel<List<MallInfoSimModel>> listResponseModel = mallClient.GetMallInfoList(getMallInfoListRequest);
                    if (listResponseModel.getCode() == 1 && listResponseModel.getData() != null) {
                        List<Long> group_mids = listResponseModel.getData().stream().map(e -> e.MallID).collect(Collectors.toList());
                        mids.addAll(group_mids);
                    }
                }
            }
            redisTemplate.set(wy_cache_key, mids, 1800L);
        }
        if (mids.contains(request.MallID) && isEmployee(request.Mobile)) {
            UserBaseResponse<List<MemberCardConfigModel>> memberCardConfigRes = clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.MallID));
            if (memberCardConfigRes.getCode() == 1 && memberCardConfigRes.getData() != null) {
                Optional<MemberCardConfigModel> innerCardConfig = memberCardConfigRes.getData().stream().filter(e -> e.getTitle().contains("内部员工卡")).findFirst();
                innerCardConfig.ifPresent(memberCardConfigModel -> updateMemberCardLevel(request.MallID, request.UID, memberCardConfigModel.getId()));
            }
        }
        return new BizResult<>();
    }

    public void updateMemberCardLevel(Long mid, Long uid, Long cardCnfId) {
        UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
        updateMallCardRequest.setMallId(mid);
        updateMallCardRequest.setuId(uid);
        Map<String, String> updateDic = new HashMap<>();
        updateDic.put("MemberCardConfigID", cardCnfId.toString());
        updateMallCardRequest.setUpdateDic(updateDic);
        clientUser.updateMallCard(updateMallCardRequest);
    }

    public Boolean isEmployee(String mobile) {
        String wy_member_system_token = "WY_Member_System_Token";
        String token = (String) redisTemplate.get(wy_member_system_token);
        if (StringUtils.isBlank(token)) {
            ApiResult getMemberSysToken = trdHttpClient.Any(new AnyHttpRequest(777L, "GetMemberSysToken", new ArrayList<>()));
            if (getMemberSysToken.getCode() == 1) {
                var tk_res = getMemberSysToken.getFormatData(AnyInvokeBaseModel.class);
                if (tk_res != null && tk_res.getSuccess()) {
                    var token_res = JsonUtil.parseObject(tk_res.getResponse(), new TypeReference<MemberSystemBaseOutput<WyOAAccessTokenModel>>() {
                    });
                    token = token_res.getData().getAccessToken();
                    redisTemplate.set(wy_member_system_token, token, token_res.getData().getExpire() - 200);
                }
            }
        }
        if (!StringUtils.isBlank(token)) {
            // 获取员工身份
            ArrayList<String> param = new ArrayList<>();
            param.add("Bearer " + token);
            param.add(mobile);
            ApiResult phoneQueryRel = trdHttpClient.Any(new AnyHttpRequest(777L, "MobilePhonesQuery", param));
            if (phoneQueryRel.getCode() == 1) {
                var mb_res = phoneQueryRel.getFormatData(AnyInvokeBaseModel.class);
                if (mb_res != null && mb_res.getSuccess()) {
                    var mb_obj_res = JsonUtil.parseObject(mb_res.getResponse(), new TypeReference<MemberSystemBaseOutput<List<MobilePhonesQueryModel>>>() {
                    });
                    List<MobilePhonesQueryModel> mobilePhonesQueryModels = mb_obj_res.getData();
                    if (mobilePhonesQueryModels != null && mobilePhonesQueryModels.stream().filter(e -> e.getEmployeeType() == 0).count() > 0) {
                        return true;
                    }
                }
            }
        }
        return false;
    }

    /**
     * 新增意见反馈
     *
     * @param request
     * @return
     */
    public BizResult addFeedback(AddFeedbackRequest request) {
        // 查询商场
        var mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(request.getMallID()));
        if (mall_res.getCode() != 1 || mall_res.getData() == null) {
            return BizResultUtil.fail("商场无效");
        }

        if (StringUtils.isBlank(mall_res.getData().MainID)) {
            return BizResultUtil.fail("商场主数据未维护");
        }
        request.setUserId(LoginUtil.getUserId());

        List<XCAttachFileModel> attachFiles = new ArrayList<XCAttachFileModel>();
        if (request.getPhotos() != null) {
            attachFiles = request.getPhotos().stream()
                    .map(e -> new XCAttachFileModel(e.substring(e.lastIndexOf('/') + 1), e, "KHTS_JC"))
                    .collect(Collectors.toList());
        }
        var params = new ArrayList<String>();
        params.add(mall_res.getData().MainID);

        // 当前登录人
        var card_res = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId()));
        if (card_res.getCode() == 1) {
            params.add(card_res.getData().getMobile());
            params.add(card_res.getData().getCardNo());
        } else {
            params.add("");
            params.add("");
        }

        //  用户信息
        var user_res = clientUser.getUser(new GetUserRequest(request.getMallID(), request.getUserId()));
        params.add(user_res.getData().getNickName());
        params.add(user_res.getData().getUserName());
        params.add(request.getContent());
        if (StringUtils.isBlank(request.getContact())) {
            request.setContact(user_res.getData().getMobile());
        }
        params.add(request.getContact());
        params.add(user_res.getData().getMobile());
        params.add(JsonUtil.serialize(attachFiles).replaceAll("\"", "\\\\\""));
        if (StringUtils.isBlank(request.getBackType())) {
            request.setBackType("10");
        }
        params.add(request.getBackType());
        AnyResponse new_rel = thirdApi.AnyMallCard(new AnyRequest("NewCustomerComplaints", params, 12067));
        if (new_rel.getCode() == 1) {
            return BizResultUtil.success();
        }
        return BizResultUtil.fail(new_rel.getMessage());
    }

    /**
     * 客户反馈列表
     *
     * @param request
     * @return
     */
    public List<FeedbackModel> feedbackList(BaseMallIDRequest request) {
        // 查询商场
        var mall_res = mallClient.GetMallInfo(new GetMallInfoRequest(request.getMallID()));
        if (mall_res.getCode() != 1 || mall_res.getData() == null) {
            return new ArrayList<>();
        }

        if (StringUtils.isBlank(mall_res.getData().MainID)) {
            return new ArrayList<>();
        }

        // 当前登录人
        var user_res = clientUser.getUser(new GetUserRequest(request.getMallID(), LoginUtil.getUserId()));
        if (user_res.getCode() != 1)
            return new ArrayList<>();
        var params = new ArrayList<String>();
        params.add(mall_res.getData().MainID);
        params.add(user_res.getData().getMobile());

        AnyResponse new_rel = thirdApi.AnyMallCard(new AnyRequest("QueryCustomerComplaints", params, 12067));
        if (new_rel.getCode() == 1) {
            List<FeedbackModel> feedbackModels = JSON.parseArray(JSON.parse(new_rel.getData()).toString(), FeedbackModel.class);
            // 新增排序
            return feedbackModels.stream().sorted(Comparator.comparing(FeedbackModel::getZtjtm).reversed()).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }

    public BizResult feedbackComment(FeedbackCommentRequest request) {
        var params = new ArrayList<String>();
        params.add(request.getZsqno().toString());
        params.add(request.getZpjpf().toString());
        params.add(DateTimeUtil.formatDateTime(DateTime.now()));
        params.add(request.getZpjnr() == null ? "" : request.getZpjnr());

        AnyResponse new_rel = thirdApi.AnyMallCard(new AnyRequest("CustomerComplaintsComment", params, 12067));
        if (new_rel.getCode() == 1) {
            return BizResultUtil.success();
        }
        return BizResultUtil.fail(new_rel.getMessage());
    }

    /**
     * 用户登录事件 用于同步给第三方信息
     *
     * @param request
     * @return
     */
    public BizResult userLogin(MQUserLogin request) {

        // 查询商场
        ResponseModel<MallInfoModel> mallInfoRes = mallClient.GetMallInfo(new GetMallInfoRequest(request.MallID));
        if (mallInfoRes.getCode() != 1) {
            return BizResultUtil.fail(mallInfoRes.getMessage());
        }
        // 判断是否是吾悦集团
        /*if (mallInfoRes.getData().GroupID == null || mallInfoRes.getData().GroupID != 625) {
            return BizResultUtil.fail("非吾悦业务");
        }*/

        // 获取微信用户信息（unionid）
        var wxUserInfo = clientUser.getWxUserInfo(new GetUserSNSInfoRequest(request.MallID, request.UserID, 3));
        if (wxUserInfo.getCode() != 1 || wxUserInfo.getData() == null) {
            return BizResultUtil.fail(wxUserInfo.getMessage());
        }

        // 检查微信用户信息是否包含Unionid
        if (StringUtils.isBlank(wxUserInfo.getData().Unionid) || wxUserInfo.getData().Unionid.length() < 10) {
            return BizResultUtil.fail("用户unionid为空");
        }
        // 获取openid
        var snsInfo = clientUser.getUserSNSInfo(new GetUserSNSInfoRequest(request.MallID, request.UserID, 3));

        if (snsInfo.getCode() != 1 || snsInfo.getData() == null) {
            return BizResultUtil.fail(snsInfo.getMessage());
        }
        if (StringUtils.isBlank(snsInfo.getData().WxMiniOpenID)) {
            return BizResultUtil.fail("用户小程序openid为空");
        }

        // 获取用户卡信息
        UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(new GetMallCardRequest(request.MallID, request.UserID));
        if (mallCardRes.getCode() != 1) {
            return BizResultUtil.fail(mallCardRes.getMessage());
        }
        WYLoginUserSync wyLoginUserSync = new WYLoginUserSync();
        wyLoginUserSync.setUnionid(wxUserInfo.getData().Unionid);
        wyLoginUserSync.setWxMiniOpenID(snsInfo.getData().WxMiniOpenID);
        wyLoginUserSync.setApplyTime(LocalDateTimeUtil.formatNormal(mallCardRes.getData().getApplyTime()));
        wyLoginUserSync.setMallName(mallInfoRes.getData().MallName);
        wyLoginUserSync.setCardTitle(mallCardRes.getData().getCardTitle());
        wyLoginUserSync.setOpenID(snsInfo.getData().OpenID);
        wyLoginUserSync.setMallid(mallInfoRes.getData().MallID);
        wyLoginUserSync.setCreateTime(LocalDateTime.now());
        wyLoginUserSync.setUpdateTime(LocalDateTime.now());
        wyLoginUserSync.setIsDel(false);
        // 同步至第三方
        var result = thirdApi.AnyMallCard(new AnyRequest("SyncLoginUser", new ArrayList<>() {
            {
                add(wyLoginUserSync.getWxMiniOpenID());
                add(wyLoginUserSync.getUnionid());
                add(wyLoginUserSync.getApplyTime());
                add(wyLoginUserSync.getMallName());
                add(wyLoginUserSync.getCardTitle());
                add(wyLoginUserSync.getMallid() + "");
                add(wyLoginUserSync.getOpenID());
            }
        }, 12067));
        if (result.getCode() != 1) {
            wyLoginUserSyncRepository.saveEntity(wyLoginUserSync);
            return BizResultUtil.fail(result.getMessage());
        }
        return BizResultUtil.success();
    }

    public BizResult userLoginAsync(MQUserLogin request) {
        asyncService.asyncDo(() -> {
            userLogin(request);
        });
        return BizResultUtil.success();
    }

    public BizResult userLoginRetry() {
        asyncService.asyncDo(() -> {
            var query = new Query(Criteria.where("IsDel").is(false));
            query.skip(0);
            query.limit(20);
            List<WYLoginUserSync> loginUsers = wyLoginUserSyncRepository.query(query);
            for (var wyLoginUserSync : loginUsers) {
                if (StringUtils.isBlank(wyLoginUserSync.getOpenID())) {
                    if (wyLoginUserSync.getUserId() == null || wyLoginUserSync.getUserId() == 0) {
                        wyLoginUserSyncRepository.getTemplate().remove(new Query(Criteria.where(DBConsts.ID)
                                .is(wyLoginUserSync.getId())), WYLoginUserSync.class);
                        continue;
                    }
                    // 获取openid
                    var snsInfo = clientUser.getUserSNSInfo(new
                            GetUserSNSInfoRequest(wyLoginUserSync.getMallid(), wyLoginUserSync.getUserId(),
                            3));
                    if (snsInfo.getCode() != 1 || snsInfo.getData() == null
                            || StringUtils.isBlank(snsInfo.getData().OpenID)) {
                        wyLoginUserSyncRepository.getTemplate().remove(new Query(Criteria.where(DBConsts.ID)
                                .is(wyLoginUserSync.getId())), WYLoginUserSync.class);
                        continue;
                    }
                    wyLoginUserSync.setOpenID(snsInfo.getData().OpenID);
                }


                var result = thirdApi.AnyMallCard(new AnyRequest("SyncLoginUser", new ArrayList<>() {
                    {
                        add(wyLoginUserSync.getWxMiniOpenID());
                        add(wyLoginUserSync.getUnionid());
                        add(wyLoginUserSync.getApplyTime());
                        add(wyLoginUserSync.getMallName());
                        add(wyLoginUserSync.getCardTitle());
                        add(wyLoginUserSync.getMallid() + "");
                        add(wyLoginUserSync.getOpenID());
                    }
                }, 12067));
                if (result.getCode() == 1) {
                    wyLoginUserSyncRepository.getTemplate().remove(new Query(Criteria.where(DBConsts.ID)
                            .is(wyLoginUserSync.getId())), WYLoginUserSync.class);
                }
            }
        });
        
        return BizResultUtil.success();
    }

    /**
     * 同步用户信息
     *
     * @param request
     * @return
     */
    public BizResult syncWyUser(SyncWyUserRequest request) {
        // 检查微信用户信息是否包含Unionid
        if (StringUtils.isBlank(request.getUnionid()) || request.getUnionid().length() < 10) {
            return BizResultUtil.fail("用户unionid为空");
        }

        if (StringUtils.isBlank(request.getWxMiniOpenID())) {
            return BizResultUtil.fail("用户小程序openid为空");
        }

        // 获取openid
        var snsInfo = clientUser.getUserSNSInfo(new GetUserSNSInfoRequest(request.getMallID(), request.getUserId(), 3));

        if (snsInfo.getCode() != 1 || snsInfo.getData() == null) {
            return BizResultUtil.fail(snsInfo.getMessage());
        }

        // 获取用户卡信息
        UserBaseResponse<GetMallCardResponse> mallCardRes = clientUser.getMallCard(new GetMallCardRequest(request.getMallID(), request.getUserId()));
        if (mallCardRes.getCode() != 1) {
            return BizResultUtil.fail(mallCardRes.getMessage());
        }

        // 查询商场
        ResponseModel<MallInfoModel> mallInfoRes = mallClient.GetMallInfo(new GetMallInfoRequest(mallCardRes.getData().getMallID()));
        if (mallInfoRes.getCode() != 1) {
            return BizResultUtil.fail(mallInfoRes.getMessage());
        }

        WYLoginUserSync wyLoginUserSync = new WYLoginUserSync();
        wyLoginUserSync.setUnionid(request.getUnionid());
        wyLoginUserSync.setWxMiniOpenID(request.getWxMiniOpenID());
        wyLoginUserSync.setApplyTime(LocalDateTimeUtil.formatNormal(mallCardRes.getData().getApplyTime()));
        wyLoginUserSync.setMallName(mallInfoRes.getData().MallName);
        wyLoginUserSync.setCardTitle(mallCardRes.getData().getCardTitle());
        wyLoginUserSync.setOpenID(snsInfo.getData().OpenID);
        wyLoginUserSync.setMallid(mallCardRes.getData().getMallID());
        wyLoginUserSync.setCreateTime(LocalDateTime.now());
        wyLoginUserSync.setUpdateTime(LocalDateTime.now());
        wyLoginUserSync.setIsDel(false);
        wyLoginUserSync.setUserId(mallCardRes.getData().getUID());

        // 记录同步日志
        WYLoginUserRecord record = new WYLoginUserRecord();
        record.LoadInitData(wyLoginUserSync);
        record.setMobile(mallCardRes.getData().getMobile());
        record.setCardNo(mallCardRes.getData().getCardNo());
        record.setCardTypeId(mallCardRes.getData().getCardTypeID());
        wyLoginUserRecordRepository.saveEntity(record);

        // 同步至第三方
        var result = thirdApi.AnyMallCard(new AnyRequest("SyncLoginUser", new ArrayList<>() {
            {
                add(wyLoginUserSync.getWxMiniOpenID());
                add(wyLoginUserSync.getUnionid());
                add(wyLoginUserSync.getApplyTime());
                add(wyLoginUserSync.getMallName());
                add(wyLoginUserSync.getCardTitle());
                add(wyLoginUserSync.getMallid() + "");
                add(wyLoginUserSync.getOpenID());
            }
        }, 12067));
        if (result.getCode() != 1) {
            wyLoginUserSyncRepository.saveEntity(wyLoginUserSync);
            return BizResultUtil.fail(result.getMessage());
        }
        return BizResultUtil.success();
    }
}
