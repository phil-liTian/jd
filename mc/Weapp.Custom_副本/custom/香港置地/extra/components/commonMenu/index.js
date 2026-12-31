import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {getMemberTagByUserID} from '../../apis/user'
import tagFilter from '../../extraUtils/tagFilter'

Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,

    },
  },
  observers: {
    hasGetLoginStatus (){
      const keyListStr = wx.getStorageSync(`homeCommonMenu-${getApp().globalData.mallId}`) || wx.getStorageSync('homeCommonMenu')
      if(keyListStr) {
        const keyList = JSON.parse(keyListStr)
        this.getData(keyList)
      }else {
        this.getData()
      }
    },
  },
  data: {
    showEditPopup: false,
    current: 0,
    restList: [],
    list: [],
    editList: [],
    canEdit: false,
    ...(function () {
      return {
      }
    })(),
  },
  methods: {
    closeHandler () {
      this.setData({
        showEditPopup: false,
      })
    },
    setKeyList (list) {
      wx.setStorageSync(`homeCommonMenu-${getApp().globalData.mallId}`, JSON.stringify(list.map(n => n.key || 'blank')))
    },
    getData (keyList) {
      Promise.all([getDataByTemplate( 'homeComponents', '常用菜单',  ['photo', 'tag','key'],  true), getMemberTagByUserID()]).then(([res, tagRes]) => {
        const allList = tagFilter(tagRes, res.list)

        let list = keyList ? keyList.map(n => {
          if(n === 'blank') {
            return {}
          }
          return allList.find(m => m.key === n) || {}
        }): allList.slice(0, 4)
        const restList = []
        allList.map( n => {
          if(!list.some(m => n.name === m.name)) {
            restList.push(n)
          }
        })
        if(list.length < 4){
          list.length = 4
          list = list.map(n => n || {})
        }
        this.setKeyList(list)

        this.setData({
          list,
          restList: restList,
          editList: [...list],
        })

      })
    },
    jumpHandler (e) {
      const {item} = e.currentTarget.dataset
      if(!item?.name){
        this.showPopup()
      }else{
        this.gotoPage(e)
      }
    },
    openEdit () {
      this.setData({
        canEdit: !this.data.canEdit,
      })
    },
    removeItem ({currentTarget: {dataset: {index, item}}}) {
      const {canEdit, restList} = this.data
      if(!canEdit || !item.name){
        return
      }
      this.setData({
        [`editList[${index}]`]: {},
        restList:  [...restList, item],
      })
    },
    setCommonList () {
      this.setKeyList(this.data.editList)
      this.setData({
        list: [...this.data.editList],
        showEditPopup: false,
      })
    },
    showPopup () {
      this.setData({
        showEditPopup: true,
        canEdit: true,
      })
    },
    addItem ({currentTarget: {dataset: {item, index}}}) {
      const restList = [...this.data.restList]
      const editIndex = this.data.editList.findIndex(n => !n.name)
      if(editIndex === -1) {
        common.showToast('请先删除一个常用功能')
        return
      }
      restList.splice(index, 1)
      this.setData({
        [`editList[${editIndex}]`]: item,
        restList: restList,
      })
    },
  },
})
