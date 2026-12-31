package com.jd.mallcoo.open.core.mp.mongo.open.service;

import com.jd.mallcoo.open.contract.mpapi.AddBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.DeleteBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.GetMutilBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.UpdateBasicDataRequest;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataListDTO;
import com.jd.mallcoo.open.contract.mpapi.dto.BasicDataNodeDTO;
import com.jd.mallcoo.open.contract.mpapi.pojo.BasicDataNode;
import com.jd.mallcoo.open.contract.utils.BizResultBuilder;
import com.jd.mallcoo.open.core.mp.mongo.open.mapper.BasicDataMapper;
import com.jd.mallcoo.open.repository.open.BasicDataRepository;
import com.jd.mallcoo.open.enums.BizCodeEnum;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

import java.util.Arrays;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

@Service
public class BasicDataService {

    @Autowired
    private BasicDataRepository basicDataRepository;

    /**
     * 查询基础数据字典
     * 先查询root节点，再递归查询子节点
     */
    public BizResult<BasicDataNodeDTO> getBasicDataList(Long id) {

        // 根节点（数据字典）
        var root = basicDataRepository.getById(id);
        var rootNode = BasicDataMapper.INSTANCE.toBasicDataNode(root);
        rootNode = getBasicRecursiveQuery(rootNode);

        var basicDataDTO = new BasicDataNodeDTO();
        basicDataDTO.setNode(rootNode);
        return BizResultBuilder.Success(basicDataDTO);
    }

    /**
     * 递归查询子节点
     */
    private BasicDataNode getBasicRecursiveQuery(BasicDataNode dataNode) {

        // 查询此Node下是否有 children
        var childrenList = basicDataRepository.findListByParentId(dataNode.getId(), null);
        dataNode.setChildren(BasicDataMapper.INSTANCE.toBasicDataNodeList(childrenList));

        for (BasicDataNode childNode : dataNode.getChildren()) {
            getBasicRecursiveQuery(childNode);
        }

        return dataNode;
    }

    /**
     * 编辑字典
     * code无法编辑
     * 名称 已启用时无法修改 没被启用过允许修改
     */
    public BizResult updateBasicData(UpdateBasicDataRequest request) {

        var oldBasicData = basicDataRepository.getById(request.getId());
        if (oldBasicData == null || oldBasicData.getIsDel()) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        if (!oldBasicData.getCode().equals(request.getCode())) {
            return BizResultBuilder.Fail("Code不允许修改");
        }

        if (oldBasicData.getStatus() == 1 && !oldBasicData.getName().equals(request.getName())) {
            return BizResultBuilder.Fail("已启用时名称不允许修改");
        }

        var basicData = BasicDataMapper.INSTANCE.toBasicData(request);
        basicDataRepository.updateBasicData(basicData);
        return BizResultBuilder.Success();
    }

    /**
     * 启用/禁用
     */
    public BizResult updateBasicDataStatus(UpdateBasicDataRequest request) {

        if (request.getStatus() == null) {
            BizResultBuilder.Create(BizCodeEnum.PARAMS_ERROR);
        }

        var oldBasicData = basicDataRepository.getById(request.getId());
        if (oldBasicData == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        var basicData = BasicDataMapper.INSTANCE.toBasicData(request);
        basicDataRepository.updateBasicDataStatus(basicData);
        return BizResultBuilder.Success();
    }

    /**
     * 新增 新增默认是禁用状态
     * 名称：同一字典下判重
     * code：同一字典下判重
     */
    public BizResult<BasicDataDTO> addBasicData(AddBasicDataRequest request) {

        var basicData = BasicDataMapper.INSTANCE.toBasicData(request);
        var isEmpty = basicDataRepository.existsByNameOrCode(basicData);
        if (!isEmpty) {
            return BizResultBuilder.Fail("Code或名称已存在");
        }

        // 新增默认是禁用状态
        basicData.setStatus(0);
        basicData.setIsDel(false);
        var basicDataDTO = BasicDataMapper.INSTANCE.toBasicDataDTO(basicDataRepository.addBasicData(basicData));
        return BizResultBuilder.Success(basicDataDTO);
    }

    /**
     * 删除：启用过的数据无法删除，只能禁用
     */
    public BizResult deleteBasicData(DeleteBasicDataRequest request) {

        var basicData = basicDataRepository.getById(request.getId());
        if (basicData == null) {
            return BizResultBuilder.Create(BizCodeEnum.DATA_IS_NULL);
        }

        if (basicData.getStatus() == 1) {
            return BizResultBuilder.Fail("已启用的数据无法删除");
        }

        // 校验此条目下是否还有已启用的子条目
        var childList = basicDataRepository.findListByParentId(request.getId(), 1);
        if (!CollectionUtils.isEmpty(childList)) {
            return BizResultBuilder.Fail("此条目下存在已启用的数据字典，无法删除");
        }

        basicDataRepository.deleteById(request.getId());
        return BizResultBuilder.Success();
    }

    /**
     * 查询业务类别--只查询启用状态的
     * 用于下拉列表
     */
    public BizResult<List<BasicDataListDTO>> getBizList() {

        var basicDataList = basicDataRepository.findListFirstByCode("1");
        var bizList = BasicDataMapper.INSTANCE.toBasicDataListDTO(basicDataList);
        return BizResultBuilder.Success(bizList);
    }

    /**
     * 查询多个基础数据字典-下拉列表
     */
    public BizResult getMutilBasicDataList(GetMutilBasicDataRequest request) {

        Map<String, List<BasicDataListDTO>> map = new HashMap(8);

        Arrays.stream(request.getCodeArray()).forEach(code -> {
            var basicDataList = basicDataRepository.findListFirstByCode(code);
            var result = BasicDataMapper.INSTANCE.toBasicDataListDTO(basicDataList);
            map.put(code, result);
        });

        return BizResultBuilder.Success(map);
    }

}
