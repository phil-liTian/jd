package com.jd.mallcoo.cardvoucher.mp.service.basic;

import com.baomidou.mybatisplus.core.conditions.query.QueryWrapper;
import com.jd.mallcoo.cardvoucher.common.utils.BizResultUtil;
import com.jd.mallcoo.cardvoucher.contract.dto.Result;
import com.jd.mallcoo.cardvoucher.contract.dto.ResultT;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListItemDTO;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListRequest;
import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.PutInChannelListResponse;
import com.jd.mallcoo.cardvoucher.entity.basic.PutInChannel;
import com.jd.mallcoo.cardvoucher.enums.Client.Code;
import com.jd.mallcoo.cardvoucher.enums.State;
import com.jd.mallcoo.cardvoucher.repository.util.CouponBusiness;
import com.jd.mallcoo.cardvoucher.mp.repository.basic.PutInChannelRepository;
import com.jd.mallcoo.mp.user.auth.utils.AuthContextUtil;
import com.jd.mallcoo.mp.user.contract.dto.CMSUserDTO;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

/**
 * 投放渠道服务
 * 对应 C#: Mc.CardVoucher.MP.Service.PutInChannelService
 */
@Service
public class PutInChannelService {

    @Autowired
    private PutInChannelRepository putInChannelRepository;

    /**
     * 根据IDList查询列表
     *
     * @param ids ID集合
     * @return 投放渠道列表
     */
    public List<PutInChannel> getChannelListByIDs(List<Long> ids) {
        return putInChannelRepository.getByIds(ids);
    }

    /**
     * 根据ID查询
     *
     * @param id ID
     * @return 投放渠道
     */
    public BizResult<PutInChannel> getChannelByID(long id) {
        return BizResultUtil.success(putInChannelRepository.get(new QueryWrapper<PutInChannel>().eq("id", id)));
    }

    /**
     * 禁用
     *
     * @param id     ID
     * @param state  状态
     * @param uid    用户ID
     * @param uname  用户名
     * @return 结果
     */
    public BizResult<Void> disablePic(long id, int state, long uid, String uname) {
        putInChannelRepository.disablePic(id, state, uid, uname);
        return BizResultUtil.success();
    }

    /**
     * 新增
     *
     * @param pic 投放渠道
     * @return 结果
     */
    public Result add(PutInChannel pic) {
        pic.setChannelNo(CouponBusiness.getPutInChannelRuleNo(putInChannelRepository.getMaxRuleNo()));
        putInChannelRepository.add(pic);
        return new Result(Code.Success.getCode(), Code.Success.getDesc());
    }

    /**
     * 分页查询(后台)
     *
     * @param pic       投放渠道实体
     * @param pageSize  数量
     * @param pageIndex 页数
     * @return 结果
     */
    public ResultT<List<PutInChannel>> getPageList(PutInChannel pic, int pageSize, int pageIndex) {
        var data = putInChannelRepository.getPageList(pic, pageSize, pageIndex);
        ResultT<List<PutInChannel>> result = new ResultT<>();
        result.setCode(Code.Success.getCode());
        result.setMessage(Code.Success.getDesc());
        result.setCount(data.getSecond());
        result.setData(data.getFirst());
        return result;
    }

    /**
     * 分页查询(后台) - DTO 入参版
     *
     * @param req 查询请求（含 channelNo/name/state + 分页参数）
     * @return 分页结果
     */
    public BizResult<PutInChannelListResponse> getList(PutInChannelListRequest req) {
        if (req == null) {
            return BizResultUtil.fail("查询参数不能为空");
        }
        int pageSize = req.getPageSize() != null ? req.getPageSize() : 20;
        int pageIndex = req.getPageIndex() != null ? req.getPageIndex() : 1;

        var data = putInChannelRepository.getPageList(req.getChannelNo(), req.getName(), req.getState(),
                pageSize, pageIndex);
        List<PutInChannel> list = data.getFirst();
        long total = data.getSecond();

        List<PutInChannelListItemDTO> items = new ArrayList<>(list.size());
        for (PutInChannel pic : list) {
            PutInChannelListItemDTO item = new PutInChannelListItemDTO();
            item.setId(pic.getId());
            item.setChannelNo(pic.getChannelNo());
            item.setName(pic.getName());
            item.setChannelEnumValue(pic.getChannelEnumValue());
            item.setChannelType(pic.getChannelType());
            item.setNodeIDList(pic.getNodeIDList());
            item.setDesc(pic.getDesc());
            item.setState(pic.getState());
            item.setCreateName(pic.getCreateName());
            item.setCreateTime(pic.getCreateTime());
            item.setUpdateName(pic.getUpdateName());
            item.setUpdateTime(pic.getUpdateTime());
            items.add(item);
        }

        PutInChannelListResponse response = new PutInChannelListResponse();
        response.setList(items);
        response.setTotal(total);
        return BizResultUtil.success(response);
    }

