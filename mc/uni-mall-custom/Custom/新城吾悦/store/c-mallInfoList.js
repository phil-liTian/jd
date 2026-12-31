import axios from '@/libs/utils/util/request.js'

const state = {
  mallInfoList: [],
}

const mutations = {
  SET_MALLINFOLIST: (state, data) => {
    state.mallInfoList = data
  },
}

const actions = {
  setMallInfoList({ commit }) {
    return new Promise(async (resolve) => {
      const res = await axios({
        url: 'api/custom/XCWY/GroupMalls',
        data: {
          groupId: 625,
        },
      })
      if (res.m === 1) {
        const result = res.d?.length ? res.d : []
        const arr = []
        result.forEach((f) => {
          if (f?.list?.length) {
            f.list.forEach((l) => {
              const mall = l?.list?.length ? l.list.map((m) => {
                return {
                  MallName: m.MallName,
                  MallId: m.MallID,
                  Location: {
                    Latitude: m.Latitude,
                    Longitude: m.Longitude
                  }
                }
              }) : []
              const item = {
                City: l.MallCityName,
                Mall: mall
              }
              arr.push(item)
            })
          }
        })
        commit('SET_MALLINFOLIST', arr)
        resolve(arr)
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
