package com.jd.mallcoo.custom.mpcore.service.custom;

import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.request.metazx.OldMemberPageListRequest;
import com.jd.mallcoo.custom.mp.contract.request.metazx.UpdateMemberRequest;
import com.jd.mallcoo.custom.mp.contract.response.metazx.OldMemberDto;
import com.jd.mallcoo.custom.mpcore.client.user.ClientUser;
import com.jd.mallcoo.custom.mpcore.client.user.dto.GetMemberCardConfigRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.ISortFunction;
import com.jd.mallcoo.custom.mpcore.repository.mongo.metazx.MetaZXOldMemberRepository;
import com.jd.mallcoo.custom.mpcore.service.ServiceBase;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.metazx.MetaZXOldMember;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import org.apache.commons.lang3.StringUtils;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.stereotype.Service;
import org.springframework.util.CollectionUtils;

/**
 * @author liuxiaoqing45
 * @date 2024-11-05
 */
@Service
public class MetaZXService extends ServiceBase {

    @Autowired
    private  MetaZXOldMemberRepository metaZXOldMemberRepository;

    @Autowired
    private ClientUser clientUser;
    public  BizResult getPageList(OldMemberPageListRequest request)
    {
        Criteria criteria = Criteria.where(DBConsts.MAll_ID).is(request.getMallID());
        if (StringUtils.isNotEmpty(request.getMobile())) {
            criteria.and("Mobile").is(request.getMobile());
        }
        if (StringUtils.isNotEmpty(request.getMiniOpenId())) {
            criteria.and("MiniOpenId").is(request.getMiniOpenId());
        }
        if(request.isHasBind()!=null){
            criteria.and("IsBind").is(request.isHasBind());
        }
        Sort sort = Sort.by(Sort.Direction.DESC, DBConsts.ID);
        ISortFunction sortFunction = x -> x.with(sort);
        var result = metaZXOldMemberRepository.getPage(request.getPageIndex(), request.getPageSize(),
                criteria, OldMemberDto.class, sortFunction, null);
        return new BizResult(result);
    }

    /**
     * 导入数据
     * @param request
     * @return
     */
    public BizResult updateMember(UpdateMemberRequest request){
        var member= ModelConverterUtil.toVo(request, MetaZXOldMember.class);
        if(metaZXOldMemberRepository.existByOpenIdAndMallId(request.getMallID(),request.getMiniOpenId())){
             return new BizResult(0,"openid已存在");
        }
        defaualVal(member);
        member.setHasBind(false);
        member.setMallid(request.getMallID());
        //region 获取会员卡配置
        try {
            var memberCardConfigRes=clientUser.getMemberCardConfig(new GetMemberCardConfigRequest(request.getMallID()));
            if(memberCardConfigRes.getCode()!=1){
                 return new BizResult(0,memberCardConfigRes.getMessage());
            }
            if(CollectionUtils.isEmpty(memberCardConfigRes.getData())){
                return new BizResult(0,"未获取会员卡配置");
            }
            var mallCardConfig=memberCardConfigRes.getData().stream().filter(x->x.getTitle().equals(request.getOldCardTitle())).findFirst().orElse(null);
            if(mallCardConfig==null){
                return new BizResult(0,"未获取对应【"+request.getOldCardTitle()+"】会员卡配置");
            }
            member.setOldCardTypeID(mallCardConfig.getId());
            member.setOldCardTitle(mallCardConfig.getTitle());
            member.setOldCardLevel(mallCardConfig.getCardLevel());
        }catch (Exception ex){
            return new BizResult(0,"获取会员卡配置失败");
        }
        //endregion
        metaZXOldMemberRepository.saveEntity(member);
        if(member==null){
            return new BizResult(0,"添加失败");
        }
        return new BizResult();
    }
}
