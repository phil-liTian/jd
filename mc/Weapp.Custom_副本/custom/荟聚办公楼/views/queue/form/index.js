import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getQueueActivityDetail,fillQueueInfo,getQueueDetail,getQueueInfo, confirmQueue} from '../detail/apis'
Page(master.build({
  data: {
    list: [{
      title: '活动主题',
      key: 'activityTitle',
    },{
      title: '排队号码',
      key: 'signNo',
    },{
      title: '活动人数',
      key: 'number',
    }],
    form: {
      countIndex: -1,
    },
    detail: {},
    mobile: common.getCookie('_mobile'),
    queueDetail: {},
    queueInfo: {
    },
    subscribeMessageConfig: [
      {
        msgkey: 10008,
        template: null,
      },
    ],
    step: 1,
    ...(function (){
      const {domain, mallId} = getApp().globalData
      return {
        resultUrl: `${domain}a/custom/${mallId}/queueResult`,
      }
    }()),
  },
  onLoad () {
    this.getQueueActivityDetail()
    // this.getQueueInfo()
  },
  onShow () {
    this.getQueueDetail()
    this.setData({
      mobile: common.getCookie('_mobile'),
    })
  },
  getQueueDetail () {
    getQueueDetail().then(res => {
      if(res.bizCode === 1){
        this.setData({
          queueDetail: res.data,
        })
        this.setCountList(1, res.data.limitNumber)

      }
    })
  },
  getQueueActivityDetail () {
    getQueueActivityDetail().then(res => {
      if(res.bizCode !== 1) {
        return
      }
      const {detail} = this.data
      this.setData({
        detail: {
          ...detail,
          ...res.data,
        },
        queueDes: res.data.queueDes,
      })
    })
  },
  setCountList (min, max) {
    this.setData({
      countList: new Array(max - min + 1).fill('')?.map((n, i) => i + min),
    })
    
  },
  inputHandler (e) {
    const {detail: {value},currentTarget:{dataset: {name}} } = e
    this.setData({
      [`form.${name}`]: value,
      ['detail.count']: value,
    })
  },
  // openSure (){
  //   const {form: {countIndex}} = this.data
  //   if(countIndex < 0){
  //     common.showToast('请选择活动人数')
  //     return
  //   }
  //   const {countList} = this.data
  //   fillQueueInfo({
  //     count: countList[countIndex],
  //   }).then(res => {
  //     if(res.bizCode === 1){
  //       this.data.queueInfo = res.data
  //       this.getQueueInfo()
  //       this.setData({
  //         step: 2,
  //       })
  //     }
  //   })
  //
  // },
  // getQueueInfo (){
  //   getQueueInfo({
  //     id: this.data.queueInfo.id,
  //   }).then(res => {
  //     this.setData({
  //       queueInfo: {
  //         ...this.data.queueInfo,
  //         ...res.data,
  //       },
  //     })
  //   })
  // },
  submit () {
    const {form: {countIndex},countList} = this.data
    if(countIndex < 0){
      common.showToast('请选择活动人数')
      return
    }
    confirmQueue({
      count: countList[countIndex],
    }).then(res => {
      if(res.bizCode === 1){
        common.goRoutePage(`${this.data.resultUrl}?id=${res.data.id}`, 'redirectTo')
      }
    })
  },
}))
