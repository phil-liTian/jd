import common from '../../../../../utils/common.js'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    toastChildren: {
      type: Object,
      value: {},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    date: '',
    childrenList: [
      {
        babyNeikName: '',
        babyBirthDay: '',
        babySex: 1,
      },
    ],
    currentSex: 1,
    sexList: [
      { label: '男', value: 1 },
      { label: '女', value: 0 },
    ],
  },
  ready () {
    this.getBodyInfo()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    stopPageScroll () {
      return
    },
    maskBindTap () {
      this.triggerEvent('editBody', {value: false})
    },
    bindNameInput (e) {
      console.log('宝贝值', e.detail.value)
      let index = e.currentTarget.dataset.index
      let newNameArr = JSON.parse(JSON.stringify(this.data.childrenList))
      newNameArr[index].babyNeikName = e.detail.value
      this.setData({
        childrenList: newNameArr,
      })
    },
    bindDateChange (e) {
      let index = e.currentTarget.dataset.index
      let newArr = JSON.parse(JSON.stringify(this.data.childrenList))
      newArr[index].babyBirthDay = e.detail.value
      this.setData({
        childrenList: newArr,
      })
    },
    bindSexTap (e) {
      console.log(this.data.childrenList, '新的值')
      let index = e.currentTarget.dataset.index
      let value = e.currentTarget.dataset.value
      let newArr = JSON.parse(JSON.stringify(this.data.childrenList))
      newArr[index].babySex = value
      this.setData({
        childrenList: newArr,
      })
    },
    // 添加新宝贝
    addBody () {
      let newArr = JSON.parse(JSON.stringify(this.data.childrenList))
      newArr.push({
        babyNeikName: '',
        babyBirthDay: '',
        babySex: 1,
      })
      this.setData({
        childrenList: newArr,
      })
    },
    // 删除宝贝
    delBoby (e) {
      if (this.data.childrenList.length <= 1) {
        return wx.showToast({
          icon: 'none',
          duration: 2000,
          title: '至少保留一个宝贝信息',
        })
      } else {
        let allChildrens = JSON.parse(JSON.stringify(this.data.childrenList))
        let index = e.currentTarget.dataset.index
        allChildrens.splice(index, 1)
        this.setData({
          childrenList: allChildrens,
        })
      }
    },
    // 提交宝贝
    submitBody () {
      const params = {
        MallID: getApp().globalData.mallId,
        babyInfos: this.data.childrenList,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFS/SaveBabyInfo`, params, {
        successCallback: res => {
          if (res.d.bizCode === 1) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '宝贝信息编辑成功',
            })
          }
          this.triggerEvent('editBody', {value: false})
        },
      })
      // console.log(this.data.childrenList, '提交宝贝')
    },
    // 获取宝贝
    getBodyInfo () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFS/queryBabyinfoList`, params, {
        successCallback: res => {
          const data = res.d.data
          console.log('data', data)
          this.setData({
            childrenList: data,
          })
        },
      })
    },
  },
})
