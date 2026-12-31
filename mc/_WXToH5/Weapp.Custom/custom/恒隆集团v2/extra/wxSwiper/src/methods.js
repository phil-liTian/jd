export default {
  /**
   * 切换至下一个slide
   * @param runCallbacks： 可选，boolean，设置为false时不会触发onSlideChange回调函数
   * @param speed: 可选，num(单位ms)，切换速度
   */
  slideNext (runCallbacks = false, speed = 300) {
    const {
      onSlideNextStart,
      onSlideNextEnd,
    } = this

    typeof onSlideNextStart === 'function' && onSlideNextStart(this)  // slide达到过渡条件时执行

    this.slideTo(this.activeIndex + 1, speed, runCallbacks)

    typeof onSlideNextEnd === 'function' && setTimeout(() => { onSlideNextEnd(this) }, speed)  //  slide过渡结束后执行
  },
  /**
   * 切换至上一个slide
   * @param runCallbacks： 可选，boolean，设置为false时不会触发onSlideChange回调函数
   * @param speed: 可选，num(单位ms)，切换速度
   */
  slidePrev (runCallbacks = false, speed = 300) {
    const {
      onSlidePrevStart,
      onSlidePrevEnd,
      onTransitionEnd,
    } = this

    typeof onSlidePrevStart === 'function' && onSlidePrevStart(this)  // slide达到过渡条件时执行

    this.slideTo(this.activeIndex - 1, speed, runCallbacks)

    typeof onSlidePrevEnd === 'function' && setTimeout(() => { onSlidePrevEnd(this) }, speed )  //  slide过渡结束后执行
    typeof onTransitionEnd === 'function' && setTimeout(() => { onTransitionEnd(this) }, speed )  //  slide过渡结束后执行

  },
  /**
   * 回弹
   * @param runCallbacks: 可选，boolean，设置为false时不会触发onSlideChange回调函数
   * @param speed: 可选，num(单位ms)，切换速度
   */
  slideBack (runCallbacks = false, speed = 300) {
    const {
      activeIndex,
      onTransitionEnd,
    } = this

    const translate = - this.calcTranslate(activeIndex)
    this.slideAnimation(translate, speed + 300)

    typeof onTransitionEnd === 'function' && setTimeout(() => { onTransitionEnd(this) }, speed )  //  slide过渡结束后执行
  },
  calcTranslate (index) {
    const {slideLength, itemWidth, nextMargin, margin, prevMargin, rectDistance} = this
    const xMargin = (750 - itemWidth - margin) / 2
    let translate = 0
    for(let i = 0; i <= index; i ++ ) {
      if(i === 1) {
        translate += (prevMargin + itemWidth - xMargin)
      }else if(i > 1 && i < slideLength - 1) {
        translate += (itemWidth + margin)
      }else if(i === slideLength - 1) {
        translate += (itemWidth + nextMargin - xMargin)
      }
    }
    return translate * (rectDistance / 750)

  },
  /**
   * 切换到指定slide
   * @param index：必选，num，指定将要切换到的slide的索引
   * @param speed：可选，num(单位ms)，切换速度
   * @param runCallbacks：可选，boolean，设置为false时不会触发onSlideChange回调函数
   */
  slideTo (index, speed = 300, runCallbacks = false) {
    // eslint-disable-next-line @typescript-eslint/no-this-alias
    const self = this
    const {
      slideLength,
      activeIndex,
      onSlideChangeStart,
      onSlideChangeEnd,
      onTransitionEnd,
      consoleException,
    } = self

    try {
      if (typeof  index !== 'number') throw 'paramType' //  参数类型错误
      if (index < 0 || index > slideLength - 1) throw 'bound'   //  越界


      const translate = -this.calcTranslate(index)
      self.previousIndex = activeIndex
      self.activeIndex = index
      self.isBeginning = self.activeIndex === self.initialSlide
      self.isEnd = self.activeIndex === self.slideLength - 1

      runCallbacks && typeof onSlideChangeStart === 'function' && onSlideChangeStart(self)  // slide达到过渡条件时执行

      self.slideAnimation(translate, speed + 300)

      runCallbacks &&  typeof onSlideChangeEnd === 'function' && setTimeout(() => { onSlideChangeEnd(self) }, speed)  //  swiper从一个slide过渡到另一个slide结束后执行
      typeof onTransitionEnd === 'function' && setTimeout(() => { onTransitionEnd(self) }, speed )  //  slide过渡结束后执行
    } catch (err) {
      consoleException(err, 'slideTo[Function]')
    }

  },
}
