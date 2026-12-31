package com.jd.mallcoo.custom.mpcore.repository.mongo.hj;

import cn.hutool.core.util.StrUtil;
import com.jd.mallcoo.custom.common.utils.ModelConverterUtil;
import com.jd.mallcoo.custom.mp.contract.dto.huiju.AppCommentRecordDto;
import com.jd.mallcoo.custom.mp.contract.request.huiju.AppCommentListRequest;
import com.jd.mallcoo.custom.mpcore.repository.mongo.BaseIDRepository;
import com.jd.mallcoo.custom.pojo.mongo.base.DBConsts;
import com.jd.mallcoo.custom.pojo.mongo.custom.hj.LiteAppComment.AppCommentRecord;
import org.springframework.data.domain.Sort;
import org.springframework.data.mongodb.core.query.Criteria;
import org.springframework.data.mongodb.core.query.Query;
import org.springframework.stereotype.Repository;

import java.util.List;

/**
 * @author liuxiaoqing45
 * @date 2022-07-27
 */
@Repository
public class AppCommentRecordRepository extends BaseIDRepository<AppCommentRecord> {
    /**
     * 获取导出数据
     * @return
     */
    public List<AppCommentRecordDto> getRecordExportList(AppCommentListRequest request){
        var where = Criteria.where("MallID").is(request.getMallID());
        if(request.getStarLevel()!=null){
            where.and("StarLevel").is(request.getStarLevel());
        }
        if(!StrUtil.isEmpty(request.getLabelName())) {
            where.and("LabelName").regex(".*" + request.getLabelName() + ".*");
        }
        Criteria cri=null;
        if(request.getTimeStart()!=null) {
            cri=Criteria.where(DBConsts.CREATE_TIME).gte(request.getTimeStart());
        }
        if(request.getTimeEnd()!=null){
            if(cri==null){
                cri=Criteria.where(DBConsts.CREATE_TIME).lt(request.getTimeEnd());
            }else{
                cri.lt(request.getTimeEnd());
            }
        }
        if(cri!=null){
            where.andOperator(cri);
        }
        Query query = new Query(where);
        query.with(Sort.by(Sort.Direction.DESC, DBConsts.ID));
        List<AppCommentRecord> list = mongoTemplate.find(query, AppCommentRecord.class);
        return  ModelConverterUtil.toVos(list, AppCommentRecordDto.class);
    }
}
