package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.DateTimeUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.request.hj.*;
import com.jd.mallcoo.custom.contract.response.hjpark.GetParkPromotionConfigResponse;
import com.jd.mallcoo.custom.core.client.msg2.MessageCenterClient;
import com.jd.mallcoo.custom.core.client.msg2.dto.SendMessageRequest;
import com.jd.mallcoo.custom.core.client.msg2.dto.UserAuth;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetParkFeeV2Request;
import com.jd.mallcoo.custom.core.client.parkapi.ParkAPIClient;
import com.jd.mallcoo.custom.core.client.parkapi.dto.GetUserInfoByPlateNoRequest;
import com.jd.mallcoo.custom.core.repository.mongo.hj.HJParkPromotionConfigRepository;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;

import java.time.Duration;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.util.HashMap;
import java.util.Map;
import java.util.concurrent.CompletableFuture;

@Service
@Component
public class HJParkService extends ServiceBase {

    @Autowired
    private ParkAPIClient parkAPIClient;
    @Autowired
    private ClientPark clientPark;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private MessageCenterClient messageCenterClient;
    @Autowired
    private RedisUtils redisTemplate;
    @Autowired
    private HJParkPromotionConfigRepository parkPromotionConfigRepository;

    //region 车场车位信息通知
    public BizResult<Boolean> parkingSpaceNotice(HJParkingSpaceRequest request)
    {
        try
        {
            //校验入参
            if (StringUtils.isEmpty(request.getPlateNo())){
                return new BizResult<>(2,"车牌号异常");
            }
            if (StringUtils.isEmpty(request.getSpaceNo())){
                return new BizResult<>(2,"车位号异常");
            }
            if(request.getParkingTime() == null){
                return new BizResult<>(2,"入场时间异常");
            }
            //参数中文转码
            String plateNo = java.net.URLDecoder.decode(request.getPlateNo(), "UTF-8");
            String spaceNo = java.net.URLDecoder.decode(request.getSpaceNo(), "UTF-8");
            //查询车牌绑定信息，根据车牌找到人
            var plateRequest = new GetUserInfoByPlateNoRequest();
            plateRequest.PlateNo = plateNo;
            plateRequest.MallID = request.getMallID();
            var plateInfo = parkAPIClient.getUserInfoByPlateNo(plateRequest);
            if(plateInfo.getCode() != 1 || plateInfo.getData() == null){
                return new BizResult<>(0, plateInfo.getMessage());
            }
            if(plateInfo.getData().UID <= 0){
                return new BizResult<>(0, "未查询到当前车牌绑定会员信息");
            }
            //region 加缓存 校验推送记录
            var redisKey = String.format("HuiJuParkingSpaceNotice:%d_%s_%s", request.getMallID(), request.getPlateNo(), request.getSpaceNo());
            if(redisTemplate.exists(redisKey)){
                return new BizResult<>(0,"当前用户已推送车位信息");
            }
            //endregion

            //region 发消息模板 推送消息
            try {
                CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    sendRequest.Event = "HuiJuParkingSpaceNotice";
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("SpaceNo", spaceNo);
                    parameters.put("PlateNo", plateNo);
                    parameters.put("NickName", plateInfo.getData().UserName);
                    parameters.put("ParkingTime", DateTimeUtil.getLocalDateTimeToStr(request.getParkingTime(), DateTimeUtil.DATETIME_FORMAT));
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = plateInfo.getData().UID;
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                    //加缓存
                    //记录推送，防止重复推送
                    redisTemplate.set(redisKey, plateInfo.getData().UID,60 * 60L);//一小时

                });
            }catch (Exception exception){

            }
            //endregion

