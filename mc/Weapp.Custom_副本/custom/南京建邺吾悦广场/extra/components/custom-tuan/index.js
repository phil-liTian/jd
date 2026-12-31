/*
 * @Author: your name
 * @Date: 2022-03-22 15:49:13
 * @LastEditTime: 2022-03-22 16:28:40
 * @LastEditors: Please set LastEditors
 * @Description: 打开koroFileHeader查看配置 进行设置: https://github.com/OBKoro1/koro1FileHeader/wiki/%E9%85%8D%E7%BD%AE
 * @FilePath: \Weapp.Custom\custom\青浦吾悦广场\extra\components\custom-tuan\index.js
 */
import common from '../common'
import { dealWidthImage } from '../../extraUtils/extraUtils'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      observer(value) {
        const { domain, mallId } = getApp().globalData
        this.setData({
          bgImg: dealWidthImage(value?.customComponentData?.bgImg) || '',
          moreTitle: value?.customComponentData?.moreTitle || '',
          moreUrl: value?.customComponentData?.moreUrl || '',
          title: value?.customComponentData?.title || '',
          list:
            value?.customComponentData?.itemList?.map(n => ({
              ...n,
              url: `${domain}a/tuan/${mallId}/tuan/detail?tid=${n.id}`,
              image: dealWidthImage(n.image),
            })) || [],
        })
      },
    },
  },
  data: {
    list: [],
    moreLink: '',
    moreTitle: '',
    moreUrl: '',
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    gotoMore() {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.properties.moreUrl,
          },
        },
      })
    },
    scrolltolowerHandler() {
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: this.data.moreUrl,
          },
        },
      })
    },
  },
})
