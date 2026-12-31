import { throttle} from '../../extraUtils/extraUtils'

export default  Behavior({
    data: {
      ...(function () {
        const {windowWidth} = wx.getSystemInfoSync()
        const [itemWidth, prevMargin,nextMargin,margin, min] = [295,20,20,12, 262]
        const max = itemWidth
        const slidingItemWidth = (375 - itemWidth - margin * 2) /2
        const firstX = min + prevMargin - slidingItemWidth
        const centerX = min + margin
        const lastX = min + nextMargin - slidingItemWidth
        return {
          timer: null,
          timer2: null,
          animates: [],
          ratio: windowWidth / 375,
          itemWidth,
          prevMargin,
          nextMargin,
          margin,
          slidingItemWidth,
          firstX, // 第一个滑动距离
          centerX, // 中间滑动距离
          lastX, // 最后一个滑动距离
          heightDis: max-  min,
          max, min,
        }
      })(),
    },
    methods: {
      onDragstart (e) {
        this.status = 'ing'
        this.startX = e.detail.scrollLeft
        clearTimeout(this.data.timer)
        clearInterval(this.data.timer2)
      },
      onDragging:throttle(function  (e) {
        const {detail: {scrollLeft}} = e
        let {timer} = this.data
        const { localIndex, currentIndex, nextIndex,currentHeight ,nextHeight} = this.getChangeItems(scrollLeft /this.data.ratio)
        this.setData({
          localIndex,
          currentIndex,
          nextIndex,
          [`list[${currentIndex}].height`]: currentHeight,
          [`list[${nextIndex}].height`]:nextHeight,
        })
        if(this.status === 'moveTo') {
          return
        }
        if(timer) {
          clearTimeout( this.data.timer)
        }
        this.data.timer = setTimeout(() => {
          this.moveToIndex(localIndex, scrollLeft)
        },50)
      }, 0 , true),
      getChangeItems (scrollLeft) {
        const {startX, data: {firstX, centerX, heightDis,max, min, lastX,ratio, list: {length}}} = this
        const dx = scrollLeft - startX
        const changeRatio = 0.3 // 滑动30%就切换下个

        let [currentIndex, nextIndex, localIndex] = [0, 0, 0]
        let dis = 0
        function dir (ratio) {
          if(dx > 0) {
            return ratio > changeRatio
          }
          return  ratio > (1 - changeRatio)
        }
        if(scrollLeft <= firstX ) {
          currentIndex = dx > 0 ? 0 : 1
          nextIndex = dx > 0 ?  1 : 0
          dis = scrollLeft / firstX * heightDis
          localIndex =  dir(scrollLeft / firstX) ? 1: 0
        }else if(scrollLeft < firstX + (centerX * (length - 3))){
          localIndex = Math.floor((scrollLeft - firstX) / centerX) + 1
          currentIndex = localIndex + (dx > 0 ? 0: 1)
          nextIndex = currentIndex + 1 - 2 * (dx > 0 ? 0: 1)
          dis = (scrollLeft - firstX) % centerX / centerX * heightDis
          localIndex = dir( dis / heightDis) ? Math.ceil((scrollLeft - firstX) / centerX) + 1 : Math.floor((scrollLeft - firstX) / centerX) + 1
        }else  {
          dis = (scrollLeft - firstX - centerX * (length - 3)) / lastX * heightDis
          currentIndex = length - 1 - (dx > 0 ? 1: 0)
          nextIndex = length - 1 - (dx > 0 ? 0 : 1)
          localIndex = dir( dis / heightDis) ? Math.ceil((scrollLeft - firstX) / centerX) + 1 : Math.floor((scrollLeft - firstX) / centerX) + 1
        }

        dis = Math.max(0, Math.min(dis,heightDis))
        let [currentHeight, nextHeight] = dx > 0 ? [max - dis, min + dis] : [min + dis, max - dis]
        let [currentOpacity, nextOpacity] = dx > 0 ? [1 - dis / heightDis * 0.2, 0.8 + dis / heightDis * 0.2] : [0.8 + dis / heightDis * 0.2, 1 - dis / heightDis * 0.2]
        this.slideAnimation(currentIndex, currentHeight * ratio, currentOpacity, 'current')
        this.slideAnimation(nextIndex, nextHeight * ratio, nextOpacity, 'next')
        return {
          localIndex,
          currentHeight,
          currentIndex,
          nextHeight,
          nextIndex,
          dx,
        }
      },
      moveToIndex (index, left) {
        const toLeft = this.calcTranslate(index)
        if(left === toLeft) {
          return
        }
        this.status = 'moveTo'
        let dir = toLeft < left ? 'left': 'right'
        let [x1, x2] = left > toLeft ? [toLeft, left] : [left, toLeft]
        if(this.data.timer2) {
          clearInterval(this.data.timer2)
        }
        this.data.timer2 = setInterval(() => {
          this.setData({
            scrollLeft: dir === 'left' ? x2: x1,
          })

          if(dir === 'left') {
            x2 -= 8
          }else {
            x1 += 8
          }
          if(x1 >= x2) {
            clearTimeout(this.data.timer)
            clearInterval(this.data.timer2)
          }
        },8)

      },
      calcTranslate (index) {
        const {list: {length}, ratio,  firstX, centerX, lastX } = this.data
        let translate = 0
        for(let i = 0; i <= index; i ++ ) {
          if(i === 1) {
            translate += firstX
          }else if(i > 1 && i < length - 1) {
            translate += centerX
          }else if(i === length - 1) {
            translate += lastX + 9999
          }
        }
        return translate * ratio
      },
      slideAnimation (index, height,opacity) {
        const animation = wx.createAnimation({
          transformOrigin: '50% 50%',
          duration: 0,
          timingFunction: 'ease',
          delay: 0,
        })
        animation.height(height).width(height).opacity(opacity).step()
        this.setData({
          [`animates[${index}]`]: animation,
        })
      },
    },
  }
)
