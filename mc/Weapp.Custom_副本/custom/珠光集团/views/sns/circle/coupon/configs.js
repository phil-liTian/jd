export default {
  couponIcon : {
    get () {
      const {mallId} = getApp().globalData 
      const list = {
        12992: 'https://i1.mallcoo.cn/sp_mall/77v6dfd1-90f7-46f9-be43-c7e364687892.png',
        13296: 'https://i1.mallcoo.cn/sp_mall/869bc161-b0f4-48e2-b4d4-4d20cbbe9a3d.png',
      }
      return list[mallId]
    },
  },
}