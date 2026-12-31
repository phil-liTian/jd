package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.sm.DeleteRewardRecordRequest;
import com.jd.mallcoo.custom.contract.dto.sjc.SJCConsumeStatDto;
import com.jd.mallcoo.custom.contract.dto.sm.ConsumeRewardRecordDto;
import com.jd.mallcoo.custom.core.client.custom.CustomClient;
import com.jd.mallcoo.custom.core.client.fun.FunClient;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChance;
import com.jd.mallcoo.custom.core.client.fun.dto.SendUserChanceItem;
import com.jd.mallcoo.custom.core.client.fun.dto.UserAddChanceParam;
import com.jd.mallcoo.custom.core.repository.mongo.consumeStat.ConsumeStatRewardRepository;
import com.jd.mallcoo.custom.core.repository.mongo.consumeStat.SJCConsumeStatRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.consumeStat.ConsumeStatReward;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jdd.mallcoo.user.login.LoginUtil;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2024-12-10
 */
@Service
public class SJCService extends ServiceBase {
    @Autowired
    private SJCConsumeStatRepository sjcConsumeStatRepository;

    @Autowired
    private ConsumeStatRewardRepository consumeStatRewardRepository;

    @Autowired
    private CustomClient customClient;

    @Autowired
    private FunClient funClient;

    /**
     * 获取账单信息
     *
     * @return
     */
    public BizResult<SJCConsumeStatDto> getConsumeStat(BaseMallIDRequest request) {
        SJCConsumeStatDto result = new SJCConsumeStatDto();
        var consumeStat = sjcConsumeStatRepository.getConsumeStat(request.getMallID(), LoginUtil.getUserId());
        if (consumeStat == null) {//数据库没有数据
            //判断会员
            var mallRes = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            //region 获取注册时间
            var userRes=getCurrUser(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
            result.setRegisterTime(userRes.getCreateTime());
            result.setUserId(LoginUtil.getUserId());
            //endregion
        } else {
            result = ModelConverterUtil.toVo(consumeStat, SJCConsumeStatDto.class);
        }
        return new BizResult<>(result);
    }

    /**
     * 发送奖励
     *
     * @param request
     * @return
     */
    public BizResult<ConsumeRewardRecordDto> sendReward(BaseMallIDRequest request) {
        //判断会员
        var mallRes = getMallcard(new BaseUserIdRequest(LoginUtil.getUserId(), request.getMallID()));
        //region 获取研发配置
        var consumeStatRewardConfig = getExtConfig(request.getMallID(), "ConsumeStat_Reward");
        if (StringUtils.isEmpty(consumeStatRewardConfig)) {
            return new BizResult(0, "奖励发送失败，请联系客服台");
        }
        var consumeStatRewardConfigArray = consumeStatRewardConfig.split("\\|");
        //endregion
        ConsumeStatReward record=null;
        if(consumeStatRewardConfigArray.length>=4&&consumeStatRewardConfigArray[4].equals("1")){
             record = consumeStatRewardRepository.getConsumeRewardRecord(request.getMallID(), LoginUtil.getUserId(),
                    Long.valueOf(consumeStatRewardConfigArray[0]),Integer.valueOf(consumeStatRewardConfigArray[1]));
        }else{
            record = consumeStatRewardRepository.getConsumeRewardRecord(request.getMallID(), LoginUtil.getUserId(), null,null);
        }
        if (record != null) {
            return new BizResult(ModelConverterUtil.toVo(record, ConsumeRewardRecordDto.class));
        }
        //region 初始化数据表
        ConsumeStatReward rewardRecord = new ConsumeStatReward();
        rewardRecord.setMallid(request.getMallID());
        rewardRecord.setUserId(LoginUtil.getUserId());
        rewardRecord.setSendRewardSuccess(false);
        rewardRecord.setLotteryID(Long.valueOf(consumeStatRewardConfigArray[0]));
        rewardRecord.setLotteryType(Integer.valueOf(consumeStatRewardConfigArray[1]));
        rewardRecord.setLotteryUrl(consumeStatRewardConfigArray[2]);
        //endregion
        //region 发送奖励
        try {
            UserAddChanceParam userAddChanceParam = new UserAddChanceParam();
            userAddChanceParam.ChannelBusinessID = "ConsumeStat_Reward";
            userAddChanceParam.ChannelBusinessName = "年度账单";
            userAddChanceParam.ChannelNo = 37;
            userAddChanceParam.MallID = rewardRecord.getMallid();
            userAddChanceParam.TracID = "ConsumeStat_Reward_" + rewardRecord.getMallid()+ "_" + rewardRecord.getUserId() + "_" +
                    rewardRecord.getLotteryID()+"_"+rewardRecord.getLotteryType();
            List<SendUserChance> sendUserChances = new ArrayList<>();
            SendUserChance sendUserChance = new SendUserChance();
            sendUserChance.UserID = rewardRecord.getUserId();
            List<SendUserChanceItem> sendUserChanceItems = new ArrayList<>();
            sendUserChanceItems.add(new SendUserChanceItem() {{
                Count = 1;
                LotteryID = rewardRecord.getLotteryID();
                LotteryType = rewardRecord.getLotteryType();
            }});
            sendUserChance.SendUserChanceItems = sendUserChanceItems;
            sendUserChances.add(sendUserChance);
            userAddChanceParam.SendUserChances = sendUserChances;
            var lotteryRes = funClient.SendUserChance(userAddChanceParam);
            if (lotteryRes.getCode() == 1) {
                rewardRecord.setSendRewardSuccess(true);
                consumeStatRewardRepository.saveEntity(rewardRecord);
                return new BizResult(ModelConverterUtil.toVo(rewardRecord, ConsumeRewardRecordDto.class));
            } else {
                rewardRecord.setSendRewardSuccess(false);
                rewardRecord.setRemarks("发送抽奖机会失败：" + lotteryRes.getMessage());
                consumeStatRewardRepository.saveEntity(rewardRecord);
                return new BizResult(0, rewardRecord.getRemarks());
            }
        } catch (Exception ex) {
            rewardRecord.setSendRewardSuccess(false);
            rewardRecord.setRemarks("发送抽奖机会异常：" + ex.getMessage());
            consumeStatRewardRepository.saveEntity(rewardRecord);
            return new BizResult(0, rewardRecord.getRemarks());
        }
        //endregion
    }

    /**
     * 删除记录
     * 用于删除测试数据
     * @return
     */
    public BizResult deleteRewardRecord(DeleteRewardRecordRequest request){
        consumeStatRewardRepository.updateSendRewardSuccess(request.getMallID(),request.getUserId(),request.getLotteryID(),request.getLotteryType());
        return new BizResult();
    }
}
