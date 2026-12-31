export const mixinTemplate = {
  props: ['messages'],
  data() {
    return {
      datas: {},
      idx: 0,
    }
  },
  created() {
    this.datas = this.messages.datas
    this.idx = this.messages.idx
  },
  methods: {
    gotoLogin(url) {
      this.$common.goAuthPage()
    },
  },
}
