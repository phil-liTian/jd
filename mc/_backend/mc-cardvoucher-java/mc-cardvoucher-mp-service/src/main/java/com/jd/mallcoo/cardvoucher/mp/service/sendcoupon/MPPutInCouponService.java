package com.jd.mallcoo.cardvoucher.mp.service.sendcoupon;

import com.baomidou.dynamic.datasource.annotation.DSTransactional;
import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.client.coupon.CouponClient;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.GetPutListByIDsRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.request.PutInCouponBatchRequest;
import com.jd.mallcoo.cardvoucher.client.coupon.dto.response.PutInCouponBatchResponse;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.common.utils.Sanitizer;
import com.jd.mallcoo.cardvoucher.contract.MPResponse;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.mpputincoupon.*;
import com.jd.mallcoo.cardvoucher.coupon.CouponResult;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.entity.PutInCouponEntity;
import com.jd.mallcoo.cardvoucher.dto.v1.putin.model.GetPutListByIDsModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponRuleListIn;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.entity.GetCouponRuleList_Out;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.model.GetCouponRuleListModel;
import com.jd.mallcoo.cardvoucher.dto.v1.querycoupon.param.GetCouponRuleListParam;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponInfo;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInCouponRule;
import com.jd.mallcoo.cardvoucher.entity.sendcoupon.MPPutInInfo;
import com.jd.mallcoo.cardvoucher.enums.Basic.CardVoucherType;
import com.jd.mallcoo.cardvoucher.enums.Basic.VerificationType;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.CommonEnum;
import com.jd.mallcoo.cardvoucher.enums.Log.LogType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MPPutInState;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpPutInCouponType;
import com.jd.mallcoo.cardvoucher.enums.SendCoupon.MpSendCouponObject;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponInfoRepository;
import com.jd.mallcoo.cardvoucher.mp.repository.sendcoupon.MPPutInCouponRuleRepository;
import com.jd.mallcoo.cardvoucher.mp.service.basic.CardVoucherRuleService;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLog;
import com.jd.mallcoo.cardvoucher.mp.service.log.oplog.OpLogContext;
import com.jd.mallcoo.cardvoucher.mp.service.objmapping.MPPutInCouponRuleV2Mapping;
import com.jd.mallcoo.cardvoucher.mp.service.util.ExcelUtil;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.web.multipart.MultipartFile;

import java.time.LocalDateTime;
import java.util.*;
import java.util.stream.Collectors;

/**
 * 后台发券服务
 * 对应 C#: Mc.CardVoucher.MP.Service.SendCoupon.MPPutInCouponService
 */
@Slf4j
@Service
public class MPPutInCouponService {

    @Autowired
    private MPPutInCouponInfoRepository mppiciRepository;

    @Autowired
    private MPPutInCouponRuleRepository mppicrRepository;

    @Autowired
    private CardVoucherRuleService cardVoucherRuleService;

    @Autowired
    private CouponClient couponAPIClient;

    //region 查询生成的详细记录数

    /**
     * 查询cvrID是否存在
     *
     * @param mpPicRid 后台发券ID
     * @param cvrid    cvrid
     * @return 数量
     */
    public long getPutInfoCount(long mpPicRid, long cvrid) {
        return mppiciRepository.getPutInfoCount(mpPicRid, cvrid);
    }

    /**
     * 根据后台发券模板ID查询后台发券详细
     *
     * @param mppicrId 后台发券模板ID
     * @return 后台发券详情列表
     */
    public List<MPPutInCouponInfo> getPutInfoList(long mppicrId) {
        return mppiciRepository.getPutInfoList(mppicrId);
    }

    /**
     * 获取后台发券详细统计量
     *
     * @param mpPicRid 后台发券模板ID
     * @return 数量
     */
    public long getPutInfoListCount(long mpPicRid) {
        return mppiciRepository.getPutInfoListCount(mpPicRid);
    }

    public boolean modifyCVRIDByID(Long id, long cvrId) {
        return modifyCVRIDByID(id, cvrId, 1);
    }

    /**
     * 通过ID修改模板ID
     *
     * @param id    id
     * @param cvrId 卡券模板ID
     * @param rank  排序
     * @return 是否成功
     */
    public boolean modifyCVRIDByID(Long id, long cvrId, int rank) {
        return mppiciRepository.modifyCVRIDByID(id, cvrId, rank);
    }

    /**
     * 删除数据
     *
     * @param mpcrId 后台发券ID
     */
    public void delOtherInfo(long mpcrId) {
        mppiciRepository.delOtherInfo(mpcrId);
    }

    //endregion

    //region 新增[后台发券模板]

    /**
     * 新增[后台发券模板]
     *
     * @param ruleEntity     后台发券模板实体
     * @param infoEntityList 后台发券详情列表
     * @return 响应结果
     */
    @DSTransactional
    @OpLog(table = "MPPutInCouponRule", type = LogType.Add)
    public BizResult<Long> addMPPutInCouponRule(MPPutInCouponRule ruleEntity, List<MPPutInCouponInfo> infoEntityList) {
        // 参数验证
        if (ruleEntity.getTitle() == null || ruleEntity.getTitle().isEmpty()) {
            return BizResultUtil.fail(Code.TitleNotEmpty.getCode(), Code.TitleNotEmpty.getDesc());
        }

        if (infoEntityList == null || infoEntityList.isEmpty()) {
            return BizResultUtil.fail(Code.Failure.getCode(), Code.Failure.getDesc());
        }

        // 数据补充
        ruleEntity.setPutInState(MPPutInState.Lock.getCode());
        ruleEntity.setCreateTime(LocalDateTime.now());
        ruleEntity.setUpdateTime(ruleEntity.getCreateTime());
        ruleEntity.setUpdateID(ruleEntity.getCreateID());
        ruleEntity.setUpdateName(ruleEntity.getCreateName());

        // 新增后台发券模板
        mppicrRepository.add(ruleEntity);
        OpLogContext.add("MPPutInCouponRule",LogType.Add,"",ruleEntity);
        // 设置详情数据
        for (MPPutInCouponInfo item : infoEntityList) {
            item.setMpPutInCouponRuleID(ruleEntity.getId());
            item.setIsSend(false);
            item.setIsSuccess(false);
            item.setIsEnable(null);
        }

        // 批量新增后台发券详情
        mppiciRepository.addList(infoEntityList);

        OpLogContext.add("MPPutInCouponInfo",LogType.Add,"",infoEntityList);
        return BizResultUtil.success(ruleEntity.getId());
    }

    //endregion

    //region 新增[券投放]

