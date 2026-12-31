package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.user.response.UserBatchCModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardInfoModel;
import com.jd.mallcoo.open.api.web.model.customization.user.GetMemberCardInfoParam;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.model.user.model.GetMemberByCardNoModel;
import com.jd.mallcoo.open.api.web.model.user.model.GetMemberByMobileModel;
import com.jd.mallcoo.open.api.web.model.user.param.GetMemberByCardNoParam;
import com.jd.mallcoo.open.api.web.model.user.param.GetMemberByMobileParam;
import com.jd.mallcoo.open.api.web.service.user.UserService;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import lombok.extern.slf4j.Slf4j;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

/**
 * 会员卡服务
 */
@Slf4j
@Service
public class MemberCardService {

    @Autowired
    private UserService userService;

    /**
     * 根据手机号或者会员卡号查询对应卡等级和折扣率
     *
     * @param param  查询参数
     * @param mallID 商场ID
     * @return 会员卡信息
     */
    public APIResponse<GetMemberCardInfoModel> getMemberInfoByMobileOrMallCardNo(GetMemberCardInfoParam param, Long mallID) {
        try {
            // 根据手机号或会员卡号获取用户
            UserBatchCModel user = null;
            String mobile = null;
            String mallCardNo = null;

            if (StringUtils.isNotBlank(param.getMobile())) {
                user = userService.getUser(mallID, 2, param.getMobile());
                mobile = param.getMobile();
            } else if (StringUtils.isNotBlank(param.getMallCardNo())) {
                user = userService.getUser(mallID, 3, param.getMallCardNo());
                mallCardNo = param.getMallCardNo();
            }

            if (user == null) {
                return ResponseBuilder.create(ClientCode.USER_IS_NULL);
            }

            // 获取用户详细信息
            GetMemberCardInfoModel model = new GetMemberCardInfoModel();

            if (StringUtils.isNotBlank(mobile)) {
                GetMemberByMobileParam memberParam = new GetMemberByMobileParam();
                memberParam.setMobile(mobile);
                ResultVO<GetMemberByMobileModel> resUser = userService.getMemberByMobile(memberParam);
                if (resUser.code == null || resUser.code != ClientCode.SUCCESS.getCode() || resUser.data == null) {
                    return ResponseBuilder.create(ClientCode.FAIL, (GetMemberCardInfoModel) null, resUser.msg);
                }
                GetMemberByMobileModel userData = resUser.data;
                model.setMallCardNo(userData.getMallCardNo());
                model.setMobile(userData.getMobile());
                // TODO: 需要扩展 GetMemberByMobileModel 以支持 cardTitle, cardTypeID, discount 字段
                // model.setCardTypeName(userData.getCardTitle());
                // model.setCardTypeID(userData.getCardTypeID());
                // model.setDiscountRate(userData.getDiscount());
            } else if (StringUtils.isNotBlank(mallCardNo)) {
                GetMemberByCardNoParam memberParam = new GetMemberByCardNoParam();
                memberParam.setMallCardNo(mallCardNo);
                ResultVO<GetMemberByCardNoModel> resUser = userService.getMemberByMallCardNo(memberParam);
                if (resUser.code == null || resUser.code != ClientCode.SUCCESS.getCode() || resUser.data == null) {
                    return ResponseBuilder.create(ClientCode.FAIL, (GetMemberCardInfoModel) null, resUser.msg);
                }
                GetMemberByCardNoModel userData = resUser.data;
                model.setMallCardNo(userData.getMallCardNo());
                model.setMobile(userData.getMobile());
                // TODO: 需要扩展 GetMemberByCardNoModel 以支持 cardTitle, cardTypeID, discount 字段
                // model.setCardTypeName(userData.getCardTitle());
                // model.setCardTypeID(userData.getCardTypeID());
                // model.setDiscountRate(userData.getDiscount());
            }

            return ResponseBuilder.create(ClientCode.SUCCESS, model);

        } catch (Exception ex) {
            log.error("MemberCardService.getMemberInfoByMobileOrMallCardNo error: mallID={}", mallID, ex);
            return ResponseBuilder.create(ClientCode.ERROR, (GetMemberCardInfoModel) null, "查询失败: " + ex.getMessage());
        }
    }
}
