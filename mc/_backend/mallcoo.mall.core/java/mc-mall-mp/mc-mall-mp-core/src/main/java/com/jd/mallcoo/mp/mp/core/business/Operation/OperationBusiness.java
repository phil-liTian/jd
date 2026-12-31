package com.jd.mallcoo.mp.mp.core.business.Operation;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.maintenance.MaintenanceStatus;
import com.jd.mallcoo.mp.mp.contract.dto.OperationViewModel;
import com.jd.mallcoo.mp.mp.core.repository.mongo.shared.MallRepository;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mall.RegionRepository;
import com.jd.mallcoo.mp.pojo.dto.Tuple;
import com.jd.mallcoo.mp.pojo.entity.Region;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import org.springframework.beans.BeanUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 运营管理业务类
 * 对应C#: Mc.Mall.MP.Business.Operation.OperationBusiness
 */
@Service
public class OperationBusiness {

    @Autowired
    private MallRepository mallRepo;

    @Autowired
    private RegionRepository regionRepository;

    /**
     * 运营管理列表
     */
    public Tuple<List<OperationViewModel>, Long> getMallList(
            Long mallID, List<Long> product, Long signAreaID, Long areaID,
            Long projectTypeID, Long projectLevelID, Long loss,
            LocalDateTime stopStartTime, LocalDateTime stopEndTime,
            int pageIndex, int pageSize) {

        MallRepository.MallPageResult result = mallRepo.getMallList(mallID, product, signAreaID, areaID,
                projectTypeID, projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);

        List<OperationViewModel> operationModelList = convertToViewModel(result.getList());

        if (operationModelList != null && !operationModelList.isEmpty()) {
            for (OperationViewModel item : operationModelList) {
                Region region = regionRepository.findById(item.getCityID());
                if (region != null && region.getId() != null && region.getId() > 0) {
                    item.setCityLevel(region.getCityLevel());
                }
                item.setLossType(getLossTypeString(item.getLossTypeID(), item.getLossType()));
            }
        }

        return new Tuple<>(operationModelList, result.getCount());
    }

    /**
     * 高级查询
     */
    public Tuple<List<OperationViewModel>, Long> getSeniorMallList(
            Long mallID, String city, Boolean isOnline, Status mallStatus,
            String keywords, MaintenanceStatus maintenanceStatus,
            Boolean maintenanceIsEmergencyDelay, Long maintenanceAreaID,
            String maintenanceRenewal, LocalDateTime maintenanceStartTime, LocalDateTime maintenanceEndTime,
            LocalDateTime maintenanceOnlineStartTime, LocalDateTime maintenanceOnlineEndTime,
            List<Long> product, Long areaID, Long cityAreaID,
            Long projectTypeID, Long projectLevelID, Long loss,
            LocalDateTime stopStartTime, LocalDateTime stopEndTime,
            int pageIndex, int pageSize) {

        MallRepository.MallPageResult result = mallRepo.getSeniorMallList(mallID, city, isOnline, mallStatus,
                keywords, maintenanceStatus, maintenanceIsEmergencyDelay, maintenanceAreaID,
                maintenanceRenewal, maintenanceStartTime, maintenanceEndTime,
                maintenanceOnlineStartTime, maintenanceOnlineEndTime, product, areaID, cityAreaID,
                projectTypeID, projectLevelID, loss, stopStartTime, stopEndTime, pageIndex, pageSize);

        List<OperationViewModel> operationModelList = convertToViewModel(result.getList());

        if (operationModelList != null && !operationModelList.isEmpty()) {
            for (OperationViewModel item : operationModelList) {
                Region region = regionRepository.findById(item.getCityID());
                if (region != null && region.getId() != null && region.getId() > 0) {
                    item.setCityLevel(region.getCityLevel());
                }
            }
        }

        return new Tuple<>(operationModelList, result.getCount());
    }

    /**
     * 转换为视图模型
     */
    private List<OperationViewModel> convertToViewModel(List<Mall> mallList) {
        if (mallList == null || mallList.isEmpty()) {
            return new ArrayList<>();
        }

        List<OperationViewModel> result = new ArrayList<>();
        for (Mall mall : mallList) {
            OperationViewModel vm = new OperationViewModel();
            BeanUtils.copyProperties(mall, vm);
            result.add(vm);
        }
        return result;
    }

    /**
     * 获取流失原因字符串
     * @param lossTypeId 流失类型ID
     * @param lossType 流失类型
     * @return 流失原因描述
     */
    public String getLossTypeString(Integer lossTypeId, String lossType) {
        if (lossTypeId == null) {
            return lossType;
        }

        switch (lossTypeId) {
            case 0:
                return "其他：" + lossType;
            case 1:
                return "被收购";
            case 2:
                return "倒闭";
            case 3:
                return "更换供应商";
            case 4:
                return "经营问题";
            case 5:
                return "未知原因";
            case 6:
                return "项目夭折";
            case 7:
                return "业务剥离";
            case 8:
                return "资金断裂";
            case 9:
                return "自建平台";
            default:
                return lossType;
        }
    }
}