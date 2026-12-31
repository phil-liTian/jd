import master from '../../../utils/app/master'
import {getUserAndMallCard2} from '../../../extra/apis/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import { getUserInfo} from '../../../extra/apis/user'
Page(master.build({
  getCardList () {
    return getDataByTemplate('userCenter', 'customUserInfo', ['points','guideText']).then(res => {
      this.setData({
        cardList: res.list,
      })
    })
  },
  getUserInfo () { 
    return getUserInfo().then(res => { 
      this.setData({
        userCardInfo: res.d,
        processValue: res.d.Remark6,
      })
    })
  },
  async getUserAndMallCard () {
    await this.getCardList()
    await this.getUserInfo()
    getUserAndMallCard2().then((res) => {
      let { processValue, cardList} = this.data
      processValue = +processValue
      let process = 0
      let currentIndex = 0
      
      // 找到满足 processValue > cardList[i].points && processValue <= cardList[i+1].points 的index
      for (let i = 0; i < cardList.length - 1; i++) {
        if (processValue > cardList[i].points && processValue <= cardList[i+1].points) {
          currentIndex = i
          break
        }
      }
      // 处理边界情况：processValue > 最后一个card的points
      if (processValue > cardList[cardList.length-1].points) {
        currentIndex = cardList.length - 1
      }
      
      const nextItem = cardList[currentIndex + 1]
      const item = cardList[currentIndex]
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', nextItem, item)
      if (currentIndex === -1) {
        process = 0
      } else if (!nextItem) {
        process = 100
      } else if(!+nextItem.points) {
        process = 0
      } else if(nextItem) {
        process = Math.min(Math.max((processValue -  item.points) / (nextItem.points - item.points) * 100, 0), 100)
      }
     
      this.setData({
        process,
        userInfo: res.d,
        currentIndex: currentIndex,
      })
    })
   
  },
  onLoad () {
    this.getUserAndMallCard()
    this.getConfig()
  },
  getConfig () {
    getDataByTemplate('pointsGuideConfig', 'config', ['desc']).then(res => {
      this.setData({
        desc: res.list?.[0]?.desc,
      })
    })
  },
}))
