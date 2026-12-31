package com.jd.mallcoo.mp.mp.core.business.maintenance;

import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MaintenanceRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.MaintenanceHistoryRepo;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.BasicDataRepo;
import com.jd.mallcoo.mp.mp.core.business.MainTenanceBusiness;
import com.jd.mallcoo.mp.pojo.entity.maintenance.Maintenance;
import com.jd.mallcoo.mp.pojo.entity.maintenance.MaintenanceHistory;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.common.enums.AuditStatus;
import com.jd.mallcoo.mp.common.enums.basic.BasicDataType;
import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.mp.contract.dto.MaintenanceViewModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.transaction.annotation.Transactional;

import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.List;
import java.util.ArrayList;
import java.util.stream.Collectors;

/**
 * 维保业务服务
 * 对应C#: Mc.Mall.MP.Business.MaintenanceBusiness
 */
@Service
public class MaintenanceBusiness {

    @Autowired
    private MaintenanceRepo maintenanceRepo;

    @Autowired
    private MaintenanceHistoryRepo historyRepo;

    @Autowired
    private MallRepository mallRepository;

    @Autowired
    private BasicDataRepo basicDataRepo;

    @Autowired
    private MainTenanceBusiness mainTenanceBusiness;

    /**
     * 新增维保数据
     * @param entity 维保实体
     * @return 维保实体
     */
    @Transactional
    public Maintenance maintenanceAdd(Maintenance entity) {
        maintenanceRepo.save(entity);
        return entity;
    }

    @Transactional
    public boolean maintenanceModify(Maintenance entity) {
        try {
            Maintenance result = maintenanceRepo.maintenanceModify(entity);
            return result != null;
        } catch (Exception e) {
            return false;
        }
    }

    @Transactional
    public boolean importMaintenance(List<Maintenance> entities, List<Maintenance> modifyEntities) {
        try {
            if (entities != null && !entities.isEmpty()) {
                maintenanceRepo.insertBatch(entities);
            }

            if (modifyEntities != null && !modifyEntities.isEmpty()) {
                for (Maintenance item : modifyEntities) {
                    maintenanceRepo.maintenanceModify(item);
                }
            }

            return true;
        } catch (Exception e) {
            return false;
        }
    }

    public Maintenance getById(Long id) {
        return maintenanceRepo.findById(id);
    }

    public Maintenance getByMallId(Long mallId) {
        return maintenanceRepo.findByMallId(mallId);
    }

    /**
     * 修改商场状态时同步修改维保的商场状态
     * 对应C#: ModifyMaintenanceMallStatus
     * @param mallId 商场ID
     * @param mallStatus 商场状态
     * @param updatorID 修改人ID
     * @param updator 修改人名称
     * @return 修改后的维保实体
     */
    public Maintenance modifyMaintenanceMallStatus(Long mallId, Status mallStatus, Long updatorID, String updator) {
        return maintenanceRepo.modifyMaintenanceMallStatus(mallId, mallStatus.getCode(), updatorID, updator);
    }

    /**
     * 修改维保基础数据
     * 对应C#: ModifyByMallID
     * @param mallId 商场ID
     * @param name 商场名称
     * @param city 城市
     * @param address 地址
     */
    public void modifyByMallID(Long mallId, String name, String city, String address) {
        maintenanceRepo.modifyByMallId(mallId, name, city, address);
    }

