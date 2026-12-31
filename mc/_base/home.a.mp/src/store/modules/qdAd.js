const state = {
  adChannelOptions: [], // 广告渠道选项
  clientTypeOptions: [], // C端类型选项
  adTypeOptions: [], // 广告类型选项
  loading: false
}

const mutations = {
  SET_AD_CHANNEL_OPTIONS: (state, options) => {
    state.adChannelOptions = options
  },
  SET_CLIENT_TYPE_OPTIONS: (state, options) => {
    state.clientTypeOptions = options
  },
  SET_AD_TYPE_OPTIONS: (state, options) => {
    state.adTypeOptions = options
  },
  SET_LOADING: (state, loading) => {
    state.loading = loading
  }
}

const actions = {
  // 获取广告渠道数据
  async getAdChannelOptions({ commit, state }) {
    // 如果数据已经存在，直接返回，避免重复请求
    if (state.adChannelOptions.length > 0) {
      return state.adChannelOptions
    }

    commit('SET_LOADING', true)
    try {
      const { getBasicDataByCode } = await import('@/api/qdAd')
      
      const adChannelRes = await getBasicDataByCode({ code: 50 })
      const adChannelData = adChannelRes.d?.data || []
      
      const adChannelOptions = adChannelData.map(d => ({
        code: d.code,
        name: d.name
      }))

      commit('SET_AD_CHANNEL_OPTIONS', adChannelOptions)
      
      return adChannelOptions
    } catch (error) {
      console.error('获取广告渠道数据失败:', error)
      throw error
    } finally {
      commit('SET_LOADING', false)
    }
  },

  // 获取C端类型数据
  async getClientTypeOptions({ commit, state }) {
    // 如果数据已经存在，直接返回，避免重复请求
    if (state.clientTypeOptions.length > 0) {
      return state.clientTypeOptions
    }

    commit('SET_LOADING', true)
    try {
      const { getBasicDataByCode } = await import('@/api/qdAd')
      
      const clientTypeRes = await getBasicDataByCode({ code: 51 })
      const clientTypeData = clientTypeRes.d?.data || []

      const clientTypeOptions = clientTypeData.map(d => ({
        code: d.code,
        name: d.name
      }))

      commit('SET_CLIENT_TYPE_OPTIONS', clientTypeOptions)
      
      return clientTypeOptions
    } catch (error) {
      console.error('获取C端类型数据失败:', error)
      throw error
    } finally {
      commit('SET_LOADING', false)
    }
  },

  // 获取广告类型数据
  async getAdTypeOptions({ commit, state }) {
    // 如果数据已经存在，直接返回，避免重复请求
    if (state.adTypeOptions.length > 0) {
      return state.adTypeOptions
    }

    commit('SET_LOADING', true)
    try {
      const { getBasicDataByCode } = await import('@/api/qdAd')
      
      const adTypeRes = await getBasicDataByCode({ code: 52 })
      const adTypeData = adTypeRes.d?.data || []

      const adTypeOptions = adTypeData.map(d => ({
        code: d.code,
        name: d.name
      }))

      commit('SET_AD_TYPE_OPTIONS', adTypeOptions)
      
      return adTypeOptions
    } catch (error) {
      console.error('获取广告类型数据失败:', error)
      throw error
    } finally {
      commit('SET_LOADING', false)
    }
  },

  // 获取基础数据（广告渠道、C端类型和广告类型）- 组合方法
  async getBasicData({ dispatch, state }) {
    // 如果数据已经存在，直接返回，避免重复请求
    if (state.adChannelOptions.length > 0 && state.clientTypeOptions.length > 0 && state.adTypeOptions.length > 0) {
      return {
        adChannelOptions: state.adChannelOptions,
        clientTypeOptions: state.clientTypeOptions,
        adTypeOptions: state.adTypeOptions
      }
    }

    try {
      // 并行获取广告渠道、C端类型和广告类型数据
      const [adChannelOptions, clientTypeOptions, adTypeOptions] = await Promise.all([
        dispatch('getAdChannelOptions'),
        dispatch('getClientTypeOptions'),
        dispatch('getAdTypeOptions')
      ])

      return {
        adChannelOptions,
        clientTypeOptions,
        adTypeOptions
      }
    } catch (error) {
      console.error('获取基础数据失败:', error)
      throw error
    }
  },

  // 清空缓存数据
  clearCache({ commit }) {
    commit('SET_AD_CHANNEL_OPTIONS', [])
    commit('SET_CLIENT_TYPE_OPTIONS', [])
    commit('SET_AD_TYPE_OPTIONS', [])
  }
}

const getters = {
  adChannelOptions: state => state.adChannelOptions,
  clientTypeOptions: state => state.clientTypeOptions,
  adTypeOptions: state => state.adTypeOptions,
  isBasicDataLoaded: state => state.adChannelOptions.length > 0 && state.clientTypeOptions.length > 0 && state.adTypeOptions.length > 0
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
  getters
}