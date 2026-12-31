Component({
  properties: {
    color: {
      type: String,
      value: 'green'
    },
    border: {
      type: Boolean,
      value: false
    },
    borderColor: {
      type: String,
      value: '#D8D8D8'
    },
    background: {
      type: String,
      value: ''
    },
    padding:{
      type: String,
      value: '4rpx 5rpx'
    }
  },
  data: {
    getClass: ''
  },
  observers: {
    'color, border, borderColor': function(color, border, borderColor) {
      const cls = [
        'jt-tag',
        `jt-tag-${color}`,
        border && borderColor ? 'is-border' : ''
      ].filter(Boolean).join(' ');
      this.setData({ getClass: cls });
    }
  }
});