            return new BizResult<>(1,"");
        }
        catch (Exception ex)
        {
            return  new BizResult<>(0,ex.getMessage());
        }

    }
    //endregion

    //region 车场车位信息通知V2

    /**
     * 1、同一天（自然日一天）车位没有发成变化不做重复推送【模板推送时段:早8-凌晨0点】
     * 2、增加了场内车接口二次判断，车位信息和出入场信息做比
     */
    public BizResult<Boolean> parkingSpaceNoticeV2(HJParkingSpaceRequest request)
    {
        try
        {
            //校验入参
            if (StringUtils.isEmpty(request.getPlateNo())){
                return new BizResult<>(2,"车牌号异常");
            }
            if (StringUtils.isEmpty(request.getSpaceNo())){
                return new BizResult<>(2,"车位号异常");
            }
            if(request.getParkingTime() == null){
                return new BizResult<>(2,"入场时间异常");
            }

            //过滤消息 【模板推送时段:早8-凌晨0点】
            // 获取当前时间
            LocalDateTime now = LocalDateTime.now();
            // 定义早上八点的时间
            LocalTime eightAM = LocalTime.of(8, 0);
            // 检查当前时间是否小于早上八点
            if (now.toLocalTime().isBefore(eightAM)) {
                return new BizResult<>(3,"当前时间小于早上八点");
            }

            //参数中文转码
            String plateNo = java.net.URLDecoder.decode(request.getPlateNo(), "UTF-8");
            String spaceNo = java.net.URLDecoder.decode(request.getSpaceNo(), "UTF-8");
            //查询车牌绑定信息，根据车牌找到人
            var plateRequest = new GetUserInfoByPlateNoRequest();
            plateRequest.PlateNo = plateNo;
            plateRequest.MallID = request.getMallID();
            var plateInfo = parkAPIClient.getUserInfoByPlateNo(plateRequest);
            if(plateInfo.getCode() != 1 || plateInfo.getData() == null){
                return new BizResult<>(0, plateInfo.getMessage());
            }
            if(plateInfo.getData().UID <= 0){
                return new BizResult<>(0, "未查询到当前车牌绑定会员信息");
            }
            //查询车辆是否入场
            var parkFeeRequest = new GetParkFeeV2Request();
            parkFeeRequest.setPlateNo(plateNo);
            parkFeeRequest.setMallId(request.getMallID());
            var parkFeeInfo = clientPark.GetParkFeeV2(parkFeeRequest);
            if(parkFeeInfo.getCode() != 1 || parkFeeInfo.getData() == null){
                return new BizResult<>(0, parkFeeInfo.getMessage());
            }
            if(StringUtils.isEmpty(parkFeeInfo.getData().getEntryTime())){
                return new BizResult<>(0, "未查询到当前车辆入场信息");
            }

            //region 加缓存 校验推送记录
            var redisKey = String.format("HuiJuParkingSpaceNoticeV2:%d_%s_%s", request.getMallID(), request.getPlateNo(), request.getSpaceNo());
            if(redisTemplate.exists(redisKey)){
                return new BizResult<>(0,"当前用户已推送车位信息");
            }
            //endregion

            //region 发消息模板 推送消息
            try {
                CompletableFuture.runAsync( () -> {
//                asyncService.asyncDo(() -> {
                    var sendRequest = new SendMessageRequest();
                    sendRequest.Module = "custombusiness";
                    sendRequest.Event = "HuiJuParkingSpaceNotice";
                    Map<String, String> parameters = new HashMap<>();
                    parameters.put("SpaceNo", spaceNo);
                    parameters.put("PlateNo", plateNo);
                    parameters.put("NickName", plateInfo.getData().UserName);
                    parameters.put("ParkingTime", DateTimeUtil.getLocalDateTimeToStr(request.getParkingTime(), DateTimeUtil.DATETIME_FORMAT));
                    sendRequest.Parameters = parameters;
                    sendRequest.MallId = request.getMallID();
                    var userAuth = new UserAuth();
                    userAuth.UserId = plateInfo.getData().UID;
                    userAuth.UserType = 1;
                    sendRequest.UserAuth = userAuth;
                    messageCenterClient.sendMessage(sendRequest);
                    //加缓存
                    //记录推送，防止重复推送
                    //ADD:同一天（自然日一天）车位没有发成变化不做重复推送【模板推送时段:早8-凌晨0点】
                    // 获取当天的 24 点，也就是第二天的 0 点
                    LocalDateTime midnight = now.toLocalDate().atTime(LocalTime.MIDNIGHT).plusDays(1);
                    // 计算当前时间到 24 点的时间差
                    Duration duration = Duration.between(now, midnight);
//                    // 获取小时和分钟
//                    long hours = duration.toHours();
//                    long minutes = duration.toMinutes() % 60;
//                    long seconds = duration.getSeconds() % 60;
//                    System.out.println("距离24点还剩下: " + hours + " 小时 " + minutes + " 分钟 " + seconds + " 秒");
                    redisTemplate.set(redisKey, plateInfo.getData().UID,duration.toSeconds());//

                });
            }catch (Exception exception){

            }
            //endregion

            return new BizResult<>(1,"");
        }
        catch (Exception ex)
        {
            return  new BizResult<>(0,ex.getMessage());
        }

    }
    //endregion


    //region 宜家荟聚 车场优惠
    public GetParkPromotionConfigResponse getPromotionConfig(BaseMallIDRequest request){

        Criteria carConfigWhere = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        var baseConfig = parkPromotionConfigRepository.queryOne(carConfigWhere);
        if(baseConfig != null){
            return ModelConverterUtil.toVo(baseConfig, GetParkPromotionConfigResponse.class);
        }
        throw new BizException(0, "暂无配置");
    }
    //endregion

}

