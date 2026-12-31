package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.core.repository.mongo.zhonghuan.ShopRecommendedDishesRepository;
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ZhongHuanRecommendedDishDto;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ZhongHuanShopRecommendedDishesRequest;

import com.alibaba.fastjson.JSON;
import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.dto.xtd.greenintegral.DonationProjectDto;
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ReserveOrderDto;
import com.jd.mallcoo.custom.contract.dto.zhonghuan.ReserveParkingSpaceConfigDto;
import com.jd.mallcoo.custom.contract.request.gh.SendSmSCodeRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.CancelReserveRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ReservationEnterNotifyRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ReserveOrderListRequest;
import com.jd.mallcoo.custom.contract.request.zhonghuan.ReserveRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.SmsClinet;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.SendSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.thirdapi.request.VerSMSCodeRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.core.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.core.repository.mongo.zhonghuan.ReserveOrderRepository;
import com.jd.mallcoo.custom.core.repository.mongo.zhonghuan.ReserveParkingSpaceConfigRepository;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.zhonghuan.ReserveOrder;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Service;
import org.springframework.web.bind.annotation.RequestBody;

import javax.annotation.Resource;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2025/11/13
 */
@Service
public class ZhongHuanService extends ServiceBase {

    //region 预约车位
    @Autowired
    private ReserveParkingSpaceConfigRepository reserveParkingSpaceConfigRepository;

    @Autowired
    private ReserveOrderRepository reserveOrderRepository;

    @Autowired
    private RedisUtils redisTemplate;

    @Autowired
    private SmsClinet smsClinet;

    @Autowired
    private ClientUser clientUser;

    @Autowired
    private TrdHttpClient trdHttpClient;

