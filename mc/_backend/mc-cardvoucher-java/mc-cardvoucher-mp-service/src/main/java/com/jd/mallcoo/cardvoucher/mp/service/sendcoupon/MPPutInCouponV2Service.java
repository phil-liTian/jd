package com.jd.mallcoo.cardvoucher.mp.service.sendcoupon;

import com.alibaba.fastjson.JSONObject;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.common.utils.TimeUtil;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.api.couponsstatechange.param.GetCouponRuleStateParam;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.*;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponInfo;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;
import com.jd.mallcoo.cardvoucher.entity.task.UserExportTask;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpPutInCouponType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpSendCouponObject;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskStatus;
import com.jd.mallcoo.cardvoucher.enums.Task.ExportTaskType;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.basic.UserExportTaskService;
import com.jd.mallcoo.cardvoucher.mp.service.common.FieldHandle;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Value;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.HashMap;
import java.util.LinkedHashMap;
import java.util.List;
import java.util.Map;
import java.util.regex.Pattern;
import java.util.stream.Collectors;

@Service
public class MPPutInCouponV2Service {

    private static final Logger _logger = LoggerFactory.getLogger(MPPutInCouponV2Service.class);

    @Autowired
    private MPPutInCouponService mppicService;

    @Autowired
    private CouponClient couponClient;

    @Autowired
    private UserExportTaskService uetService;

    @Autowired
    private CardVoucherRuleService cvrService;

    @Autowired
    private MPPutInCouponRuleRepository mppicrRepository;

    @Value("${search_minute}")
    private String searchMinute;

    public BizResult<MPPutInCouponRulePageListResponse> getMPPutInCouponRulePageList(
            GetMPPutInCouponRulePageListParam param) {
        MPPutInCouponRule rule = new MPPutInCouponRule();
        rule.setTitle(param.getTitle() == null ? null : param.getTitle().trim());
        rule.setPutInState(param.getPutInState());
        rule.setThirdType(param.getThirdType());

        return mppicService.getMPPutInCouponRulePageList(
                rule,
                TimeUtil.getLocalDateTimeMin(),
                TimeUtil.getLocalDateTimeMin(),
                param.getCouponName() == null ? null : param.getCouponName().trim(),
                param.getCouponRuleNo() == null ? null : param.getCouponRuleNo().trim(),
                param.getPutInTimeEndBegin(),
                param.getPutInTimeEndEnd(),
                param.getPageSize() == null ? 10 : param.getPageSize(),
                param.getPageIndex() == null ? 1 : param.getPageIndex()
        );
    }

    public BizResult<Integer> getCouponCountByMPPICR(GetCouponCountByMPPICRParam request) {
        return mppicService.getCouponCountByMPPICR(request);
    }

    public BizResult<?> joinQueue(JoinQueueParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return mppicService.joinQueue(param.getMppicrid(), currentUser.getId(), currentUser.getName());
    }

    public BizResult<MPPutInCouponInfoPageListResponse> getByMPPutInCouponInfoPageList(
            GetByMPPutInCouponInfoPageListParam param) {
        MPPutInCouponInfo info = new MPPutInCouponInfo();
        info.setMpPutInCouponRuleID(param.getMppicrid());
        return mppicService.getByMPPutInCouponInfoPageList(
                info,
                param.getPageSize() == null ? 10 : param.getPageSize(),
                param.getPageIndex() == null ? 1 : param.getPageIndex()
        );
    }

    public BizResult<?> deleteMPPutInCouponInfoByID(DeleteMPPutInCouponInfoByIDParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return mppicService.deleteMPPutInCouponInfoByID(
                param.getMppicrid(),
                param.getUserID(),
                param.getPhoneNumber(),
                param.getCardNumber(),
                currentUser.getId(),
                currentUser.getName()
        );
    }

    public BizResult<?> deleteMPPutInCouponInfoAll(DeleteMPPutInCouponInfoAllParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return mppicService.deleteMPPutInCouponInfoAll(
                param.getMPPICRID(),
                param.getTitle(),
                currentUser.getId(),
                currentUser.getName()
        );
    }

