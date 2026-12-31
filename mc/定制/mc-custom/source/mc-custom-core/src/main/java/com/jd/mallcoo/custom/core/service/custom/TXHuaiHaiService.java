package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.*;
import com.jd.mallcoo.custom.common.utils.otm.ObjToMapUtils;
import com.jd.mallcoo.custom.contract.request.brand.BrandBaseRequest;
import com.jd.mallcoo.custom.contract.request.brand.ExchangeRequest;
import com.jd.mallcoo.custom.contract.request.brand.GetInfoRequest;
import com.jd.mallcoo.custom.contract.request.brand.RegisterRequest;
import com.jd.mallcoo.custom.contract.response.brand.ExchangeResponse;
import com.jd.mallcoo.custom.contract.response.brand.GetInfoResponse;
import com.jd.mallcoo.custom.contract.response.brand.RegisterResponse;
import com.jd.mallcoo.custom.contract.response.brand.StoreDto;
import com.jd.mallcoo.custom.core.client.custom.dto.GetMallExtentionConfigRequest;
import com.jd.mallcoo.custom.core.client.user.ClientUser;
import com.jd.mallcoo.custom.core.client.user.UserBaseResponse;
import com.jd.mallcoo.custom.core.client.user.dto.*;
import com.jd.mallcoo.custom.core.repository.mongo.OrderConciseOperateLogRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.ConciseOperateLog;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;
import java.util.concurrent.Executors;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.TimeUnit;
import java.time.LocalDateTime;
import java.util.*;

@Service
public class TXHuaiHaiService extends ServiceBase {

    private static final long ExConfigMallID = 10000L;
    private static final String ExConfigKey_APIConfigDic = "TX_HuaiHai_APIConfig";

    @Autowired
    private ClientUser clientUser;
    @Autowired
    private OrderConciseOperateLogRepository operateLogRepository;

