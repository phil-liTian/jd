import commonBehavior from '../../../../extra/components/commonBehavior'
import {getPageUrl} from '../../../../extra/extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    icon: {
      type: String,
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'custom',
      name: 'add',
      next: 'sns/add',
    }]),

  },
  methods: {},
})
