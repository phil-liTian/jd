package com.jd.mallcoo.open.api.web.service.bi;

import com.jd.mallcoo.open.api.web.client.ApiResponse;
import com.jd.mallcoo.open.api.web.client.bi.BIApiClient;
import com.jd.mallcoo.open.api.web.client.user.UserApiClient;
import com.jd.mallcoo.open.api.web.client.user.request.MallCardGetRequest;
import com.jd.mallcoo.open.api.web.client.user.response.MallCardModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.bi.TagListParam;
import com.jd.mallcoo.open.api.web.model.bi.UserTagModel;
import com.jd.mallcoo.open.api.web.model.bi.UserTagsParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.oauth.OAuthServiceV2;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.io.UnsupportedEncodingException;
import java.net.URLDecoder;
import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * BI User 服务
 * 通过手机号或者会员卡号获取用户的标签  访问量非常高
 */
@Slf4j
@Service
public class BIUserService {

    @Autowired
    private BIApiClient biApiClient;

    @Autowired
    private UserApiClient userApiClient;

    @Autowired
    private OAuthServiceV2 oauthService;

    /**
     * 获取用户标签 (单日600)
     * 通过手机号或者会员卡号获取用户的标签
     */
    public APIResponse<List<UserTagModel>> getUserTags(UserTagsParam param, Long mallID) {
        try {
            // 通过条件换取猫酷系统下的用户ID
            Long userID = null;

            // 通过手机号查询
            if (!StringUtils.isEmpty(param.getMobile())) {
                try {
                    MallCardGetRequest request = new MallCardGetRequest();
                    request.setMallID(mallID);
                    request.setMobile(param.getMobile());
                    request.setCardNO("");
                    request.setIsCardDegree(false);
                    request.setIsRealBonus(false);

                    MallCardModel mallCardResult = userApiClient.getMallCard(request);
                    if (mallCardResult != null) {
                        userID = mallCardResult.getUid();
                    }
                } catch (Exception ex) {
                    log.error("getUserTags - query by mobile error", ex);
                    return new APIResponse<>(ClientCode.USER_IS_NULL.getCode(), ex.getMessage(), null);
                }
            }

            // 通过会员卡号查询
            if (userID == null && !StringUtils.isEmpty(param.getMallCardNo())) {
                try {
                    MallCardGetRequest request = new MallCardGetRequest();
                    request.setMallID(mallID);
                    request.setMobile("");
                    request.setCardNO(param.getMallCardNo());
                    request.setIsCardDegree(false);
                    request.setIsRealBonus(false);

                    MallCardModel mallCardResult = userApiClient.getMallCard(request);
                    if (mallCardResult != null) {
                        userID = mallCardResult.getUid();
                    } else {
                        return new APIResponse<>(ClientCode.USER_IS_NULL.getCode(), "用户数据不存在", null);
                    }
                } catch (Exception ex) {
                    log.error("getUserTags - query by mallCardNo error", ex);
                    return new APIResponse<>(ClientCode.USER_IS_NULL.getCode(), ex.getMessage(), null);
                }
            }

            // 通过openUserID查询
            if (userID == null && !StringUtils.isEmpty(param.getOpenUserID())) {
                try {
                    // TODO: 需要实现 getOpenUserByOpenUserID 方法
                    // 这里需要调用 OAuthService 的方法来获取 OpenUser
                    // 由于原C#代码调用了 oauthService.GetOpenUserByOpenUserID，
                    // 但Java版本的OAuthService还没有实现这个方法，
                    // 所以这里暂时标记为TODO
                    log.warn("getUserTags - OpenUserID lookup not implemented yet");
                    return new APIResponse<>(ClientCode.DATA_IS_NULL.getCode(), "用户数据不存在", null);
                } catch (Exception ex) {
                    log.error("getUserTags - query by openUserID error", ex);
                    return new APIResponse<>(ClientCode.USER_IS_NULL.getCode(), ex.getMessage(), null);
                }
            }

            if (userID == null) {
                return new APIResponse<>(ClientCode.USER_IS_NULL.getCode(), ClientCode.USER_IS_NULL.getDescription(), null);
            }

            // 调用BI API获取用户标签
            BIApiClient.UserTagsRequest request = new BIApiClient.UserTagsRequest();
            request.setMallid(mallID);
            request.setUid(userID);
            request.setIsgroup(param.getIsGroup());

            ApiResponse<List<BIApiClient.UserTagResponse>> response = biApiClient.getUserTags(request);

            if (response.getCode() != ClientCode.SUCCESS.getCode()) {
                return new APIResponse<>(-1, response.getMessage(), null);
            }

            if (response.getData() == null || response.getData().isEmpty()) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL);
            }

            List<UserTagModel> data = response.getData().stream()
                    .map(x -> {
                        UserTagModel model = new UserTagModel();
                        model.setName(x.getTag_name());
                        model.setGroup(x.getTag_group());
                        model.setType(x.getTag_category());
                        return model;
                    })
                    .collect(Collectors.toList());

