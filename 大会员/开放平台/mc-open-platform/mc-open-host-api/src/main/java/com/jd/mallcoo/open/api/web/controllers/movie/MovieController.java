package com.jd.mallcoo.open.api.web.controllers.movie;

import com.jd.mallcoo.open.api.web.controllers.BaseController;
import com.jd.mallcoo.open.api.web.enums.ClientCode;
import com.jd.mallcoo.open.api.web.model.response.APIResponse;
import com.jd.mallcoo.open.api.web.model.response.ResponseBuilder;
import com.jd.mallcoo.open.api.web.service.movie.MovieService;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiOperation;
import lombok.extern.slf4j.Slf4j;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.web.bind.annotation.*;

import java.util.List;

/**
 * 电影接口
 * 注意：所有接口都已注释，暂不实现
 */
@Slf4j
@RestController
@RequestMapping("/Movie/v1")
@Api(tags = "电影接口")
public class MovieController extends BaseController {

    @Autowired
    private MovieService movieService;

    // 以下所有接口在C#源代码中都已注释，暂不实现

    // /**
    //  * 获取影院列表
    //  * @return 影院列表
    //  */
    // @PostMapping("/GetCinemaList")
    // @ApiOperation(value = "获取影院列表", notes = "获取影院列表")
    // public APIResponse<List<Object>> getCinemaList() {
    //     // Implementation commented out in C# source
    //     return ResponseBuilder.create(ClientCode.ERROR);
    // }

    // /**
    //  * 影院详情
    //  * @param param 参数
    //  * @return 影院详情
    //  */
    // @PostMapping("/GetCinemaDetail")
    // @ApiOperation(value = "影院详情", notes = "影院详情")
    // public APIResponse<Object> getCinemaDetail(@RequestBody Object param) {
    //     // Implementation commented out in C# source
    //     return ResponseBuilder.create(ClientCode.ERROR);
    // }

    // /**
    //  * 影片列表
    //  * @param param 参数
    //  * @return 影片列表
    //  */
    // @PostMapping("/GetFilmList")
    // @ApiOperation(value = "影片列表", notes = "影片列表（某天）")
    // public APIResponse<List<Object>> getFilmList(@RequestBody Object param) {
    //     // Implementation commented out in C# source
    //     return ResponseBuilder.create(ClientCode.ERROR);
    // }

    // /**
    //  * 影片详情
    //  * @param param 参数
    //  * @return 影片详情
    //  */
    // @PostMapping("/GetFilmDetail")
    // @ApiOperation(value = "影片详情", notes = "影片详情")
    // public APIResponse<Object> getFilmDetail(@RequestBody Object param) {
    //     // Implementation commented out in C# source
    //     return ResponseBuilder.create(ClientCode.ERROR);
    // }

    // /**
    //  * 排片计划
    //  * @param param 参数
    //  * @return 排片计划列表
    //  */
    // @PostMapping("/GetPlayList")
    // @ApiOperation(value = "排片计划", notes = "排片计划（某天）")
    // public APIResponse<List<Object>> getPlayList(@RequestBody Object param) {
    //     // Implementation commented out in C# source
    //     return ResponseBuilder.create(ClientCode.ERROR);
    // }
}
