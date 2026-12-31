package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.enums.CodeEnum;
import com.jd.mallcoo.custom.common.exception.BizException;
import com.jd.mallcoo.custom.common.utils.BizResultUtil;
import com.jd.mallcoo.custom.mp.contract.base.BaseMallIDRequest;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglParkingAggConfigDto;
import com.jd.mallcoo.custom.mp.contract.dto.sytgl.SytglTabConfigDto;
import com.jd.mallcoo.custom.mp.contract.request.sytgl.SaveSytglParkingAggConfigRequest;
import com.jd.mallcoo.custom.mp.contract.request.sytgl.SaveSytglTabConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.sytgl.SytglMpTabRepository;
import com.jd.mallcoo.custom.mpcore.repository.mongo.sytgl.SytglParkingAggConfigRepository;
import com.jd.mallcoo.custom.mpcore.service.RedisUtils;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglMpTab;
import com.jd.mallcoo.custom.pojo.mongo.custom.sytgl.SytglParkingAggConfig;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;
import java.util.stream.Collectors;

/**
 * 三亚太古里 MP 运营配置 Service（Tab 配置 + 车场聚合页配置）
 */
@Service
public class SytglMpService extends ServiceBase {

    private static final int MAX_TAB_COUNT = 50;
    private static final int MAX_ITEM_COUNT_PER_TAB = 200;
    private static final int MAX_PARKING_AGG_COUNT = 50;
    private static final int MAX_NAME_LENGTH = 50;

    private static final long LOCK_WAIT_MS = 3000L;
    private static final long LOCK_HOLD_MS = 30000L;

    private static final String LOCK_KEY_TAB_CONFIG = "SYTGL:Lock:TabConfig:";
    private static final String LOCK_KEY_PARKING_AGG = "SYTGL:Lock:ParkingAggConfig:";

    @Autowired
    private SytglMpTabRepository sytglMpTabRepository;
    @Autowired
    private SytglParkingAggConfigRepository sytglParkingAggConfigRepository;
    @Autowired
    private RedisUtils redisUtils;

    // ==================== Tab 配置 ====================

    /**
     * 查询 Tab 配置（MP，不走缓存）
     */
    public BizResult<List<SytglTabConfigDto>> getTabConfig(BaseMallIDRequest request) {
        List<SytglTabConfigDto> list = sytglMpTabRepository.listDtoByMallId(request.getMallID());
        return new BizResult<>(list);
    }

