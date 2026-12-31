package com.jd.mallcoo.custom.pojo.mongo.common;

import com.fasterxml.jackson.annotation.JsonFormat;
import org.springframework.data.mongodb.core.mapping.Field;

import java.time.LocalDateTime;

public class GameModel {
    @Field("StarTime")
    private LocalDateTime startTime;
    @Field("EndTime")
    private LocalDateTime endTime;
    @Field("GameTypeCode")
    private String gameTypeCode;
    @Field("GameTypeName")
    private String gameTypeName;
    @Field("GameId")
    private Long gameId;
    @Field("GameName")
    private String gameName;
    @Field("Times")
    private Long times;
    @Field("ImageUrl")
    private String imageUrl;
    @Field("GameUrl")
    private String gameUrl;

    public LocalDateTime getStartTime() {
        return startTime;
    }

    public void setStartTime(LocalDateTime startTime) {
        this.startTime = startTime;
    }

    public LocalDateTime getEndTime() {
        return endTime;
    }

    public void setEndTime(LocalDateTime endTime) {
        this.endTime = endTime;
    }

    public String getGameTypeCode() {
        return gameTypeCode;
    }

    public void setGameTypeCode(String gameTypeCode) {
        this.gameTypeCode = gameTypeCode;
    }

    public String getGameTypeName() {
        return gameTypeName;
    }

    public void setGameTypeName(String gameTypeName) {
        this.gameTypeName = gameTypeName;
    }

    public Long getGameId() {
        return gameId;
    }

    public void setGameId(Long gameId) {
        this.gameId = gameId;
    }

    public String getGameName() {
        return gameName;
    }

    public void setGameName(String gameName) {
        this.gameName = gameName;
    }

    public Long getTimes() {
        return times;
    }

    public void setTimes(Long times) {
        this.times = times;
    }

    public String getImageUrl() {
        return imageUrl;
    }

    public void setImageUrl(String imageUrl) {
        this.imageUrl = imageUrl;
    }

    public String getGameUrl() {
        return gameUrl;
    }

    public void setGameUrl(String gameUrl) {
        this.gameUrl = gameUrl;
    }
}
