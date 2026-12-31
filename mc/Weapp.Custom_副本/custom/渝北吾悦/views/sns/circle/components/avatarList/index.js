import commonBehavior from '../../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    item: {
      type: Object,
      observer: 'setAvatarList',
    },
  },
  ready() {},
  data: {
    list: [
      'https://i1.mallcoo.cn/sp_mall/6amee811-43e1-46e1-b60f-8aade28c5f86.jpg',
      'https://i1.mallcoo.cn/sp_mall/67m2e18e-dc65-41ed-aad7-5c2ce6c1c6d4.jpg',
      'https://i1.mallcoo.cn/sp_mall/60m5e6cc-1d2a-46c4-9e15-6c5e58d462bb.jpg',
    ],
    avatarList: [],
  },
  methods: {
    setAvatarList(value) {
      const { UserAvatars } = value
      const { list } = this.data
      this.setData({
        avatarList: (UserAvatars || []).concat(list).slice(0, 3),
      })
    },
  },
})
