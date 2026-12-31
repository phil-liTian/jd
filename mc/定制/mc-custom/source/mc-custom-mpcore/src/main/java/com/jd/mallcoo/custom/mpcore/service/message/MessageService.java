package com.jd.mallcoo.custom.mpcore.service.message;

import com.google.common.collect.Lists;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.EnumSet;
import java.util.List;
import java.util.UUID;
import java.util.stream.Collectors;

import com.google.common.collect.Maps;

import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.enums.CommonEnum;
import com.jd.mallcoo.custom.common.enums.message.*;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.AdviceConvert;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.base.*;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeBatchDto;
import com.jd.mallcoo.custom.mp.contract.dto.message.*;
import com.jd.mallcoo.custom.mp.contract.request.message.*;
import com.jd.mallcoo.custom.mpcore.client.cmx.ClientCmx;
import com.jd.mallcoo.custom.mpcore.client.cmx.dto.GetAccountManagerRequest;
import com.jd.mallcoo.custom.mpcore.client.enterprisewx.ClientEnterpriseWx;
import com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto.CorpUserDto;
import com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto.GetCorpUserListRequest;
import com.jd.mallcoo.custom.mpcore.client.enterprisewx.dto.WeComResponseModel;
import com.jd.mallcoo.custom.mpcore.client.mall.dto.ResponseModel;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.message.AMNotifySettingRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.message.NotifyRecordRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.AMNotifySetting;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.NotifyRecipient;
import com.jd.mallcoo.custom.pojo.mongo.custom.message.NotifyTemplate;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;

/**
 * @author : penghaiqing3
 * @date : 2024/6/6 14:54
 * @desc : 消息发送逻辑
 */
@Service
public class MessageService extends ServiceBase {

    @Autowired
    private AMNotifySettingRepository amNotifySettingRepository;
    @Autowired
    private NotifyRecordRepository notifyRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ClientCmx clientCmx;
    @Autowired
    private ClientEnterpriseWx clientEnterpriseWx;


