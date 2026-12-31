import axios from '@/libs/utils/util/request.js'

const actions = {
  // 添加lightUid
  async addUuidInfo({ rootGetters, state }, { busiType, query = {} }) {
    const busiConfig = [
      {
        busiType: 1,
        busiDesc: '车场',
        apiUrl: 'api/park/UUIDInfo/AddUuidInfo',
      },
      {
        busiType: 2,
        busiDesc: '买单',
        apiUrl: 'api/mallcoopay/MallPay/AddUuidInfo',
      },
    ]
    const url = busiConfig.find((item) => item.busiType === busiType).apiUrl
    const _lightUid = state.lightUid
    if (!_lightUid) {
      return
    }
    await axios({
      url,
      data: {
        UID: state.uid || 0,
        MallID: rootGetters.mid,
        UUID: _lightUid,
        ...query,
      },
    })
  },
}

export default {
  actions,
}