    /**
     * 全量保存 Tab 配置
     */
    public BizResult<Boolean> saveTabConfig(SaveSytglTabConfigRequest request) {
        long mallId = request.getMallID();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long operatorId = currentUser != null ? currentUser.getId() : 0L;
        String operatorName = currentUser != null ? currentUser.getName() : "System";

        // 阶段一：参数校验
        validateTabConfigRequest(request);

        List<SaveSytglTabConfigRequest.TabInfo> tabList = request.getTabList();
        List<SaveSytglTabConfigRequest.TabInfo> validTabs = tabList != null ? tabList : new ArrayList<>();

        // 阶段二：存在性校验（携带 id 的 Tab 必须在库中存在且属于当前 MallID）
        List<Long> tabIds = validTabs.stream()
                .filter(t -> t.getId() > 0)
                .map(SaveSytglTabConfigRequest.TabInfo::getId)
                .collect(Collectors.toList());
        if (!tabIds.isEmpty()) {
            List<SytglMpTab> existTabs = sytglMpTabRepository.listByIdsAndMallId(tabIds, mallId);
            Set<Long> existIds = existTabs.stream()
                    .map(SytglMpTab::getId)
                    .collect(Collectors.toSet());
            for (Long id : tabIds) {
                if (!existIds.contains(id)) {
                    throw new BizException(CodeEnum.BIZ_SYTGL_DATA_NOT_EXIST.getCode(),
                            CodeEnum.BIZ_SYTGL_DATA_NOT_EXIST.getDesc());
                }
            }
        }

        // 阶段三：写入（加分布式锁）
        String lockKey = LOCK_KEY_TAB_CONFIG + mallId;
        String lockValue = "tab-" + operatorId + "-" + System.currentTimeMillis();
        boolean locked = false;
        try {
            locked = tryLock(lockKey, lockValue);
            if (!locked) {
                return BizResultUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR, "其他运营正在保存，请稍后重试");
            }

            // 锁内再查一次最新 Tab 列表，避免阶段二校验后、拿锁前他人提交了变更
            List<SytglMpTab> currentTabs = sytglMpTabRepository.listByMallId(mallId);
            Set<Long> currentIds = currentTabs.stream()
                    .map(SytglMpTab::getId)
                    .collect(Collectors.toSet());
            Set<Long> submitIds = new HashSet<>(tabIds);

            // 差集：需逻辑删除的 Tab
            List<Long> toDeleteIds = currentIds.stream()
                    .filter(id -> !submitIds.contains(id))
                    .collect(Collectors.toList());

            // 遍历入参，新增或更新
            int sortWeight = 1;
            for (SaveSytglTabConfigRequest.TabInfo tabInfo : validTabs) {
                List<SytglMpTab.Item> items = buildTabItems(tabInfo);

                if (tabInfo.getId() > 0) {
                    SytglMpTab update = new SytglMpTab();
                    update.setId(tabInfo.getId());
                    update.setMallid(mallId);
                    update.setTabName(tabInfo.getTabName());
                    update.setSortWeight(sortWeight);
                    update.setItemList(items);
                    update.setUpdatorId(operatorId);
                    update.setUpdator(operatorName);
                    if (!sytglMpTabRepository.updateTab(update)) {
                        logger.error("SYTGL SaveTabConfig update failed. MallID={}, tabId={}", mallId, tabInfo.getId());
                        throw new BizException(CodeEnum.FAIL.getCode(), "更新 Tab 失败");
                    }
                } else {
                    SytglMpTab newTab = new SytglMpTab();
                    newTab.setMallid(mallId);
                    newTab.setTabName(tabInfo.getTabName());
                    newTab.setSortWeight(sortWeight);
                    newTab.setItemList(items);
                    newTab.setIsDel(false);
                    newTab.setBizStatus(1);
                    newTab.setCreatorId(operatorId);
                    newTab.setCreator(operatorName);
                    newTab.setCreateTime(LocalDateTime.now());
                    newTab.setUpdatorId(operatorId);
                    newTab.setUpdator(operatorName);
                    newTab.setUpdateTime(LocalDateTime.now());
                    newTab = sytglMpTabRepository.saveEntity(newTab);
                    if (newTab == null || newTab.getId() <= 0) {
                        logger.error("SYTGL SaveTabConfig insert failed. MallID={}", mallId);
                        throw new BizException(CodeEnum.FAIL.getCode(), "新增 Tab 失败");
                    }
                }
                sortWeight++;
            }

            // 差集逻辑删除
            if (!toDeleteIds.isEmpty()) {
                sytglMpTabRepository.logicalDeleteBatch(toDeleteIds, mallId, operatorId, operatorName);
            }

            return BizResultUtil.success(true);
        } finally {
            if (locked) {
                releaseLockSafe(lockKey, lockValue);
            }
        }
    }

    private List<SytglMpTab.Item> buildTabItems(SaveSytglTabConfigRequest.TabInfo tabInfo) {
        List<SytglMpTab.Item> items = new ArrayList<>();
        if (tabInfo.getItemList() == null) {
            return items;
        }
        int itemSort = 1;
        for (SaveSytglTabConfigRequest.ItemInfo itemInfo : tabInfo.getItemList()) {
            SytglMpTab.Item item = new SytglMpTab.Item();
            item.setId(itemInfo.getId() > 0 ? itemInfo.getId() : null);
            item.setImageUrl(itemInfo.getImageUrl());
            item.setTitle(itemInfo.getTitle());
            item.setSubTitle(itemInfo.getSubTitle());
            item.setLink(itemInfo.getLink());
            item.setSortWeight(itemSort++);
            items.add(item);
        }
        return items;
    }

    private void validateTabConfigRequest(SaveSytglTabConfigRequest request) {
        List<SaveSytglTabConfigRequest.TabInfo> tabList = request.getTabList();
        if (tabList == null) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "TabList 不能为空");
        }
        if (tabList.size() > MAX_TAB_COUNT) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                    "Tab 数量超过上限 " + MAX_TAB_COUNT);
        }
        Set<Long> tabIdSet = new HashSet<>();
        for (SaveSytglTabConfigRequest.TabInfo tab : tabList) {
            if (StringUtils.isEmpty(tab.getTabName()) || StringUtils.isEmpty(tab.getTabName().trim())) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "TabName 不能为空");
            }
            if (tab.getTabName().trim().length() > MAX_NAME_LENGTH) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "TabName 长度不能超过 " + MAX_NAME_LENGTH);
            }
            if (tab.getId() > 0 && !tabIdSet.add(tab.getId())) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "TabID 重复提交：" + tab.getId());
            }
            List<SaveSytglTabConfigRequest.ItemInfo> items = tab.getItemList();
            if (items != null && items.size() > MAX_ITEM_COUNT_PER_TAB) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                        "单个 Tab 下子项数量超过上限 " + MAX_ITEM_COUNT_PER_TAB);
            }
            if (items != null) {
                Set<Long> itemIdSet = new HashSet<>();
                for (SaveSytglTabConfigRequest.ItemInfo item : items) {
                    if (StringUtils.isEmpty(item.getImageUrl()) || StringUtils.isEmpty(item.getImageUrl().trim())) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "ImageUrl 不能为空");
                    }
                    if (StringUtils.isEmpty(item.getTitle()) || StringUtils.isEmpty(item.getTitle().trim())) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "Title 不能为空");
                    }
                    if (item.getTitle().trim().length() > MAX_NAME_LENGTH) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                                "Title 长度不能超过 " + MAX_NAME_LENGTH);
                    }
                    if (item.getId() > 0 && !itemIdSet.add(item.getId())) {
                        throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                                "ItemID 重复提交：" + item.getId());
                    }
                }
            }
        }
    }

    // ==================== 车场聚合页配置 ====================

    /**
     * 查询车场聚合页配置（MP，不走缓存）
     */
    public BizResult<List<SytglParkingAggConfigDto>> getParkingAggConfig(BaseMallIDRequest request) {
        List<SytglParkingAggConfigDto> list = sytglParkingAggConfigRepository.listDtoByMallId(request.getMallID());
        return new BizResult<>(list);
    }

    /**
     * 全量保存车场聚合页配置
     */
    public BizResult<Boolean> saveParkingAggConfig(SaveSytglParkingAggConfigRequest request) {
        long mallId = request.getMallID();
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        long operatorId = currentUser != null ? currentUser.getId() : 0L;
        String operatorName = currentUser != null ? currentUser.getName() : "System";

        // 阶段一：参数校验
        validateParkingAggRequest(request);

        List<SaveSytglParkingAggConfigRequest.ConfigInfo> configList = request.getConfigList();
        List<SaveSytglParkingAggConfigRequest.ConfigInfo> validConfigs =
                configList != null ? configList : new ArrayList<>();

        // 阶段二：存在性校验
        List<Long> ids = validConfigs.stream()
                .filter(c -> c.getId() > 0)
                .map(SaveSytglParkingAggConfigRequest.ConfigInfo::getId)
                .collect(Collectors.toList());
        if (!ids.isEmpty()) {
            List<SytglParkingAggConfig> exists = sytglParkingAggConfigRepository.listByIdsAndMallId(ids, mallId);
            Set<Long> existIds = exists.stream()
                    .map(SytglParkingAggConfig::getId)
                    .collect(Collectors.toSet());
            for (Long id : ids) {
                if (!existIds.contains(id)) {
                    throw new BizException(CodeEnum.BIZ_SYTGL_DATA_NOT_EXIST.getCode(),
                            CodeEnum.BIZ_SYTGL_DATA_NOT_EXIST.getDesc());
                }
            }
        }

        // 阶段三：写入
        String lockKey = LOCK_KEY_PARKING_AGG + mallId;
        String lockValue = "parking-" + operatorId + "-" + System.currentTimeMillis();
        boolean locked = false;
        try {
            locked = tryLock(lockKey, lockValue);
            if (!locked) {
                return BizResultUtil.fail(CodeEnum.SYSTEM_PARAM_ERROR, "其他运营正在保存，请稍后重试");
            }

            // 锁内再查一次最新列表，避免阶段二校验后、拿锁前他人提交了变更
            List<SytglParkingAggConfig> current = sytglParkingAggConfigRepository.listByMallId(mallId);
            Set<Long> currentIds = current.stream()
                    .map(SytglParkingAggConfig::getId)
                    .collect(Collectors.toSet());
            Set<Long> submitIds = new HashSet<>(ids);
            List<Long> toDeleteIds = currentIds.stream()
                    .filter(id -> !submitIds.contains(id))
                    .collect(Collectors.toList());

            int sortWeight = 1;
            for (SaveSytglParkingAggConfigRequest.ConfigInfo configInfo : validConfigs) {
                if (configInfo.getId() > 0) {
                    SytglParkingAggConfig update = new SytglParkingAggConfig();
                    update.setId(configInfo.getId());
                    update.setMallid(mallId);
                    update.setImageUrl(configInfo.getImageUrl());
                    update.setLink(configInfo.getLink());
                    update.setSortWeight(sortWeight);
                    update.setUpdatorId(operatorId);
                    update.setUpdator(operatorName);
                    if (!sytglParkingAggConfigRepository.updateConfig(update)) {
                        logger.error("SYTGL SaveParkingAggConfig update failed. MallID={}, id={}", mallId, configInfo.getId());
                        throw new BizException(CodeEnum.FAIL.getCode(), "更新车场聚合配置失败");
                    }
                } else {
                    SytglParkingAggConfig newConfig = new SytglParkingAggConfig();
                    newConfig.setMallid(mallId);
                    newConfig.setImageUrl(configInfo.getImageUrl());
                    newConfig.setLink(configInfo.getLink());
                    newConfig.setSortWeight(sortWeight);
                    newConfig.setIsDel(false);
                    newConfig.setBizStatus(1);
                    newConfig.setCreatorId(operatorId);
                    newConfig.setCreator(operatorName);
                    newConfig.setCreateTime(LocalDateTime.now());
                    newConfig.setUpdatorId(operatorId);
                    newConfig.setUpdator(operatorName);
                    newConfig.setUpdateTime(LocalDateTime.now());
                    newConfig = sytglParkingAggConfigRepository.saveEntity(newConfig);
                    if (newConfig == null || newConfig.getId() <= 0) {
                        logger.error("SYTGL SaveParkingAggConfig insert failed. MallID={}", mallId);
                        throw new BizException(CodeEnum.FAIL.getCode(), "新增车场聚合配置失败");
                    }
                }
                sortWeight++;
            }

            if (!toDeleteIds.isEmpty()) {
                sytglParkingAggConfigRepository.logicalDeleteBatch(toDeleteIds, mallId, operatorId, operatorName);
            }

            return BizResultUtil.success(true);
        } finally {
            if (locked) {
                releaseLockSafe(lockKey, lockValue);
            }
        }
    }

    private void validateParkingAggRequest(SaveSytglParkingAggConfigRequest request) {
        List<SaveSytglParkingAggConfigRequest.ConfigInfo> configList = request.getConfigList();
        if (configList == null) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "ConfigList 不能为空");
        }
        if (configList.size() > MAX_PARKING_AGG_COUNT) {
            throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                    "配置数量超过上限 " + MAX_PARKING_AGG_COUNT);
        }
        Set<Long> idSet = new HashSet<>();
        for (SaveSytglParkingAggConfigRequest.ConfigInfo config : configList) {
            if (StringUtils.isEmpty(config.getImageUrl()) || StringUtils.isEmpty(config.getImageUrl().trim())) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(), "ImageUrl 不能为空");
            }
            if (config.getId() > 0 && !idSet.add(config.getId())) {
                throw new BizException(CodeEnum.SYSTEM_PARAM_ERROR.getCode(),
                        "ConfigID 重复提交：" + config.getId());
            }
        }
    }

    // ==================== 分布式锁辅助 ====================

    /**
     * 简单自旋尝试拿锁（等待 LOCK_WAIT_MS 内多次尝试，持有 LOCK_HOLD_MS）
     */
    private boolean tryLock(String key, String value) {
        long deadline = System.currentTimeMillis() + LOCK_WAIT_MS;
        while (System.currentTimeMillis() < deadline) {
            Boolean ok = redisUtils.getLock(key, value, LOCK_HOLD_MS);
            if (Boolean.TRUE.equals(ok)) {
                return true;
            }
            try {
                Thread.sleep(100L);
            } catch (InterruptedException e) {
                Thread.currentThread().interrupt();
                return false;
            }
        }
        return false;
    }

    /**
     * 释放锁：先校验持有者仍为本请求再删除，避免误删他人持有的锁。
     * 非原子（get+del 之间可能超时自动释放并被他人抢到），但比直接 del 安全得多，
     * 覆盖最常见的"原持有者 finally 误删新锁"场景。
     */
    private void releaseLockSafe(String key, String value) {
        if (value == null || value.isEmpty()) {
            return;
        }
        try {
            Object current = redisUtils.get(key);
            if (value.equals(current)) {
                redisUtils.remove(key);
            }
        } catch (Exception e) {
            logger.warn("SYTGL releaseLockSafe failed. key={}", key, e);
        }
    }
}
