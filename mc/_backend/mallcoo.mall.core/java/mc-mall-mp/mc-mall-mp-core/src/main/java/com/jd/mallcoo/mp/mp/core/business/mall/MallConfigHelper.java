package com.jd.mallcoo.mp.mp.core.business.mall;

import com.jd.mallcoo.mp.common.enums.Status;
import com.jd.mallcoo.mp.common.enums.promotion.PromotionUsedForType;
import com.jd.mallcoo.mp.mp.core.repository.mongo.mp.*;
import com.jd.mallcoo.mp.pojo.entity.MemberTag;
import com.jd.mallcoo.mp.pojo.entity.MallQAFastReply;
import com.jd.mallcoo.mp.pojo.entity.QuickReply;
import com.jd.mallcoo.mp.pojo.entity.bonus.ReturnBonusRule;
import com.jd.mallcoo.mp.pojo.entity.group.Mall;
import com.jd.mallcoo.mp.pojo.entity.promotion.PromotionCategory;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.stereotype.Component;

import java.time.LocalDateTime;
import java.util.ArrayList;
import java.util.List;

@Slf4j
@Component
public class MallConfigHelper {

    @Autowired
    private PromotionCategoryRepo promotionCategoryRepo;

    @Autowired
    private ReturnBonusRuleRepo returnBonusRuleRepo;

    @Autowired
    private QuickReplyRepo quickReplyRepo;

    @Autowired
    private MemberTagRepo memberTagRepo;

    @Autowired
    private MallQAFastReplyRepo mallQAFastReplyRepo;

    public void initPromotionCategoryRoot(Mall mall, PromotionUsedForType usedForType, long updatorId, String updator) {
        LocalDateTime now = LocalDateTime.now();
        String name = usedForType == PromotionUsedForType.Promotion ? "优惠分类" : "活动分类";
        
        PromotionCategory model = new PromotionCategory();
        model.setMallID(mall.getId());
        model.setMallName(mall.getName());
        model.setParentID(-1L);
        model.setName(name);
        model.setPhoto("sp_mall/6f/98/1d/ea-0d2a-45b7-b278-e01f993ec7ec.jpg");
        model.setUsedForType(usedForType.getCode());
        model.setCreateTime(now);
        model.setCreatorID(updatorId);
        model.setCreator(updator);
        model.setUpdateTime(now);
        model.setUpdatorID(updatorId);
        model.setUpdator(updator);
        model.setStatus(Status.Normal.getCode());
        promotionCategoryRepo.save(model);
    }

    public void initReturnBonusRule(Mall mall, long updatorId, String updator) {
        ReturnBonusRule entity = new ReturnBonusRule();
        entity.setMallID(mall.getId());
        entity.setCreatorID(updatorId);
        entity.setCreator(updator);
        entity.setUpdatorID(updatorId);
        entity.setUpdator(updator);
        returnBonusRuleRepo.save(entity);
    }

    public void initMallQAFastReply(Mall mall, long updatorId, String updator) {
        List<MallQAFastReply> list = new ArrayList<>();

        list.add(createMallQAFastReply(mall.getId(), "稍后联系", "您好，稍后我们将联系您，请您保持电话畅通！", updatorId, updator));
        list.add(createMallQAFastReply(mall.getId(), "投诉反馈", "您好，您反馈的问题已收到，会尽快核实并处理，对于给您造成的困扰，我们深表歉意！", updatorId, updator));
        list.add(createMallQAFastReply(mall.getId(), "建议反馈", "您好，您的建议已收到，会反馈给相关部门，非常感谢您！", updatorId, updator));
        list.add(createMallQAFastReply(mall.getId(), "联系客服", "您好，您可以拨打我们的客服电话", updatorId, updator));

        for (MallQAFastReply item : list) {
            mallQAFastReplyRepo.save(item);
        }
    }

    private MallQAFastReply createMallQAFastReply(long mallId, String name, String content, long updatorId, String updator) {
        MallQAFastReply reply = new MallQAFastReply();
        reply.setMallID(mallId);
        reply.setName(name);
        reply.setContent(content);
        reply.setCreatorID(updatorId);
        reply.setCreator(updator);
        reply.setUpdatorID(updatorId);
        reply.setUpdator(updator);
        reply.setIsDel(false);
        return reply;
    }

    public void initPosTicketBonusFastReply(long mid) {
        List<QuickReply> list = new ArrayList<>();
        
        list.add(createQuickReply(mid, "信息不全", "请上传完整小票！"));
        list.add(createQuickReply(mid, "重复积分", "该小票已积过分了，感谢您的消费！"));
        list.add(createQuickReply(mid, "拍摄不清", "请上传完整、清晰的小票！"));
        list.add(createQuickReply(mid, "不参与积分", "该商户不参与积分，感谢您的消费！"));
        list.add(createQuickReply(mid, "已过有效期", "有效期为30天，请在有效期内及时积分！"));
        list.add(createQuickReply(mid, "非商场单据", "此小票非本商场单据，无法积分！"));
        list.add(createQuickReply(mid, "小票有误", "请上传正确的小票信息，并保证小票信息完整清晰！"));
        list.add(createQuickReply(mid, "不足送积分", "您的消费金额还不足以送积分，感谢您的消费！"));
        
        for (QuickReply reply : list) {
            quickReplyRepo.save(reply);
        }
    }

    private QuickReply createQuickReply(long mid, String replyType, String replyContent) {
        QuickReply reply = new QuickReply();
        reply.setMallID(mid);
        reply.setReplyType(replyType);
        reply.setReplyContent(replyContent);
        return reply;
    }

    public void initMemberTag(long mid) {
        List<MemberTag> list = new ArrayList<>();
        
        list.add(createMemberTag(mid, "剁手达人", "月均消费1万块以上"));
        list.add(createMemberTag(mid, "网红买手", "网红KOL"));
        list.add(createMemberTag(mid, "政府官员", "政府官员人士"));
        list.add(createMemberTag(mid, "业界大佬", "业界重要人士"));
        list.add(createMemberTag(mid, "员工家属", "员工家属"));
        list.add(createMemberTag(mid, "羊毛党", "只在搞活动时才会消费"));
        list.add(createMemberTag(mid, "活动达人", "热衷于参加活动"));
        
        for (MemberTag tag : list) {
            memberTagRepo.save(tag);
        }
    }

    private MemberTag createMemberTag(long mid, String tagName, String content) {
        MemberTag tag = new MemberTag();
        tag.setMallID(mid);
        tag.setTagName(tagName);
        tag.setContent(content);
        return tag;
    }
}