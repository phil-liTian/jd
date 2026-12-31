//package com.jd.mallcoo.cardvoucher.mp.repository.doris;
//
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.UseDetailExportParam;
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListView;
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewBase;
//import com.jd.mallcoo.cardvoucher.contract.dto.mp.cardvoucherinfo.VoucherDetailsListViewNoNumber;
//import com.jd.mallcoo.cardvoucher.contract.enums.PageType;
//import com.jd.mallcoo.cardvoucher.entity.info.CardVoucherInfo;
//import com.jd.mallcoo.cardvoucher.enums.*;
//import com.jd.mallcoo.cardvoucher.enums.Basic.UseCouponState;
//import com.jd.mallcoo.cardvoucher.mp.repository.util.HandleCouponHelper;
//import org.apache.ibatis.annotations.Param;
//import org.apache.ibatis.session.SqlSession;
//import org.springframework.beans.factory.annotation.Autowired;
//import org.springframework.stereotype.Repository;
//
//import java.time.LocalDateTime;
//import java.util.HashMap;
//import java.util.List;
//import java.util.Map;
//
///**
// * 券明细表查询 - Doris仓储
// * 对应 C#: CardVoucherInfoRepository_Doris (Mc.CardVoucher.MP.Repository.DorisDB)
// *
// * 使用MyBatis进行Doris数据库查询
// */
//@Repository
//public class CardVoucherInfoDorisRepository {
//
//    @Autowired
//    private SqlSession sqlSession;
//
//    private static final String NAMESPACE = "com.jd.mallcoo.cardvoucher.mp.repository.doris.CardVoucherInfoDorisMapper";
//
//    /**
//     * 券核销分页查询[后台]
//     *
//     * @param param 查询参数
//     * @return Tuple(列表, 总数)
//     */
//    public Tuple getMPVerificationPageList(VoucherDetailsListView param) {
//        return getPageList(param);
//    }
//
//    /**
//     * 分页查询[后台]-页码分页
//     *
//     * @param param 券明细查询条件DTO
//     * @return Tuple(列表, 总数)
//     */
//    public Tuple getPageList(VoucherDetailsListView param) {
//        // 获取总数量
//        long count = sqlSession.selectOne(NAMESPACE + ".countByParam", param);
//
//        // 获取列表
//        int skip = (param.getPageIndex() - 1) * param.getPageSize();
//        param.setSkip(skip);
//
//        List<CardVoucherInfo> list = sqlSession.selectList(NAMESPACE + ".selectByParam", param);
//
//        if (list == null) {
//            return new Tuple(new java.util.ArrayList<>(), count);
//        }
//        return new Tuple(HandleCouponHelper.handleCouponList(list), count);
//    }
//
//    /**
//     * 分页查询[后台]-无页码分页（上一页下一页）
//     *
//     * @param param 券明细查询条件DTO
//     * @return Tuple(列表, 总数)
//     */
//    public Tuple getPageWithOutPageNumber(VoucherDetailsListViewNoNumber param) {
//        // 获取当前条件下的总数量
//        long sumCount = getPageWithOutPageNumberSumCount(param);
//        if (sumCount <= 0) {
//            return new Tuple(new java.util.ArrayList<>(), 0);
//        }
//
//        // 分页
//        getPageWhere(param);
//        param.setLimit(param.getPageSize());
//
//        List<CardVoucherInfo> list = sqlSession.selectList(NAMESPACE + ".selectByParamNoNumber", param);
//
//        if (list == null) {
//            return new Tuple(new java.util.ArrayList<>(), sumCount);
//        }
//
//        if (param.getPageType() == PageType.PrevPage || param.getPageType() == PageType.EndPage) {
//            java.util.Collections.reverse(list);
//        }
//
//        return new Tuple(HandleCouponHelper.handleCouponList(list), sumCount);
//    }
//
//    /**
//     * 获取无页码分页的总数据量
//     *
//     * @param param 查询参数
//     * @return 数量
//     */
//    private long getPageWithOutPageNumberSumCount(VoucherDetailsListViewNoNumber param) {
//        Long count = sqlSession.selectOne(NAMESPACE + ".countByParamNoNumber", param);
//        return count != null ? count : 0;
//    }
//
//    /**
//     * 获取分页处理
//     *
//     * @param param 查询参数
//     */
//    private void getPageWhere(VoucherDetailsListViewNoNumber param) {
//        switch (param.getPageType()) {
//            case HomePage:
//                param.setOrderBy("id DESC");
//                break;
//            case PrevPage:
//                param.setWhereAppend(" AND id > " + param.getPageID());
//                param.setOrderBy("id ASC");
//                break;
//            case NextPage:
//                param.setWhereAppend(" AND id < " + param.getPageID());
//                param.setOrderBy("id DESC");
//                break;
//            case EndPage:
//                param.setOrderBy("id ASC");
//                break;
//        }
//    }
//
//    /**
//     * 券明细列表导出查询
//     *
//     * @param param 查询参数
//     * @param limit 限制数量
//     * @param searchAfterID 搜索起始ID
//     * @return 券列表
//     */
//    public List<CardVoucherInfo> getExportList(VoucherDetailsListViewNoNumber param, int limit, Long searchAfterID) {
//        param.setLimit(limit);
//        param.setSearchAfterID(searchAfterID);
//        List<CardVoucherInfo> list = sqlSession.selectList(NAMESPACE + ".selectExportList", param);
//        if (list == null) {
//            return new java.util.ArrayList<>();
//        }
//        return HandleCouponHelper.handleCouponList(list);
//    }
//
//    /**
//     * 获取要导出的总数量
//     *
//     * @param param 查询参数
//     * @return 数量
//     */
//    public long getExportCount(VoucherDetailsListViewNoNumber param) {
//        Long count = sqlSession.selectOne(NAMESPACE + ".countExportList", param);
//        return count != null ? count : 0;
//    }
//
//    /**
//     * 获取查询条件拼接成的json字符串
//     *
//     * @param param 券明细查询条件DTO
//     * @return json字符串
//     */
//    public String getSelectWhereJson(VoucherDetailsListViewBase param) {
//        // 简化实现，实际应返回JSON
//        return "";
//    }
//
//    /**
//     * 猫管家券核销列表导出任务用 - 列表分页
//     *
//     * @param request 查询条件对象
//     * @param pageIndex 页码
//     * @param pageSize 每页条数
//     * @return 券列表
//     */
//    public List<CardVoucherInfo> getUseDetailList(UseDetailExportParam request, int pageIndex, int pageSize) {
//        int skipCount = (pageIndex - 1) * pageSize;
//        Map<String, Object> params = new HashMap<>();
//        params.put("mallID", request.getMallID());
//        params.put("shopID", request.getShopID());
//        params.put("verification", request.getVerification());
//        params.put("useState", UseCouponState.Used.getCode());
//        params.put("operatorTimeBegin", request.getOperatorTimeBegin());
//        params.put("operatorTimeEnd", request.getOperatorTimeEnd());
//        params.put("skip", skipCount);
//        params.put("limit", pageSize);
//
//        List<CardVoucherInfo> list = sqlSession.selectList(NAMESPACE + ".selectUseDetailList", params);
//        return list != null ? list : new java.util.ArrayList<>();
//    }
//
//    /**
//     * 猫管家券核销列表导出任务用 - 总数据量
//     *
//     * @param request 查询参数
//     * @return 数量
//     */
//    public long getUseDetailListTotalCount(UseDetailExportParam request) {
//        Map<String, Object> params = new HashMap<>();
//        params.put("mallID", request.getMallID());
//        params.put("shopID", request.getShopID());
//        params.put("verification", request.getVerification());
//        params.put("useState", UseCouponState.Used);
//        params.put("operatorTimeBegin", request.getOperatorTimeBegin());
//        params.put("operatorTimeEnd", request.getOperatorTimeEnd());
//
//        Long count = sqlSession.selectOne(NAMESPACE + ".countUseDetailList", params);
//        return count != null ? count : 0;
//    }
//
//    /**
//     * 简单Tuple实现
//     */
//    public static class Tuple {
//        private final List<CardVoucherInfo> list;
//        private final long count;
//
//        public Tuple(List<CardVoucherInfo> list, long count) {
//            this.list = list;
//            this.count = count;
//        }
//
//        public List<CardVoucherInfo> getList() { return list; }
//        public long getCount() { return count; }
//    }
//}
