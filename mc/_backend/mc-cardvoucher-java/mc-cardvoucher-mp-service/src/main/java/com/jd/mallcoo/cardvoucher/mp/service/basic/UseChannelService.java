package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultT;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.UseChannelListItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.UseChannelListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.UseChannelListResponse;
import com.jd.mallcoo.cardvoucher.entity.basic.UseChannel;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.UseChannelRepository;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 投放渠道服务
 * 对应 C#: UseChannelService (Mc.CardVoucher.MP.Service.Basic)
 */
@Service
public class UseChannelService {

    @Autowired
    private UseChannelRepository useChannelRepository;

    /**
     * 根据IDList查询列表
     *
     * @param ids ID集合
     * @return 投放渠道列表
     */
    public List<UseChannel> getChannelListByIDs(List<Long> ids) {
        return useChannelRepository.getByIds(ids);
    }

    /**
     * 根据ID查询
     *
     * @param id ID
     * @return 投放渠道
     */
    public BizResult<UseChannel> getByID(long id) {
        return BizResultUtil.success(useChannelRepository.getById(id));
    }

    /**
     * 新增
     *
     * @param uc 投放渠道
     * @return 结果
     */
    public Result add(UseChannel uc) {
        useChannelRepository.add(uc);
        return new Result(Code.Success.getCode(), Code.Success.getDesc());
    }

    /**
     * 分页查询(后台)
     *
     * @param uc        投放渠道实体（name 模糊匹配）
     * @param pageSize  数量
     * @param pageIndex 页数
     * @return 结果
     */
    public ResultT<List<UseChannel>> getPageList(UseChannel uc, int pageSize, int pageIndex) {
        var data = useChannelRepository.getPageList(uc, pageSize, pageIndex);
        ResultT<List<UseChannel>> result = new ResultT<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getSecond());
        result.setData(data.getFirst());
        return result;
    }

    /**
     * 分页查询(后台) - DTO 入参版
     *
     * @param req 查询请求（含 name 模糊匹配 + 分页参数）
     * @return 分页结果
     */
    public BizResult<UseChannelListResponse> getList(UseChannelListRequest req) {
        if (req == null) {
            return BizResultUtil.fail("查询参数不能为空");
        }
        int pageSize = req.getPageSize() != null ? req.getPageSize() : 20;
        int pageIndex = req.getPageIndex() != null ? req.getPageIndex() : 1;

        var data = useChannelRepository.getPageList(req.getName(), pageSize, pageIndex);
        List<UseChannel> list = data.getFirst();
        long total = data.getSecond();

        List<UseChannelListItemDTO> items = new ArrayList<>(list.size());
        for (UseChannel uc : list) {
            UseChannelListItemDTO item = new UseChannelListItemDTO();
            item.setId(uc.getId());
            item.setName(uc.getName());
            item.setChannelEnumValue(uc.getChannelEnumValue());
            item.setChannelType(uc.getChannelType());
            item.setNodeIDList(uc.getNodeIDList());
            item.setDesc(uc.getDesc());
            item.setCreateName(uc.getCreateName());
            item.setCreateTime(uc.getCreateTime());
            item.setUpdateName(uc.getUpdateName());
            item.setUpdateTime(uc.getUpdateTime());
            items.add(item);
        }

        UseChannelListResponse response = new UseChannelListResponse();
        response.setList(items);
        response.setTotal(total);
        return BizResultUtil.success(response);
    }

    /**
     * 判断渠道名称是否存在
     *
     * @param id   ID（大于 0 时排除自身）
     * @param name 名称
     * @return 是否存在
     */
    public boolean isNameExists(Long id, String name) {
        return useChannelRepository.isNameExists(id, name);
    }

    /**
     * 判断枚举对应值是否存在
     *
     * @param id               ID（大于 0 时排除自身）
     * @param channelEnumValue 枚举对应值
     * @return 是否存在
     */
    public boolean isEnumValueExists(Long id, int channelEnumValue) {
        return useChannelRepository.isEnumValueExists(id, channelEnumValue);
    }

    /**
     * 投放渠道(UseChannel)新增/编辑
     *
     * @param ucModel 投放渠道
     * @return 结果
     */
    public BizResult<Void> editUseChannel(UseChannel ucModel) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        try {
            if (ucModel.getId() > 0) {
                if (isNameExists(ucModel.getId(), ucModel.getName())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "渠道名称重复");
                }
                if (isEnumValueExists(ucModel.getId(), ucModel.getChannelEnumValue())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "枚举对应值重复");
                }
                ucModify(ucModel.getId(), ucModel.getName(),
                        ucModel.getChannelEnumValue(), ucModel.getDesc(), ucModel.getChannelType(),
                        ucModel.getMallIDList(), ucModel.getNodeIDList(),
                        currentUser.getId(), currentUser.getName());
            } else {
                if (isNameExists(0L, ucModel.getName())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "渠道名称重复");
                }
                if (isEnumValueExists(0L, ucModel.getChannelEnumValue())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "枚举对应值重复");
                }
                ucModel.setCreateID(currentUser.getId());
                ucModel.setCreateName(currentUser.getName());
                ucModel.setCreateTime(LocalDateTime.now());
                add(ucModel);
            }
            return BizResultUtil.success();
        } catch (Exception e) {
            return BizResultUtil.fail(Code.Failure.getCode(), "解析数据失败");
        }
    }

    /**
     * 修改投放渠道信息
     *
     * @param id             ID
     * @param name           名称
     * @param channel        渠道枚举值
     * @param desc           描述
     * @param channelType    渠道类型
     * @param mallIDList     商场ID列表（已废弃，保留兼容）
     * @param nodeIDList     组织架构节点ID列表
     * @param updateID       更新人ID
     * @param updatorName    更新人名称
     * @return 结果
     */
    public Result ucModify(long id, String name, int channel, String desc,
                           int channelType, List<Long> mallIDList, List<Long> nodeIDList,
                           long updateID, String updatorName) {
        useChannelRepository.ucModify(id, name, channel, desc, channelType,
                mallIDList, nodeIDList, updateID, updatorName);
        return new Result(Code.Success.getCode(), Code.Success.getDesc());
    }

    /**
     * 得到所有的投放渠道（全字段）
     *
     * @return 投放渠道列表
     */
    public List<UseChannel> getAll() {
        return useChannelRepository.getAll();
    }

    /**
     * 得到所有投放渠道基础信息（仅 id、Name）
     *
     * @return 投放渠道列表
     */
    public List<UseChannel> getAllPutInChannel() {
        return useChannelRepository.getList();
    }

    /**
     * 获取当前可以展示的渠道（发券业务渠道）
     *
     * @param mallID 商场ID
     * @return 投放渠道列表
     */
    public List<UseChannel> getListByUseBusiness(long mallID) {
        return useChannelRepository.getListByUseBusiness(mallID);
    }
}