    public BizResult<?> quitMPPutInCoupon(DeleteCouponRulePutInParam param) {
        return mppicService.deleteMPPutInCouponRule(param.getMPPICRID());
    }

    public BizResult<?> deleteCouponRulePutIn(DeleteCouponRulePutInParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        return mppicService.deleteCouponRulePutIn(
                param.getMPPICRID(),
                param.getPICMID(),
                currentUser.getId(),
                currentUser.getName()
        );
    }

    public BizResult<GetMPPutInCouponRuleModel> getMPPutInCouponRule(GetMPPutInCouponRuleParam param) {
        return mppicService.getMPPutInCouponRule(param.getMppicrid());
    }

    public BizResult<?> export(ExportMPPutInCouponParam param) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (currentUser == null || currentUser.getId() <= 0) {
            return BizResultUtil.setResult(Code.Failure.getCode(), "查询条件错误", null);
        }
        if (!isInt(searchMinute)) {
            return BizResultUtil.setResult(Code.Failure.getCode(), "配置文件分钟设置错误,请联系管理员", null);
        }

        int minute = Integer.parseInt(searchMinute);
        JSONObject conditions = new JSONObject();
        conditions.put("MPPICRID", param.getMppicrid());
        if (param.getUserID() != null && param.getUserID() > 0) {
            conditions.put("UserID", param.getUserID());
        }
        if (StringUtils.isNotBlank(param.getUserCard())) {
            conditions.put("CardNumber", param.getUserCard());
        }
        if (StringUtils.isNotBlank(param.getUserPhone())) {
            conditions.put("PhoneNumber", param.getUserPhone());
        }
        if (param.getIsException() != null) {
            conditions.put("IsEnable", param.getIsException());
        }
        if (param.getSendStatus() != null) {
            conditions.put("IsSuccess", param.getSendStatus());
        }

        boolean downloaded = uetService.getByTimeSlot(
                currentUser.getId(),
                conditions.toJSONString(),
                minute,
                ExportTaskType.MPPutInCouponList
        );
        if (downloaded) {
            return BizResultUtil.setResult(Code.Success.getCode(), minute + "分钟内已下载过", null);
        }

