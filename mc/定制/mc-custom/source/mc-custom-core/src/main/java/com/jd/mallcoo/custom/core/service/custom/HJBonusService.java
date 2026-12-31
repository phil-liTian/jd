package com.jd.mallcoo.custom.core.service.custom;

import com.fasterxml.jackson.core.type.TypeReference;
import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.mq.MQReturnBonusHistoryBase;
import com.jd.mallcoo.custom.contract.dto.shopexcitation.MQConsumeBonus;
import com.jd.mallcoo.custom.core.client.thirdapi.TrdHttpClient;
import com.jd.mallcoo.custom.core.client.thirdapi.model.AnyInvokeBaseModel;
import com.jd.mallcoo.custom.core.client.thirdapi.model.wuyue.MemberSystemBaseOutput;
import com.jd.mallcoo.custom.core.client.thirdapi.request.AnyHttpRequest;
import com.jd.mallcoo.custom.core.service.AsyncService;
import com.jd.mallcoo.custom.core.service.RedisUtils;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.framework.utils.JsonUtil;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;
import org.springframework.stereotype.Service;

import java.util.ArrayList;

@Service
@Component
public class HJBonusService extends ServiceBase {

    @Autowired
    private AsyncService asyncService;
    @Autowired
    private TrdHttpClient trdHttpClient;
    @Autowired
    private RedisUtils redisTemplate;

    public ResultVO<Boolean> consumeBonusNotify(MQConsumeBonus request) {
        //region 加缓存
//        var redisKey = String.format("HJ_ConsumeBonusSync_%d_%s", request.MallID, request.TradeID);
//        Long isNext = 1L;
//        if(redisTemplate.exists(redisKey)){
//            isNext = Long.valueOf(redisTemplate.get(redisKey).toString());
//            if(isNext.longValue() > 3){
//                return false;
//            }
//        }

        var response = new ResultVO<Boolean>();
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("ConsumeBonusNotify");
            setMallID(request.MallID);
            setRequestObjs(new ArrayList<>() {{
                add(JsonUtil.serialize(request));
            }});
        }});
        if (result.code == 1) {
            var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                var mb_obj_res = JsonUtil.parseObject(mb_res.getResponse(),new TypeReference<MemberSystemBaseOutput>(){});
                if(mb_obj_res != null && mb_obj_res.getCode() == 200)
                {
//                    return true;
                    response.code = CodeEnum.SUCCESS.getCode();
                    response.data = true;
                    return response;
                }
            }
        }
        response.code = CodeEnum.FAIL.getCode();
        response.msg = result.getMessage();
        return response;

//        throw new BizException(2, result.Message);
//        if(isNext >= 3){
//            throw new BizException(0, result.Message);
//        }
//        redisTemplate.set(redisKey, isNext + 1,12 * 60L);//12分
//        return consumeBonusNotify(request);

        //endregion
    }


    public ResultVO<Boolean> returnConsumeBonusNotify(MQReturnBonusHistoryBase request) {

        //region 加缓存
//        var redisKey = String.format("HJ_ReturnConsumeBonusSync_%d_%s_%d_%s", request.MallID, request.TradeID, request.ID, request.ReturnSerialNo);
//        Long isNext = 1L;
//        if(redisTemplate.exists(redisKey)){
//            isNext = Long.valueOf(redisTemplate.get(redisKey).toString());
//            if(isNext.longValue() > 3){
//                return false;
//            }
//        }

        var response = new ResultVO<Boolean>();
        var result = trdHttpClient.Any(new AnyHttpRequest() {{
            setMethod("ReturnConsumeBonusNotify");
            setMallID(request.MallID);
            setRequestObjs(new ArrayList<>() {{
                add(JsonUtil.serialize(request));
            }});
        }});
        if (result.code == 1) {

            var mb_res = result.getFormatData(AnyInvokeBaseModel.class);
            if(mb_res!=null && mb_res.getSuccess()) {
                var mb_obj_res = JsonUtil.parseObject(mb_res.getResponse(),new TypeReference<MemberSystemBaseOutput>(){});
                if(mb_obj_res != null && mb_obj_res.getCode() == 200)
                {
//                    return true;
                    response.code = CodeEnum.SUCCESS.getCode();
                    response.data = true;
                    return response;
                }
            }
        }
        response.code = CodeEnum.FAIL.getCode();
        response.msg = result.getMessage();
        return response;
//        if(isNext >= 3){
//            throw new BizException(0, result.Message);
//        }
//        redisTemplate.set(redisKey, isNext + 1,12 * 60L);//12分
//        return returnConsumeBonusNotify(request);
        //endregion
    }





}
