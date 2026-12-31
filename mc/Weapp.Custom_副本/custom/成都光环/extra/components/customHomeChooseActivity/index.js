import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
  },
  /**
   * 组件的初始数据
   */
  data: {
    tablist: [],
    curtab: 0,
  },
  ready () {
    this.getData()
  },
  /**
   * 组件的方法列表
   */
  methods: {
    //切换tab
    changetab (e) {
      let idx = e.currentTarget.dataset.index
      let pbList = this.data.pbList
      let pbList1 = this.data.pbList1
      let pbList2 = this.data.pbList2
      let pbList3 = this.data.pbList3
      if(idx==0){
        pbList=pbList1
      }else if(idx==1){
        pbList=pbList2
      }else if(idx==2){
        pbList=pbList3
      }
      this.handlewater(pbList)
      this.setData({
        curtab: idx,
        pbList,
      })
    },

    // 获取tab切换瀑布流数据
    getData () {
      var postData = {
        MallID: getApp().globalData.mallId,
        configNo: '211',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
        successCallback: (res) => {
          if (res?.d) {
            let result = res?.d.data
            let tabdata = result.filter((item) => {
              return item.name == '首页瀑布流-tab切换'
            })

            //tab1列表
            let list1 = result.filter((item) => {
              return item.name == 'tab1列表'
            })

            //tab2列表
            let list2 = result.filter((item) => {
              return item.name == 'tab2列表'
            })

            //tab3列表
            let list3 = result.filter((item) => {
              return item.name == 'tab3列表'
            })

            let tablist = tabdata[0].elementList.reverse()
            let pbList1 = list1[0].elementList.reverse()
            let pbList2 = list2[0].elementList.reverse()
            let pbList3 = list3[0].elementList.reverse()
            this.handlewater(pbList1)
            this.setData({
              tablist,
              pbList1:pbList1,
              pbList2:pbList2,
              pbList3:pbList3
            })
          }

        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    //处理瀑布流数据
    handlewater(data){
      //处理tab1列表数据
      let arr1 = []
      let arr2 = []
      data.forEach((item,index) => {
        item.txt1 = item.property.module2ele0.value
        item.txt2 = item.property.module2ele1.value
        item.txt3 = item.property.module2ele2.value
        item.url = item.property.module2ele4.value
        if(index % 4==0 || (index%4-1==0)){
          item.p = common.formatImgUrl(item.property.module2ele3.value, 356, 466, 3, 100, '_raw')
          item.width=356
          item.height=466
          arr1.push(item)
        }else{
          item.p = common.formatImgUrl(item.property.module2ele3.value, 356, 313, 3, 100, '_raw')
          item.width=356
          item.height=313
          arr2.push(item)
        }
      })
      
      this.setData({
        pblistleft:arr1,
        pblistright:arr2,
      })
    },

    //跳转
    linktap(e){
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    }
  },
})
