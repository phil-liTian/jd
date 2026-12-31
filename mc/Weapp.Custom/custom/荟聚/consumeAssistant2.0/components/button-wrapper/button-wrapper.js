Component({
  options: {
    multipleSlots: true
  },
  properties: {
    enableEffect: {
      type: Boolean,
      value: true
    }
  },
  data: {
    backgroundColor: '',
    isFlashing: false
  },
  methods: {
    handleClick() {
      // 生成随机背景色
      const randomColor = `#${Math.floor(Math.random()*16777215).toString(16)}`;
      this.setData({ backgroundColor: randomColor });

      if (this.data.enableEffect) {
        this.setData({ isFlashing: true });
        setTimeout(() => {
          this.setData({ isFlashing: false });
        }, 300);
      }
    }
  }
})
