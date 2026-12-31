package com.jd.mallcoo.open.api.web.client.park;

import com.jd.mallcoo.open.api.web.client.park.request.*;
import com.jd.mallcoo.open.api.web.client.park.response.*;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.stereotype.Component;

import javax.annotation.Resource;
import java.util.List;
import java.util.function.Supplier;

/**
 * 车场服务API客户端封装
 */
@Component
public class ParkClient {

    private static final Logger logger = LoggerFactory.getLogger(ParkClient.class);

    @Resource
    private ParkApi parkApi;

    private <T> T execute(String methodName, Supplier<ResultVO<T>> supplier) {
        try {
            ResultVO<T> result = supplier.get();
            if (result != null && result.data != null) {
                return result.data;
            } else {
                logger.info("{} failed", methodName);
                return null;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return null;
        }
    }

    private Boolean executeVoid(String methodName, Supplier<ResultVO<Void>> supplier) {
        try {
            ResultVO<Void> result = supplier.get();
            if (result != null && result.data != null) {
                return true;
            } else {
                logger.info("{} failed", methodName);
                return false;
            }
        } catch (Exception e) {
            logger.error("{} exception", methodName, e);
            return false;
        }
    }

    public Void enterInfoNotify(EnterOrExitRequest request) {
        executeVoid("enterInfoNotify", () -> parkApi.enterInfoNotify(request));
        return null;
    }

    public Void exitInfoNotify(EnterOrExitRequest request) {
        executeVoid("exitInfoNotify", () -> parkApi.exitInfoNotify(request));
        return null;
    }

    public List<CarLocationModel> getCarLocation(CarLocationRequest request) {
        return execute("getCarLocation", () -> parkApi.getCarLocation(request));
    }

    public ParkFeeModel getParkFee(GetParkFeeRequest request) {
        return execute("getParkFee", () -> parkApi.getParkFee(request));
    }

    public PayOrderModel payOrder(PayOrderRequest request) {
        return execute("payOrder", () -> parkApi.payOrder(request));
    }

    public MemberInfoModel getMemberInfo(GetMemberInfoRequest request) {
        return execute("getMemberInfo", () -> parkApi.getMemberInfo(request));
    }

    public MemberCardNoModel getMemberCardNo(GetMemberCardNoRequest request) {
        return execute("getMemberCardNo", () -> parkApi.getMemberCardNo(request));
    }

    public MemberRightModel getMemberRight(GetMemberRightRequest request) {
        return execute("getMemberRight", () -> parkApi.getMemberRight(request));
    }

    public Void useMemberRight(UseMemberRightRequest request) {
        executeVoid("useMemberRight", () -> parkApi.useMemberRight(request));
        return null;
    }

    public List<String> getUserBindCarList(GetUserBindCarListRequest request) {
        return execute("getUserBindCarList", () -> parkApi.getUserBindCarList(request));
    }

    public OrderQueryModel orderQuery(OrderQueryRequest request) {
        return execute("orderQuery", () -> parkApi.orderQuery(request));
    }

    public DzMemberRightModel getDzMemberRight(GetDzMemberRightRequest request) {
        return execute("getDzMemberRight", () -> parkApi.getDzMemberRight(request));
    }

    public Void useDzMemberRight(UseDzMemberRightRequest request) {
        executeVoid("useDzMemberRight", () -> parkApi.useDzMemberRight(request));
        return null;
    }
}