        UserExportTask entity = new UserExportTask();
        entity.setQueryString(conditions.toJSONString());
        entity.setMallID(0L);
        entity.setUid(currentUser.getId());
        entity.setExportTaskType(ExportTaskType.MPPutInCouponList.getCode());
        entity.setStatus(ExportTaskStatus.Queue.getCode());
        uetService.taskInsert(entity);
        return BizResultUtil.setResult(Code.Success.getCode(), "请等待一段时间后去下载页面下载", null);
    }

    public BizResult<Integer> getCouponRuleState(GetCouponRuleStateParam param) {
        MPResponse<Integer> response = cvrService.getCouponRuleState(param);
        if (response == null) {
            return BizResultUtil.fail();
        }
        return BizResultUtil.setResult(response.getCode(), response.getMessage(), response.getData());
    }

    private boolean isInt(String value) {
        return Pattern.matches("^[+-]?\\d*$", value);
    }

    /**
     * 保存后台发券模板信息接口（V2）
     *
     * 注：实现从 Controller 原封不动迁移到 Service 层。
     */
    public BizResult<?> saveMPPutInCoupon(SaveMPPutInCouponParam param) {
        if (param.getMppicrid() == null) {
            param.setMppicrid(0L);
        }
        param.setTitle(FieldHandle.xssReplace(param.getTitle()));
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        // 获取总的用户数量
        int userTotal = 0;
        MpPutInCouponType type = MpPutInCouponType.MP; // 初始化第三方发券类型，用于特殊的逻辑处理
        long couponinfoCount = 0L; // 用来存储做投放的时候的逻辑

        // 参数验证
        if (param.getPutInInfoList() == null || param.getPutInInfoList().isEmpty()) {
            Map<String, Object> body = new LinkedHashMap<>();
            body.put("list", null);
            body.put("count", param.getMppicrid());
            return BizResultUtil.setResult(Code.PutInCouponNotEmpty.getCode(), Code.PutInCouponNotEmpty.getDesc(), body);
        }

        // 新增投放时前端可能不传 PICMID，Long 拆箱会 NPE，统一按 0 处理
        for (SaveMPPutInCouponParam_PutInInfo item : param.getPutInInfoList()) {
            if (item.getPicmid() == null) {
                item.setPicmid(0L);
            }
            if (item.getCvrid() == null) {
                item.setCvrid(0L);
            }
            if (item.getEpMaxGet() == null) {
                item.setEpMaxGet(0);
            }
            if (item.getStoreCount() == null) {
                item.setStoreCount(0);
            }
        }

        // 判断没人领取数量限制 暂定为100
        if (!param.getPutInInfoList().isEmpty()) {
            boolean isExists = true;
            for (SaveMPPutInCouponParam_PutInInfo item : param.getPutInInfoList()) {
                if (item.getEpMaxGet() > 100) {
                    isExists = false;
                    break;
                }
            }
            if (!isExists) {
                Map<String, Object> body = new LinkedHashMap<>();
                body.put("list", null);
                body.put("count", param.getMppicrid());
                return BizResultUtil.setResult(Code.UpdateEPGetFailure.getCode(), "每人领取量超出限制[100]", body);
            }
        }

        List<MPPutInCouponInfo> mppicList = new ArrayList<>();
        long mppicrID = param.getMppicrid();
        // 第三方相关联ID
        String thirdCode = "";
        // 是否存在相同的券模板
        boolean isHasRepeatCVR = false;

        if (param.getMppicrid() > 0) {
            MPPutInCouponRule ruleEn1 = mppicService.getMPPutInRuleById(param.getMppicrid());
            if (ruleEn1 == null) {
                Map<String, Object> body = new LinkedHashMap<>();
                body.put("list", null);
                body.put("count", param.getMppicrid());
                return BizResultUtil.setResult(Code.Failure.getCode(), "未找到对应的后台发券数据", body);
            }
            if (ruleEn1.getPutInState() != MPPutInState.Ready.getCode() && ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
                Map<String, Object> body = new LinkedHashMap<>();
                body.put("list", null);
                body.put("count", param.getMppicrid());
                return BizResultUtil.setResult(Code.Failure.getCode(), "已经在投放中，不能修改", body);
            }

            // 得到第三方后台发券相关信息
            type = CommonEnum.getEnum(ruleEn1.getThirdType(), MpPutInCouponType.class);
            thirdCode = ruleEn1.getThirdCode();

            if (type == MpPutInCouponType.BI || type == MpPutInCouponType.Marketing) {
                //  2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
            }

            // 数据是否大于1w
            if (type == MpPutInCouponType.None || type == MpPutInCouponType.MP) {
                // 第三方后台发券就不对长度进行过滤
                long dataCountGt = mppicService.getPutInfoListCount(param.getMppicrid());
                userTotal = userTotal + (int) dataCountGt;
                if ((dataCountGt + param.getInfoList().size()) > 10000) {
                    Map<String, Object> body = new LinkedHashMap<>();
                    body.put("list", null);
                    body.put("count", param.getMppicrid());
                    return BizResultUtil.setResult(Code.DataOverflow.getCode(), "上传失败，最多只可上传10000条数据！", body);
                }
            } else {
                userTotal = userTotal + (int) couponinfoCount; // 如果是第三方调用后台发券，这边就单独取数量
            }

            // 获取后台发券详细
            mppicList = mppicService.getPutInfoList(param.getMppicrid());
            // 根据ID查询数据
            MPPutInCouponRule findRuleEn = mppicService.getMPPutInRuleById(param.getMppicrid());
            // 查询该券在当前发券后台是否已经选择
            for (SaveMPPutInCouponParam_PutInInfo itemIsRepeat : param.getPutInInfoList()) {
                if (itemIsRepeat.getPicmid() == 0) {
                    // 查询该券是否已经投放
                    long countCvr = mppicService.getPutInfoCount(param.getMppicrid(), itemIsRepeat.getCvrid());
                    if (countCvr > 0) {
                        isHasRepeatCVR = true;
                    }
                }
            }

            if (!isHasRepeatCVR) {
                List<SaveMPPutInCouponParam_PutInInfo> addPutMaList = param.getPutInInfoList().stream()
                        .filter(x -> x.getPicmid() == 0)
                        .collect(Collectors.toList());
                if (addPutMaList != null && !addPutMaList.isEmpty()) {
                    // 去重复
                    List<SaveMPPutInCouponParam_PutInInfo> cvrList = addPutMaList.stream()
                            .collect(Collectors.toMap(
                                    x -> x.getCvrid(),
                                    x -> x,
                                    (x, y) -> x
                            ))
                            .values()
                            .stream()
                            .collect(Collectors.toList());
                    if (cvrList.size() != addPutMaList.size()) {
                        isHasRepeatCVR = true;
                    }
                }
            }
        } else {
            // 新增时判断券是否有重复
            List<SaveMPPutInCouponParam_PutInInfo> addPutMaList = param.getPutInInfoList();
            if (addPutMaList != null && !addPutMaList.isEmpty()) {
                // 去重复
                List<SaveMPPutInCouponParam_PutInInfo> cvrList = addPutMaList.stream()
                        .collect(Collectors.toMap(
                                x -> x.getCvrid(),
                                x -> x,
                                (x, y) -> x
                        ))
                        .values()
                        .stream()
                        .collect(Collectors.toList());
                if (cvrList.size() != addPutMaList.size()) {
                    isHasRepeatCVR = true;
                }
            }
        }

        if (isHasRepeatCVR) {
            Map<String, Object> body = new LinkedHashMap<>();
            body.put("list", null);
            body.put("count", param.getMppicrid());
            return BizResultUtil.setResult(Code.Failure.getCode(), "存在选择相同的券", body);
        }

        // 新增的数据
        List<MPPutInCouponInfo> mpPutInCouponInfo = new ArrayList<>();

        // 判断重复问题
        if (param.getInfoList() != null && !param.getInfoList().isEmpty()) {
            // 去重
            List<SaveMPPutInfoParam_PutInfo> userList = param.getInfoList().stream()
                    .collect(Collectors.toMap(
                            x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getMenberCard(),
                            x -> x,
                            (x, y) -> x
                    ))
                    .values()
                    .stream()
                    .collect(Collectors.toList());

            for (SaveMPPutInfoParam_PutInfo itemManage : userList) {
                boolean isFind = true;
                if (isFind && itemManage.getUserID() != null && itemManage.getUserID() > 0 && !mppicList.isEmpty()) {
                    MPPutInCouponInfo findEn = mppicList.stream()
                            .filter(x -> x.getUserID() == itemManage.getUserID())
                            .findFirst()
                            .orElse(null);
                    if (findEn != null) {
                        isFind = false;
                    }
                }
                if (isFind && itemManage.getPhoneNumber() != null && !itemManage.getPhoneNumber().isEmpty() && !mppicList.isEmpty()) {
                    MPPutInCouponInfo findEn = mppicList.stream()
                            .filter(x -> x.getPhoneNumber().equals(itemManage.getPhoneNumber()))
                            .findFirst()
                            .orElse(null);
                    if (findEn != null) {
                        isFind = false;
                    }
                }
                if (isFind && itemManage.getMenberCard() != null && !itemManage.getMenberCard().isEmpty() && !mppicList.isEmpty()) {
                    MPPutInCouponInfo findEn = mppicList.stream()
                            .filter(x -> x.getCardNumber() != null && x.getCardNumber().equals(itemManage.getMenberCard()))
                            .findFirst()
                            .orElse(null);
                    if (findEn != null) {
                        isFind = false;
                    }
                }
                if (isFind) {
                    MPPutInCouponInfo entity = new MPPutInCouponInfo();
                    entity.setCardNumber(itemManage.getMenberCard());
                    entity.setMpPutInCouponRuleID(param.getMppicrid());
                    entity.setPhoneNumber(itemManage.getPhoneNumber());
                    entity.setRank(1);
                    entity.setNodeID(param.getSendNodeId());
                    entity.setUserID(itemManage.getUserID() != null ? itemManage.getUserID() : 0L);
                    mpPutInCouponInfo.add(entity);
                }
            }

            if (!mpPutInCouponInfo.isEmpty()) {
                userTotal = userTotal + mpPutInCouponInfo.size();
                if (param.getMppicrid() > 0) {
                    // 增加
                    mppicService.addMPPutInCouponInfoList(
                            mpPutInCouponInfo,
                            currentUser.getId(),
                            currentUser.getName()
                    );
                } else {
                    // 生成后台券发放规则数据
                    MPPutInCouponRule mppicr = new MPPutInCouponRule();
                    mppicr.setCreateID(currentUser.getId());
                    mppicr.setCreateName(currentUser.getName());
                    mppicr.setIsRightAway(true);
                    mppicr.setPutInObject(MpSendCouponObject.Custom.getCode());
                    mppicr.setPutInState(MPPutInState.Ready.getCode());
                    mppicr.setTitle(param.getTitle());
                    mppicr.setThirdType(type.getCode());
                    mppicr.setDesc(param.getDesc());
                    mppicr.setSendNodeType(param.getSendNodeType() == null ? 0 : param.getSendNodeType());
                    mppicr.setSendNodeId(param.getSendNodeId() == null ? 0L : param.getSendNodeId());
                    mppicr.setSendNodeName(param.getSendNodeName());

                    // 新增[后台发券模板]
                    BizResult<Long> data = mppicService.addMPPutInCouponRule(mppicr, mpPutInCouponInfo);
                    long newId = data.getData() != null && data.getData() > 0 ? data.getData() : mppicr.getId();
                    param.setMppicrid(newId);
                    mppicrID = newId;
                    if (param.getMppicrid() == 0) {
                        param.setMppicrid(newId);
                    }
                }

                mppicList = mppicService.getPutInfoList(param.getMppicrid());
            }

            if (userTotal <= 0) {
                String logsStr1 = "现在总人数" + userTotal;
            }
        }

        if (param.getMppicrid() <= 0) {
            Map<String, Object> body = new LinkedHashMap<>();
            body.put("list", null);
            body.put("count", param.getMppicrid());
            return BizResultUtil.setResult(Code.Failure.getCode(), "数据库返回过慢,请重新提交！", body);
        }

        List<SaveMPPutInCouponModel> list = new ArrayList<>();

        if (type == MpPutInCouponType.None || type == MpPutInCouponType.MP) {
            // 更新券模板投放数据
            List<SaveMPPutInCouponParam_PutInInfo> resetPutInfoList = new ArrayList<>();
            SaveMPPutInCouponModel model;
            int _rank = 1; // 排序字段
            boolean isFirstAdd = true; // 是否第一次进入
            boolean isReset = false; // 是否需要重置库存

            // 删除其他info记录
            mppicService.delOtherInfo(param.getMppicrid());

            MPPutInCouponRule ruleEn1 = mppicService.getMPPutInRuleById(mppicrID);

            // 更新标题、备注及发放方
            int sendNodeType = param.getSendNodeType() == null ? 0 : param.getSendNodeType();
            long sendNodeId = param.getSendNodeId() == null ? 0L : param.getSendNodeId();
            ruleEn1.setSendNodeType(sendNodeType);
            ruleEn1.setSendNodeId(sendNodeId);
            ruleEn1.setSendNodeName(param.getSendNodeName());
            mppicService.updateRuleBasicInfo(ruleEn1.getId(), param.getTitle(), param.getDesc(),
                    sendNodeType, sendNodeId, param.getSendNodeName(),
                    currentUser.getId(), currentUser.getName());

            // 获取投放信息
            GetPutListByIDsRequest getPutListByIDsParam = new GetPutListByIDsRequest();
            getPutListByIDsParam.setMallID(0L);
            getPutListByIDsParam.setPICMIDList(
                    param.getPutInInfoList().stream()
                            .filter(x -> x.getPicmid() > 0)
                            .map(SaveMPPutInCouponParam_PutInInfo::getPicmid)
                            .collect(Collectors.toList())
            );

            com.jd.mallcoo.cardvoucher.coupon.CouponResult<List<GetPutListByIDsModel>> PutInCouponManageList =
                    couponClient.getPutListByIDs(getPutListByIDsParam);

            List<MPPutInInfo> picmList = new ArrayList<>();

            for (SaveMPPutInCouponParam_PutInInfo item : param.getPutInInfoList()) {
                model = new SaveMPPutInCouponModel();
                int tfTotalCount = userTotal * item.getEpMaxGet();

                if (tfTotalCount <= 0) {
                    String logStr = "MPPICRID:" + param.getMppicrid() + ",item.CVRID:" + item.getCvrid() +
                            ", tfTotalCount:" + tfTotalCount + ",人数：" + userTotal + ",每人" + item.getEpMaxGet();
                    _logger.info(logStr);
                }

                if (item.getPicmid() == 0) {
                    // 新增券投放 不需要投放了
//                    BizResult<Long> addResult = mppicService.addCouponPutInNew(
//                            param.getMppicrid() == 0 ? mppicrID : param.getMppicrid(),
//                            param.getTitle(),
//                            param.getDesc(),
//                            item.getCvrid(),
//                            item.getCvrName(),
//                            item.getCvrRuleNo(),
//                            param.getSendNodeId(),
//                            tfTotalCount,
//                            currentUser.getId(),
//                            currentUser.getName(),
//                            item.getEpMaxGet()
//                    );
                    MPPutInInfo mpPutInInfo = new MPPutInInfo();
                    mpPutInInfo.setPutInCouponManageID(item.getCvrid());
                    mpPutInInfo.setCouponName( item.getCvrName());
                    mpPutInInfo.setCouponRuleNo(item.getCvrRuleNo());
                    mpPutInInfo.setCardVoucherID(item.getCvrid());
                    mpPutInInfo.setEpMaxGet(item.getEpMaxGet());
                    picmList.add(mpPutInInfo);

                    model.setCvrID(item.getCvrid());
                    model.setPicmID(item.getCvrid());
                    model.setCvrName(item.getCvrName());
                    model.setIsSuccess(true);
                    model.setMessage("");

                    list.add(model);
                } else {
                    var picm = PutInCouponManageList.getData().stream()
                            .filter(x -> x.getId() == item.getPicmid())
                            .findFirst()
                            .orElse(null);
                    if (picm.getState() == State.Normal.getCode()) {
                        MPPutInInfo picmInfo = picmList.stream().filter(t -> t.getPutInCouponManageID() == item.getPicmid().longValue()).findFirst().orElse(null);
                        picmInfo.setEpMaxGet(item.getEpMaxGet());
//                        Map<Long, Integer> picmEpMaxGet = new HashMap<>();
//                        picmEpMaxGet.put(item.getPicmid(), item.getEpMaxGet());
//
//                        // 修改券投放
//                        BizResult<String> updateResult = mppicService.updateCouponPutInNew(
//                                ruleEn1,
//                                param.getTitle(),
//                                param.getDesc(),
//                                picmEpMaxGet,
//                                userTotal,
//                                currentUser.getId(),
//                                currentUser.getName()
//                        );
                        MPPutInInfo mpPutInInfo = new MPPutInInfo();
                        mpPutInInfo.setPutInCouponManageID(item.getCvrid());
                        mpPutInInfo.setCouponName( item.getCvrName());
                        mpPutInInfo.setCouponRuleNo(item.getCvrRuleNo());
                        mpPutInInfo.setCardVoucherID(item.getCvrid());
                        mpPutInInfo.setEpMaxGet(item.getEpMaxGet());
                        picmList.add(mpPutInInfo);

                        model.setCvrID(item.getCvrid());
                        model.setPicmID(item.getPicmid());
                        model.setCvrName(item.getCvrName());
                        model.setIsSuccess(true);
                        model.setMessage("");
                        resetPutInfoList.add(item);

                        list.add(model);
//                        if (!model.getIsSuccess()) {
//                            isReset = true;
//                            break;
//                        }
                    } else {
//                        // 新增券投放
//                        BizResult<Long> addResult = mppicService.addCouponPutInNew(
//                                param.getMppicrid() == 0 ? mppicrID : param.getMppicrid(),
//                                param.getTitle(),
//                                param.getDesc(),
//                                item.getCvrid(),
//                                item.getCvrName(),
//                                item.getCvrRuleNo(),
//                                0L,
//                                tfTotalCount,
//                                currentUser.getId(),
//                                currentUser.getName(),
//                                item.getEpMaxGet()
//                        );

                        MPPutInInfo mpPutInInfo = new MPPutInInfo();
                        mpPutInInfo.setPutInCouponManageID(item.getCvrid());
                        mpPutInInfo.setCouponName( item.getCvrName());
                        mpPutInInfo.setCouponRuleNo(item.getCvrRuleNo());
                        mpPutInInfo.setCardVoucherID(item.getCvrid());
                        mpPutInInfo.setEpMaxGet(item.getEpMaxGet());
                        picmList.add(mpPutInInfo);

                        model.setCvrID(item.getCvrid());
                        model.setPicmID(item.getCvrid());
                        model.setCvrName(item.getCvrName());
                        model.setIsSuccess(true);
                        model.setMessage("");

                        list.add(model);
                    }
                }

                if (param.getPutInInfoList().size() == 1) {
                    if (model.getIsSuccess()) {
                        // 修改模板ID
                        for (MPPutInCouponInfo item1 : mppicList) {
                            mppicService.modifyCVRIDByID(item1.getId(), item.getCvrid());
                        }
                    }
                } else {
                    if (model.getIsSuccess()) {
                        List<MPPutInCouponInfo> findList = mppicList.stream()
                                .filter(x -> x.getRank() == 1 || x.getRank() == 0)
                                .collect(Collectors.toList());
                        if (isFirstAdd) {
                            for (MPPutInCouponInfo item1 : findList) {
                                mppicService.modifyCVRIDByID(item1.getId(), item.getCvrid());
                            }
                            isFirstAdd = false;
                        }
                        mppicList = mppicService.getPutInfoList(param.getMppicrid());

                        MPPutInCouponInfo findInfoEn = mppicList.stream()
                                .filter(x -> x.getCardVoucherRuleID() == item.getCvrid())
                                .findFirst()
                                .orElse(null);
                        if (findInfoEn != null) {
                            if (findInfoEn.getRank() != 1) {
                                _rank++;
                                for (MPPutInCouponInfo item1 : findList) {
                                    mppicService.modifyCVRIDByID(item1.getId(), item.getCvrid(), _rank);
                                }
                            }
                        } else {
                            _rank++;
                            List<MPPutInCouponInfo> infoList = new ArrayList<>();
                            for (MPPutInCouponInfo item1 : findList) {
                                MPPutInCouponInfo infoEn = new MPPutInCouponInfo();
                                infoEn.setMpPutInCouponRuleID(item1.getMpPutInCouponRuleID());
                                infoEn.setUserID(item1.getUserID());
                                infoEn.setPhoneNumber(item1.getPhoneNumber());
                                infoEn.setCardNumber(item1.getCardNumber());
                                infoEn.setNickName(item1.getNickName());
                                infoEn.setIsEnable(item1.getIsEnable());
                                infoEn.setIsSend(item1.getIsSend());
                                infoEn.setIsSuccess(item1.getIsSuccess());
                                infoEn.setDesc(item1.getDesc());
                                infoEn.setCardVoucherRuleID(item.getCvrid());
                                infoEn.setCardVoucherInfoID(item1.getCardVoucherInfoID());
                                infoEn.setRank(_rank);
                                infoList.add(infoEn);
                            }
                            if (!infoList.isEmpty()) {
                                mppicService.addMPPutInCouponInfoList(
                                        infoList,
                                        currentUser.getId(),
                                        currentUser.getName()
                                );
                            }
                        }
                    }
                }
            }

//            // 是否有回滚数据
//            if (!resetPutInfoList.isEmpty() && isReset) {
//                // 回滚库存
//                Map<Long, Integer> picmEpMaxGet = new HashMap<>();
//                resetPutInfoList.forEach(x -> picmEpMaxGet.put(x.getPicmid(), x.getEpMaxGet()));
//                BizResult<String> updateResult = mppicService.updateCouponPutInNew(
//                        ruleEn1,
//                        param.getTitle(),
//                        param.getDesc(),
//                        picmEpMaxGet,
//                        mpPutInCouponInfo.size(),
//                        currentUser.getId(),
//                        currentUser.getName()
//                );
//
//                // 删除新增的数据
//                for (MPPutInCouponInfo item : mpPutInCouponInfo) {
//                    mppicService.delAddUser(
//                            item.getMpPutInCouponRuleID(),
//                            item.getUserID(),
//                            item.getPhoneNumber(),
//                            item.getCardNumber()
//                    );
//                }
//            }

            // 很傻，因为方法里面会去查刚投放的投放数据，有可能会因为主从同步延迟导致获取不到，改动又太复杂，所以在此处调整为延迟一秒去获取
            try {
                Thread.sleep(1000);
            } catch (InterruptedException e) {
                e.printStackTrace();
            }

            //更新发券相关信息
            mppicrRepository.updatePICMList(param.getMppicrid(),picmList,currentUser.getId(), currentUser.getName());

            mppicService.updatePutInStateToSave(param.getMppicrid(), currentUser.getId(), currentUser.getName());

        } else {
            // 如果是第三方调用后台发券功能，则此时券的数据还没有导入，暂时不进行更新，在后面的job中更新数据
            // 同时也不进行后台投放券模板的修改
            // 进行券投放
            mppicService.delOtherInfo(param.getMppicrid());
            mppicService.updateRuleBasicInfo(param.getMppicrid(), param.getTitle(), param.getDesc(),
                    param.getSendNodeType(), param.getSendNodeId(), param.getSendNodeName(),
                    currentUser.getId(), currentUser.getName());
            for (SaveMPPutInCouponParam_PutInInfo item : param.getPutInInfoList()) {
                int tfTotalCount = userTotal * item.getEpMaxGet();
                if (tfTotalCount <= 0) {
                    String logStr = "MPPICRID:" + param.getMppicrid() + ",item.CVRID:" + item.getCvrid() +
                            ", tfTotalCount:" + tfTotalCount + ",人数：" + userTotal + ",每人" + item.getEpMaxGet();
                    // Mallcoo.Extensions.NLogFactory.getInstance().info(logStr);
                }
                if (item.getPicmid() == 0) {
                    // 新增券投放
                    mppicService.addCouponPutInNew(
                            param.getMppicrid() == 0 ? mppicrID : param.getMppicrid(),
                            param.getTitle(),
                            param.getDesc(),
                            item.getCvrid(),
                            item.getCvrName(),
                            item.getCvrRuleNo(),
                            0L,
                            tfTotalCount,
                            currentUser.getId(),
                            currentUser.getName(),
                            item.getEpMaxGet()
                    );
                }
            }

            // 修改券的状态成待处理
            mppicService.updateMPPutInStateToWait(
                    param.getMppicrid(),
                    currentUser.getId(),
                    currentUser.getName()
            );
        }

        // 营销计划进来发券时，在点击提交按钮后，需要将相应的发券任务信息推过去
        if (type == MpPutInCouponType.Marketing) {
            //  2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
            // var upsRequest = new UpdatePushSourceRequest()
        }

        Map<String, Object> body = new LinkedHashMap<>();
        body.put("list", list);
        body.put("count", param.getMppicrid());
        return BizResultUtil.setResult(Code.Success.getCode(), Code.Success.getDesc(), body);
    }
}

