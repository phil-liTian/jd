package com.jd.mallcoo.cardvoucher.coupon.api.service.rule;

/**
 * @author gelian
 * @date 2026/8/5 20:31
 */

import com.jd.mallcoo.cardvoucher.contract.dto.mp.rule.CardVoucherRuleOrgDTO;
import com.jd.mallcoo.cardvoucher.coupon.api.service.objmapping.CardVoucherRuleMapping;
import com.jd.mallcoo.cardvoucher.entity.rule.CardVoucherRuleOrg;
import com.jd.mallcoo.cardvoucher.enums.Basic.OrgNodeType;
import org.springframework.stereotype.Service;

import java.util.Collections;
import java.util.List;
import java.util.Map;
import java.util.stream.Collectors;

/**
 * 券模板组织架构（CardVoucherRuleOrg）service
 */
@Service
public class CardVoucherRuleOrgService {

    /**
     * 从全部节点集合中取出选中节点(Selected=true)，转换为 NodeDto 并拼接 nodeNameDesc。
     * <p>
     * 拼接规则为：项目节点名/项目子节点名。项目子节点(ProjectSubNode)通过 parentId 关联其项目(Project)节点，
     * 从全部节点集合中反查父级节点名进行拼接；非项目子节点直接使用自身节点名。
     *
     * @param allNodes 全部节点集合（含选中节点与其父级节点）
     * @return 选中节点对应的 NodeDto 集合（已填充 nodeNameDesc）
     */
    public List<CardVoucherRuleOrgDTO> toSelectedNodeDtoList(List<CardVoucherRuleOrg> allNodes) {
        if (allNodes == null || allNodes.isEmpty()) {
            return Collections.emptyList();
        }

        Map<Long, String> nodeNameById = allNodes.stream()
                .filter(x -> x.getNodeId() != null)
                .collect(Collectors.toMap(CardVoucherRuleOrg::getNodeId, CardVoucherRuleOrg::getNodeName, (a, b) -> a));

        List<CardVoucherRuleOrg> selectedNodes = allNodes.stream()
                .filter(x -> Boolean.TRUE.equals(x.getSelected()))
                .collect(Collectors.toList());

        List<CardVoucherRuleOrgDTO> result = CardVoucherRuleMapping.INSTANCE.mapNodeDtos(selectedNodes);
        if (result == null) {
            return Collections.emptyList();
        }

        for (int i = 0; i < result.size(); i++) {
            CardVoucherRuleOrgDTO dto = result.get(i);
            CardVoucherRuleOrg node = selectedNodes.get(i);
            if (dto == null) {
                continue;
            }
            if (node.getNodeType() != null && node.getNodeType() == OrgNodeType.ProjectSubNode.getCode()) {
                // 项目子节点：项目节点名/项目子节点名
                String parentName = node.getParentId() == null ? "" : nodeNameById.getOrDefault(node.getParentId(), "");
                dto.setNodeNameDesc(parentName + "/" + node.getNodeName());
            } else {
                // 其余节点直接用自身节点名
                dto.setNodeNameDesc(node.getNodeName());
            }
        }
        return result;
    }
}
