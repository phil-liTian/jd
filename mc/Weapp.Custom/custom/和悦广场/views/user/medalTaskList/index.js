import master from '../../../utils/app/master'
import commonBehavior from '../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getMedalListByUserID} from '../center_c/apis'

Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      list: [],
    },
    async getListApi (params) {
      const res = await getMedalListByUserID(params)
      return res?.d?.data || []
    },
  })
)
