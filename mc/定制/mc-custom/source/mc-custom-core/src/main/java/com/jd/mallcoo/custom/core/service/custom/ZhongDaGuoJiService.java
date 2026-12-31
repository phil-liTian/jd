package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQSendCouponRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQUseCouponRequest;
import com.jd.mallcoo.custom.core.client.coupon.ClientCoupon;
import com.jd.mallcoo.custom.core.client.coupon.dto.GetRuleListByIDRequest;
import com.jd.mallcoo.custom.core.client.coupon.dto.QuerySingleCouponParam;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.util.ArrayList;

@Service
public class ZhongDaGuoJiService  extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;
    @Resource
    private ClientCoupon clientCoupon;
    @Autowired
    private RedisUtils redisTemplate;

    public Boolean sendCoupon(MQSendCouponRequest request) {
        var hasDeal =  redisTemplate.getLock("CustomMQSwitchZDGJ:"+request.MallID+"_"+request.VCode,request.VCode,1000*60*5L);
        if(!hasDeal){
            return true;
        }

        var couponDetail = clientCoupon.GetRuleListByIDs(
                new GetRuleListByIDRequest() {{
                    RuleIDs = new ArrayList<>() {{
                        add(request.CardVoucherRuleID);
                    }};
                }}
        );
        String endsWith = getExtConfig(request.MallID, "KC_Coupon");
        if (StrUtil.isEmpty(endsWith)) {
            endsWith = "西安中大国际医院";
        }
        if (couponDetail.getCode() == 1 && couponDetail.getData() != null && !couponDetail.getData().isEmpty() && couponDetail.getData().get(0).Subtitle.endsWith(endsWith)) {
            var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                setMallID(request.MallID);
                setUserId(request.UserID);
            }}, true);
            var user = getCurrUser(new BaseUserIdRequest() {{
                setMallID(request.MallID);
                setUserId(request.UserID);
            }}, true);
            var VIPINFOResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("VIPINFO");
                setArgs(new ArrayList<>() {{
                    add(mallcard.getCardNo());
                    add(request.VCode);
                    add("2");
                }});
            }});
            if (VIPINFOResp.getCode() != 1) {
                VIPINFOResp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(request.MallID);
                    setMethod("VIPINFO");
                    setArgs(new ArrayList<>() {{
                        add(mallcard.getMobile());
                        add(request.VCode);
                        add("3");
                    }});
                }});
            }
            if (VIPINFOResp.getCode() != 1) {
                var ToVIPResp = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(request.MallID);
                    setMethod("ToVIP");
                    setArgs(new ArrayList<>() {{
                        add(request.VCode);
                        add(mallcard.getMobile());
                        add(user.getUserName());
                        add(DateTimeUtil.getLocalDateTimeToStr(user.getBirthday(), "yyyy-MM-dd"));
                        add(user.getGender_New() == 0 ? "3" : user.getGender_New() + "");
                        add(user.getIDNum());
                        add(mallcard.getCardNo());
                        add(mallcard.getCardTitle());
                        add("1");
                        add(DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), null));
                        add("会员注册");
                        add(mallcard.getCardTypeID() + "");
                    }});
                }});
            }
            return true;
        }
        return false;
    }

    public Boolean useCoupon(MQUseCouponRequest request) {
        var couponDetail = clientCoupon.GetRuleListByIDs(
                new GetRuleListByIDRequest() {{
                    RuleIDs = new ArrayList<>() {{
                        add(request.CVRID);
                    }};
                }}
        );

        String endsWith = getExtConfig(request.MallID, "KC_Coupon");
        if (StrUtil.isEmpty(endsWith)) {
            endsWith = "西安中大国际医院";
        }
        if (couponDetail.getCode() == 1 && couponDetail.getData() != null && !couponDetail.getData().isEmpty() && couponDetail.getData().get(0).Subtitle.endsWith(endsWith)) {

            var mallcard = getCurrUserCard(new BaseUserIdRequest() {{
                setMallID(request.MallID);
                setUserId(request.UserID);
            }}, true);
            var VIPINFOResp = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(request.MallID);
                setMethod("UseCoupons");
                setArgs(new ArrayList<>() {{
                    add("");
                    add(mallcard.getCardNo());
                    add(DateTimeUtil.getLocalDateTimeToStr(LocalDateTime.now(), null));
                    add(request.VCode);
                    add(request.Name);
                }});
            }});
            return true;
        }
        return false;
    }
}
