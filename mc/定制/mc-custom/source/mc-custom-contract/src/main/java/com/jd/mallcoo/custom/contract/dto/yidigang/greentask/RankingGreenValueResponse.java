package com.jd.mallcoo.custom.contract.dto.yidigang.greentask;

import java.util.List;

public class RankingGreenValueResponse {
    private List<RankingGreenValue> rankingGreenValueList;
    private Long myIndex;
    private RankingGreenValue my;

    public List<RankingGreenValue> getRankingGreenValueList() {
        return rankingGreenValueList;
    }

    public void setRankingGreenValueList(List<RankingGreenValue> rankingGreenValueList) {
        this.rankingGreenValueList = rankingGreenValueList;
    }

    public Long getMyIndex() {
        return myIndex;
    }

    public void setMyIndex(Long myIndex) {
        this.myIndex = myIndex;
    }

    public RankingGreenValue getMy() {
        return my;
    }

    public void setMy(RankingGreenValue my) {
        this.my = my;
    }

    public static class RankingGreenValue{
        private String userName;
        private String avatar;
        private Long monthCumulativelyValue;

        public String getUserName() {
            return userName;
        }

        public void setUserName(String userName) {
            this.userName = userName;
        }

        public String getAvatar() {
            return avatar;
        }

        public void setAvatar(String avatar) {
            this.avatar = avatar;
        }

        public Long getMonthCumulativelyValue() {
            return monthCumulativelyValue;
        }

        public void setMonthCumulativelyValue(Long monthCumulativelyValue) {
            this.monthCumulativelyValue = monthCumulativelyValue;
        }
    }

}
