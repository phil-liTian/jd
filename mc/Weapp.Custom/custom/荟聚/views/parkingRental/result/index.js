import master from '../../../utils/app/master'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'

Page(master.build({
  data: {
    loading: false,
    ...getPageUrl([
      {pre: 'custom', next: 'parkingRentalOrderList', name: 'orderList'},
    ]),
  },
}))