    /**
     * 判断渠道名称是否存在
     *
     * @param id   ID
     * @param name 名称
     * @return 是否存在
     */
    public boolean isNameExists(Long id, String name) {
        return putInChannelRepository.isNameExists(id, name);
    }

    /**
     * 判断枚举对应值是否存在
     *
     * @param id               ID（大于 0 时排除自身）
     * @param channelEnumValue 枚举对应值
     * @return 是否存在
     */
    public boolean isEnumValueExists(Long id, int channelEnumValue) {
        return putInChannelRepository.isEnumValueExists(id, channelEnumValue);
    }

    /**
     * 投放渠道(PutInChannel)新增/编辑
     *
     * @param picModel 投放渠道
     * @return 结果
     */
    public BizResult<Void> editPutInChannel(PutInChannel picModel) {
        CMSUserDTO currentUser = AuthContextUtil.getCurrentUser();
        try {
            if (picModel.getId() > 0) {
                if (isNameExists(picModel.getId(), picModel.getName())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "渠道名称重复");
                }
                if (isEnumValueExists(picModel.getId(), picModel.getChannelEnumValue())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "枚举对应值重复");
                }
                picModify(picModel.getId(), picModel.getChannelNo(), picModel.getName(),
                        picModel.getChannelEnumValue(), picModel.getDesc(), picModel.getChannelType(),
                        picModel.getMallIDList(), picModel.getNodeIDList(),
                        currentUser.getId(), currentUser.getName(),
                        picModel.getState());
            } else {
                if (isNameExists(0L, picModel.getName())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "渠道名称重复");
                }
                if (isEnumValueExists(0L, picModel.getChannelEnumValue())) {
                    return BizResultUtil.fail(Code.ParameterError.getCode(), "枚举对应值重复");
                }
                picModel.setState(State.Normal.getCode());
                picModel.setCreateID(currentUser.getId());
                picModel.setCreateName(currentUser.getName());
                picModel.setCreateTime(LocalDateTime.now());
                add(picModel);
            }
            return BizResultUtil.success();
        } catch (Exception e) {
            return BizResultUtil.fail(Code.Failure.getCode(), "解析数据失败：" + e.getMessage());
        }
    }

    /**
     * 修改投放渠道信息
     *
     * @param id             ID
     * @param channelNo      渠道编号
     * @param name           名称
     * @param channel        渠道枚举值
     * @param desc           描述
     * @param channelType    渠道类型
     * @param mallIDList     商场ID列表（已废弃，保留兼容）
     * @param nodeIDList     组织架构节点ID列表
     * @param updateID       更新人ID
     * @param updatorName    更新人名称
     * @param state          状态
     * @return 结果
     */
    public Result picModify(long id, String channelNo, String name, int channel, String desc,
                            int channelType, List<Long> mallIDList, List<Long> nodeIDList,
                            long updateID, String updatorName, int state) {
        putInChannelRepository.picModify(id, channelNo, name, channel, desc, channelType,
                mallIDList, nodeIDList, updateID, updatorName, state);
        return new Result(Code.Success.getCode(), Code.Success.getDesc());
    }

    /**
     * 得到所有的投放渠道
     *
     * @return 投放渠道列表
     */
    public List<PutInChannel> getAllPutInChannel() {
        return putInChannelRepository.getList();
    }

    /**
     * 获取当前可以展示的渠道（发券业务渠道）
     *
     * @param mallID 商场ID
     * @return 投放渠道列表
     */
    public List<PutInChannel> getListBySendBusiness(long mallID) {
        return putInChannelRepository.getListBySendBusiness(mallID);
    }
}