    public Pager<AMNotifySettingDto> getAMNotifySettingList(getAMNotifySettingListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getTaskName())) {
            criteria.and("taskName").is(request.getTaskName());
        }
        // 状态 0:未开始 1:进行中 2:已结束 3:已停止
        if (request.getStatus() != null) {
            if(request.getStatus() == 3){
                criteria.and(DBConsts.BIZSTATUS).is(2);
            }
            else{
                criteria.and(DBConsts.BIZSTATUS).is(1);
            }
            if(request.getStatus() == 0)
                criteria.and("startTime").gt(LocalDateTime.now());
            else if(request.getStatus() == 1)
            {
                criteria.orOperator(Criteria.where("periodType").is(1),
                        Criteria.where("periodType").is(2).and("startTime").lt(LocalDateTime.now())
                                .and("endTime").gt(LocalDateTime.now()));
            }
            else if(request.getStatus() == 2)
                criteria.and("endTime").lt(LocalDateTime.now());
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return amNotifySettingRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, AMNotifySettingDto.class, sortFunction, null);
    }

    public BizResult changeAMNotifySettingStatus(ChangeStatusRequest request) {
        var setting = amNotifySettingRepository.queryById(request.getId());
        if (setting == null)
            return BizResultUtil.fail("修改的通知配置无效");
        if (setting.getMallid().longValue() != request.getMallID().longValue()) {
            return BizResultUtil.fail("修改的通知配置无效");
        }
        setting = setting.CreateEntity();
        if (request.getStatus() == 3) {
            setting.setIsDel(true);
            setting.setBizStatus(request.getStatus());
        } else if (request.getStatus() == 1 || request.getStatus() == 2) {
            setting.setBizStatus(request.getStatus());
        } else {
            return BizResultUtil.fail("无效的操作");
        }
        defaualVal(setting);
        amNotifySettingRepository.updateById(setting);
        return BizResultUtil.success();
    }

    public BizResult postAMNotifySetting(postAMNotifySettingRequest request) {
        AMNotifySetting amNotifySetting = new AMNotifySetting();
        if (request.getId()!=null && request.getId() > 0) {
            amNotifySetting = amNotifySettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
            if (amNotifySetting == null)
                return BizResultUtil.fail("修改的通知配置无效");
            amNotifySetting = amNotifySetting.CreateEntity();
        } else {
            var taskNo = autoIncrementedStringRepository
                    .getNextCode("AMNS",
                            request.getMallID(),
                            "AMNotifySetting",
                            "TaskNo", "0000000");
            amNotifySetting.setTaskNo(taskNo);
            amNotifySetting.setBizStatus(2);
            amNotifySetting.setIsDel(false);
        }
        amNotifySetting.setMallid(request.getMallID());
        amNotifySetting.setTaskName(request.getTaskName());
        PeriodTypeEnum periodType = CommonEnum.getEnum(request.getPeriodType(), PeriodTypeEnum.class);
        amNotifySetting.setPeriodType(request.getPeriodType());
        amNotifySetting.setPeriodTypeName(periodType.getDesc());
        amNotifySetting.setStartTime(null);
        amNotifySetting.setEndTime(null);
        if (periodType == PeriodTypeEnum.SpecifiedValid) {
            amNotifySetting.setStartTime(request.getStartTime());
            amNotifySetting.setEndTime(request.getEndTime());
        }
        NotifyNodeEnum notifyNode = CommonEnum.getEnum(request.getNotifyNode(), NotifyNodeEnum.class);
        amNotifySetting.setNotifyNode(notifyNode.getCode());
        amNotifySetting.setNotifyNodeName(notifyNode.getDesc());
        if (request.getNotifyRecipients() == null || request.getNotifyRecipients().size() == 0) {
            return BizResultUtil.fail("未配置通知对象");
        }
        var recipients = ModelConverterUtil.toVos(request.getNotifyRecipients(), NotifyRecipient.class, (o, o2) -> {
            var newd = (NotifyRecipient) o2;
            if (StringUtils.isBlank(newd.getNrId()))
                newd.setNrId(UUID.randomUUID().toString());
        });
        amNotifySetting.setNotifyRecipients(recipients);
        if (request.getTemplates() == null || request.getTemplates().size() == 0) {
            return BizResultUtil.fail("未配置通知模板");
        }
        var templates = ModelConverterUtil.toVos(request.getTemplates(), NotifyTemplate.class);
        amNotifySetting.setTemplates(templates);
        defaualVal(amNotifySetting);
        amNotifySettingRepository.findAndUpdate(amNotifySetting);
        return BizResultUtil.success();
    }

    public BizResult delNotifyRecipient(delNotifyRecipientRequest request) {
        var amNotifySetting = amNotifySettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
        if (amNotifySetting == null)
            return BizResultUtil.fail("修改的通知配置无效");
        List<NotifyRecipient> notifyRecipients = amNotifySetting.getNotifyRecipients();
        if (notifyRecipients == null || notifyRecipients.size() == 0) {
            return BizResultUtil.fail("未配置通知对象");
        }
        NotifyRecipient notifyRecipient = notifyRecipients.stream().filter(e -> e.getNrId().equals(request.getNrId())).findFirst().orElse(null);
        if (notifyRecipient == null) {
            return BizResultUtil.fail("删除的通知对象已不存在");
        }
        amNotifySetting = amNotifySetting.CreateEntity();
        notifyRecipients.remove(notifyRecipient);
        amNotifySetting.setNotifyRecipients(notifyRecipients);
        defaualVal(amNotifySetting);
        amNotifySettingRepository.updateById(amNotifySetting);
        return BizResultUtil.success();
    }

    /**
     * 查询客服经理
     *
     * @param request
     * @return
     */
    public List<AccountManagerDto> getAccountManagers(BaseMallIDRequest request) {
        ResponseModel<List<com.jd.mallcoo.custom.mpcore.client.cmx.dto.AccountManagerDto>> managers_res = clientCmx.GetAccountManager(new GetAccountManagerRequest(request.getMallID(), false));
        if (managers_res.getCode() == 1 && managers_res.getData() != null) {
            return managers_res.getData().stream().map(e -> {
                AccountManagerDto accountManagerDto = new AccountManagerDto();
                accountManagerDto.setManagerId(e.getCmsUserID());
                accountManagerDto.setManagerAccount(e.getManagerName());
                if (StringUtils.isNotBlank(e.getRealName())) {
                    accountManagerDto.setManagerName(e.getRealName());
                } else
                    accountManagerDto.setManagerName(e.getNickName());
                accountManagerDto.setManagerMobile(e.getMobile());
                return accountManagerDto;
            }).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }

    public List<WeComAccountDto> getWeComAccounts(getWeComAccountRequest request) {
        ResponseModel<WeComResponseModel<List<CorpUserDto>>> corpUsers_res = clientEnterpriseWx.GetCorpUserList(new GetCorpUserListRequest(request.getMallID()));
        if (corpUsers_res.getCode() == 1 && corpUsers_res.getData() != null
        && corpUsers_res.getData().getCode()==1 && corpUsers_res.getData().getData()!=null) {
            return corpUsers_res.getData().getData().stream().map(e->{
                WeComAccountDto weComAccountDto = new WeComAccountDto();
                weComAccountDto.setWeComId(e.getQywxUserId());
                weComAccountDto.setWeComAccount(e.getName());
                weComAccountDto.setWeComName(e.getName());
                return weComAccountDto;
            }).collect(Collectors.toList());
        }
        return new ArrayList<>();
    }

    public BizResult<InitSettingDataDto> getInitSettingData(BaseMallIDRequest request) {
        InitSettingDataDto initSettingDataDto = new InitSettingDataDto();
        EnumSet<NotifyNodeEnum> notifyNodeEnums = EnumSet.allOf(NotifyNodeEnum.class);
        List<KVType<Integer>> notifyNodes = notifyNodeEnums.stream().map(e -> new KVType<Integer>(e.getCode(), e.getDesc()))
                .collect(Collectors.toList());
        initSettingDataDto.setNotifyNodes(notifyNodes);

        EnumSet<FieldArgEnum> fieldArgEnumEnums = EnumSet.allOf(FieldArgEnum.class);
        List<KVType<String>> fieldArgs = fieldArgEnumEnums.stream().map(e -> new KVType<String>(e.getCode(), e.getName()))
                .collect(Collectors.toList());
        initSettingDataDto.setFieldArgs(fieldArgs);

        EnumSet<MsgTypeEnum> msgTypeEnums = EnumSet.allOf(MsgTypeEnum.class);
        List<KVType<Integer>> msgTypes = msgTypeEnums.stream().map(e -> new KVType<Integer>(e.getCode(), e.getDesc()))
                .collect(Collectors.toList());
        initSettingDataDto.setMessageTypes(msgTypes);

        EnumSet<ChannelEnum> channelEnums = EnumSet.allOf(ChannelEnum.class);
        List<KVType<Integer>> channels = channelEnums.stream().map(e -> new KVType<Integer>(e.getCode(), e.getDesc()))
                .collect(Collectors.toList());
        initSettingDataDto.setChannels(channels);
        return BizResultUtil.success(initSettingDataDto);
    }

    public Pager<NotifyRecordDto> getNotifyRecordList(getNotifyRecordListRequest request) {
        return notifyRecordRepository.getNotifyRecordList(request);
    }

    public BizResult<AMNotifySettingEditDto> getAMNotifySetting(com.jd.mallcoo.custom.contract.base.IdRequest request) {
         var amNotifySetting = amNotifySettingRepository.queryByIdAndMallId(request.getId(), request.getMallID());
         if(amNotifySetting == null)
         {
             return BizResultUtil.fail("修改的配置无效");
         }
        var ret = ModelConverterUtil.toVo(amNotifySetting, AMNotifySettingEditDto.class);
        ret.setMallID(amNotifySetting.getMallid());
         return BizResultUtil.success(ret);
    }
}
