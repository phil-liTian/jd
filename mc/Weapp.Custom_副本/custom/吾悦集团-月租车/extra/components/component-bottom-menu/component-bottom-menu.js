/*
 * @Author: your name
 * @Date: 2022-01-24 15:40:08
 * @LastEditTime: 2022-01-24 16:09:22
 * @LastEditors: your name
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\components\component-bottom-menu\component-bottom-menu.js
 */
import common from '../common'
Component({
  behaviors: [],
  properties: {
    menuList: {
      type: Array,
      value: [],
    },
    imageWH: {
      type: String,
      value: '40rpx',
    },
    bgColor: {
      type: String,
      value: '#FFFFFF',
    },
    activeFontColor: {
      type: String,
      value: '#BBAD6A',
    },
    fontColor: {
      type: String,
      value: '#A4A6A7',
    },
    height: {
      type: String,
      value: '100rpx',
    },
  },
  data: {},
  lifetimes: {
    created() {},
    attached() {},
    moved() {},
    detached() {},
  },
  methods: {
    ...common.methods,
  },
})
