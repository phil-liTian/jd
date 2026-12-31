// newPackage/user/centerTransfer/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isShow: false,
      activeIndex:-1,
      detailImages:[],
      detailInfo:{},
      appointmentStartTime:'',
      appointmentEndTime:'',
      bonus:0,
      timeSquare:[],
      choiceTime:'',
      startTime:'',
      endTime:'',
      filterDatas:[]
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getVenueDetail()
    },
    clickTime (e) {
      const {timeSquare,filterDatas} = this.data;
      const {index,item} = e.currentTarget.dataset;
      const flterLen = filterDatas.length;
      const clickStartDate = item.startDate;
      const clickEndDate = item.endDate;
      console.log('filterDatas',filterDatas)
      console.log('index',index)
      console.log('flterLen',flterLen)

      if (filterDatas.length >= 2 && item.selected && index != timeSquare.length - 1 && index != 0) {
        if ( timeSquare[index-1].selected && timeSquare[index+1].selected) {
          common.showToast('必须选择连续的时间段......')
          return;
        }
        
      }
      if (!item.selected && flterLen >= 1) {
       
        if (clickEndDate == filterDatas[0].startDate ) {
          console.log(11) //点击的结束时间== 已经选中的第一个的开始时间  也是可以的
          this.nextStep(index,item)
          return;
        }  
        if (clickStartDate != filterDatas[flterLen-1].endDate) {
          common.showToast('必须选择连续的时间段');
          return;
        }
      } 
      this.nextStep(index,item)
    },
    nextStep (index,item) {
      const selected = "timeSquare["+index+"].selected"
      this.setData({
        activeIndex: index,
        [selected]:!item.selected
      })
      this.filterData()
      this.calulatePrice()
    },
    filterData () {
      const {timeSquare} = this.data;
      const filterDatas = timeSquare.filter(ele => ele.selected)
      this.setData({
        filterDatas
      })
    },
    calulatePrice () {
      const {timeSquare,detailInfo} = this.data;
      const hasSelectedtimes = timeSquare.filter(item => item.selected)
      const bonus = detailInfo.integralRatio * hasSelectedtimes?.length
      this.setData({
        bonus
      })
    },
    async getVenueDetail () {
      const today = common.dateFormat(new Date(),'yyyy-MM-dd');
      console.log('today',today)
      const params = {
        MallID:getApp().globalData.mallId,
        id:this.options.id||''
      }
      const {d:{data,msg}} = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFC/GetVenueDetail`,params)
      console.log('data',data)
      if (!data) {
        common.showToast(msg)
      } else {
        this.setData({
          detailInfo:data
        })
        let detailImages = data.detailImages;
        const units = data.units
        if (detailImages && detailImages.length > 0) {
         let detailImage = common.formatImgUrl(detailImages[0])
         this.setData({
          detailImage
         })
        }
        const estimateRange = data.estimateRange || [];
        for (const item of estimateRange) {
         item.startTime = today + ' ' +item.startTime.toString().substr(0,2) + ':' + item.startTime.toString().substr(2)
         item.endTime = today + ' ' + item.endTime.toString().substr(0,2) + ':' + item.endTime.toString().substr(2)
        }
         let newTimeArr = []
         for (let i = 0; i < estimateRange.length; i++) {
            newTimeArr.push(this.handleTime(estimateRange[i].startTime.replace(/-/g,'/'), estimateRange[i].endTime.replace(/-/g,'/'),units))
         }
         const timeSquare =  newTimeArr.flat(Infinity)
         timeSquare.map(item => item.selected = false)
         this.setData({
           timeSquare
         })
      }
    },
    handleTime (startDate,endDate,space) {
      const today = common.dateFormat(new Date(),'yyyy-MM-dd');
      // 输入两个时间startDate, endDate,还有时间间隔space(分钟)，返回两个时间之间每隔space的时间
      // 如：startDate="2022-07-06 9:00"，endDate="2022-07-06 12:00"，space=30
      const startTime = new Date(startDate).getTime()   // 将开始时间 转换成时间戳
      const endTime = new Date(endDate).getTime()
      let n = 1
      let step = 0
      let date = null
      let newStartTime = 0
      let attrTime=[]
      let time1=`${new Date(startDate).getHours()==0?'00':new Date(startDate).getHours()}:${new Date(startDate).getMinutes()==0?'00':new Date(startDate).getMinutes()}`
      console.log('time1,',time1)
      let time2=""
      while(newStartTime < endTime ){
          step = Number(space)* n * 60 *1000 // 将时间间隔转换为毫秒
          date = new Date(startTime + step) // 计算新时间
          newStartTime = new Date(startTime + step).getTime() // 新时间的时间戳
          time2 = `${date.getHours()==0?'00':date.getHours()}:${date.getMinutes()==0?'00':date.getMinutes()}`
          attrTime.push({
            time:`${time1}-${time2}`,
            startDate:today + ' '  + time1 + ':00',
            endDate:today + ' ' + time2 + ':00',
            startHour:time1,
            ednHour:time2
          })
          time1=time2
          n++
      }
      return attrTime
  },
  confirmData:common.throttle(function(){
    let _this = this
    const {timeSquare} = this.data;

    const hasSelectedtimes = timeSquare.filter(item => item.selected)
    console.log('hasSelectedtimes',hasSelectedtimes)
    if (hasSelectedtimes.length <=0 ) {
      return;
    }
    const appointmentStartTime = hasSelectedtimes[0].startDate
    const appointmentEndTime = hasSelectedtimes[hasSelectedtimes.length-1].endDate
    const startTime = common.dateFormat(appointmentStartTime,'HH:mm')
    const endTime = common.dateFormat(appointmentEndTime,'HH:mm')

    _this.setData({
      startTime,
      endTime,
      appointmentStartTime,
      appointmentEndTime,
      isShow: true,
    })
  },500),

  hideModal () {
    this.setData({
      isShow: false,
    })
  },
  confirmOrder:common.throttle(async function(){
    const appointmentDate = common.dateFormat(new Date(),'yyyy-MM-dd')
    let that = this;
    that.setData({
      isShow: false,
    })
    const params = {
      MallID:getApp().globalData.mallId,
      appointmentEndTime:this.data.appointmentEndTime,
      appointmentStartTime:this.data.appointmentStartTime,
      bonus:this.data.bonus,
      venueNo:this.data.detailInfo.venueNo
    }
    const {d:{data,msg}} = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/IFC/ConfirmVenue`,params)
    if (data) {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJ/appointmentOrder`
      common.goRoutePage(url)
    } else {
      common.showToast(msg)
    }
  },500),

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
