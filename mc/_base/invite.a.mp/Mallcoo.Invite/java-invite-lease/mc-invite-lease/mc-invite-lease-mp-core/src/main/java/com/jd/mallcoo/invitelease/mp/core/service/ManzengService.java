package com.jd.mallcoo.invitelease.mp.core.service;

import com.jd.mallcoo.invitelease.common.Pager;
import com.jd.mallcoo.invitelease.common.utils.ModelConverterUtil;
import com.jd.mallcoo.invitelease.mp.contract.base.ResponseModel;
import com.jd.mallcoo.invitelease.mp.contract.response.GetRuleAdvancedModelDto;
import com.jd.mallcoo.invitelease.mp.contract.response.SubGetRuleInfoModelDto;
import com.jd.mallcoo.invitelease.mp.core.client.base.BaseMcAPIResponse;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.ClientIncentive;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.dto.GetRuleAdvancedModel;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.dto.GetRuleInfoListRequest;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.dto.GetRuleInfoListResponse;
import com.jd.mallcoo.invitelease.mp.core.client.mangzeng.dto.GetRuleInfoModel;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.List;
import java.util.stream.Collectors;

/**
 * 满赠规则服务
 * 对应 C# 满赠规则相关业务逻辑
 * @author mallcoo
 */
@Service
public class ManzengService extends ServiceBase {

    @Autowired
    private ClientIncentive clientIncentive;

    /**
     * 获取满赠规则列表
     * 对应 C# ListView 方法中的满赠规则查询逻辑
     *
     * @param request 查询请求参数
     * @return 包含列表和分页信息的响应
     */
    public ResponseModel<Pager<SubGetRuleInfoModelDto>> getRuleInfoList(GetRuleInfoListRequest request) {
        try {
            // 调用满赠服务客户端获取数据
            BaseMcAPIResponse<GetRuleInfoListResponse> response = clientIncentive.GetRuleInfoList(request);

            // 检查返回结果
            if (response == null || response.getCode() != 1
                    || response.getData() == null || response.getData().GetRuleInfoList == null
                    || response.getData().GetRuleInfoList.isEmpty()) {

                // 返回空列表
                Pager<SubGetRuleInfoModelDto> emptyPager = new Pager<>(request.PageIndex, request.PageSize, 0, new ArrayList<>());
                return ResponseModel.success(emptyPager);
            }

            // 将 GetRuleInfoModel 转换为 SubGetRuleInfoModel
            List<SubGetRuleInfoModelDto> subRuleList = response.getData().GetRuleInfoList.stream()
                    .map(this::convertToSubModel)
                    .collect(Collectors.toList());

            // 构建分页结果
            Pager<SubGetRuleInfoModelDto> pager = new Pager<>(request.PageIndex, request.PageSize, (int) response.getData().Count, subRuleList);

            return ResponseModel.success(pager);

        } catch (Exception ex) {
            logger.error("获取满赠规则列表失败", ex);
            return ResponseModel.error(ex.getMessage());
        }
    }

    /**
     * 将 GetRuleInfoModel 转换为 SubGetRuleInfoModel
     * 对应 C# ListView 方法中的 Select 映射
     *
     * @param model 原始模型
     * @return 转换后的模型
     */
    private SubGetRuleInfoModelDto convertToSubModel(GetRuleInfoModel model) {
        SubGetRuleInfoModelDto subModel = new SubGetRuleInfoModelDto();

        // 映射字段（对应 C# Select 的字段映射）
        subModel.setCalcuRuleDesc(model.CalcuRuleDesc);
        subModel.setShowEndTime(model.ShowEndTime);
        subModel.setShowBeginTime(model.ShowBeginTime);
        subModel.setEnableEndTime(model.EnableEndTime);
        subModel.setEnableBeginTime(model.EnableBeginTime);
        subModel.setCalcuWayDesc(model.CalcuWayDesc);
        subModel.setGetRuleAdvancedList(ModelConverterUtil.toVos(model.GetRuleAdvancedList, GetRuleAdvancedModelDto.class));
        subModel.setIBRID(model.IBRID);
        subModel.setIBRName(model.IBRName);
        subModel.setIsExtraChance(model.IsExtraChance);
        subModel.setState(model.State.getValue());

        // 时间范围会通过 setter 自动计算（txtEnableTime 和 txtShowTime）
        subModel.setEnableBeginTime(model.EnableBeginTime);
        subModel.setEnableEndTime(model.EnableEndTime);
        subModel.setShowBeginTime(model.ShowBeginTime);
        subModel.setShowEndTime(model.ShowEndTime);

        return subModel;
    }
}