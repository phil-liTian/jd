export const mixinTemplate = {
  props: ['messages'],
  data() {
    return {
      datas: {},
      idx: 0,
      IsShowGrayTheme: false,
    }
  },
  created() {
    this.datas = this.messages.datas
    this.idx = this.messages.idx
    this.IsShowGrayTheme = this.messages.IsShowGrayTheme
  },
  methods: {
    gotoLogin(url) {
      this.$common.goAuthPage()
    },
  },
}
