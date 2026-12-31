package com.jd.mallcoo.cardvoucher.clientapp.service.lapp;

import com.jd.mallcoo.cardvoucher.client.org.OrgApi;
import com.jd.mallcoo.cardvoucher.client.org.dto.request.GetNodeInfosByBusinessIDsRequest;
import com.jd.mallcoo.cardvoucher.client.org.dto.response.NodeInfoModel;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import com.jd.mallcoo.rpc.rest.entity.ResultVO;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Service;

import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

/**
 * 组织节点转换服务
 * <p>
 * 统一封装 businessID(MallID/GroupID/ShopID) → NodeID 的转换，供各 API 控制器在把入参 ID
 * 赋值给券中心接口的 NodeID/NodeIDList 前调用。
 */
@Service
public class NodeConvertService {

    /**
     * businessID 大于 0 但组织架构服务未匹配到对应节点时的返回值
     */
    public static final long NODE_NOT_FOUND = -999L;

    /**
     * 组织架构服务成功返回码
     */
    private static final int SUCCESS_CODE = 1;

    @Autowired
    private OrgApi orgApi;

    /**
     * 单个 businessID 转 NodeID。
     * <ul>
     *     <li>null 或 ≤0：直接返回原值（不查询）</li>
     *     <li>&gt;0 且匹配到节点：返回对应 NodeID</li>
     *     <li>&gt;0 但未匹配到节点：返回 {@link #NODE_NOT_FOUND}</li>
     * </ul>
     *
     * @param businessID 业务ID（MallID/GroupID/ShopID）
     * @return NodeID
     */
    public Long toNodeID(Long businessID) {
        if (businessID == null || businessID <= 0) {
            return businessID;
        }
        return toNodeIDList(Collections.singletonList(businessID)).get(0);
    }

    /**
     * businessID 集合转 NodeID 集合，保持入参顺序，逐个元素按 {@link #toNodeID} 规则转换。
     *
     * @param businessIDs 业务ID集合（MallID/GroupID/ShopID）
     * @return NodeID 集合（与入参一一对应、顺序一致）
     */
    public List<Long> toNodeIDList(List<Long> businessIDs) {
        if (businessIDs == null || businessIDs.isEmpty()) {
            return new ArrayList<>();
        }

        // 仅对 >0 的 businessID 发起查询
        List<Long> queryIDs = new ArrayList<>();
        for (Long id : businessIDs) {
            if (id != null && id > 0) {
                queryIDs.add(id);
            }
        }

        Map<Long, Long> businessID2NodeID = queryNodeMap(queryIDs);

        List<Long> result = new ArrayList<>(businessIDs.size());
        for (Long id : businessIDs) {
            if (id == null || id <= 0) {
                result.add(id);
            } else {
                result.add(businessID2NodeID.getOrDefault(id, NODE_NOT_FOUND));
            }
        }
        return result;
    }

    /**
     * 调用组织架构服务，构建 businessID → NodeID 映射。查询失败或无数据时返回空映射。
     */
    private Map<Long, Long> queryNodeMap(List<Long> queryIDs) {
        Map<Long, Long> map = new HashMap<>();
        if (queryIDs.isEmpty()) {
            return map;
        }

        ResultVO<List<NodeInfoModel>> res = orgApi.getNodeInfosByBusinessIDs(queryIDs);
        // 注意：classpath 上存在两个同名 com.jd.mallcoo.rpc.rest.entity.ResultVO
        // （legacy mc-common-entity 版仅有 public 字段），此处只用两版都具备的 public code/data 字段
        if (res == null || res.code == null || res.code != SUCCESS_CODE
                || res.data == null || res.data == null) {
            return map;
        }

        for (NodeInfoModel node : res.data) {
            if (node.getBusinessID() != null) {
                map.put(node.getBusinessID(), node.getNodeID());
            }
        }
        return map;
    }
}
