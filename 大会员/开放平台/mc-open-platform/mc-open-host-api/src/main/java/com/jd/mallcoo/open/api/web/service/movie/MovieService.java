package com.jd.mallcoo.open.api.web.service.movie;

import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import lombok.extern.slf4j.Slf4j;
import org.springframework.stereotype.Service;

/**
 * 电影服务
 * 转换自 C# MovieService
 *
 * 注意：Movie已经下线，所以这部分不用迭代 2023-11-03
 * 查了一下2023-01-01到2023-11-03都没有访问记录 by wulefu
 *
 * 所有方法都已注释，保留代码结构仅供参考
 */
@Slf4j
@Service
public class MovieService {

    /*
     * 以下所有电影相关接口已下线，不需要实现
     * Movie已经下线，所以这部分不用迭代2023-11-03
     * 查了一下2023-01-01到2023-11-03都没有访问记录
     */

    // #region 获取影院列表

    /**
     * 获取影院列表（已废弃）
     *
     * @param mallId 商场编号
     * @return 影院列表
     */
    /*
    public APIResponse<List<CinemaModel>> getCinemaList(Long mallId) {
        log.warn("getCinemaList - Movie服务已下线，此接口不再提供");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED, "电影服务已下线");
    }
    */

    // #endregion

    // #region 获取影院详情

    /**
     * 获取影院详情（已废弃）
     *
     * @param shopId 商户编号
     * @param mallId 商场编号
     * @return 商户信息
     */
    /*
    public APIResponse<CinemaDetailModel> getCinemaDetail(Long mallId, Long shopId) {
        log.warn("getCinemaDetail - Movie服务已下线，此接口不再提供");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED, "电影服务已下线");
    }
    */

    // #endregion

    // #region 影院配置（关联猫酷商家和蜘蛛网影院）

    /**
     * 获取电影配置（已废弃）
     *
     * @param shopId 商户ID
     * @return 电影配置
     */
    /*
    private MovieConfigModel getMovieConfig(Long shopId) {
        log.warn("getMovieConfig - Movie服务已下线，此接口不再提供");
        return null;
    }
    */

    // #endregion

    // #region 影片列表（某天或所有影片）

    /**
     * 影片列表（已废弃）
     *
     * @param shopId 商家ID
     * @param dt     日期
     * @return 影片列表
     */
    /*
    public APIResponse<List<FilmModel>> getFilmList(Long shopId, LocalDateTime dt) {
        log.warn("getFilmList - Movie服务已下线，此接口不再提供");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED, "电影服务已下线");
    }
    */

    // #endregion

    // #region 影片详情

    /**
     * 影片详情（已废弃）
     *
     * @param shopId 商家ID
     * @param filmId 影片ID
     * @return 影片详情
     */
    /*
    public APIResponse<FilmDetailModel> getFilmDetail(Long shopId, String filmId) {
        log.warn("getFilmDetail - Movie服务已下线，此接口不再提供");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED, "电影服务已下线");
    }
    */

    // #endregion

    // #region 排片计划（某个影片某天）

    /**
     * 排片计划（已废弃）
     *
     * @param shopId 商户ID
     * @param filmId 影片ID
     * @param dt     日期
     * @return 排片计划列表
     */
    /*
    public APIResponse<List<FilmPlayModel>> getPlayList(Long shopId, String filmId, LocalDateTime dt) {
        log.warn("getPlayList - Movie服务已下线，此接口不再提供");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED, "电影服务已下线");
    }
    */

    // #endregion

    /**
     * 占位方法，表明此服务已废弃
     */
    public APIResponse<String> getServiceStatus() {
        log.info("MovieService已下线 - 2023-11-03起不再提供电影相关服务");
        return ResponseBuilder.create(ClientCode.FEATURE_DEPRECATED,
            "电影服务已下线，自2023-11-03起不再提供。查询显示2023-01-01到2023-11-03期间无访问记录。");
    }
}