    /**
     * 列表查询
     * @param areaId 区域ID
     * @param isEmergencyDelay 是否紧急延期
     * @param status 维保状态
     * @param mallId 商场ID
     * @param stopStartTime 开始时间
     * @param stopEndTime 结束时间
     * @param mallType 商场类型
     * @param pageIndex 第几页
     * @param pageSize 每页数据
     * @return 维保视图模型列表和总数
     */
    public MaintenanceListResult getMaintenanceList(String areaId, Boolean isEmergencyDelay, MaintenanceStatus status,
                                                     Long mallId, LocalDateTime stopStartTime, LocalDateTime stopEndTime, 
                                                     Integer mallType, int pageIndex, int pageSize) {
        var tupleList = maintenanceRepo.getList(areaId, mallId, isEmergencyDelay, status, 
                                                      stopStartTime, stopEndTime, mallType, pageIndex, pageSize);
        
        // 查询维保历史
        List<MaintenanceHistory> historyList = new ArrayList<>();
        if (tupleList.getKey() != null && !tupleList.getKey().isEmpty()) {
            List<Long> maintenanceIdList = tupleList.getKey().stream()
                .map(Maintenance::getId)
                .collect(Collectors.toList());
            historyList = historyRepo.findByMaintenanceIdList(maintenanceIdList);
        }
        
        List<MaintenanceViewModel> viewModelList = changeViewModel(tupleList.getKey(), historyList);
        return new MaintenanceListResult(viewModelList, tupleList.getValue());
    }

    /**
     * 根据MallIDList查询数据
     * @param mallIdList 商场ID集合
     * @return 非空缺的MallID集合与空缺的MallID集合
     */
    public MallIdListResult getListByMallIdList(List<Long> mallIdList) {
        List<Long> idList = new ArrayList<>();
        List<Maintenance> list = maintenanceRepo.findByMallIdIn(mallIdList);
        
        if (list != null && !list.isEmpty()) {
            List<Maintenance> noneList = list.stream()
                .filter(x -> x.getStatus() != null && x.getStatus() == MaintenanceStatus.None.getCode())
                .collect(Collectors.toList());
            List<Maintenance> otherList = list.stream()
                .filter(x -> x.getStatus() == null || x.getStatus() != MaintenanceStatus.None.getCode())
                .collect(Collectors.toList());
            
            List<Long> noneMallIdList = noneList.stream()
                .map(Maintenance::getMallId)
                .collect(Collectors.toList());
            
            if (otherList != null && !otherList.isEmpty()) {
                idList = otherList.stream()
                    .map(Maintenance::getMallId)
                    .collect(Collectors.toList());
            }
            return new MallIdListResult(idList, noneMallIdList);
        } else {
            return new MallIdListResult(idList, idList);
        }
    }

    /**
     * 根据MallID修改基础维保信息
     * @param mallId 商场ID
     * @param name 商场名称
     * @param city 城市
     * @param address 地址
     */
    @Transactional
    public void modifyByMallId(Long mallId, String name, String city, String address) {
        maintenanceRepo.modifyByMallId(mallId, name, city, address);
    }

    /**
     * 申请续保或申请延期
     * @param historyEn 申请历史
     * @param desc 描述信息
     * @param contractNumber 合同号
     * @return 申请历史和消息
     */
    @Transactional
    public HistoryResult applyRenewal(MaintenanceHistory historyEn, String desc, String contractNumber) {
        // 查询维保
        Maintenance maintenanceEn = maintenanceRepo.findById(historyEn.getMaintenanceId());
        if (maintenanceEn == null) {
            return new HistoryResult(new MaintenanceHistory(), "参数有误");
        }

        // 给维保历史赋值
        historyEn.setMallId(maintenanceEn.getMallId());
        historyEn.setMallName(maintenanceEn.getMallName());
        historyEn.setLinkMan(maintenanceEn.getLinkMan());
        historyEn.setMobile(maintenanceEn.getMobile());

        // 调用方法
        MaintenanceHistory result = maintenanceRepo.applyRenewal(historyEn, historyEn.getOperationType(), desc, contractNumber);
        if (result != null) {
            return new HistoryResult(historyEn, "");
        } else {
            if (historyEn.getOperationType() != null && historyEn.getOperationType() == 1) {
                return new HistoryResult(historyEn, "不满足续保条件");
            } else {
                return new HistoryResult(historyEn, "不满足延期条件");
            }
        }
    }

    /**
     * 紧急延期
     * @param id 维保ID
     * @param endTime 结束时间
     * @return 是否成功
     */
    @Transactional
    public boolean urgentExpired(Long id, LocalDateTime endTime) {
        return maintenanceRepo.urgentExpired(id, endTime);
    }

