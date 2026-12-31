package com.jd.mallcoo.mp.filter;

/**
 * 分页参数。
 */
public class PagingSpec {

    /** 页大小。 */
    private Long size = 20L;

    /** 当前页码，从 1 开始。 */
    private Long index = 1L;

    /** 总数量。 */
    private Long availCnt = 0L;

    /** 总页数。 */
    private Long availPage = 0L;

    public void rectify(long availCnt) {
        setAvailPage((availCnt + (size - 1)) / size);
        setAvailCnt(availCnt);
        setIndex(Math.max(1, Math.min(index, availPage)));
    }

    public Long getSize() {
        return size;
    }

    public void setSize(Long size) {
        this.size = size;
    }

    public Long getIndex() {
        return index;
    }

    public void setIndex(Long index) {
        this.index = index;
    }

    public Long getAvailCnt() {
        return availCnt;
    }

    public void setAvailCnt(Long availCnt) {
        this.availCnt = availCnt;
    }

    public Long getAvailPage() {
        return availPage;
    }

    public void setAvailPage(Long availPage) {
        this.availPage = availPage;
    }
}
