import {getBaseUrl} from '../../config/index'
import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    pageKey: {
      type: String,
      require: true,
    },
    options: {
      type: Array,
    },
  },
  data: {
    ...(function () {
      const {domain,mallId, statusBarHeight} = getApp().globalData
      return {
        baseUrl: getBaseUrl(domain, mallId),
        statusBarHeight,
      }
    }()),
  },
  methods: {},
})