    /**
     *获取配置
     * @return 返回配置信息
     */
    public BizResult<ReserveParkingSpaceConfigDto> getReserveParkingSpaceConfig(BaseMallIDRequest request){
        var  config=reserveParkingSpaceConfigRepository.getConfig(request.getMallID());
        if(config==null){
            return new BizResult<>(new ReserveParkingSpaceConfigDto());
        }
        var result=ModelConverterUtil.toVo(config,ReserveParkingSpaceConfigDto.class);
        try {
            var mallCardSettingRes = clientuser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if (mallCardSettingRes.getCode() == 1&&mallCardSettingRes.getData()!=null) {
                result.setCardTypeNames (mallCardSettingRes.getData().stream().filter(x->config.getCardTypeIds().contains(x.getId())).map(x->x.getTitle()).collect(Collectors.toList()));
                result.setCardTypeLevels (mallCardSettingRes.getData().stream().filter(x->config.getCardTypeIds().contains(x.getId())).map(x->x.getCardLevel()).collect(Collectors.toList()));
            }
        }catch (Exception ex){

        }
        //region 判断停车场的车位余额
        try   {
            var trdHttpResult = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("DzGetBookRemainPlace");
                setMallID(request.getMallID());
                setRequestObjs(new ArrayList<>());
            }});
            if (trdHttpResult.code == 1) {
                var mb_res = trdHttpResult.getFormatData(AnyInvokeBaseModel.class);
                if (mb_res != null && mb_res.getSuccess()) {
                    JSONObject jsonObject = JSON.parseObject(mb_res.getResponse());
                    String resultStr = jsonObject.getString("dzBookRemain");
                    JSONObject resultObject = JSON.parseObject(resultStr);
                    result.setBookRemainPlace(Long.valueOf(resultObject.getString("BookRemainPlace")));
                }
            }
        }  catch (Exception ex){

        }
        //endregion
        return new BizResult<>(result);
    }

    /**
     * 预约车位
     * @return
     */
    public BizResult<String> reserve(ReserveRequest request) {
        //region  获取配置
        var config = reserveParkingSpaceConfigRepository.getConfig(request.getMallID());
        if (config == null) {
            return new BizResult<>(0, "该功能未开放，请联系工作人员");
        }
        //endregion
        //region 判断验证码
        if(StringUtils.isEmpty(request.getCode())){
            return new BizResult<>(0,"请输入验证码");
        }
        VerSMSCodeRequest verSMSCodeRequest=new VerSMSCodeRequest();
        verSMSCodeRequest.setMallId(request.getMallID());
        verSMSCodeRequest.setMobile(request.getMobile());
        verSMSCodeRequest.setBusinessType("ZhongHuan-ReserveParkingSpace");
        verSMSCodeRequest.setCode(request.getCode());
        var verSMSCodeRes =smsClinet.verSMSCode(verSMSCodeRequest);
        if(verSMSCodeRes.code!=1||verSMSCodeRes.data==null){
            return new BizResult<>(0,"网络异常，请稍后重试");
        }
        if(verSMSCodeRes.data.getBizCode()!=1){
            return new BizResult<>(0,StringUtils.isEmpty(verSMSCodeRes.data.getMsg())?"网络异常，请稍后重试":verSMSCodeRes.data.getMsg());
        }
        //endregion
        //endregion
        //region  获取会员信息
        var card = getCurrUserCard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //endregion
        //region 判断卡等级是否支持
        if (!config.getCardTypeIds().contains(card.getCardTypeID().longValue())) {
            return new BizResult<>(0, "当前卡等级不支持此活动");
        }
        //endregion
        //region 判断今日有没有相同车牌的预约
        if(reserveOrderRepository.existsByPlateNo(request.getMallID(),request.getPlateNo(),request.getAppointmentTime())){
            return new BizResult<>(0,"每个车牌一天只能预约一次");
        }
        //endregion
        //region 判断当前车牌是当前账号绑定的第几个车牌
        if(config.getPlateLimitByPerson()!=null&&!config.getPlateLimitByPerson().equals(0)){
            if(reserveOrderRepository.getPlateNoCount(request.getMallID(),LoginUtil.getUserId(),request.getAppointmentTime())>=config.getPlateLimitByPerson()){
                return new BizResult<>(0,"会员单日可预约车辆已达上限");
            }
        }
        //endregion
        //region 判断停车场的车位余额
        try{
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("DzGetBookRemainPlace");
                setMallID(request.getMallID());
                setRequestObjs(new ArrayList<>());
            }});
            if (result.code == 1) {
                var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
                if (mb_res != null && mb_res.getSuccess()) {
                    JSONObject jsonObject = JSON.parseObject(mb_res.getResponse());
                    String resultStr = jsonObject.getString("dzBookRemain");
                    JSONObject resultObject = JSON.parseObject(resultStr);
                    if (Long.valueOf(resultObject.getString("BookRemainPlace")) <1) {
                        return new BizResult<>(0, "无可约车位");
                    }
                } else {
                    return new BizResult(0, mb_res.getExceptionMessage());
                }
            } else {
                return new BizResult(0, result.Message);
            }
        }catch (Exception ex){
            return new BizResult(0, "网络异常");
        }
        //endregion
        //region 初始化数据
        ReserveOrder order = new ReserveOrder();
        order.setMallid(request.getMallID());
        order.setCardNo(card.getCardNo());
        order.setMobile(request.getMobile());
        order.setParkCode(config.getParkCode());
        order.setParkName(config.getParkName());
        order.setCardTypeId(card.getCardTypeID());
        order.setCardTypeTitle(card.getCardTitle());
        order.setPlateNo(request.getPlateNo());
        order.setUserId(card.getUID());
        order.setAppointmentTime(request.getAppointmentTime());
        order.setStatus(-1);//待处理
        order.setLogs(new ArrayList<>());
        order.setOrderNo("ZZH_"+System.currentTimeMillis());
        order.setCreateTime(LocalDateTime.now());
        order.setUpdateTime(LocalDateTime.now());
        order = reserveOrderRepository.saveEntity(order);
        if (order.getId() <= 0) {
            return new BizResult<>(0, "未知的异常");
        }
        //endregion
        //region 调用第三方预约
        DateTimeFormatter formatter= DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
        try{
            ReserveOrder finalOrder = order;
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("ParkBookingplace");
                setMallID(request.getMallID());
                setRequestObjs(Arrays.asList(finalOrder.getOrderNo()+"_"+finalOrder.getId(),
                        finalOrder.getParkCode(),
                        finalOrder.getPlateNo(),
                        "","","","",config.getBookingPlaceId(),config.getBookingPlaceName(),
                        finalOrder.getCreateTime().format(formatter),
                        finalOrder.getAppointmentTime().format(formatter))
                );
            }});
            if (result.code == 1) {
                var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
                if (mb_res != null && mb_res.getSuccess()) {
                    reserveOrderRepository.update(order.getId(),0,
                            new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("创建预约订单成功");}}
                    );
                } else {
                    reserveOrderRepository.addLog(order.getId(),
                            new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("创建预约订单失败："+mb_res.getExceptionMessage());}}
                    );
                    return new BizResult(0, mb_res.getExceptionMessage());
                }
            } else {
                reserveOrderRepository.addLog(order.getId(),
                        new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("创建预约订单失败："+result.getMessage());}}
                );
                return new BizResult(0, result.Message);
            }
        }catch (Exception ex){
            reserveOrderRepository.addLog(order.getId(),
                    new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("创建预约订单异常："+ex.getMessage());}}
            );
            return new BizResult(0, "网络异常");
        }
        //endregion
        //endregion
        return new BizResult<>();
    }

    /**
     * 获取预约订单
     * @return
     */
    public  BizResult<List<ReserveOrderDto>>   getReserveOrderList(ReserveOrderListRequest request){
        var where = Criteria.where("MallID").is(request.getMallID()).and("UserId").is(LoginUtil.getUserId());
        if(request.getLastId()>0){
            where=where.and(DBConsts.ID).lt(request.getLastId());
        }
        if(request.getStatus()!=null){
            where=where.and("Status").is(request.getStatus());
        }else{
            where=where.and("Status").ne(-1);
        }
        Query query=new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        var  list=reserveOrderRepository.query(query);
        return  new BizResult<>(ModelConverterUtil.toVos(list,ReserveOrderDto.class));
    }

    /**
     *发送验证码
     * @param request
     * @return
     */
    public ResultVO sendSmSCode(SendSmSCodeRequest request){
        var redisKey = String.format("ZhongHuanReserveParkingSpace:%d_%d",request.getMallID(), LoginUtil.getUserId());
        if(!redisTemplate.getLock(redisKey,LoginUtil.getUserId(), 60000L)){
            throw new BizException(0, "操作频繁，稍后再试");
        }
        SendSMSCodeRequest smsCodeRequest=new SendSMSCodeRequest();
        smsCodeRequest.setMallId(request.getMallID());
        smsCodeRequest.setMobile(request.getMobile());
        smsCodeRequest.setBusinessType("ZhongHuan-ReserveParkingSpace");
        return  smsClinet.sendSMSCode(smsCodeRequest);
    }

    /**
     * 取消预约
     * @return
     */
    public BizResult cancelReserve(CancelReserveRequest request) {
        var order = reserveOrderRepository.getOrder(request.getOrderId());
        if (order == null || !order.getMallid().equals(request.getMallID()) || !LoginUtil.getUserId().equals(order.getUserId())) {
            throw new BizException(0, "订单不存在");
        }
        if (order.getStatus() != 0) {
            throw new BizException(0, "该订单不可取消");
        }
        try{
            ReserveOrder finalOrder = order;
            var result = trdHttpClient.Any(new AnyHttpRequest() {{
                setMethod("ParkCancelBook");
                setMallID(request.getMallID());
                setRequestObjs(Arrays.asList(finalOrder.getOrderNo()+"_"+finalOrder.getId(),
                        finalOrder.getParkCode(),
                        finalOrder.getPlateNo())
                );
            }});
            if (result.code == 1) {
                var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
                if (mb_res != null && mb_res.getSuccess()) {
                    reserveOrderRepository.update(order.getId(),3,
                            new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("取消预约订单成功");}}
                    );
                } else {
                    reserveOrderRepository.addLog(order.getId(),
                            new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("取消预约订单失败："+mb_res.getExceptionMessage());}}
                    );
                    return new BizResult(0, mb_res.getExceptionMessage());
                }
            } else {
                reserveOrderRepository.addLog(order.getId(),
                        new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("取消预约订单失败："+result.getMessage());}}
                );
                return new BizResult(0, result.Message);
            }
        }catch (Exception ex){
            reserveOrderRepository.addLog(order.getId(),
                    new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks("取消预约订单异常："+ex.getMessage());}}
            );
            return new BizResult(0, "网络异常");
        }
        return new BizResult();
    }


    /**
     * 预约车位推送
     * @return
     */
    public BizResult reservationEnterNotify(ReservationEnterNotifyRequest request){
        if(StringUtils.isEmpty(request.getOrderNo())){
            return  new BizResult(0,"参数异常");
        }
        if(request.getType()!=1&&request.getType()!=2){
            return  new BizResult(0,"参数异常");
        }
        long orderId=0;
        var orderNoArr=request.getOrderNo().split("_");
        try{
            var orderIdStr=orderNoArr[2];
            orderId=Long.valueOf(orderIdStr);
        }catch (Exception ex){

        }
        if(orderId<=0)
        {
            return  new BizResult(0,"参数异常");
        }
        var order = reserveOrderRepository.getOrder(orderId);
        if (order == null || !order.getMallid().equals(request.getMallID()) || !order.getOrderNo().equals(orderNoArr[0]+"_"+orderNoArr[1])) {
            throw new BizException(0, "订单不存在");
        }
        if (order.getStatus() != 0) {
            return new BizResult();
        }
        reserveOrderRepository.update(order.getId(),request.getType(),
                new ConciseOperateLog(){{setOperatorID(0);setOperatorName("系统");setOperatorTime(LocalDateTime.now());setRemarks(JsonUtil.obj2String(request));}},request.getTime()
        );
        return new BizResult();
    }
    //endregion


    @Autowired
    private ShopRecommendedDishesRepository shopRecommendedDishesRepository;

    public BizResult<List<ZhongHuanRecommendedDishDto>> getShopRecommendedDishesList(
            ZhongHuanShopRecommendedDishesRequest request) {
        if (request.getMallID() <= 0 || request.getShopId() <= 0) throw new BizException(0, "商场和商户不能为空");
        var entity = shopRecommendedDishesRepository.getByShop(request.getMallID(), request.getShopId());
        List<ZhongHuanRecommendedDishDto> result = new java.util.ArrayList<>();
        if (entity != null && entity.getDishes() != null) {
            for (var dish : entity.getDishes()) {
                var dto = new ZhongHuanRecommendedDishDto();
                dto.setName(dish.getName());
                dto.setImageUrl(formatImgUrl(dish.getImagePath()));
                result.add(dto);
            }
        }
        return new BizResult<>(result);
    }
}
