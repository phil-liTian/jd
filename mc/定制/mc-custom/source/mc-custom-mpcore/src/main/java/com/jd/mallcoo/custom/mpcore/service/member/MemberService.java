package com.jd.mallcoo.custom.mpcore.service.member;

import java.time.LocalDateTime;

import com.alibaba.excel.EasyExcel;
import com.alibaba.excel.context.AnalysisContext;
import com.alibaba.excel.event.AnalysisEventListener;

import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.common.utils.FileUtil;
import com.jd.mallcoo.custom.mp.contract.base.Pager;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeBatchDto;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeImportDto;
import com.jd.mallcoo.custom.mp.contract.dto.member.BonusChangeRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.common.BatchImportRequest;
import com.jd.mallcoo.custom.mp.contract.request.common.ReChangeBonusChangeRequest;
import com.jd.mallcoo.custom.mp.contract.request.member.getBonusChangeBatchListRequest;
import com.jd.mallcoo.custom.mp.contract.request.member.getBonusChangeRecordListRequest;
import com.jd.mallcoo.custom.mpcore.client.dto.BaseMcAPIResponse;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMallCardResponse;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusBatchRequest;
import com.jd.mallcoo.custom.mpcore.client.user.dto.ModifyVipBonusBatchResponse;
import com.jd.mallcoo.custom.mpcore.repository.mongo.AutoIncrementedStringRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.IRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.service.AsyncService;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.mpcore.utils.ExcelUtil;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeBatch;
import com.jd.mallcoo.custom.pojo.mongo.bonus.BonusChangeRecord;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.aspectj.weaver.ast.Var;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.data.mongodb.core.query.Update;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.concurrent.*;
import java.util.stream.Collectors;
import java.util.stream.Stream;

/**
 * @author : penghaiqing3
 * @date : 2024/6/3 11:08
 * @desc : 文件描述
 */
@Service
public class MemberService extends ServiceBase {

