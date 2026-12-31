Component({
  properties: {
    show: {
      type: Boolean,
      value: false
    },
    dataList: {
      type: Array,
      value: []
    },
    code: {
      type: String,
      value: ''
    },
    fieldName: {
      type: String,
      value: 'name'
    },
    fieleCode: {
      type: String,
      value: 'code'
    }
  },

  data: {
    curCode: ''
  },

  observers: {
    'code': function(code) {
      this.setData({
        curCode: code
      });
    }
  },

  methods: {
    handleChange(e) {
      const code = e.currentTarget.dataset.code;
      this.setData({
        show: false,
        curCode: code
      });
      const matchItem = this.data.dataList.find((item) => item.code === code);
      if (!matchItem) return;
      this.triggerEvent('change', { code, name: matchItem.name, type: matchItem.type });
    },

    toggleShow() {
      this.setData({
        show: !this.data.show
      });
    }
  }
});
