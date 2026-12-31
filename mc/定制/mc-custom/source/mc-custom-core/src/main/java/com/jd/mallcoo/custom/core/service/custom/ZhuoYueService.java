package com.jd.mallcoo.custom.core.service.custom;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.QQAD_PushRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQPayParkFeeRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQTimeOutPayRequest;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetOrderInfoRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.zhuoyue.SearchFoundRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
public class ZhuoYueService  extends ServiceBase {
    @Autowired
    private ThirdApi thirdApi;
    @Autowired
    private ClientPark clientPark;

    public Boolean payParkFee(MQPayParkFeeRequest request) {
        if ((request.PayStatus == 2 && request.ParkOrderStatus == 4) || request.IsTimeOutOrder) {
            var parkOrder = clientPark.GetOrderInfo(new GetOrderInfoRequest() {{
                setMallID(request.MallID);
                setOrderTradeNo(request.OrderTradeNo);
            }});
            if (parkOrder.getCode() == 1) {
                var freeAmount = parkOrder.getData().getParkingFee() - parkOrder.getData().getOrderPrice();
                thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("getBusinessOrderInfo");
                    setArgs(new ArrayList<>() {{
                        add(parkOrder.getData().getFeeID());//车场订单id
                        add(parkOrder.getData().getParkCode());//停车场编码
                        add(parkOrder.getData().getOrderTradeNo());//商业订单ID
                        add(request.PlateNo);//车牌号
                        add((parkOrder.getData().getParkingFee() / 100) + "");//应收费用（单位：元，精确到分）
                        add(DateTimeUtil.getLocalDateTimeToStr(request.getInTime(), null));//起始缴费时间
                        add(DateTimeUtil.getLocalDateTimeToStr(request.getInTime().plusMinutes(request.ParkingMinutes), null));//结束缴费时间
                        add(0 + "");//停车场优惠费用
                        add(DateTimeUtil.getLocalDateTimeToStr(request.gettime(), null));//支付时间
                        add(request.PayStatus == 2 ? "1" : "0");//支付状态
                        add(parkOrder.getData().getPaymentPlatformTradeNo());//微信支付凭证
                        add(StrUtil.isEmpty(parkOrder.getData().getOpenID()) ? "无小程序openid" : parkOrder.getData().getOpenID());//小程序openId
                        add((freeAmount / 100) + "");
//                        add(request.ParkOrderStatus + "");
                        add("2");
                    }});
                    setMallID(request.MallID);
                }});
            }
        }
        return true;
    }

    public Boolean payParkFee(MQTimeOutPayRequest request) {
        if (request.PayTarget == 3) {
            var parkOrder = clientPark.GetOrderInfo(new GetOrderInfoRequest() {{
                setMallID(request.MallId);
                setOrderTradeNo(request.OrderNo);
            }});
            if (parkOrder.getCode() == 1) {
                var freeAmount = parkOrder.getData().getParkingFee() - parkOrder.getData().getOrderPrice();
                thirdApi.AnyMallCard(new AnyRequest() {{
                    setMethod("getBusinessOrderInfo");
                    setArgs(new ArrayList<>() {{
                        add(parkOrder.getData().getFeeID());//车场订单id
                        add(parkOrder.getData().getParkCode());//停车场编码
                        add(parkOrder.getData().getOrderTradeNo());//商业订单ID
                        add(parkOrder.getData().getPlateNo());//车牌号
                        add((parkOrder.getData().getParkingFee() / 100) + "");//应收费用（单位：元，精确到分）
                        add(DateTimeUtil.getLocalDateTimeToStr(parkOrder.getData().getEntryTime(), null));//起始缴费时间
                        add(DateTimeUtil.getLocalDateTimeToStr(parkOrder.getData().getEntryTime().plusMinutes(parkOrder.getData().getParkingMinutes()), null));//结束缴费时间
                        add(0 + "");//停车场优惠费用
                        add(request.TimeEnd.replace("T", " "));//支付时间
                        add("1");//支付状态
                        add(request.TransactionId);//微信支付凭证
                        add(StrUtil.isEmpty(parkOrder.getData().getOpenID()) ? "无小程序openid" : parkOrder.getData().getOpenID());//小程序openId
                        add((freeAmount / 100) + "");
//                        add(parkOrder.getData().getParkOrderStatus() + "");
                        add("2");
                    }});
                    setMallID(request.MallId);
                }});
            }
        }
        return true;
    }

    public Boolean qqad_push(QQAD_PushRequest request) {
        thirdApi.AnyMallCard(new AnyRequest() {{
            setMallID(request.MallID);
            setMethod("QQAD_user_actions_add");
            setArgs(new ArrayList<>() {{
                add(request.MallID + "");
                add(request.OrderNo);
                add((request.OrderAmount.intValue() * 100) + "");
                add(request.GdtVid);
                add(request.OpenID);
                add(request.AppID);
            }});
        }});
        return true;
    }

    //region 搜索发现
    @Autowired
    private  SearchFoundRepository searchFoundRepository;

    /**
     * 获取搜索发现列表
     * @param request
     * @return
     */
    public BizResult getSearchFoundList(BaseMallIDRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("Status").is(1);
        ISortFunction sort= x->x.with(Sort.by(Sort.Direction.DESC, "Rank"))
                .with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        var result= searchFoundRepository.query(new Query(where),sort);
        return new BizResult(result);
    }
    //endregion
}
