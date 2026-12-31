// 鼠标移动滚动位置类
class Drag {
  constructor(vm) {
    this.dragWrap = vm // 要挂载的容器
    this._dom = {}
    this._x = 0
    this._y = 0
    this._top = 0
    this._left = 0
    this.move = false
    this.down = false
    this.canDrag = true
    this.init.apply(this, arguments)
  }

  // 绑定事件
  init() {
    this.bindEvent()
  }

  toggleEvent(canDrag) {
    this.canDrag = canDrag
  }

  // 给要素增加鼠标事件mousedown，mouseup，mousemove
  bindEvent() {
    var t = this
    this.dragWrap.addEventListener('mousedown', function (e) {
      if (!t.canDrag) return
      if (!t.move) {
        t.move = false
        t.down = true
        t._x = e.clientX
        t._y = e.clientY
        t._top = t.dragWrap.scrollTop
        t._left = t.dragWrap.scrollLeft
        document.addEventListener('mouseup', up, true)
      }
    })

    this.dragWrap.addEventListener('mousemove', function (e) {
      if (!t.canDrag) return

      if (t.down) {
        t.move = true
        let x = t._x - e.clientX
        let y = t._y - e.clientY
        t.dragWrap.scrollLeft = t._left + x
        t.dragWrap.scrollTop = t._top + y
      }
    })
    function up() {
      t.move = false
      t.down = false
      document.removeEventListener('mouseup', up, true)
    }
  }
}
export default Drag