    /**
     * 申请续保审核
     * @param entity 实体
     * @param auditResult 审核结果
     * @param desc 审核意见
     * @param historyId 历史ID
     * @return 审核结果和消息
     */
    @Transactional
    public AuditResult maintenanceAudit(Maintenance entity, boolean auditResult, String desc, Long historyId) {
        var tupleResult = maintenanceRepo.maintenanceAudit(entity, auditResult);
        if (tupleResult.getKey()) {
            if (auditResult) {
                // 通过
                historyRepo.updateAuditStatus(historyId, entity.getUpdator(), entity.getUpdatorId(), 
                                                     AuditStatus.AUDIT_YES, desc, entity.getUpdateTime(), null);
            } else {
                // 驳回
                historyRepo.updateAuditStatus(historyId, entity.getUpdator(), entity.getUpdatorId(), 
                                                     AuditStatus.AUDIT_NO, desc, entity.getUpdateTime(), null);
            }
            return new AuditResult(true, tupleResult.getValue());
        } else {
            return new AuditResult(false, tupleResult.getValue());
        }
    }

    /**
     * 延期审核
     * @param entity 实体
     * @param auditResult 审核结果
     * @param desc 审核意见
     * @param historyId 历史ID
     * @return 审核结果和消息
     */
    @Transactional
    public AuditResult expiredAudit(Maintenance entity, boolean auditResult, String desc, Long historyId) {
        MaintenanceHistory historyEn = historyRepo.findById(historyId);
        if (historyEn != null && historyEn.getUnitCount() != null) {
            entity.setNextActualEndTime(LocalDateTime.now().plusDays(historyEn.getUnitCount()));
        }
        
        var tupleResult = maintenanceRepo.expiredAudit(entity, auditResult);
        if (tupleResult.getKey()) {
            if (auditResult) {
                // 通过
                historyRepo.updateAuditStatus(historyId, entity.getUpdator(), entity.getUpdatorId(), 
                                                     AuditStatus.AUDIT_YES, desc, entity.getUpdateTime(), entity.getNextActualEndTime());
            } else {
                // 驳回
                historyRepo.updateAuditStatus(historyId, entity.getUpdator(), entity.getUpdatorId(), 
                                                     AuditStatus.AUDIT_NO, desc, entity.getUpdateTime(), null);
            }
            return new AuditResult(true, tupleResult.getValue());
        } else {
            return new AuditResult(false, tupleResult.getValue());
        }
    }

    /**
     * 强制停用
     * @param id 编号
     * @return 成功或失败
     */
    @Transactional
    public boolean forcedDisuse(Long id) {
        return maintenanceRepo.forcedDisuse(id);
    }

    /**
     * 强制开启
     * @param id 编号
     * @return 成功或失败
     */
    @Transactional
    public boolean forcedOpening(Long id) {
        return maintenanceRepo.forcedOpening(id);
    }

    /**
     * 是否让关联维保开始时间
     * @param mallId 商场ID
     * @param isRelationStartTime 维保是否不关联开始时间【false:关联;True:不关联】
     * @return 是否成功
     */
    @Transactional
    public boolean modifyRelationStartTime(Long mallId, boolean isRelationStartTime) {
        return maintenanceRepo.modifyRelationStartTime(mallId, isRelationStartTime);
    }

    /**
     * 维保历史新增
     * @param entity 历史实体
     */
    @Transactional
    public void historyInsert(MaintenanceHistory entity) {
        historyRepo.save(entity);
    }

    /**
     * 查询最新的维保记录
     * @param id 维保ID
     * @return 维保历史
     */
    public MaintenanceHistory getHistoryByMainId(Long id) {
        return historyRepo.findFirstByMaintenanceIdOrderByCreateTimeDesc(id);
    }

