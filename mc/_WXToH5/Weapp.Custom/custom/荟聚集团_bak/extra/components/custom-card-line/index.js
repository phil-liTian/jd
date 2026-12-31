import common from '../common';
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        photos: {
            type: Array
        },
        key: {
            type: String,
            value: '',
        },
        value: {
            type: null,
            value: '',
        },
        labelClass: {
            type: String,
            value: '',
        },
        valueClass: {
            type: String,
            value: '',
        },
        url: {
            type: String,
            value: '',
        },
        gridGap: {
            type: String,
            value: '16rpx',
        },
        showRich: {
            type: Boolean,
            value: false,
        },
        showCopyBtn: {
            type: Boolean,
            value: false,
        },
    },
    lifetimes: {},
    attached() {
    },
    /**
     * 组件的初始数据
     */
    data: {},
    /**
     * 组件的方法列表
     */
    methods: {
        gotoMini(e) {
            const { url } = e.currentTarget.dataset;
            if (url) {
                common.goRoutePage(url);
            }
        },
        copy() {
            wx.setClipboardData({
                data: this.properties.value,
                success: () => {
                    wx.showToast({
                        title: '复制成功'
                    });
                }
            });
        },
    },
});
