import {getGiftCategoryList,getGiftInfoList} from '../../apis/gift'
import { getMallExtentionConfig } from '../../apis/common'
import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  options: {
    addGlobalClass: true,
  },

  /**
   * 组件的初始数据
   */
  data: {},
  ready () {
    const {domain, mallId} = getApp().globalData
    this.setData({
      listUrl: `${domain}a/gift/${mallId}?cid=`,
      itemUrl: `${domain}a/gift/${mallId}/detail?gid=`,
    })
    this.getCategoryList()
    getMallExtentionConfig({ConfigKey: 'giftCategoryAlias'}).then(res => {
      this.setData({
        giftCategoryAlias: JSON.parse(res.d.ConfigValue || '{}'),
      })
    })


  },
  /**
   * 组件的方法列表
   */
  methods: {
    getCategoryList () {
      Promise.all([getGiftCategoryList(), getGiftInfoList({
        pi:1,
        ps: 200,
      })]).then(([categoryListRes,listRes]) => {
        const categoryList = categoryListRes.d || []
        const list = listRes.d || []
        list.forEach( n => {
          const categoryItem = categoryList.find( m =>m.ID === n.GiftCategoryID)
          if(categoryItem && (categoryItem?.children?.length || 0) < 4 ) {
            categoryItem.children  = [...(categoryItem.children || []), n]
          }
        })
        this.setData({
          categoryList: categoryList.filter(n => n?.children?.length),
        })
      })
    },
  },
})
