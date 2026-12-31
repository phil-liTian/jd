package com.jd.mallcoo.open.api.web.service.customization;

import com.jd.mallcoo.open.api.web.client.park.ParkClient;
import com.jd.mallcoo.open.api.web.client.park.request.GetDzMemberRightRequest;
import com.jd.mallcoo.open.api.web.client.park.request.UseDzMemberRightRequest;
import com.jd.mallcoo.open.api.web.client.park.response.DzMemberRightModel;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.customization.park.DzMemberRight;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.net.URLDecoder;
import java.nio.charset.StandardCharsets;

/**
 * 大悦城停车优惠服务
 */
@Slf4j
@Service
public class DzDiscountService {

    @Autowired
    private ParkClient parkClient;

    /**
     * 获取会员权益
     *
     * @param mallId   商场ID
     * @param cardNo   会员卡号
     * @param mobile   手机号
     * @param parkCode 停车场代码
     * @param plateNo  车牌号
     * @return 会员权益信息
     */
    public APIResponse<DzMemberRight> getMemberRight(Long mallId, String cardNo, String mobile,
                                                     String parkCode, String plateNo) {
        try {
            // URL解码车牌号
            String decodedPlateNo = plateNo;
            try {
                decodedPlateNo = URLDecoder.decode(plateNo, StandardCharsets.UTF_8);
            } catch (Exception e) {
                log.warn("URL decode plateNo failed: {}", plateNo);
            }

            // 构建请求
            GetDzMemberRightRequest request = new GetDzMemberRightRequest();
            request.setMallID(mallId);
            request.setCardNo(cardNo);
            request.setMobile(mobile);
            request.setParkCode(parkCode);
            request.setPlateNo(decodedPlateNo);

            // 调用停车服务API
            DzMemberRightModel data = parkClient.getDzMemberRight(request);

            if (data == null) {
                return ResponseBuilder.create(ClientCode.DATA_IS_NULL, (DzMemberRight) null);
            }

            DzMemberRight result = new DzMemberRight();
            result.setRightID(data.getRightID());
            result.setRightType(data.getRightType());
            result.setRightTime(data.getRightTime());
            result.setRightAmount(data.getRightAmount());

            return ResponseBuilder.create(ClientCode.SUCCESS, result);

        } catch (Exception ex) {
            log.error("DzDiscountService.getMemberRight error: mallId={}, cardNo={}, mobile={}, parkCode={}, plateNo={}",
                    mallId, cardNo, mobile, parkCode, plateNo, ex);
            return ResponseBuilder.create(ClientCode.ERROR, (DzMemberRight) null, "接口异常: " + ex.getMessage());
        }
    }

    /**
     * 核销会员权益
     *
     * @param mallId   商场ID
     * @param cardNo   会员卡号
     * @param mobile   手机号
     * @param rightId  权益ID
     * @param parkCode 停车场代码
     * @return 核销结果
     */
    public APIResponse<Void> useMemberRight(Long mallId, String cardNo, String mobile,
                                            String rightId, String parkCode) {
        try {
            // 构建请求
            UseDzMemberRightRequest request = new UseDzMemberRightRequest();
            request.setMallID(mallId);
            request.setCardNo(cardNo);
            request.setMobile(mobile);
            request.setRightID(rightId);
            request.setParkCode(parkCode);

            // 调用停车服务API
            parkClient.useDzMemberRight(request);

            return ResponseBuilder.success();

        } catch (Exception ex) {
            log.error("DzDiscountService.useMemberRight error: mallId={}, cardNo={}, mobile={}, rightId={}, parkCode={}",
                    mallId, cardNo, mobile, rightId, parkCode, ex);
            return ResponseBuilder.create(ClientCode.ERROR, "接口异常: " + ex.getMessage());
        }
    }
}