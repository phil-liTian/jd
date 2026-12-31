const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
Page(
  master.build({
    data:{
      actType:1,
      swipCurrent:0,
      myOrderUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/myOrder`,
      tabsData:[{
        name:'购卡页面',
        type:1,
      },{
        name:'我的卡包',
        type:2,
      }],
      imageList:[],
      storeCardStatus:null,
      actStatus:0,
      pageIndex:1,
      pageSize:5,
      lastPage:false,
      statusList:[{
        name:'全部',
        status:0,
      },{
        name:'可用',
        status:1,
      },{
        name:'已失效',
        status:2,
      }],
      couponList:[],
      cardList:[],
      refresh:false,
      isClick:true,
    },
    onLoad () {
      const actType = this.options?.actType || 1
      this.setData({
        actType: actType,
      })
      this._getCardList()
      this._getCounpons()
    },
    onShow () {
      const {refresh} = this.data
      if (refresh) {
        this.setData({
          couponList:[],
          pageIndex:1,
          refresh:false,
        })
        this._getCounpons()
      }
    },
    loadMoreCoupon () {
      const {lastPage} = this.data
      if (lastPage) {
        this.data.pageIndex++
        this.setData({
          pageIndex:this.data.pageIndex,
        })
        this._getCounpons()
      }
    },
    _getCardList () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetStoredCardList`,params,{
        successCallback: res => {
          const {data} = res.d
          if(data) {
            const imageList = data.imageList
            const cardList = data.categoryList
          if (imageList.length > 0) {
            for (const item of imageList) {
              item.image = common.formatImgUrl(item.image,750,420,1,100,'_raw')
            }
          }
          if (cardList.length > 0) {
            for (const item of cardList) {
              if (item.storedValueCardModels) {
                for (const ele of item.storedValueCardModels) {
                  ele.cardImage = common.formatImgUrl(ele.cardImage,375,210,1,100,'_raw')
                  ele.startTime = common.dateFormat(ele.startTime,'yyyy.MM.dd')
                  ele.endTime = common.dateFormat(ele.endTime,'yyyy.MM.dd')
                  ele.useStartTime = common.dateFormat(ele.useStartTime,'yyyy.MM.dd')
                  ele.useEndTime = common.dateFormat(ele.useEndTime,'yyyy.MM.dd')
                  ele.lastPro = parseFloat(((ele.storeCount - ele.salesCount) / ele.storeCount * 100).toFixed(2))
                }
              }
             
            }
          }
          this.setData({
            cardList,
            imageList,
          })
        }

        },
      })
    },
    confirmQuit () {
      this.setData({
        pageIndex:1,
        couponList:[],
      })
      this._getCounpons()
    },
    _getCounpons () {
      wx.showLoading({
        title:'加载中',
        mask:true,
      })
      const params = {
        MallID: getApp().globalData.mallId,
        storeCardStatus:this.data.actStatus,
        pageIndex:this.data.pageIndex,
        pageSize:this.data.pageSize,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JGH/GetMyStoredCardList`,params,{
        successCallback: res => {
          wx.hideLoading()
          console.log('卡包',res)
          const {data} = res.d
          const date = new Date()
          const dateNow = common.dateFormat(date, 'yyyy-MM-dd')
          if (data) {
            console.log('now',date.getTime())
            console.log('2022-12-23 00:00:00',new Date('2022-12-23 00:00:00').getTime())

            for (const item of data) {
              item.endtime = common.dateFormat(item.endtime.substring(0,19), 'yyyy-MM-dd')
              item.isStart = date.getTime() >  new Date(common.dateFormat(item.starttime.substring(0, 19),'yyyy-MM-dd')).getTime()?true:false
              item.diffDays = this.getDiffDay(dateNow,item.endtime)
              item.cardImage = common.formatImgUrl(item.cardImage,688,420, 1, 100, '_raw')
              item.availableamount = Number(item.availableamount).toFixed(2)
              item.cardamount = Number(item.cardamount).toFixed(2)
           }
           if (data.length < this.data.pageSize) {
            this.setData({
              lastPage:false,
            })
           } else {
            this.setData({
              lastPage:true,
            })
           }
           this.setData({
              couponList:[...this.data.couponList,...data],
            })
            console.log('couponList',this.data.couponList)
          } else {
            this.setData({
              lastPage:false,
            })
          }
        },
        errorCallback: function () {
          wx.hideLoading()
        },
      })

    },

    getDiffDay (date_1, date_2){
      console.log('date_1',date_1)
      console.log('date_2',date_2)

      // 计算两个日期之间的差值
      let totalDays,diffDate
      let myDate_1 = Date.parse(date_1)
      let myDate_2 = Date.parse(date_2)
      // 将两个日期都转换为毫秒格式，然后做差
      diffDate = Math.abs(myDate_1 - myDate_2) // 取相差毫秒数的绝对值
      totalDays = Math.ceil(diffDate / (1000 * 3600 * 24)) // 向下取整
      return totalDays    // 相差的天数
    },
    goConsume (e) {
     
      const detail = JSON.stringify(e.detail)
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/consumeDetail?detail=${detail}`
      common.goRoutePage(url)
    },
    goRules (e) {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      const {cardactivityno,cardorderno} = e.detail
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/useRules?cardActivityNo=${cardactivityno}&cardorderno=${cardorderno}`
      common.goRoutePage(url)
    },
    goPay (e) {
      this.setData({
        refresh:true,
      })
      const detail = JSON.stringify(e.detail)
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/jghgc/writeOff?detail=${detail}`
      common.goRoutePage(url)
    },
    changeTab (e) {
      const {type} = e.currentTarget.dataset
      const {actType} = this.data
      if (actType == type) {
        return
      }
      this.setData({
        actType:type,
      })
      if (type == 1) {
        this._getCardList()
      } else {
        this.setData({
          pageIndex:1,
          couponList:[],
        })
        this._getCounpons()
      }
    }, 
    changeStatus (e) {
      const {status,value} = e.currentTarget.dataset
      const {actStatus} = this.data
      if (actStatus == status) {
        return
      }
      this.setData({
        storeCardStatus:value,
        actStatus:status,
        pageIndex:1,
        couponList:[],
      })
    
      this._getCounpons()
    },
    changeSwip (e) {
      console.log(e)
      const current = e.detail.current
      this.setData({
        swipCurrent:current,
      })
    },
    godetail (e) {
      const cardActivityNo = e.detail
      const {item} = e.currentTarget.dataset
      const m = item.storedValueCardModels?.find(n => n.cardActivityNo === cardActivityNo)
      const {domain, mallId} = getApp().globalData
      const url = `${domain}a/custom/${mallId}/jghgc/cardDetail?cardActivityNo=${cardActivityNo}&cardType=${m.cardType}`
      common.goRoutePage(url)
    },
  })
)
