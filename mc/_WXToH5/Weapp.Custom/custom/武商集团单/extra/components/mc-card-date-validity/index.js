const common = require('../../../utils/common.js')
Component({
  properties: {
    show: {
      type: Boolean,
      observer (value) {
        // if (!value) {
        //   this.getData()
        // }
      },
    },
  },
  data: {
    validDate: '',
    mallId: 0,
  },
  attached () {
    if (common.isLogin()) {
      this.getData()
    }
  },
  ready () {},
  methods: {
    getData () {
      const { domain, mallId } = getApp().globalData
      // 10822 10757 10750 10748 10747 10714 10573 10572 10486 10244

      const mallIds = [10822, 10757, 10750, 10748, 10747, 10573, 10572, 10486, 10244, 10572, 10714, 10008, 10135, 10138]
      if (!mallIds.includes(mallId)) {
        return
      }
      common.invokeAPI(
        `${domain}api/customv2/WuShang/GetMemberValidDate`,
        {
          mallId,
        },
        {
          successCallback: res => {
            if (res.d) {
              const { validDate } = res.d
              // const time = new Date(validDate)
              this.setData({
                validDate: validDate,
                mallId: mallId,
              })
            }
          },
          errorCallback: console.log,
        }
      )
    },
  },
})