    @Autowired
    private IRepository<BonusChangeBatch> bonusChangeBatchRepository;
    @Autowired
    private IRepository<BonusChangeRecord> bonusChangeRecordRepository;
    @Autowired
    private AutoIncrementedStringRepository autoIncrementedStringRepository;
    @Autowired
    private ClientUser clientUser;
    @Autowired
    private AsyncService asyncService;
    @Autowired
    private RedisUtils redisTemplate;
    /**
     * 批量查询导入记录
     *
     * @param request
     * @return
     */
    public Pager<BonusChangeBatchDto> getBonusChangeBatchList(getBonusChangeBatchListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.CREATE_TIME));
        return bonusChangeBatchRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, BonusChangeBatchDto.class, sortFunction, null);
    }

    /**
     * 查询积分调整记录
     *
     * @param request
     * @return
     */
    public Pager<BonusChangeRecordDto> getBonusChangeRecordList(getBonusChangeRecordListRequest request) {
        Criteria criteria = Criteria.where("MallID").is(request.getMallID());
        if (StringUtils.isNotBlank(request.getMobile())) {
            criteria.and("mobile").is(request.getMobile());
        }
        if (StringUtils.isNotBlank(request.getBatchNo())) {
            criteria.and("batchNo").is(request.getBatchNo());
        }
        if (request.getStatus() != null) {
            criteria.and("execStatus").is(request.getStatus());
        }
        if (StringUtils.isNotBlank(request.getCardNo())) {
            criteria.and("cardNo").is(request.getCardNo());
        }
        if (request.getStartTime() != null && request.getEndTime() != null) {
            criteria.and("CreateTime").gte(request.getStartTime())
                    .lt(request.getEndTime());
        }
        ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.DESC, DBConsts.UPDATE_TIME));
        return bonusChangeRecordRepository.getPage(request.getPageIndex(), request.getPageSize(), criteria, BonusChangeRecordDto.class, sortFunction, null);
    }

    /**
     * 批量导入积分
     *
     * @param request
     * @return
     */
    public BizResult importBonusChangeData(BatchImportRequest request) {
        // 生成批次记录
        BonusChangeBatch bonusChangeBatch = new BonusChangeBatch();
        var batchNo = autoIncrementedStringRepository
                .getNextCode("BCB",
                        request.getMallID(),
                        "BonusChangeBatch",
                        "BatchNo", "0000000");
        bonusChangeBatch.setBatchNo(batchNo);
        bonusChangeBatch.setBatchStatus(0);
        bonusChangeBatch.setTotal(0);
        bonusChangeBatch.setUnknowCount(0);
        bonusChangeBatch.setSuccessCount(0);
        bonusChangeBatch.setFailCount(0);
        bonusChangeBatch.setFileUrl(request.getFileUrl());
        bonusChangeBatch.setFileName(request.getFileName());
        bonusChangeBatch.setMallid(request.getMallID());
        bonusChangeBatch.setBizStatus(1);
        bonusChangeBatch.setIsDel(false);
        defaualVal(bonusChangeBatch);
        bonusChangeBatch = bonusChangeBatchRepository.saveEntity(bonusChangeBatch);

        // 初始化导入数据
        BonusChangeBatch finalBonusChangeBatch = bonusChangeBatch;
        asyncService.asyncDo(()->readExcelData(finalBonusChangeBatch));
        return BizResultUtil.success();
    }

    private void execChangeBonus(Long mallid, String batchNo) {
        // 异步执行
        asyncService.asyncDo(() -> {
            var  batch = bonusChangeBatchRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(mallid)
                    .and("batchNo").is(batchNo),true);
            if(batch==null || batch.getSuccessCount()==batch.getTotal())
            {
                return;
            }

            // 更新状态
            Update updateBatchStatus = new Update();
            updateBatchStatus.set("batchStatus",1);
            bonusChangeBatchRepository.update(new Query(Criteria.where(DBConsts.ID).is(batch.getId())),updateBatchStatus);

            // 未执行或这执行失败的，直接执行
            long lastId = -1;
            while (lastId !=0)
            {
                var criteria = Criteria.where(DBConsts.MAll_ID).is(mallid)
                        .and("batchNo").is(batchNo)
                        .and("execStatus").in(0, -1)
                        .and(DBConsts.ID).gt(lastId);
                Query query = new Query(criteria);
                query.skip(0).limit(10);
                ISortFunction sortFunction = x -> x.with(Sort.by(Sort.Direction.ASC, DBConsts.ID));
                var records = bonusChangeRecordRepository.query(query, sortFunction,true);

                if (records.size() > 0) {
                    lastId = records.stream().max(Comparator.comparingLong(BonusChangeRecord::getId))
                            .get().getId();
                    var modifyVipBonusBatchs = new ArrayList<ModifyVipBonusBatchRequest.ModifyVipBonusList>();
                    for (BonusChangeRecord bonusChangeRecord : records) {
                        if(bonusChangeRecord.getUserId()==null)
                        {
                            try {
                                var card_res
                                        = clientUser.getMallCard(new GetMallCardRequest(bonusChangeRecord.getMallid(), 0,
                                        bonusChangeRecord.getCardNo(), bonusChangeRecord.getMobile()));
                                bonusChangeRecord.setUpdateTime(LocalDateTime.now());
                                if (card_res.getCode() == 1) {
                                    bonusChangeRecord.setUserId(card_res.getData().getUID());
                                    bonusChangeRecord.setUserName("");
                                    bonusChangeRecord.setCardNo(card_res.getData().getCardNo());
                                } else {
                                    bonusChangeRecord.setExecStatus(-1);
                                    bonusChangeRecord.setRemark(card_res.getMessage());
                                    updateChangeRecordStatus(bonusChangeRecord);
                                }
                            } catch (Exception x) {}
                        }

                        ModifyVipBonusBatchRequest.ModifyVipBonusList modifyVipBonus = new ModifyVipBonusBatchRequest.ModifyVipBonusList();
                        if (bonusChangeRecord.getUserId() != null && bonusChangeRecord.getBonus()!=0) {
                            modifyVipBonus.setBonusAction(4);//手动调整
                            modifyVipBonus.setRefID(bonusChangeRecord.getBusinessNo());
                            modifyVipBonus.setBonus(bonusChangeRecord.getBonus());
                            modifyVipBonus.setUserID(bonusChangeRecord.getUserId());
                            modifyVipBonus.setMallID(bonusChangeRecord.getMallid());
                            modifyVipBonus.setReason(bonusChangeRecord.getReason());
                            modifyVipBonus.setCreatorId((int)bonusChangeRecord.getCreatorId());
                            modifyVipBonus.setCreator(bonusChangeRecord.getCreator());
                            modifyVipBonus.setBonusTime(LocalDateTime.now());
                            modifyVipBonusBatchs.add(modifyVipBonus);
                        }
                        else{
                            bonusChangeRecord.setExecStatus(-1);
                            bonusChangeRecord.setRemark("用户信息不存在或积分为0");
                            updateChangeRecordStatus(bonusChangeRecord);
                        }
                    }
                    if (modifyVipBonusBatchs != null && modifyVipBonusBatchs.size() > 0) {
                        ModifyVipBonusBatchRequest modifyVipBonusBatchRequest = new ModifyVipBonusBatchRequest();
                        modifyVipBonusBatchRequest.setModifyVipBonusList(modifyVipBonusBatchs);
                        BaseMcAPIResponse<ModifyVipBonusBatchResponse> modifyVipBonusBatchRes = clientUser.ModifyVipBonusBatch(modifyVipBonusBatchRequest);
                        if (modifyVipBonusBatchRes.getCode() == 1
                                && modifyVipBonusBatchRes.getData() != null
                                && modifyVipBonusBatchRes.getData().getReturnList() != null) {
                            // 状态
                            updateRecordChangeStatus(batch.getId(),records, modifyVipBonusBatchRes.getData().getReturnList());
                        }
                    }
                }
                else
                    lastId = 0;
            }
            // 全部执行完成，计算数量
            var successCount = bonusChangeRecordRepository.count(Criteria.where(DBConsts.MAll_ID).is(mallid)
                    .and("batchNo").is(batchNo).and("execStatus").is(1));//成功数
            var failCount = bonusChangeRecordRepository.count(Criteria.where(DBConsts.MAll_ID).is(mallid)
                    .and("batchNo").is(batchNo).and("execStatus").is(-1));//失败数
            var unknowCount = bonusChangeRecordRepository.count(Criteria.where(DBConsts.MAll_ID).is(mallid)
                    .and("batchNo").is(batchNo).and("execStatus").is(0));//失败数
            BonusChangeBatch exist_change = bonusChangeBatchRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(mallid)
                    .and("batchNo").is(batchNo));
            exist_change = exist_change.CreateEntity();
            exist_change.setSuccessCount((int) successCount);
            exist_change.setFailCount((int) failCount);
            exist_change.setUnknowCount((int) unknowCount);
            exist_change.setBatchStatus(2);
            exist_change.setUpdateTime(LocalDateTime.now());
            if (failCount == 0 && successCount == 0)
                exist_change.setBatchStatus(0);
            bonusChangeBatchRepository.updateById(exist_change);
        });
    }

    private void updateChangeRecordStatus(BonusChangeRecord bonusChangeRecord) {
        Update update = new Update();
        update.set("execStatus", bonusChangeRecord.getExecStatus());
        update.set("userId", bonusChangeRecord.getUserId());
        update.set("cardNo", bonusChangeRecord.getCardNo());
        update.set("remark", bonusChangeRecord.getRemark());
        update.set("updateTime",LocalDateTime.now());
        Query up_query = new Query(Criteria.where(DBConsts.ID).is(bonusChangeRecord.getId()));
        bonusChangeRecordRepository.update(up_query,update);
    }

    private void updateRecordChangeStatus(long  batchId,List<BonusChangeRecord> records,
                                          List<ModifyVipBonusBatchResponse.ModifyVipBonusBatchReturn> modifys) {
        Update incUpdate = new Update();
        var succCount = modifys.stream().filter(e->e.getCode()==1||e.getCode() == 3).count();
        var failCount =  modifys.stream().filter(e->e.getCode()!=1&&e.getCode() != 3).count();
        incUpdate.inc("successCount",succCount);
        incUpdate.inc("failCount",failCount);
        incUpdate.inc("unknowCount",-(succCount+failCount));
        bonusChangeBatchRepository.findOneAndUpdate(Criteria.where(DBConsts.ID).is(batchId),incUpdate,false);

        for (var modify : modifys) {
            BonusChangeRecord record = records.stream().filter(e->e.getBusinessNo().equals(modify.getRefID()))
                    .findFirst().orElse(null);
            if (record != null) {
                // 修改指定字段信息
                Update update = new Update();
                var isSuccess = (modify.getCode() == 1 || modify.getCode() == 3);
                update.set("execStatus",isSuccess ? 1 : -1);
                if(isSuccess)
                    modify.setMsg("成功");
                update.set("remark",modify.getMsg());
                update.set("userId",record.getUserId());
                update.set("cardNo",record.getCardNo());
                update.set("updateTime",LocalDateTime.now());
                Query query = new Query(Criteria.where(DBConsts.ID).is(record.getId()));
                bonusChangeRecordRepository.update(query,update);
            }
        }
    }

    public BizResult reChangeBonusChange(ReChangeBonusChangeRequest request) {
        BonusChangeBatch changeBatch = bonusChangeBatchRepository.queryOne(Criteria.where(DBConsts.MAll_ID).is(request.getMallID())
                .and("batchNo").is(request.getBatchNo()));
        if (changeBatch == null)
            return BizResultUtil.fail("导入批次信息不存在");
        if (changeBatch.getSuccessCount() == changeBatch.getTotal()) {
            return BizResultUtil.fail("该批次数据已处理完成");
        }
        // 重新执行
        execChangeBonus(changeBatch.getMallid(), changeBatch.getBatchNo());;
        return BizResultUtil.success();
    }

    private BizResult<Integer> readExcelData(BonusChangeBatch bonusChangeBatch) {
        //region 下载
        String localFile = "";
        try {
            localFile = FileUtil.downloadHttpUrl(bonusChangeBatch.getFileUrl(), "importBonusChangeDataTemp/".concat(String.valueOf(bonusChangeBatch.getMallid())), bonusChangeBatch.getFileName());
        } catch (Exception ex) {
            return new BizResult(0, "下载文件失败");
        }
        //endregion
        java.util.concurrent.atomic.AtomicInteger counter = new java.util.concurrent.atomic.AtomicInteger();

        String finalLocalFile = localFile;
        EasyExcel.read(localFile, BonusChangeImportDto.class, new AnalysisEventListener<BonusChangeImportDto>() {

            /**
             * 单次缓存的数据量
             */
            public static final int BATCH_COUNT = 100;
            /**
             * 临时存储集合
             */
            private List<BonusChangeRecord> recordList = new ArrayList<>();

            @Override
            public void invoke(BonusChangeImportDto bonusChangeImportDto, AnalysisContext analysisContext) {
                counter.incrementAndGet();
                BonusChangeRecord bonusChangeRecord = new BonusChangeRecord();
                bonusChangeRecord.setBatchId(bonusChangeBatch.getId());
                bonusChangeRecord.setBatchNo(bonusChangeBatch.getBatchNo());
                bonusChangeRecord.setMobile(bonusChangeImportDto.getMobile());
                bonusChangeRecord.setExecStatus(0);
                if(bonusChangeImportDto.getDecBonus()!=null)
                {
                    bonusChangeRecord.setBonus(-Math.abs(bonusChangeImportDto.getDecBonus()));
                    bonusChangeRecord.setReason(bonusChangeImportDto.getDecReason());
                }
                else if(bonusChangeImportDto.getAddBonus()!=null)
                {
                    bonusChangeRecord.setBonus(Math.abs(bonusChangeImportDto.getAddBonus()));
                    bonusChangeRecord.setReason(bonusChangeImportDto.getAddReason());
                }
                else{
                    bonusChangeRecord.setBonus(0);
                }

                bonusChangeRecord.setMallid(bonusChangeBatch.getMallid());
                defaualVal(bonusChangeRecord);
                bonusChangeRecord.setBizStatus(1);
                bonusChangeRecord.setIsDel(false);
                var businessNo = autoIncrementedStringRepository
                        .getNextCode("BCR",
                                bonusChangeBatch.getMallid(),
                                "BonusChangeRecord",
                                "BusinessNo", "0000000");
                bonusChangeRecord.setBusinessNo(businessNo);
                recordList.add(bonusChangeRecord);
                if (recordList.size() >= BATCH_COUNT) {
                    // 批量保存
                    bonusChangeRecordRepository.batchSaveEntity(recordList);
                    recordList.clear();
                }
            }

            @Override
            public void doAfterAllAnalysed(AnalysisContext analysisContext) {
                // 所有数据解析完成，执行保存操作
                if (recordList.size() > 0)
                    bonusChangeRecordRepository.batchSaveEntity(recordList);
                recordList.clear();
                // 读取完毕更新信息
                bonusChangeBatch.setTotal(counter.get());
                bonusChangeBatch.setBatchStatus(0);
                if(bonusChangeBatch.getTotal() == 0)
                    bonusChangeBatch.setBatchStatus(2);
                // 更新
                Update update = new Update();
                update.set("total",bonusChangeBatch.getTotal());
                update.set("unknowCount",bonusChangeBatch.getTotal());
                update.set("batchStatus",bonusChangeBatch.getBatchStatus());
                update.set("updateTime",LocalDateTime.now());
                bonusChangeBatchRepository.update(new Query(Criteria.where(DBConsts.ID).is(bonusChangeBatch.getId())),
                        update);
                execChangeBonus(bonusChangeBatch.getMallid(), bonusChangeBatch.getBatchNo());
                FileUtil.deleteFile(finalLocalFile);
            }
        }).sheet(0).doRead();

        if (counter.get() == 0)
            return new BizResult(0, "导入的数据为空");

        return BizResultUtil.success(counter.get());
    }
}
