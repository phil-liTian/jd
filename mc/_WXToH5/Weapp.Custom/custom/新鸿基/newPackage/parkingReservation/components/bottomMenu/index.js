import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    active: {
      style: {
        type: String,
      },
    },
  },
  data: {
    ...(function () {
      const { domain,mallId} = getApp().globalData
      return {
        menus: [
          {
            icon: 'xhj-yuyuechewei',
            name: '预约车位',
            key: 'index',
            url: `${domain}a/custom/${mallId}/parkingReservation`,
          },
          {
            icon: 'xhj-yuyuejilu',
            name: '预约记录',
            key: 'record',
            url: `${domain}a/custom/${mallId}/parkingRecord`,
          },   {
            icon: 'xhj-cheliangguanli',
            name: '车辆管理',
            key: 'manage',
            url: `${domain}a/parking/${mallId}/BindCar/BindCarManage`,
          },
        ],
      }
    }()),
  },

  methods: {

  },
})
