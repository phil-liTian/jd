export default {
  /**
   * 切换控制器
   * @param touchStartTime： 手指触碰slide时的时间戳
   * @param touchEndTime： 手指离开slide时的时间戳
   * @param from： 手指触碰slide时的屏幕位置
   * @param to： 手指离开slide时的屏幕位置
   * @returns {*}
   */
  action(touchStartTime, touchEndTime, from, to) {
    const {
      activeIndex,
      slideLength,
      itemWidth,
      onTransitionStart } = this
    const deltaTime = touchEndTime - touchStartTime  //  手指触摸时长
    const distance = Math.abs(to - from)  //  滑动距离

    const k = distance / deltaTime

    if (to > from) {
      const result = (k > 0.3 || distance > itemWidth / 4) ? (activeIndex === 0 ? 'slideBack' : 'slidePrev') : 'slideBack'
      typeof onTransitionStart === 'function' && onTransitionStart(this, to - from, result)  // slide达到过渡条件时执行
      return result
    }

    if (to < from) {
      const result = (k > 0.3 || distance > itemWidth / 4) ? (activeIndex === slideLength - 1 ? 'slideBack' : 'slideNext') : 'slideBack'
      typeof onTransitionStart === 'function' && onTransitionStart(this, to - from, result)  // slide达到过渡条件时执行
      return result
    }

    if (to === from) {
      return 'slideBack'
    }
  },
}
