Component({
  properties: {
    // 评分值
    score: {
      type: Number,
      value: 0,
      observer: function (newVal) {
        this.updateStars(newVal);
      }
    }
  },
  data: {
    // 星星数组，存储每个星星的宽度百分比
    stars: ['0%', '0%', '0%', '0%', '0%']
  },
  methods: {
    updateStars(score) {
      let stars = ['0%', '0%', '0%', '0%', '0%'];
      let fullStars = Math.floor(score); // 整星数量
      let decimal = score % 1; // 小数部分
      let decimalWidth = `${Math.round(decimal * 100)}%`; // 小数星的宽度百分比

      for (let i = 0; i < fullStars; i++) {
        stars[i] = '100%'; // 整星
      }
      if (fullStars < 5) {
        stars[fullStars] = decimalWidth; // 小数星
      }
      this.setData({ stars });
    }
  },
  ready() {
    this.updateStars(this.data.score);
  }
});
