import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'
import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    detail: {
      type: Object,
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'home',
      next: 'shop/detail?id=',
      name: 'detail',
    }]),
  },
  methods: {},
})
