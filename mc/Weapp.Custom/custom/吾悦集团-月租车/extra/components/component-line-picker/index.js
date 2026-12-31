"use strict";
/*
 * @Author: Do not edit
 * @Date: 2022-02-17 11:04:52
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-17 20:33:30
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\component-line-picker\index.ts
 * @Description:
 */
Component({
    /**
     * 组件的属性列表
     */
    properties: {
        disabled: {
            type: Boolean,
            value: false,
        },
        require: {
            type: Boolean,
            value: true,
        },
        title: {
            type: String,
            value: '',
        },
        placeholder: {
            type: String,
            value: '',
        },
        list: {
            type: Array,
            value: [],
            observer: 'init',
        },
        labelKey: {
            type: String,
            value: 'label',
        },
        valueKey: {
            type: String,
            value: 'value',
        },
        value: {
            /* @ts-ignore*/
            type: [Number, String],
            observer: 'init',
        },
    },
    /**
     * 组件的初始数据
     */
    data: {
        selName: '',
        selIndex: null,
    },
    /**
     * 组件的方法列表
     */
    methods: {
        init() {
            var _a, _b;
            const { list, value, valueKey, labelKey } = this.properties;
            const selIndex = list.findIndex(c => {
                return c[valueKey] === value;
            });
            this.setData({
                selIndex,
                selName: (_a = list === null || list === void 0 ? void 0 : list[selIndex]) === null || _a === void 0 ? void 0 : _a[labelKey],
            });
            this.triggerEvent('pickerChange', (_b = list === null || list === void 0 ? void 0 : list[selIndex]) === null || _b === void 0 ? void 0 : _b[valueKey]);
        },
        pickerChange: function (e) {
            var _a, _b;
            this.setData({
                selIndex: e.detail.value,
                selName: this.properties.list[e.detail.value][this.properties.labelKey],
            });
            this.triggerEvent('pickerChange', (_b = (_a = this.properties.list) === null || _a === void 0 ? void 0 : _a[e.detail.value]) === null || _b === void 0 ? void 0 : _b[this.properties.valueKey]);
        },
    },
});
