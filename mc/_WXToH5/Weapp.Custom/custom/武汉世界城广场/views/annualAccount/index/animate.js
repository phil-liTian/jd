export default Behavior({
  methods: {
    data: {
      animateTimer: null,
    },
    getRow (className) {
      return new Promise(resolve => {
        wx.createSelectorQuery()
          .in(this)
          .selectAll(className)
          .boundingClientRect()
          .exec((res) => {
            if(!res) {
              resolve([])
            }else {
              resolve(res[0])
            }
          })
      })
    },
    execAnimate ({list, i = 0, className}) {
      if(i === list.length) {
        clearTimeout(this.data.animateTimer)
      }else {
        this.data.animateTimer = setTimeout(() => {
          this.animate(`${className}-${i+1}`,  [{ opacity: 0 }, { opacity: 1 }], 700)
          this.execAnimate({list,className,i: i + 1})
        }, 800)
      }
    },
    execAnimate2 ({list, i = 0, className}) {
      if(i < list.length) {
        this.animate(`${className}-${i+1}`,  [{ opacity: 0 }, { opacity: 1 }], 1500)
        this.execAnimate2({list,className,i: i + 1})
      }
    },
    async startAnimate (className) {
      const list = await this.getRow(className)
      if(this.data.animateTimer){
        clearTimeout(this.data.animateTimer)
      }
      this.execAnimate({list: list,className})
    },
    async startAnimate2 (className) {
      const list = await this.getRow(className)
      if(this.data.animateTimer){
        clearTimeout(this.data.animateTimer)
      }
      this.execAnimate2({list: list,className})
    },
    async hideAnimate (className) {
      const list = await this.getRow(className)
      list.forEach((item, index)=> {
        this.clearAnimation(`${className}-${index+1}`)
      })
    },
  },
})