    //region service api
    public BizResult<RegisterResponse> vipRegister(BrandBaseRequest request) {

        var checkRes = checkParams(request);
        if(checkRes.bizCode != 1){
            var log = new ConciseOperateLog(checkRes.bizCode, checkRes.msg, LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(ExConfigMallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(checkRes.bizCode, checkRes.msg);
        }

        var mallID = checkRes.getData();
        var bizContent = JsonUtil.string2Obj(request.getBiz_content(), RegisterRequest.class);
        if(StringUtils.isEmpty(bizContent.getMobile())){
            var log = new ConciseOperateLog(40001, "缺少参数", LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(40001, "缺少参数");
        }

        //todo 先查询会员
        //region 获取用户
        var cardRes = clientUser.getMallCard(new GetMallCardRequest(mallID,0, null, bizContent.getMobile()));
        if(cardRes.getCode() == 1){
            var cardInfoData = cardRes.getData();
            var result = new RegisterResponse();
            result.setLevelName(cardInfoData.getCardTitle());
            result.setMobile(cardInfoData.getMobile());
            result.setName(cardInfoData.getUserName());
            result.setRegisterTime(DateTimeUtil.getLocalDateTimeToStr(cardInfoData.getApplyTime(), ""));
            result.setScore((float) cardInfoData.getBonus());
            result.setVipId(cardInfoData.getCardNo());
            result.setExpireTime("");

            var log = new ConciseOperateLog(10000, "成功", LocalDateTime.now(), String.format("高德云台-注册接口-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            var responseBizResult = new BizResult<RegisterResponse>();
            responseBizResult.setBizCode(10000);
            responseBizResult.setData(result);
            responseBizResult.setMsg("success");
            return responseBizResult;
        }
        //endregion


        try {
            Map<String, String> map = new HashMap<>();
            map.put("NickName", bizContent.getName());
            map.put("UserName", bizContent.getName());
            PostMallCardRequest postMallCardRequest = new PostMallCardRequest();
            postMallCardRequest.setUserInfo(JsonUtil.obj2String(map));
            MallCardPostCModel mallCardPostCModel = new MallCardPostCModel();
            mallCardPostCModel.setMallID(mallID);
            mallCardPostCModel.setMobile(bizContent.getMobile());
            mallCardPostCModel.setDataSource(11);
            mallCardPostCModel.setBusinessSourceID(28902); //【TX淮海】高德云台注册

            var mapBusinessSourceData = new HashMap<>();
            mapBusinessSourceData.put("channel", bizContent.getChannel());
            mapBusinessSourceData.put("source", bizContent.getSource());
            mallCardPostCModel.setBusinessSourceData(JsonUtil.obj2String(mapBusinessSourceData));

            postMallCardRequest.setMallCardPostCModel(mallCardPostCModel);
            UserBaseResponse<UserLoginCModel> response = clientUser.postMallCard(postMallCardRequest);
            if (response == null) {
                var log = new ConciseOperateLog(40004, "业务处理失败", LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                return BizResultUtil.fail(40004, "业务处理失败");
            }
            if (response.getCode() != 1) {
                if(response.getCode() == 307){
                    var log = new ConciseOperateLog(20002, response.getMessage(), LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
                    operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                    return BizResultUtil.fail(20002, "该手机号已存在会员信息，请勿重复注册");
                }

                var log = new ConciseOperateLog(40004, response.getMessage(), LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                return BizResultUtil.fail(40004, response.getMessage());
            }
            var result = new RegisterResponse();
            result.setMobile(bizContent.getMobile());
            var log = new ConciseOperateLog(10000, "成功", LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            try {
                Thread.sleep(2000);
            } catch (InterruptedException e) {
                throw new RuntimeException(e);
            }

            //region 获取用户
            var queryCardRes = clientUser.getMallCard(new GetMallCardRequest(mallID,0, null, bizContent.getMobile()));
            if(queryCardRes.getCode() == 1){
                var cardInfoData = queryCardRes.getData();
                var queryResult = new RegisterResponse();
                queryResult.setLevelName(cardInfoData.getCardTitle());
                queryResult.setMobile(cardInfoData.getMobile());
                queryResult.setName(cardInfoData.getUserName());
                queryResult.setRegisterTime(DateTimeUtil.getLocalDateTimeToStr(cardInfoData.getApplyTime(), ""));
                queryResult.setScore((float) cardInfoData.getBonus());
                queryResult.setVipId(cardInfoData.getCardNo());
                queryResult.setExpireTime("");

                var log1 = new ConciseOperateLog(10000, "成功", LocalDateTime.now(), String.format("高德云台-注册接口-查询会员信息入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log1);

                var responseBizResult = new BizResult<RegisterResponse>();
                responseBizResult.setBizCode(10000);
                responseBizResult.setData(queryResult);
                responseBizResult.setMsg("success");
                return responseBizResult;
            }

            if(queryCardRes.getCode() == 403){
                var log2 = new ConciseOperateLog(20001, queryCardRes.getMessage(), LocalDateTime.now(), String.format("高德云台-注册接口-查询会员信息入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log2);

                return new BizResult(20001, queryCardRes.getMessage());
            }

            var log3 = new ConciseOperateLog(queryCardRes.getCode(), queryCardRes.getMessage(), LocalDateTime.now(), String.format("高德云台-注册接口-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log3);

            return new BizResult(queryCardRes.getCode(),queryCardRes.getMessage());

            //endregion

//            var responseBizResult = new BizResult<RegisterResponse>();
//            responseBizResult.setBizCode(10000);
//            responseBizResult.setData(result);
//            responseBizResult.setMsg("success");
//            return responseBizResult;

        } catch (Exception exception){
            var log = new ConciseOperateLog(40004, "业务处理失败", LocalDateTime.now(), String.format("高德云台-注册会员入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(40004, "业务处理失败");

        }

    }

    /**
     * 积分变更
     */
    public BizResult<ExchangeResponse> vipExchange(BrandBaseRequest request) {

        var checkRes = checkParams(request);
        if(checkRes.bizCode != 1){
            var log = new ConciseOperateLog(checkRes.bizCode, checkRes.msg, LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(ExConfigMallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(checkRes.bizCode, checkRes.msg);
        }

        var mallID = checkRes.getData();
        var bizContent = JsonUtil.string2Obj(request.getBiz_content(), ExchangeRequest.class);
        if(StringUtils.isEmpty(bizContent.getVipId())){
            var log = new ConciseOperateLog(40001, "缺少参数", LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return new BizResult(40001, "缺少参数");
        }

        try {
            //查询 会员信息
            //region 获取用户
            var cardRes=clientUser.getMallCard(new GetMallCardRequest(mallID,0, bizContent.getVipId(), null));
            if(cardRes.getCode()!=1){
                var log = new ConciseOperateLog(cardRes.getCode(), cardRes.getMessage(), LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                return new BizResult(cardRes.getCode(),cardRes.getMessage());
            }
            //endregion

            //region 扣减积分

            BonusPostRequest bonusPost = new BonusPostRequest();
            bonusPost.setBonus(-bizContent.getScoreAmount());
            bonusPost.setBonusAction(2000);
            bonusPost.setBonusTime(LocalDateTime.now());
            bonusPost.setCreatorID(cardRes.getData().getUID());
            bonusPost.setCreator("");
            bonusPost.setMallID(mallID);
            bonusPost.setReason(bizContent.getReason());
            bonusPost.setUserID(cardRes.getData().getUID());
            bonusPost.setCost(0);
            bonusPost.setPwd("");
            bonusPost.setRefID(bizContent.getRequestId());

            var bonusResult = clientUser.ModifyVipBonus(bonusPost);
            if (bonusResult.getCode() != 1) {
                var log = new ConciseOperateLog(40004, bonusResult.getMessage(), LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                return BizResultUtil.fail(40004, bonusResult.getMessage());
            }

            var result = new ExchangeResponse();
            result.setScoreBalance((float) bonusResult.getData().getBonus());
            result.setVipId(bizContent.getVipId());
            result.setOrderId(bizContent.getOutOrderId());

            var log = new ConciseOperateLog(10000, "成功", LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            var responseBizResult = new BizResult<ExchangeResponse>();
            responseBizResult.setBizCode(10000);
            responseBizResult.setData(result);
            responseBizResult.setMsg("success");
            return responseBizResult;

//            return BizResultUtil.success(result);

            //endregion

        } catch (Exception exception){
            var log = new ConciseOperateLog(40004, "业务处理失败", LocalDateTime.now(), String.format("高德云台-积分变更入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(40004, "业务处理失败");

        }

    }

    /**
     * 查询会员信息
     */
    public BizResult<GetInfoResponse> vipGetInfo(BrandBaseRequest request) {

        var checkRes = checkParams(request);
        if(checkRes.bizCode != 1){
            var log = new ConciseOperateLog(checkRes.bizCode, checkRes.msg, LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(ExConfigMallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);


            return BizResultUtil.fail(checkRes.bizCode, checkRes.msg);
        }

        var mallID = checkRes.getData();
        var bizContent = JsonUtil.string2Obj(request.getBiz_content(), GetInfoRequest.class);
        if(StringUtils.isEmpty(bizContent.getVipId()) && StringUtils.isEmpty(bizContent.getMobile())){
            var log = new ConciseOperateLog(40001, "缺少参数", LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return new BizResult(40001, "缺少参数");
        }

        try {
            //查询 会员信息
            //region 获取用户
            var cardRes=clientUser.getMallCard(new GetMallCardRequest(mallID,0, bizContent.getVipId(), bizContent.getMobile()));
            if(cardRes.getCode()!=1){

                if(cardRes.getCode() == 403){
                    var log = new ConciseOperateLog(20001, cardRes.getMessage(), LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
                    operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                    return new BizResult(20001, cardRes.getMessage());
                }

                var log = new ConciseOperateLog(cardRes.getCode(), cardRes.getMessage(), LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
                operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

                return new BizResult(cardRes.getCode(),cardRes.getMessage());
            }
            //endregion

            var cardInfoData = cardRes.getData();
            var result = new GetInfoResponse();
            result.setLevelName(cardInfoData.getCardTitle());
            result.setMobile(cardInfoData.getMobile());
            result.setName(cardInfoData.getUserName());
            result.setRegisterTime(DateTimeUtil.getLocalDateTimeToStr(cardInfoData.getApplyTime(), ""));
            result.setScore((float) cardInfoData.getBonus());
            result.setVipId(cardInfoData.getCardNo());
            result.setExpireTime("");

            var log = new ConciseOperateLog(10000, "成功", LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            var responseBizResult = new BizResult<GetInfoResponse>();
            responseBizResult.setBizCode(10000);
            responseBizResult.setData(result);
            responseBizResult.setMsg("success");
            return responseBizResult;

//            return BizResultUtil.success(result);

            //endregion

        } catch (Exception exception){
            var log = new ConciseOperateLog(40004, "业务处理失败", LocalDateTime.now(), String.format("高德云台-查询会员信息入参：%s", JsonUtil.obj2String(request)));
            operateLogRepository.save(mallID, request.getUtc_timestamp(), "TXHuaiHaiService", log);

            return BizResultUtil.fail(40004, "业务处理失败");

        }

    }


    /**
     * 入参校验
     */
    public BizResult<Long> checkParams(BrandBaseRequest request){
        if(StringUtils.isEmpty(request.getApp_id()) || StringUtils.isEmpty(request.getMethod()) || StringUtils.isEmpty(request.getBiz_content())
                || StringUtils.isEmpty(request.getSign()) || StringUtils.isEmpty(request.getUtc_timestamp())){
            return new BizResult(40001, "缺少参数");
        }
        var bizContent = JsonUtil.string2Obj(request.getBiz_content(), RegisterRequest.class);
        if(bizContent == null){
            return new BizResult(40001, "缺少参数");
        }

        //查询 配置 配置
        var extConfig = customExtConfigClient.GetMallExtentionConfig(new GetMallExtentionConfigRequest(
                ExConfigMallID, ExConfigKey_APIConfigDic));
        if (extConfig.getCode() != 1 || extConfig.getData() == null || StringUtils.isEmpty(extConfig.getData().getConfigValue())) {
            return new BizResult(40001, "缺少配置参数");
        }

        //配置 shopId mallId key
        List<StoreDto> storeDtoList = JsonUtil.json2ObjectList(extConfig.getData().getConfigValue(), StoreDto.class);
        if(CollectionUtils.isEmpty(storeDtoList)){
            return new BizResult(40001, "缺少配置参数");
        }
        var storeConfig = storeDtoList.stream().filter(x -> x.getStoreNo().equals(bizContent.getStoreNo())).findFirst().orElse(null);
        if(storeConfig == null){
            return new BizResult(40001, "缺少配置参数");
        }
        Long mallID = storeConfig.getMallId();
        var tempConfigs = storeConfig.getKey().split("#");
        var publicKey = tempConfigs[1];
        try {
            //校验 sign
            Map<String, String> paramFromAmap = ObjToMapUtils.objToMap(request, null);
            var isCheck = CheckSignUtils.checkSign(paramFromAmap, publicKey);
            if(isCheck){
                return BizResultUtil.success(mallID);
            }
            return BizResultUtil.fail(40004, "验签失败");

        }catch (Exception exception){
            return BizResultUtil.fail(40004, "业务处理失败");
        }
    }

    //endregion service api

}
