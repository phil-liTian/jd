const common = require('../../../../utils/common.js')
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer (newVal, oldVal) {
        if(newVal?.ui?.mcObj){
          this.handleMessageObj(newVal)
        }
      }
    },
    newMessageId:{
      type: String | Number,
      value: 0,
    }
  },
  data:{
    defaultProvince:"",
    dfPlateNo:"",
    isIphoneX: false,
    parkkeyborder:"",
    hours: "--",
    minutes: "--"
  },
  ready() {
   
  },
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url 
      common.goRoutePage(url)
    },
    handleMessageObj(message) {
      message.ui.mcObj.plateNo = decodeURIComponent(message.ui.mcObj.plateNo)
      let { hours , minutes } = this.convertMinutesToHoursAndMinutes(message.ui.mcObj.parkingMinutes)
      this.setData({
        "message.ui.mcObj.plateNo": decodeURIComponent(message.ui.mcObj.plateNo),
        hours,
        minutes
      })
    },
    convertMinutesToHoursAndMinutes(totalMinutes) {
      // 确保输入是一个正数
      totalMinutes = Math.abs(Math.round(totalMinutes));
      // 计算小时数
      const hours = Math.floor(totalMinutes / 60);
      // 计算剩余的分钟数
      const minutes = totalMinutes % 60;
      return { hours, minutes };
    },
    
    gotoPoint() {
      this.triggerEvent('sendMsg', { value: '去积分', type: 2 })
    },
    gotoQuan() {
      let message = this.data.message
      if(message.ui.mcObj.config.type == 3) {
        wx.navigateToMiniProgram({
          appId: message.ui.mcObj.config.appId,
          path: message.ui.mcObj.config.url,
          extraData: {},
          success(res) {
            // 打开成功
            console.log(res)
          }
        })
      }else {
        common.goRoutePage(message.ui.mcObj.config.url)
      }
    },
    showParkPop() {
      this.triggerEvent('parkpopshow');
    },
  }
});