    /**
     * 同步商场状态
     * @param updatorId 更新人ID
     * @param updator 更新人
     * @return 同步结果和消息
     */
    @Transactional
    public SyncResult updateMallStatus(Long updatorId, String updator) {
        List<Maintenance> maintenanceList = maintenanceRepo.findAll();
        StringBuilder updateError = new StringBuilder();
        StringBuilder noMall = new StringBuilder();
        StringBuilder mess = new StringBuilder();
        
        for (Maintenance item : maintenanceList) {
            Mall mall = mallRepository.findById(item.getMallId());
            if (mall != null) {
                boolean isSuccess = maintenanceRepo.updateMallStatus(item.getId(), mall.getStatus(), 
                                                                           mall.getMallType(), updatorId, updator);
                if (!isSuccess) {
                    updateError.append(item.getMallId()).append("、");
                }
            } else {
                noMall.append(item.getMallId()).append("、");
            }
        }
        
        if (noMall.length() > 0) {
            mess.append("商场：").append(noMall).append("无效;");
        }
        if (updateError.length() > 0) {
            mess.append("商场").append(updateError).append("同步失败");
        }
        
        return new SyncResult(true, mess.toString());
    }

    /**
     * 修改维保时间
     * @param id 维保ID
     * @param startTime 开始时间
     * @param endTime 结束时间
     * @param onlineTime 上线时间
     * @param remark 备注
     * @param updatorId 更新人ID
     * @param updator 更新人
     * @return 是否成功
     */
    @Transactional
    public boolean modifyMaintenance(Long id, LocalDateTime startTime, LocalDateTime endTime, 
                                      LocalDateTime onlineTime, String remark, Long updatorId, String updator) {
        endTime = endTime.plusDays(1).minusNanos(1);
        Maintenance maintenance = maintenanceRepo.modifyMaintenance(id, startTime, endTime, onlineTime, updatorId, updator);
        
        if (maintenance != null) {
            MaintenanceHistory maintenanceHistory = new MaintenanceHistory();
            maintenanceHistory.setMaintenanceId(id);
            maintenanceHistory.setMallId(maintenance.getMallId());
            maintenanceHistory.setMallName(maintenance.getMallName());
            maintenanceHistory.setOperationType(3);
            maintenanceHistory.setAuditStatus(AuditStatus.NO_NEED_AUDIT.getCode());
            maintenanceHistory.setEndTime(maintenance.getEndTime());
            maintenanceHistory.setLinkMan(maintenance.getLinkMan());
            maintenanceHistory.setMobile(maintenance.getMobile());
            maintenanceHistory.setCreaterId(updatorId);
            maintenanceHistory.setCreater(updator);
            maintenanceHistory.setCreateTime(LocalDateTime.now());
            maintenanceHistory.setRemark(remark);
            
            historyRepo.save(maintenanceHistory);
            return true;
        }
        return false;
    }

    // ============ 私有方法 ============

    private static final DateTimeFormatter DATE_FORMATTER = DateTimeFormatter.ofPattern("yyyy/MM/dd");
    private static final DateTimeFormatter DATE_TIME_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd HH:mm:ss");
    private static final DateTimeFormatter DATE_ONLY_FORMATTER = DateTimeFormatter.ofPattern("yyyy-MM-dd");

