import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  properties: {},
  data: {
    tabList: [
      'https://i1-t.mallcoo.cn/sp_mall/8f2dg038-5632-45c8-a6ea-6716896a842d.png',
      'https://i1-t.mallcoo.cn/sp_mall/8f28g0d5-070d-404b-99ab-dca125251313.png',
      'https://i1-t.mallcoo.cn/sp_mall/8e2bg94f-e578-4e77-8167-bbc2920f46fd.png',
      'https://i1-t.mallcoo.cn/sp_mall/8b27g6ac-201e-4ef3-a2aa-6a2e280fcbae.png',
    ],
    currentTab: 0,
    swiperList: [
      'https://i1-t.mallcoo.cn/sp_mall/8229g6f0-0e03-4d81-b5bd-d9e71d62660a.png',
      'https://i1-t.mallcoo.cn/sp_mall/8e2fgc4d-7b65-4282-95cf-3cd656f93a10.png',
      'https://i1-t.mallcoo.cn/sp_mall/8a2cg84f-3eeb-4969-965e-1c464c4e26b2.png',
      'https://i1-t.mallcoo.cn/sp_mall/8721g339-23c4-49e6-b662-56775af14b5c.png',
    ],
  },
  methods: {
    tabChange ({currentTarget: {dataset: {index}}}) {
      this.setData({
        currentTab: index,
      })
    },
    swiperChange ({detail: {current}}) {
      this.setData({
        currentTab: current,
      })
    },
    changeArror ({currentTarget: {dataset: {type}}}) {
      this.setData({
          currentTab: this.data.currentTab + (type === 'mius' ? -1 : 1),
      })
    },
  },
})