package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.response.SubGoodsLimitActivityResultModelDto;
import com.jd.mallcoo.invitelease.mp.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.mp.core.client.tuan.ClientTuan;
import com.jd.mallcoo.invitelease.mp.core.client.tuan.dto.GetGoodsLimitActivityListRequest;
import com.jd.mallcoo.invitelease.mp.core.client.tuan.dto.GetGoodsLimitActivityListResponse;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 团购限时活动服务
 * 对应 C# 团购限时活动相关业务逻辑
 * @author mallcoo
 */
@Service
public class TuanService extends ServiceBase {

    @Autowired
    private ClientTuan clientTuan;

    /**
     * 获取团购限时活动列表
     * 对应 C# ListView 方法中的团购限时活动查询逻辑
     *
     * @param request 查询请求参数
     * @return 包含列表和分页信息的响应
     */
    public ResponseModel<Pager<SubGoodsLimitActivityResultModelDto>> getGoodsLimitActivityList(GetGoodsLimitActivityListRequest request) {
        try {
            // 调用团购服务客户端获取数据
            BaseMcAPIResponse<GetGoodsLimitActivityListResponse> response = clientTuan.GetGoodsLimitChanceActivityList(request);

            // 检查返回结果
            if (response == null || response.getCode() != 1
                    || response.getData() == null || response.getData().ActivityList == null
                    || response.getData().ActivityList.isEmpty()) {

                // 返回空列表
                Pager<SubGoodsLimitActivityResultModelDto> emptyPager = new Pager<>(request.PageIndex, request.PageSize, 0, new ArrayList<>());
                return ResponseModel.success(emptyPager);
            }

            // 将 GoodsLimitActivityResultModel 转换为 SubGoodsLimitActivityResultModelDto
            List<SubGoodsLimitActivityResultModelDto> subActivityList = response.getData().ActivityList.stream()
                    .map(this::convertToSubModel)
                    .collect(Collectors.toList());

            // 构建分页结果（Count 是 Long 类型，转换为 int）
            Pager<SubGoodsLimitActivityResultModelDto> pager = new Pager<>(
                    request.PageIndex,
                    request.PageSize,
                    response.getData().Count != null ? response.getData().Count.intValue() : 0,
                    subActivityList
            );

            return ResponseModel.success(pager);

        } catch (Exception ex) {
            logger.error("获取团购限时活动列表失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 将 GoodsLimitActivityResultModel 转换为 SubGoodsLimitActivityResultModelDto
     * 对应 C# ListView 方法中的 Select 映射
     *
     * @param model 原始模型
     * @return 转换后的模型
     */
    private SubGoodsLimitActivityResultModelDto convertToSubModel(GetGoodsLimitActivityListResponse.GoodsLimitActivityResultModel model) {
        SubGoodsLimitActivityResultModelDto subModel = new SubGoodsLimitActivityResultModelDto();

        // 映射字段（对应 C# Select 的字段映射）
        subModel.setID(model.ID);
        subModel.setMallId(model.MallId);
        subModel.setName(model.Name);
        subModel.setType(model.Type);
        subModel.setGoodsNumber(model.GoodsNumber);
        subModel.setCreateTime(model.CreateTime);
        subModel.setTagName(model.TagName);

        return subModel;
    }
}