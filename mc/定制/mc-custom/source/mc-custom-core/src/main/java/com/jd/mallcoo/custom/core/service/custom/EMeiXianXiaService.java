package com.jd.mallcoo.custom.core.service.custom;

import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.contract.base.BaseUserIdRequest;
import com.jd.mallcoo.custom.contract.base.mq.MQOpenOrBindingMallCardRequest;
import com.jd.mallcoo.custom.core.client.user.dto.UpdateMallCardRequest;
import com.jd.mallcoo.custom.core.repository.mongo.emeixianxia.LocalMemberRecordRepository;
import com.jd.mallcoo.custom.core.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.OperateLog;
import com.jd.mallcoo.custom.pojo.mongo.custom.emeixianxia.LocalMemberRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.Arrays;
import java.util.HashMap;
import java.util.Map;

/**
 * @author liuxiaoqing45
 * @date 2024-07-16
 */
@Service
public class EMeiXianXiaService extends ServiceBase {

    @Autowired
    private LocalMemberRecordRepository localMemberRecordRepository;

    /**
     * 开绑卡事件
     *
     * @return
     */
    public BizResult MQOpenOrBindingMallCard(MQOpenOrBindingMallCardRequest request) {
        var extConfig = getExtConfig(request.getMallId(), "EMeiXianXia_LocalMember_Config");
        if (StringUtils.isEmpty(extConfig)) {
            return new BizResult(1, "该商场未开通此功能");
        }
        //region 创建记录
        LocalMemberRecord localMemberRecord = new LocalMemberRecord();
        localMemberRecord.setMallid(request.getMallId());
        localMemberRecord.setUserId(request.getUserId());
        localMemberRecord.setMobile(request.getMobile());
        localMemberRecord.setCardNo(request.getCardNo());
        localMemberRecord.setLogs(Arrays.asList(new OperateLog(0, "", LocalDateTime.now(), "创建记录")));
        localMemberRecord = localMemberRecordRepository.saveEntity(localMemberRecord);
        if (localMemberRecord.getId() <= 0) {
            throw new BizException(0, "记录数据失败");
        }
        //endregion
        //region 查询用户信息获取身份证号
        try {
            var userRes = getCurrUser(new BaseUserIdRequest(localMemberRecord.getUserId(), localMemberRecord.getMallid()));
            localMemberRecord = localMemberRecordRepository.updateRecord(localMemberRecord.getId(), userRes.getIDNum(), new OperateLog(0, ""
                    , LocalDateTime.now(), "获取身份证成功:" + userRes.getIDNum()));
        } catch (Exception ex) {
            localMemberRecord = localMemberRecordRepository.updateRecord(localMemberRecord.getId(), "", new OperateLog(0, ""
                    , LocalDateTime.now(), "获取身份证失败:" + ex.getMessage()));
            return new BizResult(1, "获取身份证失败:" + ex.getMessage());
        }
        //endregion
        if (StringUtils.isEmpty(localMemberRecord.getIDNum())) {
            return new BizResult(1, "身份证为空" );
        }
        var configs = extConfig.split("\\|");

        //region 判断是否符合本地会员的标准
        LocalMemberRecord finalLocalMemberRecord = localMemberRecord;
        boolean isLocal = Arrays.stream(configs[0].split(",")).anyMatch(item -> finalLocalMemberRecord.getIDNum().startsWith(item));
        localMemberRecord = localMemberRecordRepository.updateRecord(localMemberRecord.getId(), "", new OperateLog(0, ""
                , LocalDateTime.now(), (isLocal ? "符合" : "不符合") + ":" + configs[0]));
        //endregion
        if(isLocal){
            //region 调整卡等级
            UpdateMallCardRequest updateMallCardRequest = new UpdateMallCardRequest();
            updateMallCardRequest.setMallId(localMemberRecord.getMallid());
            updateMallCardRequest.setuId(localMemberRecord.getUserId());
            updateMallCardRequest.setUpdator("system");
            Map<String, String> map = new HashMap<>();
            map.put("MemberCardConfigID", String.valueOf(configs[1]));
            map.put("GraderecordRemark",  configs[0] + "身份证号码注册默认为本地会员");
            updateMallCardRequest.setUpdateDic(map);
            var updateCardRes = clientuser.updateMallCard(updateMallCardRequest);
            if (updateCardRes.getCode() != 1) {
                //return new BizResult(updateCardRes.getCode(), updateCardRes.getMessage());
                localMemberRecord = localMemberRecordRepository.updateRecord(localMemberRecord.getId(), "", new OperateLog(0,
                        "", LocalDateTime.now(), "调整卡等级失败：" + updateCardRes.getMessage()));
            } else {
                localMemberRecord = localMemberRecordRepository.updateRecord(localMemberRecord.getId(), "",
                        new OperateLog(0, "", LocalDateTime.now(), "调整卡级成功"));
            }
            //endregion
        }
        return new BizResult();
    }

}