            return new APIResponse<>(ClientCode.SUCCESS.getCode(), response.getMessage(), data);
        } catch (Exception ex) {
            log.error("getUserTags error", ex);
            return new APIResponse<>(ClientCode.ERROR.getCode(), ex.getMessage(), null);
        }
    }

    /**
     * 给用户打标签(批量)
     */
    public APIResponse<Void> importTagsBatch(TagListParam param, Long mallID) {
        if (param == null || param.getTagList() == null || param.getTagList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
        }

        try {
            List<BIApiClient.TagRequest> tagList = new ArrayList<>();

            for (int i = 0; i < param.getTagList().size(); i++) {
                TagListParam.TagItem item = param.getTagList().get(i);

                if (StringUtils.isEmpty(item.getMobile())
                        && StringUtils.isEmpty(item.getMallCardNo())
                        && StringUtils.isEmpty(item.getOpenUserID())) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }

                if (StringUtils.isEmpty(item.getTagGroup()) || StringUtils.isEmpty(item.getTagName())) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }

                // 获取用户ID
                Long userID = getUserID(mallID, item.getMobile(), item.getMallCardNo(), item.getOpenUserID());
                if (userID == null || userID <= 0) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "第" + (i + 1) + "条用户信息异常");
                }

                BIApiClient.TagRequest tagRequest = new BIApiClient.TagRequest();
                tagRequest.setMallId(mallID);
                tagRequest.setUserId(userID);

                try {
                    tagRequest.setTagGroup(URLDecoder.decode(item.getTagGroup(), "UTF-8"));
                    tagRequest.setTagName(URLDecoder.decode(item.getTagName(), "UTF-8"));
                    tagRequest.setTagValue(item.getTagValue() != null ? URLDecoder.decode(item.getTagValue(), "UTF-8") : null);
                } catch (UnsupportedEncodingException e) {
                    log.warn("Failed to decode tag data, using original value", e);
                    tagRequest.setTagGroup(item.getTagGroup());
                    tagRequest.setTagName(item.getTagName());
                    tagRequest.setTagValue(item.getTagValue());
                }

                tagList.add(tagRequest);
            }

            biApiClient.importTagsBatch(tagList);

            return ResponseBuilder.create(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("importTagsBatch error", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    /**
     * 删除用户标签(批量)
     */
    public APIResponse<Void> deleteTagsBatch(TagListParam param, Long mallID) {
        if (param == null || param.getTagList() == null || param.getTagList().isEmpty()) {
            return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "参数异常，请正确传入必填参数");
        }

        try {
            List<BIApiClient.TagRequest> tagList = new ArrayList<>();

            for (int i = 0; i < param.getTagList().size(); i++) {
                TagListParam.TagItem item = param.getTagList().get(i);

                if (StringUtils.isEmpty(item.getMobile())
                        && StringUtils.isEmpty(item.getMallCardNo())
                        && StringUtils.isEmpty(item.getOpenUserID())) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }

                if (StringUtils.isEmpty(item.getTagGroup())) {
                    return ResponseBuilder.create(ClientCode.PARAMS_ERROR, "第" + (i + 1) + "条参数异常，请正确传入必填参数");
                }

                // 获取用户ID
                Long userID = getUserID(mallID, item.getMobile(), item.getMallCardNo(), item.getOpenUserID());
                if (userID == null || userID <= 0) {
                    return ResponseBuilder.create(ClientCode.USER_IS_NULL, "第" + (i + 1) + "条用户信息异常");
                }

                BIApiClient.TagRequest tagRequest = new BIApiClient.TagRequest();
                tagRequest.setMallId(mallID);
                tagRequest.setUserId(userID);

                try {
                    tagRequest.setTagGroup(URLDecoder.decode(item.getTagGroup(), "UTF-8"));
                    tagRequest.setTagName(item.getTagName() != null ? URLDecoder.decode(item.getTagName(), "UTF-8") : null);
                } catch (UnsupportedEncodingException e) {
                    log.warn("Failed to decode tag data, using original value", e);
                    tagRequest.setTagGroup(item.getTagGroup());
                    tagRequest.setTagName(item.getTagName());
                }

                tagList.add(tagRequest);
            }

            biApiClient.deleteTagsBatch(tagList);

            return ResponseBuilder.create(ClientCode.SUCCESS);
        } catch (Exception ex) {
            log.error("deleteTagsBatch error", ex);
            return ResponseBuilder.create(ClientCode.ERROR, ex.getMessage());
        }
    }

    /**
     * 获取用户ID
     * 通过手机号、会员卡号或OpenUserID查询用户ID
     */
    private Long getUserID(Long mallID, String mobile, String mallCardNo, String openUserID) {
        try {
            // 通过手机号查询
            if (!StringUtils.isEmpty(mobile)) {
                MallCardGetRequest request = new MallCardGetRequest();
                request.setMallID(mallID);
                request.setMobile(mobile);
                request.setCardNO("");
                request.setIsCardDegree(false);
                request.setIsRealBonus(false);

                MallCardModel result = userApiClient.getMallCard(request);
                if (result != null) {
                    return result.getUid();
                }
            }

            // 通过会员卡号查询
            if (!StringUtils.isEmpty(mallCardNo)) {
                MallCardGetRequest request = new MallCardGetRequest();
                request.setMallID(mallID);
                request.setMobile("");
                request.setCardNO(mallCardNo);
                request.setIsCardDegree(false);
                request.setIsRealBonus(false);

                MallCardModel result = userApiClient.getMallCard(request);
                if (result != null) {
                    return result.getUid();
                }
            }

            // 通过OpenUserID查询
            if (!StringUtils.isEmpty(openUserID)) {
                // TODO: 需要实现 getOpenUserByOpenUserID 方法
                log.warn("getUserID - OpenUserID lookup not implemented yet");
            }

            return null;
        } catch (Exception ex) {
            log.error("getUserID error", ex);
            return null;
        }
    }
}
