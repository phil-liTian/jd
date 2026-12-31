package com.jd.mallcoo.mp.task.core.job;

import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.task.core.config.ConfigHelper;
import com.jd.mallcoo.mp.task.core.model.TengXunRegionModel;
import com.jd.mallcoo.mp.task.core.model.WebRegion;
import com.jd.mallcoo.mp.task.core.service.RegionService;
import com.jd.mallcoo.mp.task.core.util.EncryptHelper;
import org.quartz.DisallowConcurrentExecution;
import org.quartz.JobExecutionContext;
import org.quartz.JobExecutionException;
import org.slf4j.Logger;
import org.slf4j.LoggerFactory;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.http.ResponseEntity;
import org.springframework.scheduling.quartz.QuartzJobBean;
import org.springframework.web.client.RestTemplate;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.Comparator;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 更新省市Job
 * 定时更新省市区数
 */
@DisallowConcurrentExecution
public class UpdateRegionJob extends QuartzJobBean {

    private static final Logger logger = LoggerFactory.getLogger(UpdateRegionJob.class);

    @Autowired
    private RegionService regionService;

    private final RestTemplate restTemplate = new RestTemplate();

    @Override
    protected void executeInternal(JobExecutionContext context) throws JobExecutionException {
        logger.info("UpdateRegionJob running at: {}", LocalDateTime.now());
        try {
            updateRegion();
        } catch (Exception ex) {
            logger.error("UpdateRegionJob Error", ex);
        }
    }

    /**
     * 更新省市
     */
    private void updateRegion() {
        try {
            String sig = EncryptHelper.md5Encrypt("/ws/district/v1/list?key=" + ConfigHelper.TengXunMapKey + ConfigHelper.TengXunMapSecretKey);
            String url = ConfigHelper.TengXunMapRealmName + ConfigHelper.TengXunMapWebServiceAPIPath + "?key=" + ConfigHelper.TengXunMapKey + "&sig=" + sig;

            ResponseEntity<TengXunRegionModel> response = restTemplate.getForEntity(url, TengXunRegionModel.class);
            TengXunRegionModel model = response.getBody();

            if (model == null || model.getResult() == null) {
                logger.error("Failed to fetch region data from Tencent API");
                return;
            }

            // 查询转换数据
            List<WebRegion> totalRegionList = new ArrayList<>();
            for (List<WebRegion> item : model.getResult()) {
                totalRegionList.addAll(item);
            }

            // 获取现有数据库中的数据【删除、冻结、正常的都查询出来
            List<Region> mongoRegionData = regionService.getRegionList();

            int version = mongoRegionData.stream()
                    .max(Comparator.comparingInt(Region::getVerson))
                    .map(Region::getVerson)
                    .orElse(0);
            version = version + 1;

            // 查询数据中存在而腾讯数据源没有
            List<Region> tengXunNoHaveList = new ArrayList<>();
            List<Region> mongoRegionData1 = mongoRegionData.stream()
                    .filter(x -> x.getStatus() == 1)
                    .collect(Collectors.toList());

            for (Region item : mongoRegionData1) {
                WebRegion findEn = totalRegionList.stream()
                        .filter(x -> x.getId() == item.getId())
                        .findFirst()
                        .orElse(null);

                if (findEn == null) {
                    // 没找说明腾讯数据源中没有
                    // 去除几个特定的数据后 把库中有而腾讯没有的数据设置为删除状
                    if (!String.valueOf(item.getId()).endsWith("100")) {
                        tengXunNoHaveList.add(item);
                    }
                } else if (!item.getName().equals(findEn.getFullname())) {
                    // 本地数据和腾讯数据名称不一样的话修改本地数
                    regionService.modifyName(item.getId(), findEn.getFullname(), version);
                }
            }

            // 把腾讯没有的数据置为删除状
            if (!tengXunNoHaveList.isEmpty()) {
                List<Long> idList = tengXunNoHaveList.stream()
                        .map(Region::getId)
                        .collect(Collectors.toList());
                regionService.modifyStatusByIdList(idList, version);
            }

            // 查询数据库中没有而数据源有的数据 新增
            List<WebRegion> webRegionList = new ArrayList<>();
            for (WebRegion item : totalRegionList) {
                Region findEn = mongoRegionData.stream()
                        .filter(x -> x.getId() == item.getId())
                        .findFirst()
                        .orElse(null);
                if (findEn == null) {
                    webRegionList.add(item);
                } else if (findEn.getStatus() == -1) {
                    regionService.updateStatus(item.getId(), 1);
                }
            }

            // 分组数据并插
            List<Region> depth1RegionList = new ArrayList<>();
            List<Region> depth2RegionList = new ArrayList<>();
            List<Region> depth3RegionList = new ArrayList<>();

            for (WebRegion item : webRegionList) {
                Region regionEntity = new Region();
                regionEntity.setCreateTime(LocalDateTime.now());
                regionEntity.setStatus(1);
                regionEntity.setVerson(version);

                String idStr = String.valueOf(item.getId());
                if (idStr.endsWith("0000")) {
                    regionEntity.setDepth(1);
                    regionEntity.setId(item.getId());
                    regionEntity.setName(item.getFullname());
                    regionEntity.setParentID(0L);
                    depth1RegionList.add(regionEntity);
                } else if (idStr.endsWith("00")) {
                    regionEntity.setDepth(2);
                    regionEntity.setId(item.getId());
                    regionEntity.setName(item.getFullname());
                    String regionParentId = idStr.substring(0, 2) + "0000";
                    regionEntity.setParentID(Long.parseLong(regionParentId));
                    depth2RegionList.add(regionEntity);
                } else {
                    regionEntity.setDepth(3);
                    regionEntity.setId(item.getId());
                    regionEntity.setName(item.getFullname());
                    String regionParentId = idStr.substring(0, 4) + "00";
                    regionEntity.setParentID(Long.parseLong(regionParentId));
                    depth3RegionList.add(regionEntity);
                }
            }

            // 插入数据
            if (!depth1RegionList.isEmpty()) {
                insertBatchWithCheck(depth1RegionList, mongoRegionData, totalRegionList, version);
            }
            if (!depth2RegionList.isEmpty()) {
                regionService.insertBatch(depth2RegionList);
            }
            if (!depth3RegionList.isEmpty()) {
                regionService.insertBatch(depth3RegionList);
            }

        } catch (Exception ex) {
            logger.error("UpdateRegion Error", ex);
        }
    }

    private void insertBatchWithCheck(List<Region> depth1RegionList, List<Region> mongoRegionData,
                                      List<WebRegion> totalRegionList, int version) {
        List<Long> idList = depth1RegionList.stream()
                .map(Region::getId)
                .collect(Collectors.toList());

        List<Region> mongoHasDataList = mongoRegionData.stream()
                .filter(x -> idList.contains(x.getId()))
                .collect(Collectors.toList());

        if (!mongoHasDataList.isEmpty()) {
            List<WebRegion> urlList = totalRegionList.stream()
                    .filter(x -> idList.contains(x.getId()))
                    .collect(Collectors.toList());

            for (WebRegion item : urlList) {
                regionService.modifyRegionVersionById(item.getId(), item.getFullname(), 1, version);
            }

            for (Region item : mongoHasDataList) {
                depth1RegionList.removeIf(x -> x.getId().equals(item.getId()));
            }

            if (!depth1RegionList.isEmpty()) {
                regionService.insertBatch(depth1RegionList);
            }
        } else {
            regionService.insertBatch(depth1RegionList);
        }
    }
}
