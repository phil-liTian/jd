package com.jd.mallcoo.custom.core.client.thirdapi.request;

public class QueryMemberParam {

    private long MallID;

    //
    // 摘要:
    //     查询信息
    private String Query;

    //
    // 摘要:
    //     查询类型 0:Mobile； 1:CardNo
    private int QueryType;

    /**
     * 无参构造函数
     */
    public QueryMemberParam() {
    }

    /**
     * 全参数构造函数
     * 
     * @param mallID 商场ID
     * @param query 查询信息
     * @param queryType 查询类型 0:Mobile； 1:CardNo
     */
    public QueryMemberParam(long mallID, String query, int queryType) {
        this.MallID = mallID;
        this.Query = query;
        this.QueryType = queryType;
    }

    public long getMallID() {
        return MallID;
    }

    public void setMallID(long mallID) {
        MallID = mallID;
    }

    public String getQuery() {
        return Query;
    }

    public void setQuery(String query) {
        Query = query;
    }

    public int getQueryType() {
        return QueryType;
    }

    public void setQueryType(int queryType) {
        QueryType = queryType;
    }
}
