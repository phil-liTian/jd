"use strict";
/*
 * @Author: your name
 * @Date: 2022-02-08 15:02:39
 * @LastEditTime: 2022-02-08 16:37:27
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\newPackage\billing-history-list\index.ts
 */
const master = require('../../utils/app/master.js');
const common = require('../../utils/common.js');
const headBarHeight = getApp().globalData.statusBarHeight + 44;
const scrollHeight = getApp().globalData.windowHeight;
Page(master.build({
    /**
     * 页面的初始数据
     */
    data: {
        //埋点信息
        _st_data: {
            _cp: 'wsk_custom/wyyzc/billingHistoryList',
            _signid: 0,
            _tit: '开票历史',
        },
        scrollHeight: scrollHeight,
        headBarHeight: headBarHeight,
        items: [
            { value: '沪C·55C88', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C89', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59', checked: 'true' },
            { value: '沪C·55C80', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C81', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C82', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C83', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C83', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
            { value: '沪C·55C83', amount: '699', status: '已开票', payTime: '2022-1-5 12:19:59' },
        ], status: '已开票',
    },
    onLoad: function (option) {
    },
    onReady: function () { },
}));