    /**
     * 新增[券投放]
     *
     * @param mppicrId   后台发券模板ID
     * @param title      标题
     * @param desc       备注
     * @param cvrId      券模板ID
     * @param cvrName    券名称
     * @param cvrRuleNo  券编号
     * @param nodeId     节点ID
     * @param storeCount 库存总数
     * @param createId   创建者ID
     * @param createName 创建者姓名
     * @param epMaxGet   每人最多领取
     * @return 响应结果
     */
    @OpLog(table = "MPPutInCouponRule", type = LogType.Add)
    public BizResult<Long> addCouponPutInNew(long mppicrId, String title, String desc, long cvrId, String cvrName,
                                             String cvrRuleNo, long nodeId, int storeCount, long createId,
                                             String createName, int epMaxGet) {
        // 参数验证（mallId 仍传给 CouponAPI，调用方可传 0）
        if (mppicrId < 1) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        if (title == null || title.isEmpty()) {
            return BizResultUtil.fail(Code.TitleNotEmpty.getCode(), Code.TitleNotEmpty.getDesc());
        }

        if (cvrId < 1) {
            return BizResultUtil.fail(Code.PutInCouponNotEmpty.getCode(), Code.PutInCouponNotEmpty.getDesc());
        }

        if (storeCount < 1) {
            return BizResultUtil.fail(Code.StockNotEmpty.getCode(), Code.StockNotEmpty.getDesc());
        }

        // 构造投放参数并调用CouponAPIClient
        List<PutInCouponEntity> opeParamList = new ArrayList<>();
        PutInCouponEntity opeParam = new PutInCouponEntity();
        opeParam.setCardVoucherRuleID(cvrId);
        opeParam.setEPMaxGet(epMaxGet);
        opeParam.setEDMaxGet(epMaxGet);
        opeParam.setIsEDMaxGetInfinite(true);
        opeParam.setIsEPMaxGetInfinite(false);
        opeParam.setPutInChannelID(9);
        opeParam.setStoreCount(storeCount);
        opeParam.setThirdPartyID(mppicrId);
        opeParam.setThirdPartyName(title);
        opeParam.setThirdPartyItemID(java.util.UUID.randomUUID().toString());
        opeParamList.add(opeParam);

        PutInCouponBatchRequest putInCouponsParam = new PutInCouponBatchRequest();
        putInCouponsParam.setUserID(createId);
        putInCouponsParam.setUserName(createName);
        putInCouponsParam.setAddPutInCoupon(opeParamList);
        putInCouponsParam.setNodeIDList(Arrays.asList(nodeId));

        // 调用批量投发接口
        CouponResult<PutInCouponBatchResponse> putInResult = couponAPIClient.putInCouponBatch(putInCouponsParam);

        // 取得投放结果
        if (putInResult.getCode() != Code.Success.getCode() ||
                (putInResult.getData() != null && putInResult.getData().getFailKey() != null && !putInResult.getData().getFailKey().isEmpty())) {
            // 因为券模板投放失败所以把当前发券模板状态改为锁定状态
            mppicrRepository.updatePutInState(mppicrId, MPPutInState.Lock, createId, createName, 0L);
            return BizResultUtil.fail(Code.Failure.getCode(), putInResult.getMessage());
        }


        // 构造投放信息
        String failKey = String.valueOf(mppicrId) + (opeParam.getThirdPartyItemID() != null ? opeParam.getThirdPartyItemID() : "");
        Long putInId = 0L;
        if (putInResult.getData() != null && putInResult.getData().getItemResult() != null
                && putInResult.getData().getItemResult().containsKey(failKey)) {
            putInId = putInResult.getData().getItemResult().get(failKey).getPutInID();
        }

        MPPutInInfo mpPutInInfo = new MPPutInInfo();
        mpPutInInfo.setPutInCouponManageID(putInId);
        mpPutInInfo.setCouponName(cvrName);
        mpPutInInfo.setCouponRuleNo(cvrRuleNo);
        mpPutInInfo.setCardVoucherID(cvrId);
        mpPutInInfo.setEpMaxGet(epMaxGet);

        mppicrRepository.updateCouponPutIn(mppicrId, mpPutInInfo, title, desc, createId, createName);

        // 新增日志
        String contentAfter = String.format("[发券模板ID(MPPICRID)]为[%d]的数据新增券投放。投放ID为[%d]，投放库存为[%d]，被投放的券模板ID为[%d]",
                mppicrId, putInId, storeCount, cvrId);
        // 这里简化处理，实际需要调用 Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch

        // 更新投放信息
        MPPutInCouponRule mppicr = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));

        OpLogContext.before(mppicr);
        OpLogContext.after(contentAfter);

        return BizResultUtil.success(putInId);
    }

    //endregion

    //region 批量新增[后台发券详情]

    /**
     * 批量新增[后台发券详情]
     *
     * @param entityList 实体列表
     * @param createId   创建者ID
     * @param createName 创建者姓名
     * @return 响应结果
     */
    @DSTransactional
    @OpLog(table = "MPPutInCouponInfo", type = LogType.Add)
    public BizResult<List<MPPutInCouponInfo>> addMPPutInCouponInfoList(List<MPPutInCouponInfo> entityList,
                                                                       long createId, String createName) {
        mppiciRepository.addList(entityList);
        OpLogContext.before(entityList);
        OpLogContext.after("");
        return BizResultUtil.success(entityList);
    }

    //endregion

    //region 修改[券投放库存]

    /**
     * 修改[券投放库存]
     *
     * @param mppicr       后台发券模板
     * @param title        标题
     * @param desc         描述
     * @param picmEpMaxGet 每人领取量配置
     * @param userCount    用户数量
     * @param updateId     修改者ID
     * @param updateName   修改者姓名
     * @return 响应结果
     */
    @OpLog(table = "MPPutInCouponRule", type = LogType.Add)
    public BizResult<String> updateCouponPutInNew(MPPutInCouponRule mppicr, String title, String desc,
                                                  Map<Long, Integer> picmEpMaxGet, long userCount,
                                                  long updateId, String updateName) {
        // 参数验证（mallID 仍用于 CouponAPI，不再做空值校验）
        if (mppicr == null || picmEpMaxGet == null || picmEpMaxGet.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        if (title == null || title.isEmpty()) {
            return BizResultUtil.fail(Code.TitleNotEmpty.getCode(), Code.TitleNotEmpty.getDesc());
        }

        if (userCount < -1) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        // 更新标题、备注及发放方
        mppicrRepository.updateTitle(mppicr.getId(), title, desc,
                mppicr.getSendNodeType(), mppicr.getSendNodeId(), mppicr.getSendNodeName(),
                updateId, updateName);

        // 获取投放信息
        GetPutListByIDsRequest getPutListParam = new GetPutListByIDsRequest();
        getPutListParam.setMallID(mppicr.getMallID());
        getPutListParam.setPICMIDList(new ArrayList<>(picmEpMaxGet.keySet()));

        CouponResult<List<GetPutListByIDsModel>> putListResult = couponAPIClient.getPutListByIDs(getPutListParam);
        if (putListResult.getCode() != Code.Success.getCode() || putListResult.getData() == null) {
            return BizResultUtil.fail(Code.Failure.getCode(), putListResult.getMessage());
        }

        List<PutInCouponEntity> opeParamList = new ArrayList<>();
        for (var putManage : putListResult.getData()) {
            if (putManage.getState() != 1) { // State.Normal.getValue()
                continue;
            }

            int epMaxGet = putManage.getEpMaxGet();
            if (picmEpMaxGet.containsKey(putManage.getId()) && picmEpMaxGet.get(putManage.getId()) != -1) {
                epMaxGet = picmEpMaxGet.get(putManage.getId());
            }

            long storeCount = (long) epMaxGet * userCount - putManage.getStoreCount();
            if (storeCount != 0) {
                PutInCouponEntity opeParam = new PutInCouponEntity();
                opeParam.setCardVoucherRuleID(putManage.getCardVoucherRuleID());
                opeParam.setEPMaxGet(epMaxGet);
                opeParam.setEDMaxGet(epMaxGet);
                opeParam.setId(putManage.getId());
                opeParam.setIsEDMaxGetInfinite(putManage.getIsEDMaxGetInfinite());
                opeParam.setIsEPMaxGetInfinite(putManage.getIsEPMaxGetInfinite());
                opeParam.setPutInChannelID(putManage.getPutInChannelID());
                opeParam.setStoreCount((int) storeCount);
                opeParam.setThirdPartyID(mppicr.getId());
                opeParam.setThirdPartyName(mppicr.getTitle());
                opeParam.setThirdPartyItemID(java.util.UUID.randomUUID().toString());
                opeParam.setType(putManage.getType());
                opeParamList.add(opeParam);
            }
        }

        // 更新列表为空时，直接返回
        if (opeParamList.isEmpty()) {
            return BizResultUtil.success();
        }

        PutInCouponBatchRequest putInCouponsParam = new PutInCouponBatchRequest();
        putInCouponsParam.setMallID(mppicr.getMallID());
        putInCouponsParam.setUserID(mppicr.getUpdateID());
        putInCouponsParam.setUserName(mppicr.getUpdateName());
        putInCouponsParam.setUpdatePutInCoupon(opeParamList);

        CouponResult<PutInCouponBatchResponse> apiResult = couponAPIClient.putInCouponBatch(putInCouponsParam);

        if (apiResult.getCode() != Code.Success.getCode() ||
                (apiResult.getData() != null && apiResult.getData().getFailKey() != null && !apiResult.getData().getFailKey().isEmpty())) {
            // 因为券模板投放失败所以把当前发券模板状态改为锁定状态
            mppicrRepository.updatePutInState(mppicr.getId(), MPPutInState.Lock, updateId, updateName, mppicr.getMallID());
            return BizResultUtil.fail(Code.Failure.getCode(), apiResult.getMessage());
        }
        // 需要调用 Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.PutInCouponBatch
        MPPutInCouponRule mpPutInCouponRule = mppicrRepository.getByID(mppicr.getId());

        for (Long picmId : picmEpMaxGet.keySet()) {
             String contentAfter = String.format("[发券模板ID(MPPICRID)]为[%d]的数据修改券投放库存。投放ID为[%d]，用户数量为[%d]，标题更新为[%s]",
                     mppicr.getId(), picmId, userCount, title);
            OpLogContext.add("MPPutInCouponRule",LogType.Update,"",contentAfter);
         }

        return BizResultUtil.success();
    }

    //endregion

    //region 后台分页查询[后台发券模板集合]

    /**
     * 后台分页查询[后台发券模板集合]
     *
     * @param entity            后台发券模板实体
     * @param createTimeBegin   创建时间[开始]
     * @param createTimeEnd     创建时间[结束]
     * @param couponName        券名称
     * @param couponRuleNo      券编号
     * @param putInTimeEndBegin 投放结束时间[开始]
     * @param putInTimeEndEnd   投放结束时间[结束]
     * @param pageSize          数量
     * @param pageIndex         页数
     * @return 响应结果
     */
    public BizResult<MPPutInCouponRulePageListResponse> getMPPutInCouponRulePageList(MPPutInCouponRule entity,
                                                                                     LocalDateTime createTimeBegin,
                                                                                     LocalDateTime createTimeEnd,
                                                                                     String couponName, String couponRuleNo,
                                                                                     LocalDateTime putInTimeEndBegin,
                                                                                     LocalDateTime putInTimeEndEnd,
                                                                                     int pageSize, int pageIndex) {
        MPPutInCouponRuleRepository.Tuple tuple = mppicrRepository.getPageList(entity, createTimeBegin, createTimeEnd,
                couponName, couponRuleNo, putInTimeEndBegin, putInTimeEndEnd, pageSize, pageIndex);

        List<MPPutInCouponRulePageListItemDTO> list = new ArrayList<>();
        if (tuple.getList() != null) {
            Map<Long, Long> targetCounts = mppiciRepository.countUsers(
                    tuple.getList().stream().map(MPPutInCouponRule::getId).toList()
            );
            for (MPPutInCouponRule rule : tuple.getList()) {
                list.add(toPageListItemDTO(rule, targetCounts.getOrDefault(rule.getId(), 0L)));
            }
        }

        MPPutInCouponRulePageListResponse response = new MPPutInCouponRulePageListResponse();
        response.setList(list);
        response.setCount(tuple.getCount());
        return BizResultUtil.success(response);
    }

    /**
     * 实体转列表项 DTO。投放对象数=投放用户数；发券券数=投放对象数×PICMList 条数。
     */
    private MPPutInCouponRulePageListItemDTO toPageListItemDTO(MPPutInCouponRule rule, long targetCount) {
        MPPutInCouponRulePageListItemDTO dto = new MPPutInCouponRulePageListItemDTO();
        dto.setId(rule.getId());
        dto.setTitle(rule.getTitle());
        dto.setSendNodeName(rule.getSendNodeName());
        dto.setSendNodeType(rule.getSendNodeType());
        dto.setSendNodeId(rule.getSendNodeId());
        dto.setPutInState(rule.getPutInState());
        dto.setTargetCount(targetCount);
        dto.setCouponCount(calculateCouponCount(targetCount, rule.getPicmList()));
        dto.setPutInTimeBegin(rule.getPutInTimeBegin());
        dto.setPutInTimeEnd(rule.getPutInTimeEnd());
        dto.setSuccessCount(rule.getSuccessCount());
        dto.setFailCount(rule.getFailCount());
        dto.setExceptionCount(rule.getExceptionCount());
        dto.setRemark(rule.getDesc());
        dto.setCreateName(rule.getCreateName());
        dto.setCreateTime(rule.getCreateTime());
        dto.setUpdateTime(rule.getUpdateTime());
        dto.setUpdateName(rule.getUpdateName());
        return dto;
    }

    static int calculateCouponCount(long targetCount, List<MPPutInInfo> picmList) {
        int picmCount = picmList == null ? 0 : picmList.size();
        return Math.toIntExact(targetCount * picmCount);
    }

    //endregion

    //region 后台分页查询[发券详情集合]


    public BizResult<MPPutInCouponInfoPageListResponse> getByMPPutInCouponInfoPageList(MPPutInCouponInfo entity) {
        return getByMPPutInCouponInfoPageList(entity, 10, 1);
    }

    /**
     * 后台分页查询[发券详情集合]
     *
     * @param entity 后台发券详情实体
     * @return 响应结果
     */
    public BizResult<MPPutInCouponInfoPageListResponse> getByMPPutInCouponInfoPageList(MPPutInCouponInfo entity, int pageSize, int pageIndex) {
        MPPutInCouponInfoRepository.Tuple tuple = mppiciRepository.getByMPPutInCouponInfoPageList(entity, pageSize, pageIndex, false);

        List<MPPutInCouponInfoPageListItemDTO> list = new ArrayList<>();
        if (tuple.getList() != null) {
            for (MPPutInCouponInfo info : tuple.getList()) {
                list.add(toInfoPageListItemDTO(info));
            }
        }

        MPPutInCouponInfoPageListResponse response = new MPPutInCouponInfoPageListResponse();
        response.setList(list);
        response.setCount(tuple.getCount());
        return BizResultUtil.success(response);
    }

    private MPPutInCouponInfoPageListItemDTO toInfoPageListItemDTO(MPPutInCouponInfo info) {
        MPPutInCouponInfoPageListItemDTO dto = new MPPutInCouponInfoPageListItemDTO();
        dto.setId(info.getId());
        dto.setMpPutInCouponRuleID(info.getMpPutInCouponRuleID());
        dto.setUserID(info.getUserID());
        dto.setPhoneNumber(info.getPhoneNumber());
        dto.setCardNumber(info.getCardNumber());
        dto.setNickName(info.getNickName());
        dto.setIsEnable(info.getIsEnable());
        dto.setIsSend(info.getIsSend());
        dto.setIsSuccess(info.getIsSuccess());
        dto.setDesc(info.getDesc());
        dto.setCardVoucherInfoID(info.getCardVoucherInfoID());
        dto.setCardVoucherRuleID(info.getCardVoucherRuleID());
        dto.setRank(info.getRank());
        return dto;
    }

    //endregion

    //region 获取后台发券任务将要发放的券数量

    /**
     * 获取后台发券任务将要发放的券数量
     *
     * @param request 接口入参
     * @return 响应结果
     */
    public BizResult<Integer> getCouponCountByMPPICR(GetCouponCountByMPPICRParam request) {
        // 基础入参校验
        if (request == null || request.getMppicrid() == null || request.getMppicrid() <= 0) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        // 获取对应的后台发券任务
        MPPutInCouponRule mppicr = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", request.getMppicrid()));
        if (mppicr == null) {
            return BizResultUtil.fail(Code.DataEmpty.getCode(), Code.DataEmpty.getDesc());
        }

        // 获取其对应的投放信息
        if (mppicr.getPicmList() != null && !mppicr.getPicmList().isEmpty()) {
            List<Long> picmIdList = new ArrayList<>();
            for (MPPutInInfo picm : mppicr.getPicmList()) {
                picmIdList.add(picm.getPutInCouponManageID());
            }

            GetPutListByIDsRequest getPutListParam = new GetPutListByIDsRequest();
            getPutListParam.setMallID(mppicr.getMallID());
            getPutListParam.setPICMIDList(picmIdList);

            CouponResult<List<GetPutListByIDsModel>> getPutListResponse = couponAPIClient.getPutListByIDs(getPutListParam);
            if (getPutListResponse.getCode() != Code.Success.getCode() || getPutListResponse.getData() == null) {
                return BizResultUtil.fail(Code.Failure.getCode(), getPutListResponse.getMessage());
            }

            int totalStoreCount = 0;
            for (var item : getPutListResponse.getData()) {
                totalStoreCount += item.getStoreCount();
            }
            // 需要调用 Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync
            // 简化处理，返回0（原逻辑在 setData(totalStoreCount) 后被覆盖为 0）
            return BizResultUtil.success(0);
        } else {
            return BizResultUtil.success(0);
        }
    }

    //endregion

    //region 把任务加入开始投放的队列

    /**
     * 把任务加入开始投放的队列
     *
     * @param mppicrId   后台发券模板ID
     * @param updateId   最后修改人ID
     * @param updateName 最后修改人姓名
     * @return 响应结果
     */
    public BizResult<?> joinQueue(long mppicrId, long updateId, String updateName) {
        // 判断当前数据所属状态
        MPPutInCouponRule findEn = mppicrRepository.getByID(mppicrId);
        if (findEn == null) {
            return BizResultUtil.fail(Code.DataError.getCode(), "未找到对应任务");
        }

        if (findEn.getPutInState() != MPPutInState.Ready.getCode()) {
            if (findEn.getPutInState() == MPPutInState.Queue.getCode()) {
                return BizResultUtil.fail(Code.Failure.getCode(), "当前任务已经投放中");
            } else {
                if (findEn.getPutInState() == MPPutInState.AllFail.getCode()
                        || findEn.getPutInState() == MPPutInState.PartSuccess.getCode()
                        || findEn.getPutInState() == MPPutInState.Success.getCode()) {
                    return BizResultUtil.fail(Code.Failure.getCode(), "已经投放完成！");
                } else {
                    return BizResultUtil.fail(Code.Failure.getCode(),
                            "当前任务已经" + CommonEnum.getEnum(findEn.getPutInState(), MPPutInState.class).getDesc());
                }
            }
        }

        MPPutInCouponRule updated = mppicrRepository.updatePutInState(mppicrId, MPPutInState.Queue, updateId, updateName, 0L);
        if (updated != null) {
            // 营销计划进来发券时，在点击发券按钮后，需要将发券开始时间推送过去
            if (findEn.getThirdType() == MpPutInCouponType.Marketing.getCode()) {
                //  2023-11-07 BI组反馈Mallcoo.BI.API.Client后端站点已于2023-02-16下线
                // 原代码已注释，此处保留注释说明
            }
            return BizResultUtil.setResult(Code.Success.getCode(), "任务提交" + Code.Success.getDesc(), null);
        } else {
            return BizResultUtil.fail(Code.Failure.getCode(), "任务提交" + Code.Success.getDesc());
        }
    }

    //endregion

    //region 根据条件删除数据

    /**
     * 根据条件删除数据
     *
     * @param mppid       后台发券规则ID
     * @param userId      用户ID
     * @param phoneNumber 手机号码
     * @param cardNumber  会员卡号
     */
    public void delAddUser(long mppid, long userId, String phoneNumber, String cardNumber) {
        mppiciRepository.delAddUser(mppid, userId, phoneNumber, cardNumber);
    }

    //endregion

    //region 删除单个投放用户信息

    /**
     * 删除单个投放用户信息
     *
     * @param mppicrId   后台发券任务ID
     * @param userId     投放用户ID
     * @param mobile     投放用户手机号
     * @param cardNo     投放用户会员卡号
     * @param deleteId   删除人ID
     * @param deleteName 删除人姓名
     * @return 响应结果
     */
    @DSTransactional
    @OpLog(table = "MPPutInCouponInfo", type = LogType.Delete)
    public BizResult<?> deleteMPPutInCouponInfoByID(long mppicrId, long userId, String mobile, String cardNo,
                                                    long deleteId, String deleteName) {
        // 基础数据验证
        if (mppicrId <= 0 || deleteId < 1 || deleteName == null || deleteName.isEmpty()
                || (userId <= 0 && (mobile == null || mobile.isBlank()) && (cardNo == null || cardNo.isBlank()))) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }
        if (mobile == null) {
            mobile = "";
        }
        if (cardNo == null) {
            cardNo = "";
        }
        MPPutInCouponRule ruleEn1 = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        if (ruleEn1.getPutInState() != MPPutInState.Ready.getCode() && ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
            return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能删除");
        }

        // 删除此任务下，指定的用户的所有待发券信息
        mppiciRepository.delete(mppicrId, userId, mobile, cardNo);

        // 更新投放状态
        updatePutInStateToSave(mppicrId, deleteId, deleteName);

        // 获取当前用户数量
        long userCount = mppiciRepository.countUser(mppicrId);

        // 更新投放库存
        MPPutInCouponRule ruleEn = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        if (ruleEn.getPicmList() != null && !ruleEn.getPicmList().isEmpty()) {
            List<MPPutInInfo> findPICMList = new ArrayList<>();
            for (MPPutInInfo picm : ruleEn.getPicmList()) {
                if (picm.getState() == State.Normal.getCode()) {
                    findPICMList.add(picm);
                }
            }

            if (!findPICMList.isEmpty()) {
                List<Long> picmIds = new ArrayList<>();
                for (MPPutInInfo picm : findPICMList) {
                    picmIds.add(picm.getPutInCouponManageID());
                }

                // 用户全部删除时，回滚库存，并锁定后台发券模板表实体
                if (userCount == 0) {
                    cardVoucherRuleService.resettingPutInStockNew(0L, ruleEn1.getId(), ruleEn1.getTitle(), picmIds, deleteId, deleteName);
                    mppicrRepository.deleteCouponPutInBatch(mppicrId, picmIds, deleteId, deleteName);
                } else {
                    Map<Long, Integer> picmEpMaxGet = new java.util.HashMap<>();
                    for (Long picmId : picmIds) {
                        picmEpMaxGet.put(picmId, -1);
                    }
                    BizResult<String> updateResult = updateCouponPutInNew(ruleEn1, ruleEn.getTitle(),
                            ruleEn.getDesc(), picmEpMaxGet, userCount, deleteId, deleteName);
                    if (!BizResultUtil.isSuccess(updateResult)) {
                        return BizResultUtil.fail(updateResult.getBizCode(), updateResult.getMsg());
                    }
                }
            }
        }
        OpLogContext.add("MPPutInCouponInfo",LogType.Delete,mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId)),"删除单个投放用户信息");
        return BizResultUtil.setResult(Code.Success.getCode(), "删除" + Code.Success.getDesc(), null);
    }

    //endregion

    //region 删除所有【后台发券模板ID】下的投放用户信息

    /**
     * 删除所有【后台发券模板ID】下的投放用户信息
     *
     * @param mppicrId   后台发券模板ID
     * @param title      标题
     * @param deleteId   删除人ID
     * @param deleteName 删除人姓名
     * @return 响应结果
     */
    @DSTransactional
    @OpLog(table = "MPPutInCouponInfo", type = LogType.Delete)
    public BizResult<?> deleteMPPutInCouponInfoAll(long mppicrId, String title,
                                                   long deleteId, String deleteName) {
        if (mppicrId < 1 || deleteId < 1 || deleteName == null || deleteName.isEmpty()
                || title == null || title.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        MPPutInCouponRule ruleEn1 = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        if (ruleEn1.getPutInState() != MPPutInState.Ready.getCode() && ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
            return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能删除");
        }

        // 删除所有【后台发券模板ID】下的投放用户信息
        mppiciRepository.deleteByMPPICRIDAll(mppicrId);

        // 更新投放状态
        updatePutInStateToSave(mppicrId, deleteId, deleteName);

        MPPutInCouponRule ruleEn = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        // 更新投放库存
        if (ruleEn.getPicmList() != null && !ruleEn.getPicmList().isEmpty()) {
            List<MPPutInInfo> normalPICMList = new ArrayList<>();
            for (MPPutInInfo picm : ruleEn.getPicmList()) {
                if (picm.getState() == State.Normal.getCode()) {
                    normalPICMList.add(picm);
                }
            }

            if (!normalPICMList.isEmpty()) {
                List<Long> picmIds = new ArrayList<>();
                for (MPPutInInfo picm : normalPICMList) {
                    picmIds.add(picm.getPutInCouponManageID());
                }

                // 重置投放
                cardVoucherRuleService.resettingPutInStockNew(0L, ruleEn1.getId(), ruleEn1.getTitle(), picmIds, deleteId, deleteName);

                mppicrRepository.deleteCouponPutInBatch(mppicrId, picmIds, deleteId, deleteName);
            }
        }

        OpLogContext.before("后台发券模板删除所有投放用户信息");
        OpLogContext.after(String.format("删除所有【后台发券模板ID】为[%d],标题为【%s】下的投放用户信息（批量新增前自动删除）", mppicrId, title));

        return BizResultUtil.setResult(Code.Success.getCode(), "全部删除" + Code.Success.getDesc(), null);
    }

    //endregion

    //region 删除单个券模板投放数据

    /**
     * 删除单个券模板投放数据
     *
     * @param mppicrId   后台发券模板ID
     * @param picmId     投放ID
     * @param updateId   最后修改人ID
     * @param updateName 最后修改人姓名
     * @return 响应结果
     */
    @DSTransactional
    public BizResult<?> deleteCouponRulePutIn(long mppicrId, long picmId, long updateId, String updateName) {
        if (mppicrId < 1 || picmId < 1 || updateId < 1 || updateName == null || updateName.isEmpty()) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        MPPutInCouponRule ruleEn1 = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        if (ruleEn1 == null) {
            return BizResultUtil.fail(Code.DataEmpty.getCode(), Code.DataEmpty.getDesc());
        }

        long cvrId = 0;

        // 获取投放信息
        List<Long> picmIdList = new ArrayList<>();
        picmIdList.add(picmId);
        GetPutListByIDsRequest getPutListParam = new GetPutListByIDsRequest();
        getPutListParam.setMallID(ruleEn1.getMallID());
        getPutListParam.setPICMIDList(picmIdList);

        CouponResult<List<GetPutListByIDsModel>> putInCouponManageList = couponAPIClient.getPutListByIDs(getPutListParam);
        if (putInCouponManageList.getCode() == Code.Success.getCode() && putInCouponManageList.getData() != null) {
            for (var item : putInCouponManageList.getData()) {
                if (item.getId() == picmId) {
                    cvrId = item.getCardVoucherRuleID();
                    break;
                }
            }
        }

        if (ruleEn1.getPutInState() != MPPutInState.Ready.getCode() && ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
            return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能操作券数据");
        }

        // 兼容当用户删除完毕时，其对应的投放信息也会全部删除的情况
        boolean hasNormal = false;
        if (ruleEn1.getPicmList() != null) {
            for (MPPutInInfo picm : ruleEn1.getPicmList()) {
                if (picm.getState() == State.Normal.getCode()) {
                    hasNormal = true;
                    break;
                }
            }
        }

        if (!hasNormal) {
            return BizResultUtil.setResult(Code.Success.getCode(), "删除" + Code.Success.getDesc(), null);
        }

        // 重置投放库存
        List<Long> picmIds = new ArrayList<>();
        picmIds.add(picmId);
        Result resettingResult = cardVoucherRuleService.resettingPutInStockNew(0L, ruleEn1.getId(), ruleEn1.getTitle(), picmIds, updateId, updateName);
        if (resettingResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.fail(Code.Failure.getCode(), resettingResult.getMessage());
        }


        // 删除单个券模板投放数据
        mppicrRepository.deleteCouponPutIn(mppicrId, picmId, updateId, updateName);

        // 删除 info数据
        mppiciRepository.delInfoByCVRID(cvrId, mppicrId);

        // 更新投放状态
        updatePutInStateToSave(mppicrId, updateId, updateName);

        return BizResultUtil.setResult(Code.Success.getCode(), "删除" + Code.Success.getDesc(), null);
    }

    //endregion

    //region 查询后台发券模板

    /**
     * 查询后台发券模板
     *
     * @param id ID
     * @return 后台发券模板
     */
    public MPPutInCouponRule getMPPutInRuleById(long id) {
        return mppicrRepository.getByID(id);
    }

    /**
     * 更新标题、备注及发放方信息
     */
    public void updateRuleBasicInfo(long mppicrId, String title, String desc,
                                    Integer sendNodeType, Long sendNodeId, String sendNodeName,
                                    long updateId, String updateName) {
        mppicrRepository.updateTitle(mppicrId, title, desc,
                sendNodeType == null ? 0 : sendNodeType,
                sendNodeId == null ? 0L : sendNodeId,
                sendNodeName,
                updateId, updateName);
    }

    /**
     * 查询后台发券模板
     *
     * @param mppicrId 后台发券模板ID
     * @return 响应结果
     */
    public BizResult<GetMPPutInCouponRuleModel> getMPPutInCouponRule(long mppicrId) {
        GetMPPutInCouponRuleModel model = new GetMPPutInCouponRuleModel();

        // 参数验证
        if (mppicrId < 1) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        // 获取后台发券模板
        MPPutInCouponRule mppicr = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        if (mppicr == null) {
            return BizResultUtil.fail(Code.ParameterError.getCode(), Code.ParameterError.getDesc());
        }

        model.setTitle(mppicr.getTitle());
        model.setDesc(mppicr.getDesc());
        model.setIsUpdate(mppicr.getPutInState() == MPPutInState.Ready.getCode() || mppicr.getPutInState() == MPPutInState.Lock.getCode());

        // 判断是否存在券模板投放信息
        if (mppicr.getPicmList() == null || mppicr.getPicmList().isEmpty()) {
            return BizResultUtil.success(model);
        }

        // 获取券模板投放信息
        List<Long> picmIdList = new ArrayList<>();
        List<Long> cvrIdList = new ArrayList<>();
        for (MPPutInInfo item : mppicr.getPicmList()) {
            picmIdList.add(item.getPutInCouponManageID());
            cvrIdList.add(item.getCardVoucherID());
        }

        List<GetCouponRuleListIn> couponRuleList = new ArrayList<>();

        GetCouponRuleListParam getCouponRuleListParam = new GetCouponRuleListParam();

        for (var item : mppicr.getPicmList()) {
            var getCouponRuleList_In = new GetCouponRuleListIn();
            getCouponRuleList_In.setCvrid(item.getCardVoucherID());
            getCouponRuleList_In.setPutInID(item.getPutInCouponManageID());
            couponRuleList.add(getCouponRuleList_In);
        }
        getCouponRuleListParam.setGetCouponRuleInList(couponRuleList);

        CouponResult<GetCouponRuleListModel> responseResult = couponAPIClient.getCouponRuleList(getCouponRuleListParam);
        if (responseResult.getCode() != Code.Success.getCode()) {
            return BizResultUtil.setResult(Code.Failure.getCode(), responseResult.getMessage(), model);
        }

        List<GetMPPutInCouponRuleModel_PutInCouponInfo> putInCouponInfoList = new ArrayList<>();
        GetMPPutInCouponRuleModel_PutInCouponInfo putInCouponInfo;
        for (MPPutInInfo item : mppicr.getPicmList()) {
            if (item.getState() != State.Normal.getCode()) {
                continue;
            }

            putInCouponInfo = new GetMPPutInCouponRuleModel_PutInCouponInfo();

            // 从API响应中查找对应的投放信息。
            // 历史数据存在 PutInID 不一致/为空的情况，优先按 CVRID 匹配，避免整条被过滤。
            GetCouponRuleList_Out picmCvrInfo = null;
            if (responseResult.getData() != null && responseResult.getData().getGetCouponRuleOutList() != null) {
                for (GetCouponRuleList_Out respItem : responseResult.getData().getGetCouponRuleOutList()) {
                    if (respItem.getId() != null && respItem.getId() == item.getCardVoucherID()) {
                        picmCvrInfo = respItem;
                        break;
                    }
                }
            }

            if (picmCvrInfo == null) {
                continue;
            }

            putInCouponInfo.setPicmid(item.getPutInCouponManageID());
            putInCouponInfo.setCvrid(picmCvrInfo.getId());
            putInCouponInfo.setName(picmCvrInfo.getName());
            putInCouponInfo.setRuleNo(picmCvrInfo.getRuleNo());
            putInCouponInfo.setStoreCount(picmCvrInfo.getStoreCount());
            putInCouponInfo.setStoreOverCount(picmCvrInfo.getStoreOverGount());
            putInCouponInfo.setTypeName(CommonEnum.getEnum(picmCvrInfo.getType(), CardVoucherType.class).getDesc());
            putInCouponInfo.setVerification(picmCvrInfo.getVerification());
            putInCouponInfo.setPutInStoreCount(picmCvrInfo.getPutInStoreCount());
            putInCouponInfo.setEpMaxGet(item.getEpMaxGet());

            putInCouponInfo.setOrgVerifyList(MPPutInCouponRuleV2Mapping.INSTANCE.toOrgDto(picmCvrInfo.getUseNodeList()));
            putInCouponInfoList.add(putInCouponInfo);
        }

        model.setPutInCouponInfoList(putInCouponInfoList);

        return BizResultUtil.success(model);
    }

    //endregion

    //region 保存[后台发券模板]时更新其投放状态

    /**
     * 保存[后台发券模板]时更新其投放状态
     *
     * @param mppicrId   后台发券模板ID
     * @param updateId   修改人ID
     * @param updateName 修改人姓名
     */
    public void updatePutInStateToSave(long mppicrId, long updateId, String updateName) {
        // 获取待投放的用户数量
        long count = mppiciRepository.countUser(mppicrId);

        // 获取[后台发券模板]
        QueryWrapper<MPPutInCouponRule> mppicrQw = new QueryWrapper<>();
        mppicrQw.eq("id", mppicrId);
        MPPutInCouponRule mppicr = mppicrRepository.get(mppicrQw);

        // 获取所有正常状态的投放渠道管理ID
        List<Long> picmIdList = new ArrayList<>();
        if (mppicr.getPicmList() != null) {
            for (MPPutInInfo picm : mppicr.getPicmList()) {
                if (picm.getState() == State.Normal.getCode()) {
                    picmIdList.add(picm.getPutInCouponManageID());
                }
            }
        }
        GetPutListByIDsRequest getPutListParam = new GetPutListByIDsRequest();
        getPutListParam.setMallID(mppicr.getMallID());
        getPutListParam.setPICMIDList(picmIdList);

        CouponResult<List<GetPutListByIDsModel>> picmListResult = couponAPIClient.getPutListByIDs(getPutListParam);
        // 获取券投放信息
        boolean isNormal = true;
        if (count == 0) {
            isNormal = false;
        } else if (!picmIdList.isEmpty()) {

            if (picmListResult.getCode() != Code.Success.getCode() || picmListResult.getData() == null || picmListResult.getData().isEmpty()) {
                isNormal = false;
            } else {
                for (var item : picmListResult.getData()) {
                    // State.Normal = 1
                    if (item.getState() == State.None.getCode() && item.getStoreCount() < count * item.getEpMaxGet()) {
                        isNormal = false;
                        break;
                    }
                }
            }
        } else {
            isNormal = false;
        }

        // 更新投放状态
        MPPutInState newState = isNormal ? MPPutInState.Ready : MPPutInState.Lock;
        mppicrRepository.updatePutInState(mppicrId, newState, updateId, updateName, mppicr.getMallID());
    }

    //endregion

    //region 第三方后台发券状态更新

    /**
     * 第三方后台发券的时候,将当前卡券状态变成待处理
     *
     * @param mppicrId   后台发券模板ID
     * @param updateId   修改者ID
     * @param updateName 修改者姓名
     */
    public void updateMPPutInStateToWait(long mppicrId, long updateId, String updateName) {
        // 调用此接口均为系统执行，updateid维持不变
        mppicrRepository.updatePutInState(mppicrId, MPPutInState.ThirdMPWaitLoad, updateId, updateName, 0L);
    }

    //endregion

    //region 逻辑删除后台投放卡券信息

    /**
     * 逻辑删除后台投放卡券信息,本逻辑只提供给第三方后台发券功能使用
     *
     * @param mppicrId 后台发券模板ID
     * @return 响应结果
     */
    @DSTransactional
    @OpLog(table = "MPPutInCouponRule", type = LogType.Delete)
    public BizResult<?> deleteMPPutInCouponRule(long mppicrId) {
        // 逻辑和条件：只能是锁定状态，没有占用库存，没有券投放
        MPPutInCouponRule ruleEn1 = mppicrRepository.get(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));

        // 只接受删除Lock状态的后台发券模板
        if (ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
            return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能操作券数据");
        }
        OpLogContext.before(ruleEn1);
        // 检查是否有投放
        List<Long> putInCouponManageIDs = new ArrayList<>();
        if (ruleEn1.getPicmList() != null) {
            for (MPPutInInfo picm : ruleEn1.getPicmList()) {
                putInCouponManageIDs.add(picm.getPutInCouponManageID());
            }
        }

        // 获取投放列表，检查是否有投放
        if (!putInCouponManageIDs.isEmpty()) {
            GetPutListByIDsRequest getPutListParam = new GetPutListByIDsRequest();
            getPutListParam.setMallID(ruleEn1.getMallID());
            getPutListParam.setPICMIDList(putInCouponManageIDs);

            CouponResult<List<GetPutListByIDsModel>> putInCouponManageList = couponAPIClient.getPutListByIDs(getPutListParam);
            if (putInCouponManageList.getCode() == Code.Success.getCode()
                    && putInCouponManageList.getData() != null
                    && !putInCouponManageList.getData().isEmpty()) {
                return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能操作券数据");
            }
        }
        // 需要调用 Mc.Coupon.API.Client.V1.CouponAPIClient.GetInstance.GetPutListByIDsAsync

        // 检查是否有详情数据
        MPPutInCouponInfo mpici = mppiciRepository.getPutInfoList(mppicrId).stream().findFirst().orElse(null);
        if (mpici != null) {
            return BizResultUtil.fail(Code.Failure.getCode(), "已经在投放中，不能操作券数据");
        }

        // 执行物理删除
        mppicrRepository.delete(new QueryWrapper<MPPutInCouponRule>().eq("id", mppicrId));
        OpLogContext.after("删除后台投放卡券信息:"+ruleEn1.getTitle()+"-"+ruleEn1.getId());
        return BizResultUtil.setResult(Code.Success.getCode(), "", null);
    }

    //endregion

    /**
     * 导入后台发券用户信息
     */
    public MPResponse<List<MPPutInCouponInfoPageListItemDTO>> importMPPutInCouponUserInfo(
            String title, long nodeID, String desc, long mppicrID, MultipartFile file) {

        var result = new MPResponse<List<MPPutInCouponInfoPageListItemDTO>>();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (title == null || title.isEmpty()) {
            result.setCode(Code.TitleNotEmpty.getCode());
            result.setMessage(Code.TitleNotEmpty.getDesc());
            return result;
        }

        // 数据获取
        MPResponse<List<MPPutInCouponInfo>> getDataResult = mppicuiGetData(file, mppicrID);
        if (getDataResult.getCode() != Code.Success.getCode()) {
            return result;
        }
        List<MPPutInCouponInfo> infoEntityList = getDataResult.getData();

        // 数据去重
        var infoEntityList_Transfer = new ArrayList<MPPutInCouponInfo>();
        var entityList = new ArrayList<MPPutInCouponInfo>();
        for (var item : infoEntityList) {
            var item1 = new MPPutInCouponInfo();
            if (item.getUserID() == 0 &&
                    (item.getPhoneNumber() == null || item.getPhoneNumber().trim().isEmpty()) &&
                    (item.getCardNumber() == null || item.getCardNumber().trim().isEmpty())) {
                continue;
            }
            item1.setUserID(item.getUserID());
            item.setNodeID(nodeID);
            item1.setNodeID(nodeID);
            item.setCardNumber(item.getCardNumber() == null || item.getCardNumber().trim().isEmpty() ? null : item.getCardNumber().trim());
            item1.setCardNumber(item.getCardNumber());
            item.setPhoneNumber(item.getPhoneNumber() == null || item.getPhoneNumber().trim().isEmpty() ? null : item.getPhoneNumber().trim());
            item1.setPhoneNumber(item.getPhoneNumber());
            infoEntityList_Transfer.add(item);

            entityList.add(item1);
        }

        if (infoEntityList_Transfer.isEmpty()) {
            var response = new MPResponse<List<MPPutInCouponInfoPageListItemDTO>>();
            response.setCode(Code.FileNotEmpty.getCode());
            response.setMessage(Code.FileNotEmpty.getDesc());
            return response;
        }

        // 去重处理
        infoEntityList_Transfer = infoEntityList_Transfer.stream()
                .filter(distinctByKey(x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getCardNumber()))
                .collect(Collectors.toCollection(ArrayList::new));
        entityList = entityList.stream()
                .filter(distinctByKey(x -> x.getPhoneNumber() + "_" + x.getUserID() + "_" + x.getCardNumber()))
                .collect(Collectors.toCollection(ArrayList::new));

        infoEntityList = infoEntityList_Transfer;

        // 查找所有已经上传投放对象
        if (mppicrID != 0) {
            var infoList = getPutInfoList(mppicrID);
            if (infoList != null && !infoList.isEmpty()) {
                var infoEntityList_Normal = new ArrayList<MPPutInCouponInfo>(); // 未重复的数据
                // 筛选不重复的数据
                for (var item : infoEntityList) {
                    var findEn = infoList.stream()
                            .filter(x -> x.getUserID() == item.getUserID() &&
                                    Objects.equals(x.getPhoneNumber(), item.getPhoneNumber()) &&
                                    Objects.equals(x.getCardNumber(), item.getCardNumber()))
                            .findFirst()
                            .orElse(null);
                    if (findEn == null) {
                        infoEntityList_Normal.add(item);
                    }
                }
                infoEntityList = infoEntityList_Normal;
            }
        }
        if (mppicrID == 0) {
            if (infoEntityList != null && !infoEntityList.isEmpty()) {
                // 生成后台券发放模板数据
                var mppicr = new MPPutInCouponRule();
                mppicr.setCreateID(currentUser.getId());
                mppicr.setCreateName(currentUser.getRealName());
                mppicr.setIsRightAway(true);
                mppicr.setSendNodeId(nodeID);
                mppicr.setPutInObject(MpSendCouponObject.Custom.getCode());
                mppicr.setPutInState(MPPutInState.Ready.getCode());
                mppicr.setTitle(title);
                mppicr.setDesc(desc);

                // 新增[后台发券模板]
                var data = addMPPutInCouponRule(mppicr, infoEntityList);
                mppicrID = data.getData();
            }
        } else {
            if (infoEntityList != null && !infoEntityList.isEmpty()) {
                long finalMppicrID = mppicrID;
                // 再次补全后台发券详情
                infoEntityList.forEach(x -> x.setMpPutInCouponRuleID(finalMppicrID));
                boolean isSaveInfo = true; // 是否存储详细信息
                boolean isPutCouponSuccess = true; // 投放库存是否成功
                String putCouponLess = ""; // 库存不足的券
                // 查找后台发券主表信息
                var ruleEntity = getMPPutInRuleById(mppicrID);
                if (ruleEntity == null) {
                    result.setCode(Code.DataError.getCode());
                    result.setMessage(Code.DataError.getDesc());
                    return result;
                }
                // 备份的投放数据
                var backUpsList = new ArrayList<PutCouponBackups>();

                // 查找已经投放用户数量
                var tfCount = cardVoucherRuleService.countUser(0, mppicrID);

                if (ruleEntity.getPicmList() != null && !ruleEntity.getPicmList().isEmpty()) {
                    var normalList = ruleEntity.getPicmList().stream()
                            .filter(x -> x.getState() == State.Normal.getCode())
                            .collect(Collectors.toList());

                    if (normalList != null && !normalList.isEmpty()) {
                        // 本次投放的量 infoEntityList.size()
                        int totalCount = (int) (tfCount + infoEntityList.size());

                        int index = 1;

                        // 获取券投放信息
                        var opeParamList = new ArrayList<PutInCouponEntity>();

                        GetPutListByIDsRequest getPutListByIDsParam = new GetPutListByIDsRequest();
                        getPutListByIDsParam.setPICMIDList(normalList.stream()
                                .map(x -> x.getPutInCouponManageID())
                                .collect(Collectors.toList()));

                        CouponResult<List<GetPutListByIDsModel>> putInCouponManageList = couponAPIClient.getPutListByIDs(getPutListByIDsParam);

                        for (var item : normalList) {
                            var putManageEn = putInCouponManageList.getData().stream()
                                    .filter(x -> x.getId() == item.getPutInCouponManageID())
                                    .findFirst()
                                    .orElse(null);

                            if (putManageEn != null && putManageEn.getState() == State.Normal.getCode()) {
                                // 修改券投放
                                Map<Long, Integer> picmEpMaxGet = new HashMap<>();
                                picmEpMaxGet.put(item.getPutInCouponManageID(), -1);

                                var updateResult = updateCouponPutInNew(ruleEntity, ruleEntity.getTitle(),
                                        ruleEntity.getDesc(), picmEpMaxGet, totalCount, currentUser.getId(),
                                        currentUser.getRealName());

                                if (BizResultUtil.isSuccess(updateResult)) { // 投放成功
                                    var backUpsEn = new PutCouponBackups();
                                    backUpsEn.setEPMaxGet(putManageEn.getEpMaxGet());
                                    backUpsEn.setMPPICRID(mppicrID);
                                    backUpsEn.setPICMID(putManageEn.getId());
                                    backUpsEn.setStoreCount((int) tfCount);
                                    backUpsEn.setTitle(ruleEntity.getTitle());
                                    backUpsEn.setUpdateId(ruleEntity.getUpdateID());
                                    backUpsEn.setUpdateName(ruleEntity.getUpdateName());
                                    backUpsList.add(backUpsEn);
                                } else {
                                    putCouponLess = "【" + updateResult.getData() + "】," + updateResult.getMsg();
                                    isSaveInfo = false;
                                    isPutCouponSuccess = false;
                                    break;
                                }

                                if (index == 1) {
                                    int finalIndex = index;
                                    infoEntityList.forEach(x -> x.setRank(finalIndex));
                                    if (putManageEn != null) {
                                        infoEntityList.forEach(x -> x.setCardVoucherRuleID(putManageEn.getCardVoucherRuleID()));
                                    }
                                } else {
                                    entityList.forEach(x -> x.setCardVoucherRuleID(0L));
                                    var thirdEn = entityList;
                                    int finalIndex = index;
                                    thirdEn.forEach(x -> x.setRank(finalIndex));
                                    thirdEn.forEach(x -> x.setMpPutInCouponRuleID(finalMppicrID));
                                    if (putManageEn != null) {
                                        thirdEn.forEach(x -> x.setCardVoucherRuleID(putManageEn.getCardVoucherRuleID()));
                                    }
                                    infoEntityList.addAll(thirdEn);
                                }
                                index++;
                            }
                        }
                    }
                }

                if (!isPutCouponSuccess) {
                    var failResult = mppicuiFailHandle(backUpsList, ruleEntity, tfCount, putCouponLess);
                    return failResult;
                }

                if (isSaveInfo) {
                    // 新增数据
                    addMPPutInCouponInfoList(infoEntityList, currentUser.getId(), currentUser.getRealName());
                    // 更新投放状态
                    updatePutInStateToSave(mppicrID, currentUser.getId(), currentUser.getRealName());
                }
            }
        }

        long finalMppicrID1 = mppicrID;
        BizResult<MPPutInCouponInfoPageListResponse> pageResult = getByMPPutInCouponInfoPageList(new MPPutInCouponInfo() {{
            setMpPutInCouponRuleID(finalMppicrID1);
        }});
        result.setCode(pageResult.getBizCode());
        result.setMessage(pageResult.getMsg());
        if (pageResult.getData() != null) {
            result.setData(pageResult.getData().getList());
            result.setCount(pageResult.getData().getCount());
        }

        return result;
    }

    /**
     * 上传失败的数据操作
     */
    private MPResponse mppicuiFailHandle(List<PutCouponBackups> backUpsList, MPPutInCouponRule ruleEntity,
                                         long tfCount, String putCouponLess) {
        MPResponse result = new MPResponse();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        if (!backUpsList.isEmpty()) {
            // 修改券投放
            Map<Long, Integer> picmEpMaxGet = new HashMap<>();
            for (var x : backUpsList) {
                picmEpMaxGet.put(x.getPICMID(), -1);
            }

            updateCouponPutInNew(ruleEntity, ruleEntity.getTitle(), ruleEntity.getDesc(),
                    picmEpMaxGet, tfCount, currentUser.getId(), currentUser.getRealName());
        }
        result.setCode(Code.DataOverflow.getCode());
        result.setMessage("上传失败，" + putCouponLess);
        return result;
    }

    /**
     * 获取后台发券批量上传用户的数据
     */
    private MPResponse<List<MPPutInCouponInfo>> mppicuiGetData(MultipartFile file, long mppicrID) {
        MPResponse<List<MPPutInCouponInfo>> result = new MPResponse<>();

        String path = "upload";
        path += "/MPPutInCoupon";
        List<Map<String, Object>> dt = ExcelUtil.convertDataTable(file, path);
        if (dt == null || dt.isEmpty()) {
            result.setCode(Code.FileNotEmpty.getCode());
            result.setMessage(Code.FileNotEmpty.getDesc());
            return result;
        }

        // 模板验证

        MPResponse columnCheck = mppicuiColumnCheck(dt);
        if (columnCheck.getCode() != Code.Success.getCode()) {
            result.setCode(columnCheck.getCode());
            result.setMessage(columnCheck.getMessage());
            return result;
        }
        // 把DataTable转换为实体（Excel列名为PascalCase，直接按列名取值）
        List<MPPutInCouponInfo> infoEntityList = new ArrayList<>(dt.size());
        for (Map<String, Object> row : dt) {
            MPPutInCouponInfo entity = new MPPutInCouponInfo();
            Object userIdVal = row.get("UserID");
            if (userIdVal != null && !userIdVal.toString().isBlank()) {
                entity.setUserID(Long.parseLong(userIdVal.toString().trim()));
            }
            Object phoneVal = row.get("PhoneNumber");
            entity.setPhoneNumber(phoneVal == null ? null : phoneVal.toString());
            Object cardVal = row.get("CardNumber");
            entity.setCardNumber(cardVal == null ? null : cardVal.toString());
            infoEntityList.add(entity);
        }

        // 数据简单校验
        if (infoEntityList.size() > 10000) {
            result.setCode(Code.DataOverflow.getCode());
            result.setMessage("上传失败，最多只可上传10000条数据！");
            return result;
        }

        // 后台发券用户导入的xss校验
        mppicuiXss(infoEntityList);

        var findLenth = infoEntityList.stream()
                .filter(x -> x.getCardNumber() != null && !x.getCardNumber().isEmpty() && x.getCardNumber().length() > 20)
                .findFirst()
                .orElse(null);

        if (findLenth != null) {
            var mess = "";
            if (findLenth.getPhoneNumber() != null && !findLenth.getPhoneNumber().isEmpty()) {
                mess += ",手机号:" + findLenth.getPhoneNumber();
            }
            if (findLenth.getCardNumber() != null && !findLenth.getCardNumber().isEmpty()) {
                mess += ",会员卡号:" + findLenth.getCardNumber();
            }
            if (findLenth.getUserID() > 0) {
                mess += ",用户ID:" + findLenth.getUserID();
            }
            if (mess.startsWith(",")) {
                mess = mess.substring(1);
            }

            result.setCode(Code.DataOverflow.getCode());
            result.setMessage("上传失败，存在会员卡号过长的数据！最长长度20," + mess);
            return result;
        }

        if (mppicrID > 0) {
            var infoCount = getPutInfoListCount(mppicrID);
            if ((infoEntityList.size() + infoCount) > 10000) {
                result.setCode(Code.DataOverflow.getCode());
                result.setMessage("上传失败，最多只可上传10000条数据！");
                return result;
            }
        }

        if (mppicrID > 0) {
            var ruleEn1 = getMPPutInRuleById(mppicrID);
            if (ruleEn1 == null) {
                result.setCode(Code.DataError.getCode());
                result.setMessage(Code.DataError.getDesc());
                return result;
            }
            if (ruleEn1.getPutInState() != MPPutInState.Ready.getCode()
                    && ruleEn1.getPutInState() != MPPutInState.Lock.getCode()) {
                result.setCode(Code.Failure.getCode());
                result.setMessage("上传失败，已经在投放中,不能上传数据");
                return result;
            }
        }

        result.setCode(Code.Success.getCode());
        result.setData(infoEntityList);
        return result;
    }

    /**
     * 后台发券用户导入的xss校验
     */
    private void mppicuiXss(List<MPPutInCouponInfo> infoEntityList) {
        for (var info : infoEntityList) {
            if (info.getPhoneNumber() != null && !info.getPhoneNumber().trim().isEmpty()) {
                info.setPhoneNumber(Sanitizer.getSafeHtml(info.getPhoneNumber()));
            }
            if (info.getCardNumber() != null && !info.getCardNumber().trim().isEmpty()) {
                info.setCardNumber(Sanitizer.getSafeHtml(info.getCardNumber()));
            }
        }
    }

    /**
     * 后台发券用户批量导入的列模板校验
     */
    private MPResponse mppicuiColumnCheck(List<Map<String, Object>> dt) {
        boolean isUserID = false;
        boolean isPhoneNumber = false;
        boolean isCardNumber = false;

        if (!dt.isEmpty()) {
            Map<String, Object> firstRow = dt.get(0);
            for (String columnName : firstRow.keySet()) {
                switch (columnName) {
                    case "UserID":
                        isUserID = true;
                        break;
                    case "PhoneNumber":
                        isPhoneNumber = true;
                        break;
                    case "CardNumber":
                        isCardNumber = true;
                        break;
                }
            }
        }

        if (!isUserID || !isPhoneNumber || !isCardNumber) {
            return new MPResponse(Code.FileTemplateError.getCode(), Code.FileTemplateError.getDesc());
        }

        return new MPResponse(Code.Success.getCode(), "");
    }

    private static <T> java.util.function.Predicate<T> distinctByKey(java.util.function.Function<? super T, ?> keyExtractor) {
        Map<Object, Boolean> seen = new HashMap<>();
        return t -> seen.putIfAbsent(keyExtractor.apply(t), Boolean.TRUE) == null;
    }

    public static class PutCouponBackups {
        private Long MPPICRID;
        private String Title;
        private Long PICMID;
        private Long MallID;
        private Integer StoreCount;
        private Long UpdateId;
        private String UpdateName;
        private Integer EPMaxGet;

        public Long getMPPICRID() {
            return MPPICRID;
        }

        public void setMPPICRID(Long mPPICRID) {
            MPPICRID = mPPICRID;
        }

        public String getTitle() {
            return Title;
        }

        public void setTitle(String title) {
            Title = title;
        }

        public Long getPICMID() {
            return PICMID;
        }

        public void setPICMID(Long pICMID) {
            PICMID = pICMID;
        }

        public Long getMallID() {
            return MallID;
        }

        public void setMallID(Long mallID) {
            MallID = mallID;
        }

        public Integer getStoreCount() {
            return StoreCount;
        }

        public void setStoreCount(Integer storeCount) {
            StoreCount = storeCount;
        }

        public Long getUpdateId() {
            return UpdateId;
        }

        public void setUpdateId(Long updateId) {
            UpdateId = updateId;
        }

        public String getUpdateName() {
            return UpdateName;
        }

        public void setUpdateName(String updateName) {
            UpdateName = updateName;
        }

        public Integer getEPMaxGet() {
            return EPMaxGet;
        }

        public void setEPMaxGet(Integer ePMaxGet) {
            EPMaxGet = ePMaxGet;
        }
    }
}
