Component({
  data:{
  },
  properties:{
    item:{
      type:Object,
      value:{},
    },
    index:{
      type:Object,
      value:Number
    },
    leg:{
      type:Object,
      value:Number
    }
  },
  methods:{
    toDetail (){
      const item = this.data.item
      wx.navigateTo({
        url: `/views/home/lostAndFound/foundDetail/index?id=${item.id}`,
      })
    },
  },
  lifetimes:{
    // attached (){
    // },
  },
})