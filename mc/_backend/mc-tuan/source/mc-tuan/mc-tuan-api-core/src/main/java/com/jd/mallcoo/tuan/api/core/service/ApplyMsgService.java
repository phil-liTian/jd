package com.jd.mallcoo.tuan.api.core.service;

import com.jd.mallcoo.tuan.api.contract.dto.TuanDetailDto;
import com.jd.mallcoo.tuan.api.contract.response.ApplyTuanMsgV2Response;
import com.jd.mallcoo.tuan.api.core.repository.mongo.SendGroupMsgTaskRepository;
import com.jd.mallcoo.tuan.common.enums.TaskState;
import com.jd.mallcoo.tuan.common.utils.TimeUtil;
import com.jd.mallcoo.tuan.pojo.mongo.GlobalConfig;
import com.jd.mallcoo.tuan.pojo.mongo.SendGroupMsgTask;
import com.jd.mallcoo.tuan.pojo.mongo.TuanOffer;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;

@Service
public class ApplyMsgService {

    private static final Logger logger = LoggerFactory.getLogger(ApplyMsgService.class);

    @Autowired
    private TuanQueryService tuanService;
    @Autowired
    private SendGroupMsgTaskRepository sendGroupMsgTaskRepository;

    public ApplyTuanMsgV2Response apply(Long uid, Long tuanid) {
        ApplyTuanMsgV2Response result = new ApplyTuanMsgV2Response();
        result.setRemindMinutes(0);

        // 这个地方使用缓存问题不大
        TuanOffer tuan = tuanService.getTuan(tuanid, true);
        if (tuan == null) {
            result.setShowMessage("未找到团购信息");
            result.setShowLabelMessage("未找到团购信息");
            result.setApplyResult(false);
            return result;
        }

        TuanDetailDto tuanDetail = tuanService.convertDto(tuan);
        // todo 此逻辑并非合理逻辑，查询营销活动的数据，存在较大的没有必要，后续整理相关接口
        tuanDetail = tuanService.getActivityDetail(tuanDetail, tuan.getMallId());
        if (tuanDetail.getBeginTime() < TimeUtil.convertDateTimeInt(LocalDateTime.now())) {
            result.setShowMessage("团购已经开始");
            result.setShowLabelMessage("团购已经开始");
            result.setApplyResult(false);
            return result;
        }

        int mins = 5;
        String userName = "";
        // var enabled = false;
        boolean enabled = true;
        try {
            GlobalConfig globalConfig = tuanService.getGlobalConfig(tuan.getMallId());
            if (globalConfig != null && globalConfig.getPushMins() > 0) {
                enabled = true;
                mins = globalConfig.getPushMins();
            } else {
                mins = 5;
            }
        } catch (Exception ex) {
            logger.error("", ex);
        }

        if (tuanDetail.getBeginTime() < TimeUtil.convertDateTimeInt(LocalDateTime.now().plusMinutes(mins))) {
            result.setShowMessage("<strong>时间快到了</strong><p style=\"margin-top:10px;\">快做好准备，开始抢购吧~</p>");
            result.setShowLabelMessage("时间快到了，快做好准备，开始抢购吧~");
            result.setApplyResult(false);
            return result;
        }

        SendGroupMsgTask task = new SendGroupMsgTask();
        task.setId(tuanid + "_" + uid + "_" + tuan.getVersion() + "_" + tuanDetail.getBeginTime());
        task.setCreateTime(LocalDateTime.now());
        task.setEnabled(enabled);
        task.setMallId(tuan.getMallId());
        task.setNextExeTime(TimeUtil.stampToDateTime(tuanDetail.getBeginTime()).minusMinutes(mins));
        task.setRetryCount(0);
        task.setTuanId(tuanid);
        task.setTuanName(tuan.getName());
        task.setUserId(uid);
        task.setUserName(userName);
        task.setState(TaskState.Watting.getCode());
        task.setErrMsg("");
        task.setInterval(10);
        task.setBeginTime(TimeUtil.stampToDateTime(tuanDetail.getBeginTime()));

        sendGroupMsgTaskRepository.cancelledSendTask(task.getTuanId(), task.getUserId());
        sendGroupMsgTaskRepository.insertMsgTask(task);

        result.setShowMessage("<strong>设置成功</strong><p style=\"margin-top:10px;\">将于开抢前" + mins + "分钟提醒您！</p>");
        result.setShowLabelMessage("设置成功，将于开抢前" + mins + "分钟提醒您！~");
        result.setApplyResult(true);
        result.setRemindMinutes(mins);

        return result;
    }


    public ApplyTuanMsgV2Response canceled(long uid, long tuanid) {
        ApplyTuanMsgV2Response result = new ApplyTuanMsgV2Response();
        result.setRemindMinutes(0);

        var tuan = tuanService.getTuan(tuanid, true);
        if (tuan == null) {
            result.setShowMessage("未找到团购信息");
            result.setShowLabelMessage("未找到团购信息");
            result.setApplyResult(false);
            return result;
        }

        TuanDetailDto tuanDetail = tuanService.convertDto(tuan);
        //todo 此逻辑并非合理逻辑，查询营销活动的数据，存在较大的没有必要，后续整理相关接口
        tuanDetail = tuanService.getActivityDetail(tuanDetail, tuan.getMallId());

        if (tuanDetail.getBeginTime() < TimeUtil.convertDateTimeInt(LocalDateTime.now())) {
            result.setShowMessage("团购已经开始");
            result.setShowLabelMessage("团购已经开始");
            result.setApplyResult(false);
            return result;
        }

        //这个逻辑不要了
        //repository.UpdateEnabled(tuanid + "_" + uid + "_" + tuan.getVersion(), false);
        sendGroupMsgTaskRepository.cancelledSendTask(tuanid, uid);

        int mins = 5;
        try {
            var globalConfig = tuanService.getGlobalConfig(tuan.getMallId());
            if (globalConfig != null && globalConfig.getPushMins() > 0) {
                mins = globalConfig.getPushMins();
            } else {
                mins = 5;
            }
        } catch (Exception ex) {
            logger.error(ex.getMessage(), ex);
        }

        if (tuanDetail.getBeginTime() < TimeUtil.convertDateTimeInt(LocalDateTime.now().plusMinutes(mins)) || tuanDetail.getBeginTime() == TimeUtil.convertDateTimeInt(LocalDateTime.now().plusMinutes(mins))) {
            result.setShowMessage("<strong>时间快到了</strong><p style=\"margin-top:10px;\">快做好准备，开始抢购吧~</p>");
            result.setShowLabelMessage("时间快到了，快做好准备，开始抢购吧~");
            result.setApplyResult(false);
            return result;
        }

        result.setShowMessage("<strong>取消提醒成功</strong><p style=\"margin-top:10px;\">您可能会错失抢购机会哦~</p>");
        result.setShowLabelMessage("取消提醒成功，您可能会错失抢购机会哦~");
        result.setApplyResult(true);
        return result;
    }

    public boolean exists(long uid, long tuanid, int version, long beginTime) {
        return sendGroupMsgTaskRepository.exists(tuanid + "_" + uid + "_" + version + "_" + beginTime);
    }
}