    /**
     * 把对象转换为页面展示的值
     * @param entities 维保数据
     * @param historyList 历史列表
     * @return 视图模型列表
     */
    private List<MaintenanceViewModel> changeViewModel(List<Maintenance> entities, List<MaintenanceHistory> historyList) {
        var basicList = basicDataRepo.getBasicDataList(String.valueOf(BasicDataType.Area.getCode()));
        
        if (entities != null && !entities.isEmpty()) {
            List<MaintenanceViewModel> list = new ArrayList<>();
            
            for (Maintenance item : entities) {
                final Long maintenanceId = item.getId();
                var findHistoryList = historyList.stream()
                    .filter(x -> x.getMaintenanceId() != null && x.getMaintenanceId().equals(maintenanceId))
                    .collect(Collectors.toList());
                
                MaintenanceViewModel viewModel = new MaintenanceViewModel();
                viewModel.setId(item.getId());
                viewModel.setMallId(item.getMallId());
                viewModel.setMallName(item.getMallName());
                
                var findBasicEn = basicList.stream()
                    .filter(x -> x.getCode() != null && x.getCode().equals(String.valueOf(item.getAreaId())))
                    .findFirst()
                    .orElse(null);
                
                if (findBasicEn != null) {
                    viewModel.setAreaId(findBasicEn.getName());
                } else {
                    viewModel.setAreaId("未分配");
                }
                
                viewModel.setCity(item.getCity());
                viewModel.setAddress(item.getAddress());
                
                if (item.getStatus() != null && item.getStatus() == MaintenanceStatus.None.getCode()) {
                    viewModel.setMaintenanceTime("--");
                    viewModel.setStartTime("--");
                    viewModel.setEndTime("--");
                    viewModel.setActualEndTime("--");
                    viewModel.setOnlineTime("--");
                } else {
                    viewModel.setMaintenanceTime(item.getStartTime().format(DATE_FORMATTER) + "---" + item.getActualEndTime().format(DATE_FORMATTER));
                    viewModel.setStartTime(item.getStartTime().format(DATE_ONLY_FORMATTER));
                    viewModel.setEndTime(item.getEndTime().format(DATE_TIME_FORMATTER));
                    viewModel.setActualEndTime(item.getActualEndTime().format(DATE_ONLY_FORMATTER));
                    viewModel.setOnlineTime(item.getOnlineTime() != null ? item.getOnlineTime().format(DATE_ONLY_FORMATTER) : "--");
                }
                
                viewModel.setPeriod(item.getPeriod());
                viewModel.setLinkMan(item.getLinkMan());
                viewModel.setMobile(item.getMobile());
                viewModel.setEmail(item.getEmail());
                viewModel.setGrade(item.getGrade());
                viewModel.setRenewal(item.getRenewal());
                viewModel.setMaintenancer(item.getMaintenancer());
                viewModel.setOperator(item.getOperator());
                viewModel.setAmount(item.getAmount());
                viewModel.setEmergencyDelay(item.getIsEmergencyDelay());
                viewModel.setForcedDisuse(item.getIsForcedDisuse());
                viewModel.setStatus(item.getStatus());
                viewModel.setMallStatus(item.getMallStatus());
                viewModel.setMallType(item.getMallType());
                viewModel.setAuditType(0);
                viewModel.setHistoryId(0L);
                
                Long totalStats = mainTenanceBusiness.getMallTotalUsers(item.getMallId());
                viewModel.setTotalUsers(totalStats);
                
                if (findHistoryList != null && !findHistoryList.isEmpty()) {
                    MaintenanceHistory historyEn = findHistoryList.get(0);
                    viewModel.setAuditType(historyEn.getOperationType() != null ? historyEn.getOperationType() : 0);
                    viewModel.setHistoryId(historyEn.getId());
                }
                list.add(viewModel);
            }
            return list;
        } else {
            return new ArrayList<>();
        }
    }

    // ============ 结果类 ============

    public static class MaintenanceListResult {
        private List<MaintenanceViewModel> list;
        private Long total;

        public MaintenanceListResult(List<MaintenanceViewModel> list, Long total) {
            this.list = list;
            this.total = total;
        }

        public List<MaintenanceViewModel> getList() { return list; }
        public Long getTotal() { return total; }
    }

    public static class MallIdListResult {
        private List<Long> idList;
        private List<Long> noneMallIdList;

        public MallIdListResult(List<Long> idList, List<Long> noneMallIdList) {
            this.idList = idList;
            this.noneMallIdList = noneMallIdList;
        }

        public List<Long> getIdList() { return idList; }
        public List<Long> getNoneMallIdList() { return noneMallIdList; }
    }

    public static class HistoryResult {
        private MaintenanceHistory history;
        private String message;

        public HistoryResult(MaintenanceHistory history, String message) {
            this.history = history;
            this.message = message;
        }

        public MaintenanceHistory getHistory() { return history; }
        public String getMessage() { return message; }
    }

    public static class AuditResult {
        private boolean success;
        private String message;

        public AuditResult(boolean success, String message) {
            this.success = success;
            this.message = message;
        }

        public boolean isSuccess() { return success; }
        public String getMessage() { return message; }
    }

    public static class SyncResult {
        private boolean success;
        private String message;

        public SyncResult(boolean success, String message) {
            this.success = success;
            this.message = message;
        }

        public boolean isSuccess() { return success; }
        public String getMessage() { return message; }
    }
}
