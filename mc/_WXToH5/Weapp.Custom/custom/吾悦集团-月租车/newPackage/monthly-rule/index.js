var __awaiter = (this && this.__awaiter) || function (thisArg, _arguments, P, generator) {
    function adopt(value) { return value instanceof P ? value : new P(function (resolve) { resolve(value); }); }
    return new (P || (P = Promise))(function (resolve, reject) {
        function fulfilled(value) { try { step(generator.next(value)); } catch (e) { reject(e); } }
        function rejected(value) { try { step(generator["throw"](value)); } catch (e) { reject(e); } }
        function step(result) { result.done ? resolve(result.value) : adopt(result.value).then(fulfilled, rejected); }
        step((generator = generator.apply(thisArg, _arguments || [])).next());
    });
};
/*
 * @Author: your name
 * @Date: 2022-01-26 15:04:43
 * @LastEditTime: 2022-02-16 20:44:47
 * @LastEditors: lqiao
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\monthly-rule\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
import { getParkConfig } from '../../extra/extraUtils/extraUtils';
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/monthlyRule',
            _signid: 0,
            _tit: '包月规则',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        monthlyExplain: ''
    },
    onLoad: function (option) {
        return __awaiter(this, void 0, void 0, function* () {
            const parkConfig = yield getParkConfig();
            this.setData({
                monthlyExplain: parkConfig.monthlyExplain || ''
            });
        });
    },
    onReady: function () { },
    backRoute() {
        wx.navigateBack();
    }
}));
