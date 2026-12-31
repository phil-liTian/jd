package com.jd.mallcoo.crm.mp.web.controllers;

import com.google.common.collect.Lists;
import com.jd.mallcoo.crm.common.utils.PinyinUtil;
import com.jd.mallcoo.mp.user.auth.filters.CheckPermission;
import com.jd.mallcoo.pms.contract.filter.CheckMaint;
import com.jd.mallcoo.rpc.rest.entity.BizResult;
import io.swagger.annotations.Api;
import io.swagger.annotations.ApiImplicitParam;
import io.swagger.annotations.ApiOperation;
import org.springframework.web.bind.annotation.GetMapping;
import org.springframework.web.bind.annotation.RequestParam;
import org.springframework.web.bind.annotation.RestController;

import java.util.List;

/**
 * 拼音工具
 *
 * @author YUANCHENGMAN
 * @date 2020-09-28
 */
@RestController
@Api(tags = "拼音工具")
@CheckMaint("XTCRM3.0")
public class PinyinController {

    /**
     * 获取汉字首字母
     *
     * @param chinese 汉字
     * @return
     */
    @GetMapping("/pinyin/get")
    @CheckPermission
    @ApiOperation("获取汉字首字母")
    @ApiImplicitParam(dataType = "query", name = "chinese", value = "汉字", required = true)
    public BizResult<String> getPinyin(@RequestParam String chinese) {
        String pinyin = PinyinUtil.getEachFirstSpell(chinese);
        return new BizResult<>(pinyin);
    }

    /**
     * 获取汉字全拼
     *
     * @param chinese 汉字
     * @return
     */
    @GetMapping("/pinyin/getfull")
    @CheckPermission
    @ApiOperation("获取汉字全拼")
    @ApiImplicitParam(dataType = "query", name = "chinese", value = "汉字", required = true)
    public BizResult<String> getFullPinyin(@RequestParam String chinese) {
        String pinyin = PinyinUtil.getFullSpell(chinese);
        return new BizResult<>(pinyin);
    }

    /**
     * 获取汉字全拼和首字母
     *
     * @param chinese 汉字
     * @return
     */
    @GetMapping("/pinyin/getcomplex")
    @CheckPermission
    @ApiOperation("获取汉字全拼和首字母")
    @ApiImplicitParam(dataType = "query", name = "chinese", value = "汉字", required = true)
    public BizResult<List<String>> getComplexPinyin(@RequestParam String chinese){
        String pinyin = PinyinUtil.getFullSpell(chinese);
        String py = PinyinUtil.getEachFirstSpell(chinese);
        List<String> list = Lists.newArrayList(pinyin, py);
        return new BizResult<>(list);
    }
}
