

Component({
  properties: {

  },
  data: {
    guidetitle1: true,
    guidetitle2: true,
    errImgList: [
      {
        name: '信息遮挡',
        url: 'https://i1.mallcoo.cn/sp_mall/71o962a9-8631-4c86-a61e-df12ac328460.png'
      },
      {
        name: '票据太小',
        url: 'https://i1.mallcoo.cn/sp_mall/7dod670f-afc1-4832-ac65-208be75396a7.png'
      },
      {
        name: '多张票据',
        url: 'https://i1.mallcoo.cn/sp_mall/7eof6982-230f-49c3-bbd6-ad52ccadf782.png'
      },
      {
        name: '模糊不清',
        url: 'https://i1.mallcoo.cn/sp_mall/73od610e-06f1-49d3-95b2-8589fa4409da.png'
      },
      {
        name: '票据褶皱',
        url: 'https://i1.mallcoo.cn/sp_mall/79o069ff-410c-4774-9366-c3f54c27a229.png'
      },
      {
        name: '票据不平',
        url: 'https://i1.mallcoo.cn/sp_mall/7foc66d6-9f55-41e6-909f-6d4e6b854ac3.png'
      },
    ],
  },
  methods: {
    selectGuide(e) {
      const self = this
      const { guidetitle } = e.currentTarget.dataset
      if(guidetitle == '1') {
        this.setData({
          guidetitle1: !self.data.guidetitle1,
        })
      }
      if(guidetitle == '2') {
        this.setData({
          guidetitle2: !self.data.guidetitle2,
        })
      }
    }
  }
})