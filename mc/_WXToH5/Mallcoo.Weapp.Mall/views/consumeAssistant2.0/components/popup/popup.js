Component({
  properties: {
    show: {
      type: Boolean,
      value: false
    },
    muid: {
      type: Number,
      value: 0
    }
  },
  data:{
    focusStatus: false,
    focusHeight: 0,
    questionArray: [
      {
        tags: "虚假信息/不正确",
        active: false
      },
      {
        tags: "没有帮助",
        active: false
      },
      {
        tags: "回答不清晰",
        active: false
      },
      {
        tags: "内容重复",
        active: false
      },
      {
        tags: "其他",
        active: false
      },
    ],
    tags: [],
    desc: ""
  },
  methods: {
    closePopup() {
      this.setData({ show: false }, () => {
        this.resetForm()
      });
      this.triggerEvent('close');
    },
    changeTags(e) {
      let tags = e.currentTarget.dataset.tags
      let index = this.data.questionArray.findIndex(item => item.tags === tags)
      this.setData({
        [`questionArray[${index}].active`]: !this.data.questionArray[index].active
      })
    },
    stopPropagation() {
      // 阻止事件冒泡
    },
    focus(e) {
      this.setData({
        focusStatus: true,
        // focusHeight: e.detail.height
      })
    },
    blur() {
      this.setData({
        focusStatus: false,
        // focusHeight: 0
      })
    },
    input(e) {
      this.setData({
        desc: e.detail.value
      })
    },
    submit() {
      let tags = []
      this.data.questionArray.map(item => {
        if(item.active) {
          tags.push(item.tags)
        }
      })
      this.triggerEvent('sendCommentData', {
        type: 2,
        muid: this.data.muid,
        desc: this.data.desc,
        tags: tags,
      });
      
      this.resetForm()
    },
    resetForm() {
      this.setData({
        desc: "",
        tags:[],
        questionArray: [
          {
            tags: "虚假信息/不正确",
            active: false
          },
          {
            tags: "没有帮助",
            active: false
          },
          {
            tags: "回答不清晰",
            active: false
          },
          {
            tags: "内容重复",
            active: false
          },
          {
            tags: "其他",
            active: false
          },
        ],
      })
    }
  }
});
