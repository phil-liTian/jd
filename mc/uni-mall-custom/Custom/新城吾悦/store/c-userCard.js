import axios from '@/libs/utils/util/request.js'

const state = {
  // 当前用户是否开过新城集团支付宝讯联卡
  isOpenXunLianCard: Boolean(uni.getStorageSync('isOpenXunLianCard')),
  // 新城集团各商场对接讯联开卡out_string参数配置
  outStringConfig: JSON.parse(uni.getStorageSync('outStringConfig') || '[]'),
}

const mutations = {
  SET_IS_OPEN_XUN_LIAN_CARD: (state, data) => {
    state.isOpenXunLianCard = data
    uni.setStorageSync('isOpenXunLianCard', data)
  },
  SET_OUT_STRING_CONFIG: (state, data) => {
    state.outStringConfig = data
    uni.setStorageSync('outStringConfig', JSON.stringify(data))
  },
}

const actions = {
  setIsOpenXunLianCard({ commit }, data) {
    commit('SET_IS_OPEN_XUN_LIAN_CARD', data)
  },
  setOutStringConfig({ commit }) {
    return new Promise(async (resolve) => {
      const res = await axios({
        url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
        data: {
          MallID: '10000',
          ConfigKey: 'Custom_XCG_OutString',
        },
      })
      if (res.m === 1) {
        const val = res.d?.ConfigValue
        const result = val ? JSON.parse(val) : []
        commit('SET_OUT_STRING_CONFIG', result)
        resolve(result)
      } else {
        resolve([])
      }
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
