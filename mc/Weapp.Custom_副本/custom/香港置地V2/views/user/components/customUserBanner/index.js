import commonBehavior from '../../../../extra/components/commonBehavior'

Component({
  behaviors: [commonBehavior],
  properties: {
    //由父页面通过接口配置「Self service points/bannerList」传入，与 V1 selfintegral_c getbanner 一致
    list: {
      type: Array,
      value: [],
    },
  },
})
