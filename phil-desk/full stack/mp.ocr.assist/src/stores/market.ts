import { defineStore } from 'pinia'
/* 
  修改store数据
*/
const marketStore = defineStore('market', {
  state: () => ({
    count: 0,
  }),
  getters: {
    double: (state) => state.count * 2,
  },
  actions: {
    increment() {
      this.count++
    },
  },
})

export default marketStore
