package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.JsonUtil;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQBindAndUnBindCarRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQGradeChangeModel;
import com.jd.mallcoo.custom.core.client.park.ClientPark;
import com.jd.mallcoo.custom.core.client.park.dto.GetPlateNoByUIDRequest;
import com.jd.mallcoo.custom.core.client.park.dto.PlateNoUserModel;
import com.jd.mallcoo.custom.core.client.thirdapi.ThirdApi;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyRequest;
import com.jd.mallcoo.custom.core.repository.mongo.xaxdg.XAXDGFixedCarRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.xadyc.FixedCar;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * @author liuxiaoqing45
 * @date 2025-08-18
 */
@Service
public class XAXDGService extends ServiceBase {

    @Autowired
    private XAXDGFixedCarRepository XAXDGFixedCarRepository;

    @Autowired
    private ClientPark clientPark;

    @Autowired
    private ThirdApi thirdApi;

    public List<String> getExtConfig(long mallId){
        var extConfig = getExtConfig(mallId, "XAXDG_liFang_FixedCar");
        if(StringUtils.isEmpty(extConfig)){
            throw new BizException(0,"未开通此功能");
        }
        try {
            return Arrays.stream(extConfig.split(",")).collect(Collectors.toList());
        }catch (Exception ex){
            throw new BizException(0,"配置错误");
        }
    }
    /**
     * 绑定车牌和解绑车牌推送
     * @param request
     * @return
     */
    public ResultVO MQBindAndUnBindCar(MQBindAndUnBindCarRequest request){
        var extConfig=getExtConfig(request.getMallId());
        //等于null,固定车新增和固定车充值
        FixedCar newFixedCar =new FixedCar();
        newFixedCar.setMallid(request.getMallId());
        newFixedCar.setCreateTime(LocalDateTime.now());
        newFixedCar.setUpdateTime(LocalDateTime.now());
        newFixedCar.setIsDel(false);
        newFixedCar.setUserId(request.getUserId());
        newFixedCar.setPlateNo(request.getPlateNo());
        var mallCard=getMallcard(new BaseUserIdRequest(request.getUserId(), request.getMallId()));
        newFixedCar.setCardTypeId(mallCard.getCardTypeID());
        if(request.getAction()==1){//添加固定车
            if(!extConfig.contains(String.valueOf(newFixedCar.getCardTypeId()))){
                newFixedCar.setStatus(-1);
                newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"绑车牌推送",LocalDateTime.now(),"当前卡等级不支持此活动")));
                XAXDGFixedCarRepository.saveEntity(newFixedCar);
                return new ResultVO(1,"当前卡等级不支持此活动");
            }else{
                newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"绑车牌推送",LocalDateTime.now(),"新增车牌")));
                newFixedCar.setStatus(0); //新增
                XAXDGFixedCarRepository.saveEntity(newFixedCar);
                var response = thirdApi.AnyMallCard(new AnyRequest() {{
                    setMallID(newFixedCar.getMallid());
                    setMethod("BatchSyncBlackCard");
                    setArgs(new ArrayList<>() {{
                        add("{\"count\":1,\"data\":[{\"act\":1,\"carCode\":\""+newFixedCar.getPlateNo()+"\"}]}");
                    }});
                }});
                XAXDGFixedCarRepository.addLogs(newFixedCar.getId(),new ConciseOperateLog(0,"调用第三方接口",LocalDateTime.now(), JsonUtil.obj2String(response)));
            }
        }else if(request.getAction()==2){//解绑
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"绑车牌推送",LocalDateTime.now(),"")));
            newFixedCar.setStatus(1); //删除
            XAXDGFixedCarRepository.saveEntity(newFixedCar);
            var response = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(newFixedCar.getMallid());
                setMethod("BatchSyncBlackCard");
                setArgs(new ArrayList<>() {{
                    add("{\"count\":1,\"data\":[{\"act\":0,\"carCode\":\""+newFixedCar.getPlateNo()+"\"}]}");
                }});
            }});
            XAXDGFixedCarRepository.addLogs(newFixedCar.getId(),new ConciseOperateLog(0,"调用第三方接口",LocalDateTime.now(),JsonUtil.obj2String(response)));
        }
        return new ResultVO();
    }

    /**
     * 卡等级变更事件
     */
    public ResultVO MQGradeChange(MQGradeChangeModel request){
        var extConfig=getExtConfig(request.MallID);
        GetPlateNoByUIDRequest plateNoByUIDRequest=new GetPlateNoByUIDRequest();
        plateNoByUIDRequest.setMallId(request.MallID);
        plateNoByUIDRequest.setUserId(request.UserID);
        var plateRes= clientPark.GetPlateNoByUID(plateNoByUIDRequest);
        if(plateRes.getCode()!=1){
            return new ResultVO(2,"获取车牌失败");
        }
        var plateNoList=plateRes.getData();
        if(CollectionUtils.isEmpty(plateNoList)){
            return new ResultVO(1,"未查询到绑定车牌");
        }
        FixedCar newFixedCar =new FixedCar();
        newFixedCar.setMallid(request.MallID);
        newFixedCar.setCreateTime(LocalDateTime.now());
        newFixedCar.setUpdateTime(LocalDateTime.now());
        newFixedCar.setIsDel(false);
        newFixedCar.setUserId(request.UserID);
        newFixedCar.setPlateNo(String.join(",",plateNoList.stream()
                .map(PlateNoUserModel::getPlateNo)
                .collect(Collectors.toList())));
        var mallCard=getMallcard(new BaseUserIdRequest(request.UserID, request.MallID));
        newFixedCar.setCardTypeId(mallCard.getCardTypeID());
        newFixedCar.setStatus(2);
        if(extConfig.contains(String.valueOf(request.CardTypeAfterID))){// 绑定
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"等级变更推送",LocalDateTime.now(),"调整后的卡等级符合："+String.valueOf(request.CardTypeAfterID))));
            XAXDGFixedCarRepository.saveEntity(newFixedCar);
            var response = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(newFixedCar.getMallid());
                setMethod("BatchSyncBlackCard");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(Map.of(
                            "count", plateNoList.size(),
                            "data", plateNoList.stream().map(item->{
                                return Map.of(
                                        "act",1,
                                        "carCode",item.getPlateNo()
                                        );
                            }).collect(Collectors.toList())
                    )));
                }});
            }});
            XAXDGFixedCarRepository.addLogs(newFixedCar.getId(),new ConciseOperateLog(0,"调用第三方接口",LocalDateTime.now(),JsonUtil.obj2String(response)));

        }else if(extConfig.contains(String.valueOf(request.CardTypeBeforeID))){//解绑
            newFixedCar.setLogs(Arrays.asList(new ConciseOperateLog(0,"等级变更推送",LocalDateTime.now(),"调整前的卡等级符合："+String.valueOf(request.CardTypeAfterID))));
            XAXDGFixedCarRepository.saveEntity(newFixedCar);
            var response = thirdApi.AnyMallCard(new AnyRequest() {{
                setMallID(newFixedCar.getMallid());
                setMethod("BatchSyncBlackCard");
                setArgs(new ArrayList<>() {{
                    add(JsonUtil.obj2String(Map.of(
                            "count", plateNoList.size(),
                            "data", plateNoList.stream().map(item->{
                                return Map.of(
                                        "act",0,
                                        "carCode",item.getPlateNo()
                                );
                            }).collect(Collectors.toList())
                    )));
                }});
            }});
            XAXDGFixedCarRepository.addLogs(newFixedCar.getId(),new ConciseOperateLog(0,"调用第三方接口",LocalDateTime.now(),JsonUtil.obj2String(response)));

        }
        return  new ResultVO();
    }
}
