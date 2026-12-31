// @ts-ignore
import common from '../../../utils/common.js';
import { getFocusPhotos } from '../../../extra/apis/common';
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        swiperCode: {
            type: String,
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        imageOptions: {
        // folder: 'jpg',
        },
        navigationBarHeight: getApp().globalData.statusBarHeight + 44,
        showCurrent: 0,
        list: [],
    },
    ready() {
        this.getList();
    },
    pageLifetimes: {
        show() { },
        hide() { },
    },
    /**
     * 组件的方法列表
     */
    methods: {
        //跳转页面
        gotoPage(e) {
            const { url } = e.currentTarget.dataset;
            common.goRoutePage(url);
        },
        getList() {
            getFocusPhotos({
                Code: this.properties.swiperCode || 'JGJHOMESWIPER',
            }).then(res => {
                if (!res.d) {
                    return;
                }
                this.setData({
                    list: res.d,
                });
            });
        },
        changeHandler(e) {
            const { current } = e.detail;
            this.setData({
                showCurrent: current,
            });
        },
    },
});
