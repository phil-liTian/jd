function updataHtml() {}
document.documentElement.style.fontSize = '16px'

// 设置cookie
function setCookie(c_name, value, expiredays) {
  var exdate = new Date()
  exdate.setDate(exdate.getDate() + expiredays)
  document.cookie = c_name + '=' + escape(value) + (expiredays == null ? '' : ';expires=' + exdate.toGMTString())
}
// 获取cookie
function getCookie(c_name) {
  if (document.cookie.length > 0) {
    c_start = document.cookie.indexOf(c_name + '=')
    if (c_start != -1) {
      c_start = c_start + c_name.length + 1
      c_end = document.cookie.indexOf(';', c_start)
      if (c_end == -1) c_end = document.cookie.length
      return unescape(document.cookie.substring(c_start, c_end))
    }
  }
  return ''
}
Array.prototype.contains = function (item) {
  return RegExp('\\b' + item + '\\b').test(this)
}

// 加载js
var loadJs = function (src, fun) {
  var script = null
  script = document.createElement('script')
  script.type = 'text/javascript'
  //script.src = src + "?_=" + Date.now();
  script.src = src
  if (typeof fun === 'function') {
    script.onload = fun
  }

  document.getElementsByTagName('head')[0].appendChild(script)
}
// 获取url 参数
function GetQueryString(name) {
  var reg = new RegExp('(?:^|&)' + name + '=([^&]*)(?:&|$)', 'i')
  var r = window.location.search.substr(1).match(reg)
  if (r != null) return decodeURI(r[1])
  return null
} // 单页
function SPA() {
  if (!this._isSupportH5History()) {
    throw new Error('Not Support H5 History API !')
  }
}
SPA.prototype = {
  getWindowHash: function () {
    return window.location.hash //remove # prefix
  },
  getAll: function (hash) {
    var params = hash.split('&')
    var pageParams = {}
    for (var paramIndex = 0, paramCount = params.length; paramIndex < paramCount; paramIndex++) {
      var param = params[paramIndex]
      if (param != '') {
        var paramNameEnd = param.indexOf('=')
        if (paramNameEnd == -1) paramNameEnd = param.length

        var paramName = param.substring(0, paramNameEnd)
        paramName = unescape(paramName)

        var paramValue = param.substring(paramNameEnd + 1)
        paramValue = unescape(paramValue)

        pageParams[paramName] = paramValue
      }
    }

    return pageParams
  },
  mapParams: function () {
    return this.getAll(this.getWindowHash())
  },
  // 解析url 默认执行方法
  _fnPopStateHandler: function (target) {
    var query = this.getWindowHash()
    if (!query) {
      var query = this.default.url + MFloor.defaultShopFid
      this._addToHistory(query, true)
    }
    this._showContent(query)
  },
  _showContent: function (action, flag) {
    var that = this
    // 执行
    $(window).trigger('router', [action])

    // 非replace && 不同URL
    if (flag != 'replace' && action != this.getWindowHash()) {
      that._addToHistory(action, false)
    }
  },
  _addToHistory: function (hash, noState) {
    if (noState) window.history.replaceState(null, '', hash)
    else window.history.pushState(null, '', hash)
  },
  _isSupportH5History: function () {
    return !!('pushState' in window.history)
  },
  default: {
    url: '#p=p1&mode=shop&fid=',
  },
  init: function (url) {
    var that = this
    // 监听
    this._fnPopStateHandler()

    // 解决chrome不触发
    window.addEventListener('load', function () {
      setTimeout(function () {
        window.addEventListener('popstate', function () {
          that._fnPopStateHandler()
        })
      }, 0)
    })

    // 监听click dom
    $(document).bind('click', '[data-type=linkTo]', function (e) {
      var rh = $(this).data('replace-href')
      var href = $(this).data('href')
      var flag = $(this).data('push')
      if (!!rh) {
        window.history.replaceState(null, '', rh)
      }
      if (href != undefined && href != '') {
        that._showContent(href, flag)
      }
    })
    // back
    $(document).bind('click', '[data-type=linkBack]', function (e) {
      history.go(-1)
    })

    //将所有的href改成click
    $(document).bind('click', '[data-type=a][data-href]', function () {
      var url = $(this).attr('data-href')
      if (!util.isNullOrEmpty(url)) {
        app.gotoPage(url)
      }
    })

    //返回上一页
    $(document).bind('click', '[data-type=a][data-back]', function () {
      app.backPage()
    })
  },
}

var spa = new SPA() // 楼层
//var fData = JSON.parse('{"m":1,"d":[{"ID":-3,"Name":"B3","Tag":"停车场","IsHavePark":true,"IsHaveShop":false,"IsEntrance":false},{"ID":0,"Name":"1F","Tag":"","IsHavePark":false,"IsHaveShop":true,"IsEntrance":false}],"fid":0,"f":"1F"}');
function map_floor(res) {
  this.init(res)
}
map_floor.prototype = {
  init: function (res) {
    var d = res.d
    // 格式化数据 {-3:{"ID":-3,"Name":"B3"}} 方便查找
    this.optimizeFloorData = this.formatFloor(d)
    // 默认商场楼层
    this.defaultShopFid = this.getDefaultShopFloor(d)
    // 默认停车场楼层
    this.defaultParkFid = this.getDefaultParkFloor(d)
    // 地图数据加载完毕 回调定义
    $(window).bind('mapdata', { _this: this }, function (event, svg, info, fid) {
      var _this = event.data._this
      _this.createFloor(d, fid)
      _this.fid = fid
      _this.fname = _this.getFloorItem(fid, 'Name')
    })
  },
  createFloor: function (data, fid) {
    var _this = this,
      str = ''
    for (var i = 0; i < data.length; i++) {
      var d = data[i],
        id = d.ID
      // 停车场页面过滤非停车楼层
      // if(map.page=='park' && d.IsHavePark==false){continue}
      var tag = d.Tag != '' ? ' (' + d.Tag + ')' : ''
      if (fid == id) {
        str += '<option value=' + id + ' selected>' + d.Name + tag + '</option>'
      } else {
        str += '<option value=' + id + '>' + d.Name + tag + '</option>'
      }
    }
    $('#floorPanel').html(str)
    $('#floorPanel')
      .mobiscroll()
      .select({
        theme: 'mobiscroll',
        lang: 'zh',
        display: 'bottom',
        showInput: false,
        onSelect: function (v, obj) {
          var f = obj._tempValue
          if (f != _this.fid) {
            // mapShow.closeAlonePos();
            _this.fnChangeFloor(parseInt(obj._tempValue))
          }
        },
      })
  },
  // false手动 | true自动
  actType: true,
  // 切换楼层
  fnChangeFloor: function (fid, flag) {
    debugger
    if (fid == undefined) {
      return
    }
    var fname = MFloor.getFloorItem(fid, 'Name')
    $('#changeFloor').html(fname)
    if (flag) {
      // 自动
      this.actType = true
    } else {
      this.actType = false
    }
    MData.get(fid)
  },
  // 获取指定楼层任意值
  getFloorItem: function (fid, para) {
    return this.optimizeFloorData[fid][para]
  },
  //格式化楼层数据{id:{}}
  formatFloor: function (data) {
    var temp = {}
    for (var i = 0; i < data.length; i++) {
      //{"ID":-3,"name":"B3","fid":0,"f":"1F","tag":"地下停车场","IsHavePark":true,"IsHaveShop":true}
      temp[data[i].ID] = data[i]
    }
    return temp
  },
  // 初始商场楼层
  getDefaultShopFloor: function (d) {
    var arr = d.filter(function (item) {
      return item.IsHaveShop == true && item.IsHavePark == false
    })
    // 有1楼,就优先返回1楼
    for (var i = 0; i < arr.length; i++) {
      if (arr[i]['ID'] == 0) {
        return 0
      }
    }
    return arr[0]['ID']
  },
  // 初始停车楼层
  getDefaultParkFloor: function (d) {
    var arr = d.filter(function (item) {
      return item.IsHavePark == true
    })
    if (arr.length == 0) {
      return d[0]['ID']
    }
    return arr[arr.length - 1]['ID']
  },
  isHavePark: function (fid) {
    return this.optimizeFloorData[fid].IsHavePark
  },
}
// 初始化
var MFloor = new map_floor(fData) // 获取地图数据（svg， mapinfo）
function mapData(mallId) {
  this.svg_url = '/' + mallId + '/Shop/GetSVG'
  this.mapinfo_url = '/' + mallId + '/Shop/GetMapInfo'
  this.cache = this.cache || {}
}
mapData.prototype = {
  get: function (fid) {
    var _this = this
    var d = this.cache && this.cache[fid]
    $.when(this.getSvg(fid), this.getMapInfo(fid)).then(
      function (svg, info) {
        // 商铺数据
        var d = eval('(' + info.replace(/[\n\r\s]/g, '') + ')')
        // 执行
        $(window).trigger('mapdata', [svg, d, fid])
      },
      function () {
        // error
      }
    )
  },
  // 取svg
  getSvg: function (fid) {
    var defer = $.Deferred()
    debugger
    $.ajax({
      type: 'POST',
      data: { floorID: fid },
      url: this.svg_url,
      success: function (d) {
        defer.resolve(d)
      },
    })
    // 返回promise对象
    return defer.promise()
  },
  // 取商户数据
  getMapInfo: function (fid) {
    var defer = $.Deferred()
    $.ajax({
      type: 'POST',
      data: { floorID: fid },
      url: this.mapinfo_url,
      success: function (d) {
        defer.resolve(d)
      },
    })
    // 返回promise对象
    return defer.promise()
  },
  // 无楼层数据
  noData: function () {
    // map.loadSvg.close();
    $('#svgBox').html('<p class="nodata">抱歉，此楼层不对外开放！<br/>请切换其他楼层</p>')
    $('#svgBox').css('visibility', 'visible')
  },
  // 商场无map
  noMap: function (fData) {
    if (fData.length == 0) {
      $('#svgBox').html('<p class="nodata">抱歉，地图正在开发中！<br/>请返回<a href="javascript:history.go(-1)">上一页</a></p>')
      $('#svgBox').css('visibility', 'visible')
      $('.sear_f_box').hide()
      $('.icon-compass').hide()
      return
    }
  },
}
var MData = new mapData(mallId)

// 定义响应
$(window).bind('mapdata', function (event, svg, info, fid) {
  MCore.init(svg.res)
  MHd.formatJson()
  MShopName.init(info)

  // 全屏居中
  MCore.getPointCenter()
  $('#svgBox').css('visibility', 'visible')

  // $(window).trigger('mapshow',[fid]);
})
/*
 * p = p1
 * shop => 商户地图基础页
 * point => 地图选点
 *
 * p = p2 输入起始点
 *
 * p = p3 搜索页
 *
 */
;(function () {
  function Router(para) {
    this.init(para)
  }

  Router.prototype = {
    init: function (para) {
      // 页面加载 获取全局参数
      window.pg_para = para
      // 新页面隐藏定位点
      $('#followBox').hide()

      //停车场
      if (para.parkfn == 'markcar') {
        this.markcar(para)
      } else if (para.parkfn == 'findcar') {
        this.findcar(para)
      }

      var p = para.p
      if (p == 'p3') {
        this.search(para)
      }
      if (p == 'p2') {
        this.input(para)
      }
      if (p == 'p1') {
        switch (para.mode) {
          case 'shop':
            this.shop(para)
            break
          case 'point':
            this.point(para)
            break
          case 'nav':
            this.nav(para)
            break
        }
      }
    },
    shop: function (para) {
      Mact_shop.render(para)
    },
    point: function (para) {
      MPick.render(para)
    },
    nav: function (para) {
      MmapNav.render(para)
    },
    // 输入起始点,终点
    input: function (para) {
      Mto_place.render(para)
    },
    // 搜索
    search: function (para) {
      Msear.render(para)
    },
    // 记车
    markcar: function (para) {
      MPark.render(para)
    },
    // 寻车
    findcar: function (para) {
      MPark.render(para)
    },
  }

  $(window).bind('router', function (event, url) {
    url = url.substring(1)
    var para = spa.getAll(url)
    new Router(para)
  })
})()
function map_core(opt) {
  var opts = (this.opts = $.extend({}, this.defaults, opt))
  this.$box = opts.box
  // 放缩初始化
  this.multitouch()
}
map_core.prototype = {
  defaults: {
    imagesize: 20,
    fontsize: 11,
    scale: 1,
    followScale: 12,
    mapGap: 0.5, // 地图移动区域边距全屏80%
    gpsGap: 10, // gps路径展示边距
    txtGap: 20, // 文字边距
    border_size: 0.3,
    imgDir: '/assets/images/p/',
  },
  init: function (str_svg) {
    // 生成svg及初始化
    this.createSvg(str_svg)
  },
  createSvg: function (str_svg) {
    var s = this.formatViewBox(str_svg)
    $('#svgBox').html(s)
    this.vp = $('#viewport')
    this.getLevel()
  },
  // 过滤得到原始宽高 并 设置svg字符串为全屏
  formatViewBox: function (str_svg) {
    var w = 0,
      h = 0
    // // width="347.524px" height="123.275px" viewBox="0 0 347.524 123.275"
    // // abc replace对应的参数 [width="347.524px", 347.524, 117]
    str_svg = str_svg.replace(/width=\"(.*?)px\"/, function (a, b, c) {
      w = b
      return 'width="100%"'
    })
    str_svg = str_svg.replace(/height=\"(.*?)px\"/, function (a, b, c) {
      h = b
      return 'height="100%"'
    })
    // svg体系宽高
    this.vb_w = w
    this.vb_h = h
    return str_svg.replace(/viewBox=\".*?\"/, '')
  },
  // 计算比率
  getLevel: function () {
    var box_w = (this.box_w = this.$box.width()),
      box_h = (this.box_h = this.$box.height()),
      widthLevel = box_w / this.vb_w,
      heightLevel = box_h / this.vb_h,
      // ratio初始值是满屏时比例
      ratio = (this.ratio = Math.min(widthLevel, heightLevel))
    this.scale = this.last_scale || ratio
    // 四周空间
    this.mapGap_w = this.opts.mapGap * this.box_w
    this.mapGap_h = this.opts.mapGap * this.box_h
  },
  // 使x,y坐标点 在scale级上居中
  getPointCenter: function (scale, x, y) {
    // 先找到视图中心点,然后比对x|y 差值,再加上svg最后一次定位
    this.r_w = 1 / 2
    this.r_h = 1 / 2
    var c = this.getViewPortCenter(),
      scale = scale || this.ratio
    var disX = c.x - x || 0,
      disY = c.y - y || 0,
      getPos = this.getPosTransform(scale),
      posX = getPos.x + disX * scale,
      posY = getPos.y + disY * scale
    this.map_show(scale, posX, posY, 'transformend')
  },
  // 视口中心点
  getViewPortCenter: function () {
    // 视口中心点的左侧占比*总长度 等于 视口中心x,y
    return {
      x: this.vb_w * this.r_w,
      y: this.vb_h * this.r_h,
    }
  },
  // 获取位移, 以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
  getPosTransform: function (scale) {
    var w = this.vb_w,
      h = this.vb_h
    return {
      x: this.box_w / 2 - w * this.r_w * scale,
      y: this.box_h / 2 - h * this.r_h * scale,
    }
  },
  // 平移放缩地图展示
  map_show: function (scale, posX, posY, type) {
    var r_bound = 0,
      l_bound = 0,
      t_bound = 0,
      b_bound = 0,
      box_h = this.box_h,
      box_w = this.box_w,
      box_h1 = this.vb_h,
      box_w1 = this.vb_w,
      mapGap_w = this.mapGap_w,
      mapGap_h = this.mapGap_h
    if (scale < this.ratio) {
      scale = this.ratio
    }
    t_bound = mapGap_h
    l_bound = mapGap_w
    // 先使svg右侧贴地图左边，然后再露出gap空间
    b_bound = -box_h1 * scale + (box_h - mapGap_h)
    r_bound = -box_w1 * scale + (box_w - mapGap_w)

    if (posX < r_bound) {
      posX = r_bound
    }
    if (posY < b_bound) {
      posY = b_bound
    }

    // 优先处理左上角边界,覆盖上面的右下
    if (posX > l_bound) {
      posX = l_bound
    }
    if (posY > t_bound) {
      posY = t_bound
    }

    this.posX = posX
    this.posY = posY
    this.scale = scale

    var matrix = 'matrix(' + scale + ',0,0,' + scale + ',' + posX + ',' + posY + ')'
    this.vp[0].setAttribute('transform', matrix)

    // 放缩,移动停止时,记录最后一次数据
    if (type == 'dragend' || type == 'transformend') {
      this.lastPosX = posX
      this.lastPosY = posY
      // r_w,r_h 以视口中心点为基点,计算左侧占比
      var r = this.getPosRatio(scale)
      this.r_w = r.r_w
      this.r_h = r.r_h
    }
    if (type == 'transformend') {
      this.last_scale = scale
      this.stroke_zoom() // 边框
    }

    $(window).trigger('transform', [type, this])
  },
  stroke_zoom: function () {
    var bsize = this.opts.border_size,
      scale = this.scale
    $('._area_merchant,._area_parking')
      .children()
      .attr('stroke-width', bsize / scale)
    $('._area_background')
      .children()
      .attr('stroke-width', bsize / scale)
  },
  // 获取位移比率,以容器中心点为基点,放大后左半边的占比(中心点+左位移 除以 总大小)
  getPosRatio: function (scale) {
    return {
      r_w: (this.box_w / 2 - this.posX) / (this.vb_w * scale),
      r_h: (this.box_h / 2 - this.posY) / (this.vb_h * scale),
    }
  },
  // svg视口范围
  viewPortArea: function () {
    var box_h = this.box_h,
      box_w = this.box_w,
      scale = this.scale
    // 起点坐标:lastPos-差额部分算出, 终点坐标:起点+视口宽高
    var x1 = -this.lastPosX / scale,
      y1 = -this.lastPosY / scale,
      x2 = x1 + box_w / scale,
      y2 = y1 + box_h / scale
    return [x1, y1, x2, y2]
  },
  // 获取区域中心
  getAreaCenter: function (ele) {
    var cx, cy, height, rect, width, x, x1, x2, y, y1, y2, _ref, _ref1, _ref2
    if (!ele.length) {
      return { x: 0, y: 0 }
    }
    if (ele.attr('cxy') != null && ele.attr('cxy') !== '') {
      ;(_ref = ele.attr('cxy').split(',')), (cx = _ref[0]), (cy = _ref[1])
    } else {
      rect = ele.find('rect')
      if (rect[0] != null) {
        ;(_ref1 = [
          rect.attr('x'),
          rect.attr('y'),
          parseFloat(rect.attr('x')) + parseFloat(rect.attr('width')),
          parseFloat(rect.attr('y')) + parseFloat(rect.attr('height')),
        ]),
          (x1 = _ref1[0]),
          (y1 = _ref1[1]),
          (x2 = _ref1[2]),
          (y2 = _ref1[3])
        cx = (parseFloat(x1) + parseFloat(x2)) / 2
        cy = (parseFloat(y1) + parseFloat(y2)) / 2
      } else {
        ;(_ref2 = ele[0].getBBox()), (x = _ref2.x), (y = _ref2.y), (width = _ref2.width), (height = _ref2.height)
        cx = x + width / 2
        cy = y + height / 2
      }
    }
    return {
      x: parseFloat(cx),
      y: parseFloat(cy),
    }
  },
  // 根据铺位id或x,y,计算基于视口(0,0)的x,y
  id_calcPos: function () {
    var $area,
      _ref,
      x,
      y,
      scale = this.scale,
      arg = arguments
    if (arg.length > 1) {
      x = arg[0] * scale + this.posX
      y = arg[1] * scale + this.posY
    } else if (arg.length == 1) {
      $area = $('#' + arg[0])
      _ref = this.getAreaCenter($area)
      x = _ref.x * scale + this.posX
      y = _ref.y * scale + this.posY
    }
    return { x: x, y: y }
  },
  createSvgDom: function (dom) {
    return document.createElementNS('http://www.w3.org/2000/svg', dom)
  },
  // 计算元素碰撞
  checkIsCovered: function (type, arr, visible) {
    var flag = false,
      scale = this.scale,
      imagesize = this.opts.imagesize,
      rect,
      rect1,
      tGap
    if (type == 'txt') {
      rect = getBoundTxt(arr, scale)
      tGap = this.opts.txtGap / scale
    } else if (type == 'hd') {
      rect = getBoundHd(arr, scale, imagesize)
      tGap = 10 / scale
    }
    var left = rect.l - tGap
    var top = rect.t - tGap
    var right = rect.r + tGap
    var bottom = rect.b + tGap

    for (var i = 0, n = visible.length; i < n; i++) {
      if (type == 'txt') {
        rect1 = getBoundTxt(visible[i], scale)
      } else if (type == 'hd') {
        rect1 = getBoundHd(visible[i], scale, imagesize)
      }
      var left1 = rect1.l
      var top1 = rect1.t
      var right1 = rect1.r
      var bottom1 = rect1.b

      //左边
      if (left < left1 && right > left1 && !(top > bottom1 || bottom < top1)) {
        flag = true
        break
      }

      //右边
      if (left < right1 && right > right1 && !(top > bottom1 || bottom < top1)) {
        flag = true
        break
      }

      //上边
      if (top < top1 && bottom > top1 && !(right < left1 || left > right1)) {
        flag = true
        break
      }

      //下边
      if (top < bottom1 && bottom > bottom1 && !(right < left1 || left > right1)) {
        flag = true
        break
      }

      //内部上下
      if (left > left1 && right < right1 && !(top > bottom1 || bottom < top1)) {
        flag = true
        break
      }

      //内部左右
      if (top > top1 && bottom < bottom1 && !(right < left1 || left > right1)) {
        flag = true
        break
      }
    }

    function getBoundTxt(arr, scale) {
      var id = arr[0],
        x = arr[1],
        y = arr[2],
        len = arr[3],
        name = arr[4]
      return {
        i: id,
        name: name,
        l: x,
        t: y,
        r: x + len / scale,
        b: y + 14 / scale,
      }
    }
    function getBoundHd(arr, scale, imagesize) {
      var id = arr[0],
        x = arr[1],
        y = arr[2]
      return {
        i: id,
        l: x,
        t: y,
        r: x + imagesize / scale,
        b: y + imagesize / scale,
      }
    }
    return flag
  },
  // 放缩svg
  multitouch: function () {
    var _this = this
    if (this.hammertime) {
      return
    }
    var hammertime = (this.hammertime = Hammer(this.$box[0], {
      transform_always_block: true,
      transform_min_scale: 1,
      drag_block_horizontal: true,
      drag_block_vertical: true,
      drag_min_distance: 0,
    }))

    hammertime.on('drag dragstart dragend transformstart transform transformend', function (ev) {
      manageMultitouch(ev)
    })
    function manageMultitouch(ev) {
      var posX = _this.posX,
        posY = _this.posY
      switch (ev.type) {
        //缩放中
        case 'transform':
          _this.scale = Math.max(_this.ratio, Math.min(_this.last_scale * ev.gesture.scale, 30))
          //以容器为中心点,放大后左半边的位移等于(中心点坐标-放大后左边大小)
          var getPos = _this.getPosTransform(_this.scale)
          posX = getPos.x
          posY = getPos.y
          break
        case 'drag':
          posX = ev.gesture.deltaX + _this.lastPosX
          posY = ev.gesture.deltaY + _this.lastPosY
          break
      }
      // 展示地图
      _this.map_show(_this.scale, posX, posY, ev.type)
    }
  },
  // 新版
  multitouch1: function () {
    var _this = this
    var mc = new Hammer(this.$box[0])
    mc.get('pan').set({ direction: Hammer.DIRECTION_ALL })
    mc.get('pinch').set({ enable: true })
    mc.on('pan panend', function (ev) {
      _this.posX = ev.deltaX + _this.lastPosX
      _this.posY = ev.deltaY + _this.lastPosY
      // _this.map_show(_this.scale, ev.type);
    })
  },
  createIconImg: function (x, y, src) {
    var ele = document.createElement('img')
    ele.src = src
    ele.style.left = x + 'px'
    ele.style.top = y + 'px'
    return ele
  },
}
// 初始化地图底层
var MCore = new map_core({ box: $('#svgFrame') })
/*  比例尺
 *  原始地图1px = 1m
 *  32px及32m的原始地图,为了全屏会放大10倍至320px,真实米数为320/10=32m
 *  px / scale = m
 */
function widget() {}

widget.prototype = {
  scaleRule: function (scale) {
    var grade = [200, 100, 75, 50, 40, 30, 20, 10, 5, 1, 0.5],
      d = 36 / scale, //表示36px对应地图真实长度(m)
      num = 0
    // 比对合适级别
    for (var i = 0, n = grade.length; i < n; i++) {
      if (d > grade[0]) {
        num = grade[0]
        break
      }
      if (d < grade[i] && d > grade[i + 1]) {
        num = grade[i]
        break
      }
      if (d < grade[n - 1]) {
        num = grade[n - 1]
        break
      }
    }
    // 级别长度(m) * scale = 比例尺长度(px)
    $('.map_scaleCtrl').width(num * scale)
    $('.map_scaleCtrl .text').text(num + '米')
  },
  // 组件位置排版-标尺、跟随
  show: function (bottom, isShow) {
    var flag = Mloc.locObj
    isShow = isShow == undefined ? true : false
    if (flag && isShow) {
      $('#mapLocal')
        .css({ left: '10px', bottom: bottom + 10 })
        .show()
      $('.map_scaleCtrl').css({ left: '60px', bottom: bottom + 20 })
    } else {
      $('#mapLocal').hide()
      $('.map_scaleCtrl').css({ left: '10px', bottom: bottom + 20 })
    }
  },
  // 左上角指南针 d.data.heading
  compass: function (v) {
    $('.icon-compass i').css({ transform: 'rotate(' + 0 + 'deg)' })
  },
  // 地图展示区域
  mapArea: function (top, bottom) {
    if (!top) {
      top = 0
    }
    if (!bottom) {
      bottom = 0
    }
    $('#svgFrame').css({ top: top, bottom: bottom })
    // 组件区域同步
    $('.map-widget').css({ top: top, bottom: bottom }).show()
  },
  // 蓝牙定位按钮
  showMarkCar: function () {
    var flag = Mloc.locObj
    if (flag) {
      $('.markAgain').show()
    }
  },
  dialog: function (str, json) {
    return new $.Zebra_Dialog(str, json)
  },
}

// 初始化地图组件
var widgets = new widget()

// 地图放缩时标尺变化
$(window).bind('transform', function (event, type, map) {
  if (type == 'transformend') {
    widgets.scaleRule(map.scale)
  }
})

// 地图加载罗盘数据
$(window).bind('mapdata', function (event, svg, info, fid) {
  widgets.compass(info.data.heading)
}) // 商铺文本
function shopName(opt) {
  // this.init(opt.res)
  // 文本变化
  var _this = this
  $(window).bind('transform', function (event, type, map) {
    if (type == 'drag') {
      var last_visibleTxt = _this.visiblenodes || []
      for (var i = 0, n = last_visibleTxt.length; i < n; i++) {
        var vmid = last_visibleTxt[i][0],
          _pos = map.id_calcPos(vmid)
        $('#m_' + vmid).css({ left: _pos.x, top: _pos.y })
      }
    }
    if (type == 'transformstart') {
      // 变化前全部元素隐藏
      $('#g_txt').html('')
    }

    if (type == 'dragend' || type == 'transformend') {
      // 搜集视口内 商铺,设备id
      _this.shopViewPort(map)
      _this.show(type, map)
    }
  })
}
shopName.prototype = {
  init: function (res) {
    var list = (this.shopList = res.data.floorList[0].bizList)
    this.arrTxt = this.formatArr(list)
  },
  show: function (type, map) {
    // 放缩时,清空上次数据
    if (type == 'transformend') {
      $('#g_txt').html('')
      this.visiblenodes = []
    }
    var scale = map.scale,
      arrTxt = this.arrTxt,
      arr = this.viewportAreaShop,
      visiblenodes = [], // 本次数据
      last_visible = this.visiblenodes, //上一次数据
      new_temp_arrs = [] //新增数据

    // 循环上一次结果,筛选变化的数据, drag 状态下
    if (last_visible && type != 'transformend') {
      for (var i = 0, n = last_visible.length; i < n; i++) {
        var id = last_visible[i][0]
        if (arr.contains(id)) {
          visiblenodes.push(arrTxt[id].slice(0))
          arr.splice(arr.indexOf(id), 1)
        } else {
          $('#m_' + id).remove()
        }
      }
    }

    for (var i = 0, n = arr.length; i < n; i++) {
      var id = arr[i]
      if (!arrTxt[id]) {
        continue
      }

      // 临时数组, 存储变化
      var temp_arr = arrTxt[id].slice(0),
        textWidth = temp_arr[3]
      // 总体默认加上圆点padding,精确比对值
      temp_arr[3] += 12
      // 上移半个汉字,模拟汉字垂直居中
      temp_arr[2] -= 14 / 2 / scale
      // 当ratio非常小,scale=2时,依然很小,故ratio*scale=2,为实际2倍,文字才可能小于铺位尺寸,开放文字居中
      if (scale > 2) {
        var g = $('#' + id)
            .children()
            .first()[0],
          w = g.getBoundingClientRect().width,
          h = g.getBoundingClientRect().height
        // 临时数组, 存储居中偏移参数
        if (w > textWidth + 10) {
          temp_arr[3] = textWidth // 没有圆点时,恢复宽度
          temp_arr[1] -= textWidth / 2 / scale //模拟x坐标居中
          temp_arr[6] = 1
        }
      }
      // false为不覆盖
      if (!map.checkIsCovered('txt', temp_arr, visiblenodes)) {
        visiblenodes.push(temp_arr)
        new_temp_arrs.push(temp_arr)
      }
    }
    this.setText(new_temp_arrs, map)
    this.visiblenodes = visiblenodes
  },
  // 获取视口商户
  shopViewPort: function (MCore) {
    // 循环当前商铺坐标, 保存当前在视口内的商户id
    var _this = this,
      area = MCore.viewPortArea(),
      x1 = area[0],
      y1 = area[1],
      x2 = area[2],
      y2 = area[3],
      arr = [] //初始化视口商铺
    $('._area_merchant,._area_parking').each(function () {
      var x0, y0, id, bbox
      var bbox = MCore.getAreaCenter($(this))
      x0 = bbox.x
      y0 = bbox.y
      if (x1 < x0 && x0 < x2 && y1 < y0 && y0 < y2) {
        arr.push($(this).attr('id'))
      }
    })
    // 视口内 商户,设备id
    this.viewportAreaShop = arr
  },
  // 格式化文本数组 {f11002:[铺位id,中心坐标x,y,文本宽度,商户名称, 类型(车位|商铺)]}
  formatArr: function (list) {
    var _this = this,
      arr = {}
    $.each(list, function (i, item) {
      var mapareaid = item.mapAreaId.replace(/\//g, '-'),
        name = item.name,
        x,
        y,
        _ref
      if ($('#' + mapareaid).length == 0) {
        return true
      }
      _ref = MCore.getAreaCenter($('#' + mapareaid))
      x = _ref.x
      y = _ref.y
      arr[mapareaid] = [mapareaid, x, y, _this.getBytesWidth(name), name, item.bizType]
    })
    return arr
  },
  /* 获取字符串字节数宽度 */
  getBytesWidth: function (str) {
    var span = document.createElement('span'),
      txt = document.createTextNode(str),
      w = 1
    span.appendChild(txt)
    document.body.appendChild(span)
    w = span.offsetWidth
    document.body.removeChild(span)
    return w
  },
  // 插入文本 [铺位id,中心坐标x,y,文本宽度,商户名称,isDot]
  setText: function (arr, map) {
    var html = ''
    for (var i = 0, n = arr.length; i < n; i++) {
      var item = arr[i],
        mapareaid = item[0],
        name = item[4],
        noDot = item[6] || false,
        len = item[3]
      // 重新获取div的商户中心坐标
      var _pos = map.id_calcPos(mapareaid)
      // 判断是否 车位或商铺
      var type = item[5] == 1 ? 'm' : 'p'
      // 无圆点-左偏移一半(居中)
      if (noDot) {
        html +=
          '<span style="left:' +
          _pos.x +
          'px;top:' +
          _pos.y +
          'px;margin-left:-' +
          len / 2 +
          'px" data-type="' +
          type +
          '" id="m_' +
          mapareaid +
          '" class="cls_txt">' +
          name +
          '</span>'
      } else {
        html +=
          '<span style="left:' +
          _pos.x +
          'px;top:' +
          _pos.y +
          'px;" data-type="' +
          type +
          '" id="m_' +
          mapareaid +
          '" class="cls_txt cls_txt_circle">' +
          name +
          '</span>'
      }
    }
    $('#g_txt').append(html)
    $('.cls_txt').addClass('cls_txt1')
  },
  // bizId: 30517, name: "屈臣氏", mapAreaId: "F1S9026", area: "", bizType: 1, dx: 0, dy: 0
  // var sid = MShopName.getAreaInfo('mapAreaId',mid,'bizId')
  getAreaInfo: function (type1, v1, type2) {
    var list = this.shopList
    if (v1 == undefined) {
      return
    }
    for (var i = 0, n = list.length; i < n; i++) {
      if (list[i][type1] == v1) {
        return list[i][type2]
      }
    }
  },
  // 主入口
  posEntrance: function (maid) {
    var x = this.getAreaInfo('mapAreaId', maid, 'dx'),
      y = this.getAreaInfo('mapAreaId', maid, 'dy')
    if (x == 0 || x == undefined) {
      var ref = MCore.getAreaCenter($('#' + maid))
      x = ref.x
      y = ref.y
    }
    return { x: x, y: y }
  },
}

// 初始化商铺停车位信息
var MShopName = new shopName() // 设施
function map_hd() {
  this.init()
}
map_hd.prototype = {
  conf: {
    elevator: '直梯',
    stair: '楼梯',
    escalator: '自动扶梯',
    toilet: '洗手间',
    service: '服务台',
    'a-toilet': '残障人士洗手间',
    motherbaby: '母婴室',
    cashier: '收银台',
    vip: '会员处',
    tailoring: '剪裁处',
    atm: '自动取款机',
    smoking: '吸烟室',
    ask: '问询处',
    exit: '安全出口',
    'husband-nursery': '老公寄存处',
    taxi: '出租车等候',
  },
  init: function () {
    var _this = this
    // 文本变化
    $(window).bind('transform', function (event, type, map) {
      if (type == 'drag') {
        var last_visibleHd = _this.visiblenodes || []
        for (var i = 0, n = last_visibleHd.length; i < n; i++) {
          var item = last_visibleHd[i],
            _pos = map.id_calcPos(item[1], item[2])
          $('#hd_' + item[0]).css({ left: _pos.x, top: _pos.y })
        }
      }
      if (type == 'transformstart') {
        // 变化前全部元素隐藏
        $('#g_hd').empty()
      }

      if (type == 'dragend' || type == 'transformend') {
        // 搜集视口内 商铺,设备id
        _this.shopViewPort(map)
        _this.show(type, map)
      }
    })
  },
  // 设备变化
  show: function (type, map) {
    // 放缩时,清空上次数据
    if (type == 'transformend') {
      $('#g_hd').html('')
      this.visiblenodes = []
    }
    var imagesize = map.opts.imagesize,
      scale = map.scale,
      arrHd = this.arrHd, //所有设备id
      arr = this.viewportAreaHd, //视口内设备id
      visiblenodes = [], // 本次数据
      last_visible = this.visiblenodes || [], //上一次数据
      new_temp_arrs = [] //新增数据

    // 循环上一次结果,筛选变化的数据, drag 状态下
    if (last_visible && type != 'transformend') {
      for (var i = 0, n = last_visible.length; i < n; i++) {
        var id = last_visible[i][0]
        if (arr.contains(id)) {
          visiblenodes.push(arrHd[id].slice(0))
        } else {
          $('#hd_' + id).remove()
        }
      }
    }

    for (var i = 0, n = arr.length; i < n; i++) {
      var id = arr[i]
      // 临时数组, 存储变化
      var temp_arr = arrHd[id].slice(0)

      var g = $('#' + id)
          .children()
          .first()[0],
        w = g.getBoundingClientRect().width,
        h = g.getBoundingClientRect().height

      // 高亮条件下,提取指定设备类型
      if (this.lastHD && temp_arr[3] == this.lastHD) {
        temp_arr[4] = 1
        new_temp_arrs.push(temp_arr)
      }

      // false为不覆盖
      if (!map.checkIsCovered('hd', temp_arr, visiblenodes) && w > imagesize + 10 && h > imagesize + 10 && temp_arr[0] != this.lastHD) {
        visiblenodes.push(temp_arr)
        new_temp_arrs.push(temp_arr)
      }
    }
    this.add(new_temp_arrs, map)
    this.visiblenodes = visiblenodes
  },
  // 插入设备
  add: function (arr, map) {
    var fragment = document.createDocumentFragment() //创建文档片段
    var pack = document.querySelector('#g_hd')
    var imagesize = map.opts.imagesize,
      scale = map.scale
    for (var i = 0, n = arr.length; i < n; i++) {
      var item = arr[i],
        id = item[0],
        name = item[3],
        w = (h = imagesize),
        x = item[1],
        y = item[2],
        suffix = item[4] ? '_h' : '',
        src = map.imgDir + 'icon_' + name + suffix + '.png'

      // 比率在3倍的时候, 设备和铺位大小接近
      if (scale < 3) {
        // 随着scale大小变化, ratio/3为初始值
        w = h = (imagesize / 3) * scale
      }

      // 重新获取div的商户中心坐标
      var _pos = map.id_calcPos(x, y)
      var ele = this.createIconV1(_pos.x, _pos.y, 'icon-' + name)
      ele.setAttribute('id', 'hd_' + id)
      ele.setAttribute('alt', name)
      fragment.appendChild(ele)
    }
    if (!pack) {
      var g_hd = document.createElement('div')
      g_hd.setAttribute('id', 'g_hd')
      g_hd.appendChild(fragment)
      $('#svgFrame')[0].appendChild(g_hd)
    } else {
      pack.appendChild(fragment)
    }
  },
  // 格式化设备id {icon1:[x,y,name]}
  formatJson: function () {
    var icons = (this.eles = this.getEles()),
      _ref,
      name,
      arr = {}
    for (var i = 0, n = icons.length; i < n; i++) {
      var icon = icons[i]
      // 统一设置设备铺位id
      icon.setAttribute('id', 'icon' + i)

      name = icon.getAttribute('class').substring(6)
      _ref = MCore.getAreaCenter($(icon))
      arr['icon' + i] = [i, _ref.x, _ref.y, name]
    }
    this.arrHd = arr
  },
  // 设备对象
  getEles: function () {
    var arr = Object.keys(this.conf),
      $obj = $([])
    for (var i = 0; i < arr.length; i++) {
      $obj = $obj.add('._area_' + arr[i])
    }
    return $obj
  },
  isFacility: function (s) {
    var arr = Object.keys(this.conf)
    return arr.indexOf(s) > -1 ? s : null
  },
  // 获取视口商户
  shopViewPort: function (MCore) {
    // 循环当前商铺坐标, 保存当前在视口内的商户id
    var _this = this,
      area = MCore.viewPortArea(),
      x1 = area[0],
      y1 = area[1],
      x2 = area[2],
      y2 = area[3],
      arr = []
    this.eles.each(function () {
      var x0, y0, id, bbox
      var bbox = MCore.getAreaCenter($(this))
      x0 = bbox.x
      y0 = bbox.y
      if (x1 < x0 && x0 < x2 && y1 < y0 && y0 < y2) {
        arr.push($(this).attr('id'))
      }
    })

    // 视口内 商户,设备id
    this.viewportAreaHd = arr
  },
  // iconfont
  createIconV1: function (x, y, cls) {
    var ele = document.createElement('span')
    ele.setAttribute('class', 'iconfont ' + cls)
    ele.style.left = x + 'px'
    ele.style.top = y + 'px'
    return ele
  },
}

// 初始化公共设施
var MHd = new map_hd()
/* 地图交互模式
 *
 * 1.搜索结果展示mapsear_1
 * searchType=0&searchVal=escalator
 * 0公共设施|自动扶梯  1优惠信息  2关键字  3商铺(单个店铺sid)
 *
 * 优惠接口和 商铺接口 数据不统一 需要shim
 *
 *
 * 2.临时结果展示mapsear_2
 * 可点击查看其它商铺信息
 *
 * 如果点击的商铺正好是结果中,切换结果展示
 *
 */
function act_shop() {}

act_shop.prototype = {
  id: 0,
  markArr: {},
  markAlone: {},
  render: function (para) {
    var d = {
      searchType: para.searchType != undefined ? para.searchType : '',
      searchVal: para.searchVal != undefined ? para.searchVal : '',
    }
    var fid = para.fid != undefined ? para.fid : 0
    d.fname = MFloor.getFloorItem(fid, 'Name')
    d.fid = fid
    var html = new EJS({ url: tpl_root + 'shop.ejs' }).render({ d: d })
    $('.wrap').html(html)
    $('#svgFrame').show()
    widgets.mapArea(0, 0)
    widgets.show(0)
    Mloc.follow = true
    // 取地图数据
    MData.get(fid)
  },
  sear: function () {
    var _this = this,
      type = parseInt(pg_para.searchType),
      fid = pg_para.fid,
      val = pg_para.searchVal
    this.destroy()
    if (!isNaN(type)) {
      switch (type) {
        case 0: // 公共设施
          this.hd()
          break
        case 1: // 惠
          promotion.getPromotionList(fid, function (d) {
            _this.shop_base(d, 1)
          })
          break
        case 2: // 关键字
          //this.shop_base(result,2);
          break
        case 3: // 单个店铺sid
          var sid = val
          if (!sid) {
            location.href = '/Shop/p0?_mid=' + _mid
          }

          this.getShopInfo(sid, function (d) {
            _this.shop_base([d], 3)
          })
          break
      }
    }
  },
  // 商户操作
  act: function (e) {
    var tar = e.target,
      nodeName = tar.nodeName.toLowerCase(),
      parEle = tar.parentNode,
      cls = parEle.getAttribute('class'),
      g,
      result,
      id
    // 商铺g区域
    if ((g = $(tar).closest('._area_merchant')).length) {
      id = g.attr('id')
      this.shop_alone_pos(id)
      return false
    }
    // 停车场g区域
    if ((g = $(tar).closest('._area_parking')).length) {
      id = g.attr('id')
      this.park_alone_pos(id)
      return false
    }
    // 设施g区域
    if (cls && (result = MHd.isFacility(cls.replace('_area_', ''))) != null) {
      g = $(tar).closest('._area_' + result)
      id = g.attr('id')
      this.hd_alone_pos(id, result)
      return false
    }

    // 商铺信息禁止操作
    if ($(tar).closest('.shop_info_inner').length) {
      return false
    }
    this.closeAlonePos()
  },
  // 临时商铺标注
  shop_alone_pos: function (mid) {
    var _this = this,
      sid = MShopName.getAreaInfo('mapAreaId', mid, 'bizId'),
      str_div = ''
    // 判断是否已是搜索标注区域
    if (mid in this.markArr) {
      $('#' + this.markArr[mid].id).click()
      return false
    }
    // 没有数据, !sid表示未落位
    if (!$('#' + mid).length || !sid) {
      return false
    }
    this.getShopInfo(sid, function (d) {
      //d=JSON.parse(d);
      $.extend(d, { mid: mid, idx: null })
      str_div = _this.createShopPanel(d, 3)
      _this.alone_pos(mid, str_div)
    })
  },
  // 临时公共设施标注
  hd_alone_pos: function (mid, v) {
    var _this = this,
      str_div = '',
      name = MHd.conf[v]
    // 判断是否已是搜索标注区域
    if (mid in this.markArr) {
      $('#' + this.markArr[mid].id).click()
      return false
    }
    str_div = this.createHdPanel(mid, 'abc', v, '', name)
    this.alone_pos(mid, str_div)
  },
  // 停车场
  park_alone_pos: function (maid) {
    var _this = this,
      sid = MShopName.getAreaInfo('mapAreaId', maid, 'bizId'),
      str_div = ''
    // 判断是否已是搜索标注区域
    if (maid in this.markArr) {
      $('#' + this.markArr[maid].id).click()
      return false
    }
    // 没有数据, !sid表示未落位
    if (!$('#' + maid).length || !sid) {
      return false
    }
    str_div = this.createParkPanel(maid)
    this.alone_pos(maid, str_div)
  },
  // 临时标注方法
  alone_pos: function (mid, str_div) {
    var cxy = MCore.getAreaCenter($('#' + mid)),
      _pos = MCore.id_calcPos(mid)
    //当前id等于mid时,就保持现状
    if ($('#abc').length) {
      var id = $('#abc').data('id')
      if (id == mid) {
        return false
      }
      $('#abc').remove()
    }
    var str_icon =
      '<div id="abc" data-id="' + mid + '" class="map_marker map_marker_dfl" style="top:' + (_pos.y - 29) + 'px;left:' + (_pos.x - 11) + 'px;"></div>'
    $('#searMark').append(str_icon)

    $('#mapsear_1').hide()
    $('#mapsear_2').html(str_div)
    $('#mapsear_2').show()
    this.markAlone = { id: 'abc', x: cxy.x, y: cxy.y }
  },
  closeAlonePos: function () {
    $('#abc').remove()
    $('#mapsear_1').hide()
    $('#mapsear_2 .inner').html('')
    $('#mapsear_2').hide()
    this.markAlone = null
  },
  // 获取信息
  getShopInfo: function (sid, callback) {
    var ajax = $.ajax({
      url: '/' + mallId + '/shop/DetailData',
      data: { shopId: sid },
      success: function (res) {
        if (!res.success) {
          return false
        }
        var info = eval('(' + res.entity + ')').d
        callback(info)
      },
    })
  },
  // 清除搜索标注及面板
  destroy: function () {
    // 移除搜索mark
    this.markArr = {}
    //this.mySwiper && this.mySwiper.destroy();
  },
  // 搜索标注自增id
  getId: function () {
    this.id = this.id + 1
    return 'sear_mark_num' + this.id
  },
  // 搜索商铺面板
  createShopPanel: function (d, type) {
    var card = '',
      ref = MShopName.posEntrance(d.mid),
      fid,
      fn,
      name,
      link,
      pn,
      dn,
      pn,
      src
    // 优惠商铺面板
    if (type == 1) {
      card += '<span class="shoptype shoptype2">惠</span>'
      fid = pg_para.fid
      fn = d.fn
      name = d.sn
      sid = d.sid
      src = util.formatImgUrl(d.sl, 200, 200)
      dn = d.dn
      pn = d.pn
    } else {
      if (d.vip) {
        //是否已设置会员卡
        card += '<i class="icon_sp1 s-icon1"></i>'
      }
      if (d.hg) {
        //是否有团购
        card += '<span class="shoptype shoptype1">团</span>'
      }
      if (d.hp) {
        //是否有促销(普通 or限时)
        card += '<span class="shoptype shoptype2">惠</span>'
      }
      fid = d.fid
      sid = d.id
      fn = d.f
      name = d.n
      src = util.formatImgUrl(d.logo, 200, 200)

      dn = d.dn
      pn = d.cn
    }

    var href = '#p=p2&ex=' + ref.x + '&ey=' + ref.y + '&efid=' + fid + '&ename=' + escape(name),
      link
    if (mallId > 10000) {
      link = $SiteDomain_Standard_WebSite + mallId + '/shop/detail?id=' + sid
    } else {
      link = $SiteDomain_Project_WebSite + 'shop/detail?_mid=' + mallId + '&shopId=' + sid
    }

    // 为了历史记录 修改url fid
    var rp = ''
    if (pg_para.searchVal == undefined) {
      rp = '#p=p1&mode=shop&fid=' + MFloor.fid
    }
    return (
      '<div class="Mitem swiper-slide" data-id="' +
      d.mid +
      '">' +
      '<div class="inner">' +
      '<a class="inforhd" data-type="a" data-href="' +
      link +
      '">' +
      '<img src="' +
      src +
      '" class="shoppic">' +
      '<div class="con">' +
      '<div class="tit">' +
      '<h4>' +
      (d.idx ? d.idx + '. ' : '') +
      name +
      '</h4>' +
      card +
      '</div>' +
      '<p class="addr ellipsis">' +
      pn +
      ' ' +
      fn +
      ' ' +
      dn +
      '</p>' +
      '</div>' +
      '<i class="arrow-r"></i>' +
      '</a>' +
      '<div class="inforbd" data-type="linkTo" data-href="' +
      href +
      '" data-replace-href=' +
      rp +
      '><i class="s_map icon-dist"></i>到这里</div>' +
      '</div>' +
      '</div>'
    )
  },
  // 搜索设施面板
  createHdPanel: function (mid, id, v, num, name) {
    var ref = MCore.getAreaCenter($('#' + mid))
    var href = '#p=p2&ex=' + ref.x + '&ey=' + ref.y + '&efid=' + pg_para.fid + '&ename=' + escape(name)
    var rp = ''
    if (pg_para.searchVal == undefined) {
      rp = '#p=p1&mode=shop&fid=' + MFloor.fid
    }
    return (
      '<div class="Mitem swiper-slide" data-id="' +
      mid +
      '">' +
      '<div class="inner">' +
      '<div class="inforhd">' +
      '<div class="con">' +
      '<div class="tit">' +
      '<img src="' +
      MCore.opts.imgDir +
      '/icon_' +
      v +
      '_h.png" width="20px"> ' +
      '<h4>' +
      (num ? num + '. ' : '') +
      name +
      '</h4>' +
      '</div>' +
      '</div>' +
      '</div>' +
      '<div class="inforbd" data-type="linkTo" data-href="' +
      href +
      '" data-replace-href=' +
      rp +
      '><i class="s_map icon-dist"></i>到这里</div>' +
      '</div>' +
      '</div>'
    )
  },
  // 搜索设施面板
  createParkPanel: function (maid) {
    var ref = MShopName.posEntrance(maid)
    var name = MShopName.getAreaInfo('mapAreaId', maid, 'name')
    var href = '#p=p2&ex=' + ref.x + '&ey=' + ref.y + '&efid=' + pg_para.fid + '&ename=' + escape(name)
    var rp = ''
    if (pg_para.searchVal == undefined) {
      rp = '#p=p1&mode=shop&fid=' + MFloor.fid
    }
    return (
      '<div class="Mitem swiper-slide" data-id="' +
      maid +
      '">' +
      '<div class="inner">' +
      '<div class="inforhd">' +
      '<div class="con">' +
      '<div class="tit">' +
      '<img src="' +
      MCore.opts.imgDir +
      '/ic_park_locpark.png" width="20px"> ' +
      '<h4>' +
      name +
      '</h4>' +
      '</div>' +
      '</div>' +
      '</div>' +
      '<div class="inforbd" data-type="linkTo" data-href="' +
      href +
      '" data-replace-href=' +
      rp +
      '><i class="s_map icon-dist"></i>到这里</div>' +
      '</div>' +
      '</div>'
    )
  },
  // 搜索标注icon
  createMark: function (mid, id, idx, x, y, num) {
    return (
      '<div id="' +
      id +
      '" data-id="' +
      mid +
      '" data-idx="' +
      idx +
      '" class="map_marker map_marker11' +
      (idx == 0 ? ' cur' : '') +
      '" style="top:' +
      (y - 29) +
      'px;left:' +
      (x - 11) +
      'px;">' +
      num +
      '</div>'
    )
  },
  // 搜索公共设施标注
  hd: function () {
    var _this = this,
      v = pg_para.searchVal,
      name = MHd.conf[v],
      str_icon = '',
      str_div = ''
    $('._area_' + v).each(function (idx) {
      var mid = $(this).attr('id'), // icon1
        cxy = MCore.getAreaCenter($(this)),
        _pos = MCore.id_calcPos(mid),
        id = _this.getId(),
        num = idx + 1

      str_icon += _this.createMark(mid, id, idx, _pos.x, _pos.y, num)
      str_div += _this.createHdPanel(mid, id, v, num, name)

      // 保存mark数据
      _this.markArr[mid] = {
        x: cxy.x,
        y: cxy.y,
        id: id,
      }
    })
    $('.ipt_sear').html(name)
    this.list_pos(str_div, str_icon)
  },
  // 滑动列表
  list_pos: function (str_div, str_icon) {
    var _this = this
    $('#mapsear_1 .swiper-wrapper').html(str_div)
    if (str_div != '') {
      $('#mapsear_1').show()
    } else {
      $('#mapsear_1').hide()
    }
    $('#searMark').html(str_icon)

    this.mySwiper && this.mySwiper.destroy()
    var swiper = (this.mySwiper = new Swiper('.swiper-container', {
      slidesPerView: 1.1,
      centeredSlides: true,
      onSlideChangeEnd: function (obj) {
        var idx = obj.activeIndex,
          id = $(obj.slides[idx]).data('id')
        _this.mark_focus(id)
      },
    }))
  },
  // 搜索店铺列表
  shop_base: function (data, type) {
    var _this = this,
      str_icon = '',
      str_div = ''
    for (var i = 0, n = data.length; i < n; i++) {
      var item = data[i]
      if (type != 1) {
        var mid = MShopName.getAreaInfo('bizId', item.id, 'mapAreaId')
      } else {
        var mid = MShopName.getAreaInfo('bizId', item.sid, 'mapAreaId')
      }
      // 没有数据
      if (!mid || $('#' + mid).length == 0) {
        continue
      }

      var cxy = MCore.getAreaCenter($('#' + mid)),
        _pos = MCore.id_calcPos(mid),
        id = _this.getId(),
        num = i + 1

      str_icon += _this.createMark(mid, id, i, _pos.x, _pos.y, num)
      item.mid = mid
      item.idx = num
      str_div += this.createShopPanel(item, type)

      // 保存mark数据
      this.markArr[mid] = {
        x: cxy.x,
        y: cxy.y,
        id: id,
      }
    }
    if (type == 1) {
      $('.ipt_sear').html('优惠信息')
    }
    if (type == 3) {
      $('.ipt_sear').html(data[0].n)
    }
    this.list_pos(str_div, str_icon)
  },
  // 标注跟随地图位移
  mark_move: function () {
    var _this = this,
      list = this.markArr
    // 列表
    for (var i in list) {
      fn(list[i])
    }
    // 临时
    fn(this.markAlone)
    function fn(item) {
      if (!item) {
        return false
      }
      var id = item.id,
        x = item.x,
        y = item.y,
        pos = MCore.id_calcPos(x, y)
      $('#' + id).css({ left: pos.x - 11, top: pos.y - 29 })
    }
  },
  // 搜索标注绑定信息面板
  mark_focus: function (mid) {
    var ele = this.markArr[mid],
      id = ele.id,
      x = ele.x,
      y = ele.y,
      area = MCore.viewPortArea(),
      x1 = area[0],
      y1 = area[1],
      x2 = area[2],
      y2 = area[3]
    $('#searMark .cur').removeClass('cur')
    $('#' + id).addClass('cur')

    // 判断是否在视口范围,不在的话自动移至视口内
    if (!(x1 < x && x < x2 && y1 < y && y < y2)) {
      MCore.getPointCenter(null, x, y)
    }
  },
}
var Mact_shop = new act_shop()

// 点击标注
$(document).on('click', '.map_marker', function (e) {
  if (pg_para.mode != 'shop') {
    return
  }
  var id = $(this).data('id')
  if ($(this).is('#abc')) {
    return false
  } else {
    var idx = $(this).data('idx')
    Mact_shop.mark_focus(id)
    Mact_shop.mySwiper.slideTo(idx, 1000, false)
    Mact_shop.closeAlonePos()
    $('#mapsear_1').show()
  }
})
// 清除搜索结果
$(document).on('click', '#searchDel', function (e) {
  $(this).data('replace-href', '#p=p1&mode=shop&fid=' + MFloor.fid)
  $('.mapInfor').hide()
  $('#searMark').empty()
  $('.ipt_sear').addClass('ipt_sear_default').html('搜店名、查设施、找优惠')
  $('#searchDel').hide()
})
// 去搜索
$(document).on('click', '#lk_global_sear', function (e) {
  $(this).data('href', '#p=p3&fid=' + MFloor.fid)
})

// 地图放缩
$(window).bind('transform', function (event, type, map) {
  Mact_shop && Mact_shop.mark_move()
})

// 新楼层
$(window).bind('mapdata', function (event) {
  if (pg_para.mode == 'shop') {
    Mact_shop.sear()
  }
})

// 单击地图
$('#svgFrame').bind('click', function (e) {
  var mode = pg_para.mode
  var parkfn = pg_para.parkfn
  if (parkfn) {
    MPark.modePark(e)
  }
  if (mode == 'shop') {
    Mact_shop.act(e)
  }
  if (mode == 'point') {
    MPick.modePoint(e)
  }
  e.stopPropagation()
})

// 切换楼层
$('.wrap').on('click', '#changeFloor', function (e) {
  $('#floorPanel').mobiscroll('show')
})
/*
 * 注意：
 * 停车场默认不启动定位功能
 * 假如我的位置在商铺楼层，提示不能进入非停车场楼层
 *
 * 步骤：
 * 1
 * 默认启动蓝牙记车功能
 *
 * 2
 * 无结果，进入默认停车场楼层
 * 有结果，进入指定停车场楼层
 *
 *
 * markcar 记车（记车和结果展示两块）
 * 默认蓝牙自动记车
 *
 * 通过cookie（mapCarId > mapareaid，mapCarFid > 楼层） 查看是否有记录信息
 * 有记录 > 车位信息
 * 无记录 > 自动蓝牙 或 手动记录
 *
 * findcar 寻车
 *
 * 车位红绿灯功能（地图加载完）
 *
 */
function mpark(mallId) {
  // 红绿灯url
  this.emptySpace_url = '/' + mallId + '/Shop/GetEmptySpaceList'
  this.mapClickEnable = true
}
mpark.prototype = {
  render: function (para) {
    this.para = para
    // 读取cookie
    var fid = para.fid || getCookie('mapCarFid') || MFloor.defaultParkFid
    var maid = para.maid || getCookie('mapCarId')
    // 车位名
    var name = para.name || getCookie('mapCarName') || ''
    var parkfn = para.parkfn
    // 记车
    if (parkfn == 'markcar') {
      this.pg_mark(fid, maid, name)
    }
    // 寻车
    if (parkfn == 'findcar') {
      this.pg_find(fid, maid, name, para)
    }
  },
  pg_mark: function (fid, maid, name) {
    var d = {}
    fid = fid != '' ? fid : MFloor.defaultParkFid
    d.fname = MFloor.getFloorItem(fid, 'Name')
    var html = new EJS({ url: tpl_root + 'park_mark.ejs' }).render({ d: d })
    $('.wrap').html(html)
    $('#svgFrame').show()

    widgets.mapArea(56, 0)
    widgets.show(0)

    // 搜索车位
    this.parkSearch()

    if (maid == '') {
      this.mark()
    } else {
      this.markSuc(fid, maid, name)
    }
  },
  pg_find: function (fid, maid, name, para) {
    var d = {
      maid: maid,
      name: name,
    }
    d.fname = MFloor.getFloorItem(fid, 'Name')
    d.plateNo = para.plateNo && unescape(para.plateNo)
    d.payurl = para.payurl || ''
    var html = new EJS({ url: tpl_root + 'park_find.ejs' }).render({ d: d })
    $('.wrap').html(html)
    $('#svgFrame').show()
    if (d.payurl == '') {
      $('#park_pay').hide()
    }

    var bottom = 0
    // 无记录
    if (!maid) {
      // 搜索车位
      this.parkSearch()
      this.findManual()
    } else {
      this.findSuc(fid, maid, name, para)
      bottom = $('.tools-button-wrapper').height()
    }
    // 加载svg
    widgets.mapArea(56, bottom)
    MData.get(fid)
  },
  // 自动标记
  mark: function () {
    if (!Mloc.locObj || uuid == '') {
      $('.markAgain').hide()
      this.markManual()
      return
    }
    $('#loadingToast .weui_toast_content').html('标记中...')
    $('#loadingToast').show()
    Mloc.markcar()
  },
  // 停车红绿灯状态
  markParking_status: function (fid) {
    var defer = $.Deferred()
    //车位信息
    $.ajax({
      type: 'POST',
      data: { floorID: fid },
      url: this.emptySpace_url,
      success: function (res) {
        defer.resolve(res)
      },
    })
    // 返回promise对象
    return defer.promise()
  },
  modePark: function (e) {
    var tar = e.target,
      nodeName = tar.nodeName.toLowerCase(),
      parEle = tar.parentNode,
      parNodeName = parEle.nodeName.toLowerCase(),
      cls = parEle.getAttribute('class'),
      id,
      type

    // 店铺名称文本
    if ($(tar).closest('#g_txt').length) {
      type = $(tar).data('type')
      id = tar.getAttribute('id').replace('m_', '')
      if (type == 'p') {
        this.markPark(id)
      }
      return false
    }
    // 商铺g区域
    if (cls && cls.indexOf('parking') > -1) {
      id = parEle.id
      this.markPark(id)
      return false
    }
  },
  // 点击地图选车位
  markPark: function (maid) {
    var _this = this,
      $area = $('#' + maid)
    var parkfn = this.para.parkfn
    if (this.id_markPark == maid) {
      return false
    }
    //$area.hasClass('parking_disable') 已停车 此条件成立,可继续停车
    // 铺位不存在|商铺 禁用, 不再记住车位
    if (!$area.length || $area.hasClass('_area_merchant') || !this.mapClickEnable) {
      return false
    }

    if (parkfn == 'findcar') {
      this.markPosEnd(maid)
    }
    this.markfn(maid)
  },
  // 进入地图导航-终点选点
  markPosEnd: function (maid) {
    var _ref = MCore.getAreaCenter($('#' + maid)),
      name = MShopName.getAreaInfo('mapAreaId', maid, 'name'),
      href = '#p=p2&ex=' + _ref.x + '&ey=' + _ref.y + '&efid=' + MFloor.fid + '&ename=' + name
    $('#mark_park').attr('data-href', href)
    $('#mark_park').addClass('active')
  },
  // 标记
  markfn: function (maid) {
    var name = MShopName.getAreaInfo('mapAreaId', maid, 'name')
    // 清除原有记录
    this.resetSearBtn()
    $('#' + maid).addClass('g_mark')
    $('#plateSearch').val(name)
    $('#mark_park').addClass('active').data({ maid: maid, name: name, fid: MFloor.fid })
    $('.parkSearchBox').hide()
    // 不在区域内 居中显示
    if (!MShopName.viewportAreaShop.contains(maid)) {
      var cxy = MCore.getAreaCenter($('#' + maid))
      MCore.getPointCenter(null, cxy.x, cxy.y)
    }

    this.createFlag(maid)
    this.id_markPark = maid
  },
  // 手动记车位面板
  markManual: function () {
    $('#loadingToast').hide()

    // 取地图数据
    MData.get(MFloor.defaultParkFid)

    var t
    t = $('.hd_nav_findpark').height()
    $('.parkSearchBox').css('top', t + 2)

    // 显示定位
    widgets.show(0)

    // 关闭蓝牙标记, 以免覆盖后期手动选点的结果
    // this.processEnable = false;
  },
  findManual: function () {
    var t
    t = $('.hd_nav_findpark').height()
    $('.parkSearchBox').css('top', t + 2)
    $('.tools-button-wrapper').hide()
    widgets.show(0)
  },
  // 记住成功
  markSuc: function (fid, maid, name) {
    // 关闭loading
    $('#loadingToast').hide()
    var fname = MFloor.getFloorItem(fid, 'Name')
    $('#markCar_floor').html(fname)
    $('#markCar_NO').html(name)

    $('#changeFloor').html(fname)
    // 面板
    $('#parkFail').hide()
    $('#parkSuc').show()
    $('#tip_markfail').hide()
    $('#tip_marksuc').show()

    $('.markAgain').hide()

    // map不可点
    this.mapClickEnable = false
    // 隐藏定位
    widgets.show(0, false)
    this.id_markPark = maid
    // 取地图数据
    MData.get(fid)

    setCookie('mapCarId', maid, 1)
    setCookie('mapCarFid', fid, 1)
    setCookie('mapCarName', name, 1)
  },
  // 找车成功
  findSuc: function (fid, maid, name, para) {
    $('.f_num').hide()
    // 面板
    $('#parkFail').hide()
    $('#parkSuc').show()

    $('.tools-button-wrapper').show()

    // map不可点
    this.mapClickEnable = false
    // 隐藏
    widgets.show(0, false)
    this.id_markPark = maid
  },
  // 重置按钮状态
  resetSearBtn: function () {
    var maid = this.id_markPark
    if (maid) {
      $('#' + maid).removeClass('g_mark')
      $('#g_markcar').remove()
      $('#mark_park').removeClass('active')
    }
  },
  // 重置结果
  resetResult: function () {
    this.resetSearBtn()
    $('#plateSearch').val('')
    $('#icon_carmark').hide()
    this.id_markPark = null
    setCookie('mapCarId', '', 0)
    setCookie('mapCarFid', '', 0)
    setCookie('mapCarName', '', 0)
  },
  // type 设施(icon)或铺位(空)
  createFlag: function (maid, type) {
    var _pos = MCore.id_calcPos(maid)
    if ($('#icon_carmark').length == 0) {
      var ele = MCore.createIconImg(_pos.x, _pos.y, MCore.opts.imgDir + 'iconfont-dituhongse.png')
      ele.setAttribute('id', 'icon_carmark')
      ele.width = 26
      $('#svgFrame').append(ele)
    } else {
      $('#icon_carmark').css({ left: _pos.x, top: _pos.y }).show()
    }
    $('#icon_carmark').data('maid', maid)
  },
  parkSearch: function () {
    // 搜索框
    var temp_v = '',
      _this = this
    $('#plateSearch').bind('input propertychange', function () {
      var v = $.trim($(this).val())
      if (temp_v == v) {
        return false
      } else {
        temp_v = v
      }
      if (v != '') {
        get(v)
      } else {
        clear()
      }
      _this.resetSearBtn()
    })
    function get(v) {
      var d = MShopName.shopList
        .filter(function (item) {
          // 真实存在maid  兼容大小写v
          var mid = item.mapAreaId
          return $('#' + mid).length && (item.name.indexOf(v) > -1 || item.name.indexOf(v.toUpperCase()) > -1)
        })
        .slice(0, 5)
      var html = '<ul>'
      for (var i = 0, n = d.length; i < n; i++) {
        var item = d[i]
        html += '<li sid="' + item.bizId + '" maid="' + item.mapAreaId + '">' + item.name + '</li>'
      }
      html += '</ul>'
      $('.parkSearchBox').html(html).show()
    }
    function clear() {
      $('.parkSearchBox').hide()
      $('#icon_carmark').remove()
    }
  },
  zoom: function () {
    var ele = $('#icon_carmark')
    if (ele.length) {
      var maid = ele.data('maid')
      var _pos = MCore.id_calcPos(maid)
      $('#icon_carmark').css({ left: _pos.x, top: _pos.y })
    }
  },
  changeFloor: function () {
    $('#icon_carmark').remove()
    $('#plateSearch').val('')
    $('#mark_park').removeClass('active')
  },
  // 停车场跟随
  actFollow: function () {
    if (this.para.parkfn) {
      // 非停车场楼层
      if (!MFloor.isHavePark(Mloc.Mloc_last.fid)) {
        // console.log('非停车场')
        return false
      }
    }
  },
}
var MPark = new mpark(mallId)

// 记住车位
$(document).on('click', '#mark_park', function (e) {
  if (!$(this).hasClass('active') || pg_para.parkfn == 'findcar') {
    return
  }
  var maid = $(this).data('maid'),
    name = $(this).data('name'),
    fid = $(this).data('fid')

  MPark.markSuc(fid, maid, name)
})

// 蓝牙再次标记
$(document).on('click', '.markAgain', function (e) {
  MPark.resetResult()
  MPark.mark()
})
// 返回重新标记
$(document).on('click', '.markRepair', function (e) {
  ui_ctrl.mcConfirm('重新标记将清除原有记录', '提示', suc)
  function suc() {
    MPark.resetResult()
    $('#parkFail').show()
    $('#parkSuc').hide()
    // 显示跟随
    widgets.show(0)
    // 显示蓝牙记车
    widgets.showMarkCar()

    MPark.mapClickEnable = true
  }
})

// 搜索标记
$(document).on('click', '.parkSearchBox li', function (e) {
  var parkfn = pg_para.parkfn
  var maid = $(this).attr('maid')
  $('.parkSearchBox').hide()
  if (parkfn == 'findcar') {
    MPark.markPosEnd(maid)
  }
  MPark.markfn(maid)
})

// 定义响应
$(window).bind('mapdata', function (event, svg, info, fid) {
  var parkfn = pg_para.parkfn
  // 停车场
  if (parkfn) {
    // 记车
    if (parkfn == 'markcar') {
      // 监听标注显示
      var maid = MPark.id_markPark
      if (maid) {
        var ele = $('#' + MPark.id_markPark)
        if (ele.length) {
          // 创建标注
          MPark.markfn(maid)
        } else {
          // 切换楼层时 重置结果
          MPark.resetResult()
        }
      }
    }
    // 寻车
    if (parkfn == 'findcar') {
      var maid = pg_para.maid || MPark.id_markPark
      if (maid) {
        var ele = $('#' + MPark.id_markPark)
        if (ele.length == 0) {
          // 切换楼层时 重置结果
          MPark.resetResult()
          return
        }
        var name = MShopName.getAreaInfo('mapAreaId', maid, 'name')
        // 导航链接
        var _ref = MCore.getAreaCenter($('#' + maid)),
          href = '#p=p2&ex=' + _ref.x + '&ey=' + _ref.y + '&efid=' + fid + '&ename=' + name
        $('#park_go').attr('data-href', href)
        // 创建标注
        MPark.markfn(maid)
      }
    }

    // 红绿灯
    MPark.markParking_status(fid).then(
      function (res) {
        res = eval('(' + res + ')')
        var dataCarList = res
        if (!dataCarList) {
          return false
        }
        $('._area_parking').removeClass('parking_disable')
        for (var i = 0, n = dataCarList.length; i < n; i++) {
          var maid = MShopName.getAreaInfo('bizId', dataCarList[i].id, 'mapAreaId')
          if (!maid) {
            return false
          }
          var ele = document.querySelector('#' + maid)
          if (!ele) {
            continue
          }
          ele.setAttribute('class', '_area_parking parking_disable')
        }
      },
      function () {
        // console.log('error')
      }
    )
  }
})

// 结果
$(window).bind('markcar', { _this: MPark }, function (event, res) {
  // {"m":1,"d":{"maid":"B360101","pno":"60101","fid":-3}}
  var _this = event.data._this,
    m = res.m,
    msg = res.msg || '蓝牙记车失败',
    d = res.d || {},
    maid = d.maid,
    pno = d.pno,
    fid = d.fid
  if (m < 0 || maid == undefined) {
    // 失败 切手动
    widgets.dialog(msg, { buttons: false, modal: false, auto_close: 2000 })
    _this.markManual()
  } else {
    _this.markSuc(fid, maid, pno)
  }
})

// 地图放缩
$(window).bind('transform', function (event, type, map) {
  MPark.zoom()
}) // 搜索p3
function map_sear() {}
map_sear.prototype = {
  init: function () {
    // 重置mode
    pg_para.mode = null
    $('#svgFrame').hide()
    // pg_para.page = 'map_sear';
  },
  render: function (para) {
    var d = { fid: para.fid }
    var _this = this
    var html = new EJS({ url: tpl_root + 'search.ejs' }).render({ d: d })
    $('.wrap').html(html)
    this.init()

    // 搜索框
    var temp_v = ''
    $('#global_sear_ipt').bind('input propertychange', function () {
      var v = $.trim($(this).val())
      if (temp_v == v) {
        return false
      } else {
        temp_v = v
      }
      if (v != '') {
        _this.getList(v)
      } else {
        _this.clearSearIpt()
      }
    })
  },
  getList: function (v) {
    var _this = this,
      $box = $('#sear_list'),
      cacheSear = this.cacheSear || []
    for (var i = 0, n = cacheSear.length; i < n; i++) {
      if (cacheSear[i].name == v) {
        $box.find('ul').html(cacheSear[i].d)
        $box.show()
        return false
      }
    }

    $.ajax({
      url: 'SuggestList', //判断验证码
      type: 'post',
      data: {
        keyword: v,
        pageSize: 10,
      },
      success: function (res) {
        var data = JSON.parse(res).d
        var s = Mto_place.createList(data)
        $box.find('ul').html(s)
        $box.show()
        cacheSear.push({ name: v, d: s })
        _this.cacheSear = cacheSear
      },
    })
  },
  // ipt为空时,suggestion变化
  clearSearIpt: function () {
    var $box = $('#sear_list')
    $box.find('ul').html('')
    $box.hide()
    $('#searIptTxt').val('')
  },
  // servicebar
}

var Msear = new map_sear()

$(document).on('click', '.sear_sugg_list li', function (e) {
  var d = $(this).data(),
    id = $(this).data('id'),
    fid = $(this).data('fid'),
    href = ''
  // 暂无数据
  if (id == undefined) {
    return
  }
  href = '#p=p1&mode=shop&fid=' + fid + '&searchType=3&searchVal=' + id
  spa._showContent(href)
})

// 公共设施
$(document).on('click', '.servicebar li', function (e) {
  var v = $(this).attr('v')
  var fid = MFloor.fid
  var href = '#p=p1&mode=shop&fid=' + fid + '&searchType=0&searchVal=' + v
  $(this).attr('data-href', href)
  // $(this).attr('replace-href', '#p=p1&mode=shop&fid=' + fid);
}) // 蓝牙扫描数据
// attenuationFactorN : 3
// bluetoothBrand : "xunxi"
// floor : [
//     [
//         bluetooth_group: [
//             UUID : "FDA50693-A4E2-4FB1-AFCF-C6EB07647825"
//             bluetoothMac : "ff:ff:ff:ff:ff:ff"
//             bluetoothName : "568"
//             major : "10047"
//             minor : "568"
//             rssiThreshold : -80
//             x : 48.074
//             y : 63.905
//         ],
//         floorID: 2,
//         y_length: 214.693,
//     ]
// ]
// groupID : null,
// groupName : null,
// mallID : 42,
// oneMeterRssiA : -72,
// rssiFloorLimit : -80,
// rssiLowerLimit : -90
function locate_bt(mallId) {
  var url = '/' + mallId + '/shop/getbts'
  this.getBts(url)
}
locate_bt.prototype = {
  getBts: function (url) {
    var _this = this
    get(url).then(
      function (data) {
        var d = JSON.parse(data).d
        if (!Object.keys(d).length) {
          return
        }
        $(window).trigger('Btload', [d, _this])
      },
      function () {
        // 错误
      }
    )
    function get(url) {
      // 取商户数据
      var defer = $.Deferred()
      $.ajax({
        url: url,
        success: function (d) {
          defer.resolve(d)
        },
      })
      // 返回promise对象，其实返回
      return defer.promise()
    }
  },
  start: function () {
    var _this = this
    try {
      wx.ready(function () {
        wx.startSearchBeacons({
          complete: function (arg) {
            var msg = arg.errMsg.split(':')[1]
            switch (msg) {
              case 'bluetooth power off':
                widgets.dialog('蓝牙未打开，请在设置中打开', { buttons: false, modal: false, auto_close: 2500 })
                break
              case 'system unsupported':
                widgets.dialog('系统不支持定位', { buttons: false, modal: false, auto_close: 2500 })
                break
            }
          },
        })

        wx.onSearchBeacons({
          complete: function (argv) {
            _this.getLoc(argv.beacons)
          },
        })
      })
    } catch (err) {
      Mloc.locObj = false
    }
  },
  stop: function () {
    try {
      wx.ready(function () {
        wx.stopSearchBeacons()
      })
    } catch (err) {}
  },
  // 取值数组
  arr_loc: [],
  // 取值次数
  loc_times: 0,
  /* 定位
   * 是另一个线程, 跟svg加载是分开的, svg加载过程时不进行定位
   */
  getLoc: function (d) {
    if (!this.bt_data) {
      return
    }
    var list1 = this.arr_loc
    var times = this.loc_times
    // 过滤信号(小于-95 和 重复数据)
    list1 = this.filterRssi(list1, d)

    times += 1
    // 超过三次没有数据
    if (times >= 2 && list1.length == 0) {
      times = 0
      $(window).trigger('loc')
    }
    // 个数大于3 或者 3次过后
    if (list1.length >= 3 || (times >= 2 && list1.length > 0)) {
      // 过滤有效楼层数据
      var filterData = this.filterFloor(list1),
        fid = filterData.fid,
        // x,y
        pos = this.calc(filterData.list)
      times = 0
      list1 = []
      $(window).trigger('loc', [pos, fid, filterData])
    }
    this.arr_loc = list1
    this.loc_times = times
  },
  // 循环每个新数据,重复的不添加, 过滤小于的信号
  filterRssi: function (list1, d) {
    for (var i = 0; i < d.length; i++) {
      if (parseInt(d[i].rssi) < -100 || parseInt(d[i].rssi) > -1) {
        continue
      }
      var temp_arr = this.filterMac(list1, d[i])
      if (temp_arr.length == 0) {
        list1.push(d[i])
      }
    }
    return list1
  },
  // 搜集mac信息
  filterMac: function (arr, obj) {
    return arr.filter(function (item) {
      return item.major == obj.major && item.minor == obj.minor
    })
  },
  // 过滤当前楼层
  filterFloor: function (d) {
    var f = this.bt_data.floor
    /* 过滤第二步,
     * 重组数据,合并同楼层{fid:[{"major":10025}]}
     */
    var list2 = {}
    // ?
    for (var i = 0; i < d.length; i++) {
      for (var j = 0; j < f.length; j++) {
        var fid = f[j].floorID
        // ?
        var a2 = f[j].bluetooth_group.filter(function (item) {
          return item.major == d[i].major && item.minor == d[i].minor
        })
        // 匹配楼层中的蓝牙
        if (a2.length > 0) {
          list2[fid] = list2[fid] || []
          // d[i] 微信数据(信号值), a2后台蓝牙数据, 合并成(x,y,rssi,major,minor)
          a2[0].rssi = d[i].rssi
          list2[fid].push(a2[0])
        }
      }
    }

    // 个数排序(提取最多的楼层)
    // 默认为0个,对比出最大值
    var firstLen = 0
    // 楼层
    var key
    $.each(list2, function (i, item) {
      var n = item.length
      if (firstLen < n) {
        firstLen = n
        key = i
      }
    })
    return { fid: key, list: list2[key] }
  },
  // 核心定位
  calc: function (d) {
    // 没数据退出
    if (d == undefined) {
      return
    }

    // 取最大的4条,先排序再截取
    d = this.rssiSort(d)
    d = d.slice(0, 4)

    var obj = {}
    switch (d.length) {
      case 1:
        obj = { x: d[0].x, y: d[0].y }
        break
      case 2:
        obj = this.two_points(d)
        break
      case 3:
        // 是否为钝角
        var angle = this.getAngle(d)
        if (!angle) {
          d = this.rssiSort(d)
          d = d.slice(0, 2)
          obj = this.two_points(d)
        } else {
          obj = this.more_points(d)
        }
        break
      case 4:
        obj = this.more_points(d)
        break
    }
    return obj
  },
  // 取最大的4条,先排序再截取
  rssiSort: function (d) {
    return d.sort(function (a, b) {
      return parseInt(b.rssi) - parseInt(a.rssi)
    })
  },
  // 获取单层蓝牙
  floorBts: function (fid, d) {
    var obj = {}
    obj = d.filter(function (item) {
      return item.floorID == fid
    })
    return obj[0].bluetooth_group
  },
  // 找最近第3点,先粗略过滤20米内的蓝牙,然后再细算距离
  nearBT: function (p1, p2) {
    var x1 = p1.x,
      y1 = p1.y,
      x2 = p2.x,
      y2 = p2.y
    // 2点间的中心点
    var x = (x1 + x2) / 2,
      y = (y1 + y2) / 2
    // 15米内
    var list = this.floorBts(MFloor.fid, this.bt_data.floor)
    var temp_list = list.sort(function (a, b) {
      var dis1_x = Math.abs(x - a.x),
        dis1_y = Math.abs(y - a.y),
        dis2_x = Math.abs(x - b.x),
        dis2_y = Math.abs(y - b.y),
        dis1 = Math.sqrt(Math.pow(dis1_x, 2) + Math.pow(dis1_y, 2)),
        dis2 = Math.sqrt(Math.pow(dis2_x, 2) + Math.pow(dis2_y, 2))
      return dis1 - dis2
    })
    // 过滤原来的2个
    var i = 0,
      BT
    while (i < 3) {
      var t_x = temp_list[i].x,
        t_y = temp_list[i].y
      if ((t_x == x1 && t_y == y1) || (t_x == x2 && t_y == y2)) {
        i++
        continue
      } else {
        BT = temp_list[i]
        break
      }
    }
    return { x: BT.x, y: BT.y }
  },
  // 2点定位, a平方+b平方-c平方除以 2*a*c
  two_points: function (arr) {
    var p1 = arr[0],
      p2 = arr[1],
      p3 = this.nearBT(p1, p2)

    // 最强信号半径
    var r = this.disRssi(p1.rssi)

    // 在近圆(12边形)顶中寻找离其他两点的最近点
    var arr2 = []
    for (var times = 0; times < 12; times++) {
      var radina = (Math.PI / 180) * times * 30
      var X = p1.x + Math.cos(radina) * r
      var Y = p1.y + Math.sin(radina) * r
      arr2.push({ x: X, y: Y })
    }

    // 遍历360个点分别到p2,p3的总长度排序
    arr2 = arr2.sort(function (a, b) {
      function dis(p1, p2) {
        return Math.sqrt(Math.pow(Math.abs(p1.x - p2.x), 2) + Math.pow(Math.abs(p1.y - p2.y), 2))
      }
      var dis1 = dis(p2, a) + dis(p3, a)
      var dis2 = dis(p2, b) + dis(p3, b)
      return dis1 - dis2
    })
    return { x: arr2[0].x, y: arr2[0].y }
  },
  // 求最终x,y
  more_points: function (arr) {
    var a1 = [],
      _this = this,
      v_x = 0,
      v_y = 0,
      v = 0

    arr.forEach(function (item) {
      var r = _this.disRssi(item.rssi)
      var w = disRssi_ratio(r)
      v_x += w * item.x
      v_y += w * item.y
      v += w
    })
    return { x: v_x / v, y: v_y / v }

    // 根据距离求权值
    function disRssi_ratio(dis) {
      return 1 / Math.pow(dis, 2)
    }
  },
  // 根据3边计算角度是否为钝角
  getAngle: function (d) {
    var p1 = d[0],
      p2 = d[1],
      p3 = d[2],
      b = this.fn_z(p1, p2),
      c = this.fn_z(p1, p3),
      a = this.fn_z(p2, p3),
      cosA = (Math.pow(b, 2) + Math.pow(c, 2) - Math.pow(a, 2)) / (2 * b * c),
      cosC = (Math.pow(a, 2) + Math.pow(b, 2) - Math.pow(c, 2)) / (2 * a * b),
      angleA = parseInt(fn_angle(cosA)),
      angleC = parseInt(fn_angle(cosC)),
      angleB = 180 - angleA - angleC

    if (angleA > 90 || angleB > 90 || angleC > 90) {
      return false
    }
    return false

    //转角度
    function fn_angle(cos) {
      var radina = Math.acos(cos)
      return (180 * radina) / Math.PI
    }
  },
  // 求三边长
  fn_z: function (p1, p2) {
    var x = Math.abs(p1.x - p2.x)
    var y = Math.abs(p1.y - p2.y)
    return Math.sqrt(Math.pow(x, 2) + Math.pow(y, 2))
  },
  // 根据信号强度求距离
  disRssi: function (rssi) {
    var b = this.bt_data
    var A = $('#A').val() || b.oneMeterRssiA
    var N = $('#N').val() || b.attenuationFactorN
    var a = (rssi - A) / (-10 * N)
    return Math.pow(10, a)
  },
}
/* locate_type
 * 0 无定位
 * 1 app (不区分bt、wifi)
 * 2 bt
 * 3 wifi
 * 4 第三方（皮革城）
 *
 * 使用定位功能页列表：
 * 地图页（商户，选点，导航）
 * 非地图页（起始页我的位置）
 *
 * 多处使用定位功能，定位数据一直在后台运行,避免切换页面时不断开启关闭扫描定位功能
 * 故进入地图页默认开启一次，不关闭, 需要数据时直接去读
 *
 * 通过 url 搜索结果 进来的，取消跟随
 *
 * 首次跟随，放缩比例10
 *
 */
function loc(locate_type) {
  this.first = true
  // 实时数据
  this.Mloc_orig = { x: null, y: null, fid: null }
  // 最后一条数据
  this.Mloc_last = { x: null, y: null, fid: null }
  // 默认有定位
  this.locObj = true
  this.locate_type = locate_type

  // 默认跟随
  this.follow = false
}
loc.prototype = {
  init: function () {
    // 只初始化一次
    if (!this.first) {
      return
    }
    var locate_type = this.locate_type
    if (locate_type == 0) {
      this.locObj = false
      $('#mapLocal').hide()
      return
    } else if (locate_type == 1) {
      this.app()
    } else if (locate_type == 2) {
      this.bt()
    } else if (locate_type == 3) {
      this.wifi()
    }

    this.first = false

    // 跟随点
    $(window).bind('transform', { _this: this }, function (event, type, map) {
      var _this = event.data._this
      var d = _this.Mloc_last
      // 没有数据退出
      if (d.fid == null) {
        return
      }
      if (type == 'dragstart') {
        _this.followClose()
      }
      var _ref = MCore.id_calcPos(d.x, d.y),
        x = _ref.x,
        y = _ref.y
      $('#followBox').css({ left: x, top: y })
    })

    $(window).bind('mapdata', { _this: this }, function (event) {
      var _this = event.data._this
      // 手动切换楼层，隐藏定位点
      if (!MFloor.actType) {
        _this.followClose()
      }
      _this.watchFloorLoc()
      // 跟随开启状态
      if (_this.follow) {
        var scale
        // 首次跟随，放缩比例10
        if (_this.firstFollowStatue) {
          scale = 6
        }
        _this.followFn(scale)
      }
    })
  },
  // 定位赋值
  setLoc: function (x, y, fid, d) {
    this.Mloc_orig = {
      fid: fid,
      x: x,
      y: y,
      d: d,
    }
    this.Mloc_last = {
      fid: fid,
      x: x,
      y: y,
      d: d,
    }
  },
  // 定位失败设为null
  setLocNull: function () {
    this.Mloc_orig = {
      fid: null,
      x: null,
      y: null,
      d: null,
    }
  },
  firstFollowStatue: true,
  // 获得定位数据触发 初次跟随, 只执行一次
  firstFollow: function () {
    // 非地图首页默认取消跟随
    if (pg_para.p != 'p1' || pg_para.mode != 'shop') {
      return
    }
    if (!this.firstFollowStatue) {
      return
    }
    // 成功
    if (this.follow) {
      this.followOpen()
    }
  },
  // app
  app: function () {
    var _this = this
    // 结果
    function func(res) {
      var _this = this
      res = eval('(' + res + ')')
      // var res = {success:1,data:{buildingId:275, floorId:-1, x:28, y:180}};
      if (res.success == 1) {
        // 有值
        var d = res.data,
          x = d.x,
          y = d.y,
          fid = d.floorId
        _this.setLoc(x, y, fid)
        // 初次进来 启动跟随
        _this.firstFollow()
      } else {
        // 无值
        _this.setLocNull()
      }
    }
    window.loc_callback = func.bind(this)

    // app 连续回调
    MallcooJavaScriptInterface.onWifiLocation('loc_callback', '2')
    // setTimeout(function(){
    //     loc_callback();
    // },1)
  },
  // app 记车(单次扫描)
  app_markcar: function () {
    // 自动记车单次回调
    window.markCar_result = function (res) {
      res = eval('(' + res + ')')
      if (res.status == -1) {
        $(window).trigger('markcar', [{ m: -1, msg: '蓝牙扫描失败' }])
      } else if (res.status == -2) {
        $(window).trigger('markcar', [{ m: -2, msg: '蓝牙未开启' }])
        return
      } else if (res.status == -3) {
        $(window).trigger('markcar', [{ m: -3, msg: '蓝牙未落位' }])
      } else {
        var major = res.major,
          minor = res.minor
        Mloc.getCarNo(major, minor)
      }
    }
    window.markcar_ready = function () {}
    // setTimeout(function(){
    //     // markCar_result('{"major":10022, "minor":13587}');
    //     markCar_result('{"status":-2}');
    // },1)
    MallcooJavaScriptInterface.onScanBluetooth('markcar_ready', 'markCar_result', 1, uuid)
  },
  // 微信蓝牙
  bt: function () {
    var _this = this
    var Mlocate = new locate_bt(mallId)
    $(window).bind('Btload', function (event, res, obj) {
      obj.bt_data = res
    })
    // 结果
    $(window).bind('loc', function (event, pos, fid, d) {
      if (pos == undefined) {
        _this.setLocNull()
      } else {
        _this.setLoc(pos.x, pos.y, fid, d)
      }
      // 初次进来 启动跟随
      _this.firstFollow(true)
      _this.bt_markcar()
    })

    Mlocate.start()
  },
  // 微信 记车(单次扫描)
  bt_markcar: function () {
    if (this.btMarkCar) {
      var item = this.Mloc_last.d,
        major = 0,
        minor = 0
      if (item != null) {
        major = item[0].major
        minor = item[0].minor
      }
      Mloc.getCarNo(major, minor)
      // 关闭
      this.btMarkCar = false
    }
  },
  // wifi
  wifi: function () {
    // wifi
    // var Mwf = new locate_wf();
  },
  markcar: function () {
    var locate_type = this.locate_type
    if (locate_type == 1) {
      this.app_markcar()
    } else if (locate_type == 2) {
      this.btMarkCar = true
    } else if (locate_type == 3) {
      // this.wifi();
    }
  },
  /*
   * 楼层不一样时, 切换楼层后继续走, 最终会走进当前楼层。
   * 然后关闭首次跟随的开关
   */
  followOpen: function () {
    if ($(this).hasClass('icon-follow')) {
      return
    }
    if (this.Mloc_last.x == null) {
      // 初次打开页面时来不及扫描到结果，定位失败不提示
      return
    }
    this.follow = true
    var curFid = MFloor.fid
    var loc_fid = this.Mloc_last.fid
    $('#mapLocal').addClass('icon-follow')
    if (curFid != loc_fid) {
      MFloor.fnChangeFloor(loc_fid, true)
    } else {
      this.followFn()
      // 首次跟随 关闭开关
      this.firstFollowStatue = false
    }
  },
  followClose: function () {
    $('#mapLocal').removeClass('icon-follow')
    this.follow = false
  },
  followFn: function (scale) {
    // 跟随（标注居中，地图移动）
    var d = this.Mloc_last,
      x = d.x,
      y = d.y,
      loc_fid = d.fid,
      curFid = MFloor.fid,
      _ref
    if (loc_fid && loc_fid == curFid) {
      MCore.getPointCenter(scale || MCore.scale, x, y)
      _ref = MCore.id_calcPos(x, y)
      x = _ref.x
      y = _ref.y
      $('#followBox').css({ left: x, top: y }).show()
    }
  },
  // 切换楼层时监听当前位置
  watchFloorLoc: function () {
    var curFid = MFloor.fid
    var d = this.Mloc_last
    var loc_fid = d.fid
    /*
     * 有定位数据并且在当前楼层条件下 显示我的位置
     */
    if (loc_fid && curFid == loc_fid) {
      var x = d.x,
        y = d.y,
        _ref
      _ref = MCore.id_calcPos(x, y)
      x = _ref.x
      y = _ref.y
      $('#followBox').css({ left: x, top: y }).show()
    } else {
      $('#followBox').hide()
    }
  },
  // 寻找对应车位
  getCarNo: function (major, minor) {
    get('/' + mallId + '/Shop/GetParkingByBTInfo', major, minor).then(
      function (res) {
        //{"m":1,"d":{"maid":"B10117","pno":"0117"}}
        res = eval('(' + res + ')')
        // 执行
        $(window).trigger('markcar', [res])
      },
      function () {
        // 错误
      }
    )
    function get(url, major, minor) {
      // 取商户数据
      var defer = $.Deferred()
      $.ajax({
        type: 'POST',
        url: url,
        data: { major: major, minor: minor, BTUseFor: 1, mallID: mallId, uuid: uuid },
        success: function (d) {
          defer.resolve(d)
        },
      })
      // 返回promise对象，其实返回
      return defer.promise()
    }
  },
}

var locate_type = 0
var isAppNative = appNative.isAppNative()
if ((!isFromMp && !isAppNative) || $('body').hasClass('noNavi')) {
  // 浏览器端, 无定位
  locate_type = 0
} else {
  locate_type = 2
  // app
  if (isAppNative) {
    locate_type = 1
  }
}

var Mloc = new loc(locate_type)

// map点击跟随
$('.wrap').on('click', '#mapLocal', function () {
  // 停车场跟随
  // if(MPark.actFollow()==false){return}
  Mloc.followOpen()
}) // 页面加载 获取全局参数
function to_place() {}
to_place.prototype = {
  init: function () {
    var _this = this
    $('#svgFrame').hide()

    this.update()

    this.p1_act()
    this.p2_act()
  },
  // 页面1事件
  p1_act: function () {
    var _this = this
    // 开始路线规划
    $('#readyNav').bind('click', function (e) {
      if (!_this.s_ready || !_this.e_ready) {
        return false
      }
      var me = _this.isMe
      widgets.dialog_userpos = widgets.dialog('正在导航中,请稍等', { buttons: false, modal: false, show_close_button: false })
      if (me) {
        return _this.callMyPos()
      }
    })

    // 切换起始点
    $('#switchBox').bind('click', function () {
      _this.iptSwitch()
    })

    // 清空
    $('.suggestion-del').bind('click', function () {
      var id = $(this).data('id')
      _this.clearResult(id)
    })

    // input起止点
    $('.gm-input').bind('click', function () {
      var v = $(this).val(),
        name = ''
      if ($(this).is('#iptStart')) {
        _this.type = 'start'
      } else {
        _this.type = 'end'
      }
      $('#searIptTxt').val(v)
      _this.change_sear_pg(1)
    })
  },
  // 页面2事件
  p2_act: function () {
    var _this = this
    // 单击我的位置
    $('#lk_curLoc').bind('click', function () {
      if (_this.type == 'start') {
        $('#iptStart').val('我的位置')
        $('#iptStart').next().css('display', 'block')
      } else {
        $('#iptEnd').val('我的位置')
        $('#iptEnd').next().css('display', 'block')
      }
      _this.change_sear_pg(0)
    })
    // 搜索框
    var temp_v = ''
    $('#searIptTxt').bind('input propertychange', function () {
      var v = $.trim($(this).val())
      if (temp_v == v) {
        return false
      } else {
        temp_v = v
      }
      if (v != '') {
        _this.getList(v)
      } else {
        _this.clearSearIpt()
      }
    })
    // 返回0
    $('#close_nav_1').bind('click', function () {
      _this.change_sear_pg(0)
    })
  },
  render: function (para) {
    // 是否有定位 判断'请输入' 或 '我的位置''
    var sname = para.sname || (Mloc.locObj ? '我的位置' : '')
    var d = {
      sx: para.sx || '',
      sy: para.sy || '',
      fid: para.fid || '',
      sname: sname,
      ex: para.ex || '',
      ey: para.ey || '',
      efid: para.efid || '',
      ename: para.ename || '',
      visible1: sname ? 'block' : 'none',
      visible2: para.ename ? 'block' : 'none',
    }
    var html = new EJS({ url: tpl_root + 'input.ejs' }).render({ d: d })
    $('.wrap').html(html)
    this.init()
  },
  // 快捷清除结果
  clearResult: function (id) {
    var $ele = $('#' + id)
    $ele.data({ x: '', y: '', fid: '' }).val('')
    this.update()
  },
  // 更新各种元素状态
  update: function () {
    var _this = this
    this.isMe = 0
    var p = (this.params = {
      sx: $('#iptStart').data('x'),
      sy: $('#iptStart').data('y'),
      fid: $('#iptStart').data('fid'),
      sname: $('#iptStart').val(),
      ex: $('#iptEnd').data('x'),
      ey: $('#iptEnd').data('y'),
      efid: $('#iptEnd').data('fid'),
      ename: $('#iptEnd').val(),
    })

    // 清空按钮
    if (p.sname) {
      this.s_ready = true
      $('#iptStart').next().css('display', 'block')
      if (p.sname == '我的位置') {
        this.isMe = 1
      }
    } else {
      this.s_ready = false
      $('#iptStart').next().css('display', 'none')
    }
    if (p.ename) {
      this.e_ready = true
      $('#iptEnd').next().css('display', 'block')
      if (p.ename == '我的位置') {
        this.isMe = 2
      }
    } else {
      this.e_ready = false
      $('#iptEnd').next().css('display', 'none')
    }
    p.sname = escape(p.sname)
    p.ename = escape(p.ename)

    var s_p = (_this.s_param = _this.formatParam(p))
    $('#readyNav').addClass('btn-disabled')
    $('#readyNav').data('href', '')
    $('#readyNav').data('replace-href', '')

    // 启动导航button
    if (this.s_ready && this.e_ready) {
      $('#readyNav').removeClass('btn-disabled')
      if (!this.isMe) {
        $('#readyNav').data('href', '#p=p1&mode=nav&' + s_p)
        $('#readyNav').data('replace-href', '#p=p2&' + s_p)
      }
    }
  },
  formatParam: function (p) {
    var arr = []
    for (var i in p) {
      arr.push(i + '=' + p[i])
    }
    return arr.join('&')
  },
  iptSwitch: function () {
    var ele_1 = $('#iptStart'),
      d1 = $.extend({}, ele_1.data()),
      v1 = ele_1.val(),
      ele_2 = $('#iptEnd'),
      d2 = $.extend({}, ele_2.data()),
      v2 = ele_2.val()
    ele_1.data(d2).val(v2)
    ele_2.data(d1).val(v1)
    this.update()
  },
  // 切换选点页
  change_sear_pg: function (idx) {
    $('#sear_nav_0').hide()
    $('#sear_nav_1').hide()
    $('#sear_nav_' + idx).show()
    if (idx == 0) {
      this.clearSearIpt()
      this.update()
    } else {
      var s_p = this.s_param
      var href = '#p=p1&mode=point&fid=' + (MFloor.fid || 0) + '&target=' + this.type
      // $('#lk_mapPick').data({'href':href});
      $('#lk_mapPick').data({ href: href, 'replace-href': '#p=p2&' + s_p })
    }
  },
  // ipt为空时,suggestion变化
  clearSearIpt: function () {
    var $box = $('#sear_list')
    $box.find('ul').html('')
    $box.hide()
    $('#searIptTxt').val('')
  },
  getList: function (v) {
    var _this = this,
      $box = $('#sear_list'),
      cacheSear = this.cacheSear || []
    for (var i = 0, n = cacheSear.length; i < n; i++) {
      if (cacheSear[i].name == v) {
        $box.find('ul').html(cacheSear[i].d)
        $box.show()
        return false
      }
    }

    $.ajax({
      url: 'SuggestList', //判断验证码
      type: 'post',
      data: {
        keyword: v,
        pageSize: 10,
      },
      success: function (res) {
        var data = JSON.parse(res).d
        var s = _this.createList(data)
        $box.find('ul').html(s)
        $box.show()
        cacheSear.push({ name: v, d: s })
        _this.cacheSear = cacheSear
      },
    })
  },
  createList: function (data) {
    var s = '',
      len = data.length
    if (len == 0) {
      return '<li><span>暂无数据</span></li>'
    }
    for (var i = 0, n = len; i < n; i++) {
      var d = data[i]
      s +=
        '<li data-id="' +
        d.id +
        '" data-name="' +
        d.n +
        '" data-fid ="' +
        d.fid +
        '" data-x="' +
        d.x +
        '" data-y="' +
        d.y +
        '"><i class="icon_sp1 date-icon"></i><span><em>' +
        d.n +
        '</em>' +
        d.cn +
        ' ' +
        d.f +
        '</span></li>'
      if (i >= 5) {
        break
      }
    }
    return s
  },
  // 进入导航
  callMyPos: function () {
    var me = this.isMe,
      _this = this
    var p = (this.params = {
      sx: $('#iptStart').data('x'),
      sy: $('#iptStart').data('y'),
      fid: $('#iptStart').data('fid'),
      sname: escape($('#iptStart').val()),
      ex: $('#iptEnd').data('x'),
      ey: $('#iptEnd').data('y'),
      efid: $('#iptEnd').data('fid'),
      ename: escape($('#iptEnd').val()),
    })
    var d = Mloc.Mloc_last,
      fid = d.fid,
      x = d.x,
      y = d.y
    // 定位获取失败
    if (fid == undefined) {
      widgets.dialog_userpos.close()
      widgets.dialog('我的位置获取失败,请手动选择地图点', { buttons: false, modal: false, show_close_button: false, auto_close: 2000 })
    }

    if (me == 1) {
      p.sx = x
      p.sy = y
      p.fid = fid
    } else if (me == 2) {
      p.ex = x
      p.ey = y
      p.efid = fid
    }

    var s_p = (this.s_param = this.formatParam(p))
    var href = '#p=p1&mode=nav&' + s_p
    // 拼接参数
    $('#readyNav').data('href', href)
    $('#readyNav').data('replace-href', '#p=p2&' + s_p)
    spa._showContent(href)
    return false
  },
}

var Mto_place = new to_place()
/* 导航视图
 * 先获取导航路径,判断初始楼层,再进行地图展示
 * http://localhost:12308/Shop/map_p0?_mid=47#p=map_p1&mode=nav&sx=77.845&sy=65.407&fid=0&ex=757.882&ey=583.573&efid=0
 */
function mapNav(mallId) {
  this.url = '/' + mallId + '/shop/Navigation'
}
mapNav.prototype = {
  init: function () {
    // 导航数据未加载,退出初始化
    if (!this.loaded) {
      return
    }
    var step = this.step,
      fid = MFloor.fid
    if (Mloc.follow) {
      step = this.steps.indexOf(parseInt(fid))
    }
    this.setStep(step)
    // 更新nav面板状态
    this.statusNavTab(fid, step)
    this.draw(fid)
  },
  render: function (para) {
    var d = {
      sname: para.sname,
      ename: para.ename,
    }
    var fid = para.fid != undefined ? para.fid : 0
    d.fname = MFloor.getFloorItem(fid, 'Name')
    var html = new EJS({ url: tpl_root + 'nav.ejs' }).render({ d: d })
    $('.wrap').html(html)
    widgets.mapArea(0, 55)
    widgets.show(0)
    $('#svgFrame').show()
    // 重置
    this.reset()

    // 获取导航数据
    this.getData(this.url)

    // 默认禁用跟随, 手动开启
    Mloc.follow = false

    // 取地图数据
    MData.get(para.fid)
  },
  reset: function () {
    this.loaded = false
    this.steps = [] //跨层fid顺序
    this.formatData = []
  },
  createNavTab: function (res) {
    this.setStep(0)
    this.format(res.gs)
    // 初始化导航面板
    this.navTab()
    this.act()
    // 导航数据加载好,可以执行
    this.loaded = true
    this.init()
  },
  act: function () {
    // 楼层切换提示,点击功能
    $('#pathTip').on('click', { obj: this }, function (e) {
      var fid = $(this).data('f'),
        step = parseInt($(this).data('step'))
      e.data.obj.step = step
      MFloor.fnChangeFloor(fid)
    })
    // 退出导航
    $('#quitNav').bind('click', function () {
      history.go(-1)
    })
    $('#panel_nav_tab').on('click', 'li', { obj: this }, function (e) {
      var fid = $(this).data('f'),
        idx = $(this).index(),
        step = parseInt($(this).data('step'))
      if ($(this).hasClass('cur')) {
        return
      }
      // 可能1楼分2步,不同步骤也会触发导航数据
      e.data.obj.step = idx
      MFloor.fnChangeFloor(fid)
    })
  },

  // 设置第几段, 非导航数据楼层,step设为-1
  setStep: function (n) {
    this.step = n == undefined ? -1 : n
  },
  //sx=63.03&sy=62.719&fid=1&ex=73.002&ey=7.584&efid=0
  getData: function (url) {
    var _this = this,
      p = pg_para,
      d = {
        sx: p.sx,
        sy: p.sy,
        sfid: p.fid,
        ex: p.ex,
        ey: p.ey,
        efid: p.efid,
      }
    get(url, d).then(
      function (res) {
        widgets.dialog_userpos && widgets.dialog_userpos.close()
        var res = eval('(' + res + ')')
        if (res.m != 1) {
          _this.failNav()
          return false
        }
        if (res.gs == null) {
          _this.failNav()
          return
        }
        _this.createNavTab(res)
      },
      function () {
        // 错误
        _this.failNav()
      }
    )
    function get(url, data) {
      // 取商户数据
      var defer = $.Deferred()
      $.ajax({
        url: url,
        data: data,
        success: function (d) {
          defer.resolve(d)
        },
      })
      // 返回promise对象，其实返回
      return defer.promise()
    }
  },
  failNav: function () {
    widgets.dialog('导航失败,请重新导航', { buttons: false, modal: false, auto_close: 2000 })
    setTimeout(function () {
      history.go(-1)
    }, 2000)
  },
  // 画点,路径
  draw: function (fid) {
    var step = this.step
    // 切换到非导航路线楼层,清除数据
    if (step == -1) {
      return false
    }
    var d = this.formatData,
      points = d[step].point,
      steps = this.steps,
      id = d[step].id,
      sPoint = points[0],
      s_x = sPoint.X,
      s_y = sPoint.Y,
      ePoint = points[points.length - 1],
      e_x = ePoint.X,
      e_y = ePoint.Y,
      arr = []
    //转化[x,y,x,y]
    for (var i = 0, n = points.length; i < n; i++) {
      arr.push(points[i].X, points[i].Y)
    }
    this.drawLine(arr.join())
    // 画起点icon
    var ele_s = this.drawIcon(s_x, s_y, 's')
    var ele_e = this.drawIcon(e_x, e_y, 'e')
    $('#navMark').html(ele_s + ele_e)
    this.drawArrow(points)
    this.drawTip(step, steps, e_x, e_y)
  },
  // 切换导航楼层
  navTab: function () {
    var _this = this,
      s = '',
      steps = this.steps,
      len = steps.length,
      fdata = MFloor.optimizeFloorData,
      flag = false
    for (var i = 0; i < len; i++) {
      var fid = steps[i],
        cls = '',
        d = fdata[fid]
      if (MFloor.fid == fid && !flag) {
        cls = 'cur'
        flag = true
      }
      s += '<li class="' + cls + '" data-step="' + i + '" data-f="' + d.ID + '"><span class="floornum">' + d.Name + '</span><i class="s_map"></i></li>'
    }
    s = '<ul>' + s + '</ul>'
    $('.routelist').html(s)
    $('.routelist ul').width(118 * len)
    $('#panel_nav_tab').show()
  },
  // nav tab面板
  statusNavTab: function (fid, step) {
    $('#panel_nav_tab .cur').removeClass()
    $('#pathArrow').empty()
    $('#pathTip').empty()
    $('#navMark').empty()
    if (step != -1) {
      $('#panel_nav_tab li').eq(step).addClass('cur')
    }
  },
  // 切换楼层提示
  drawTip: function (step, steps, x, y) {
    var _this = this,
      nextIdx = step + 1,
      next = steps[nextIdx],
      fdata = MFloor.optimizeFloorData,
      pos = MCore.id_calcPos(x, y)
    if (next != undefined) {
      $('#pathTip')
        .css({ left: pos.x, top: pos.y - 55 })
        .html('到' + fdata[next].Name)
        .show()
      $('#pathTip').attr({ 'data-f': next, 'data-step': nextIdx, 'data-x': x, 'data-y': y })
    } else {
      $('#pathTip').html('').hide()
    }
  },
  // 判断起始点状态
  passFloor: function (type) {
    var len = this.steps.length,
      step = this.step
    // 起点状态, 在数组第1项,说明是起点,否则过渡点
    if (type == 's') {
      if (step == 0) {
        return 'start'
      }
      return 'pass_start'
    }
    // 终点状态, 在数组最后项,说明是终点,否则过渡点
    if (type == 'e') {
      if (step == len - 1) {
        return 'end'
      }
      return 'pass_end'
    }
  },
  drawIcon: function (x, y, type, id) {
    var pos = MCore.id_calcPos(x, y),
      status = this.passFloor(type, id),
      cls = ''
    if (status == 'start') {
      cls = 'map_marker_star'
    } else if (status == 'end') {
      cls = 'map_marker_end'
    } else if (status == 'pass_start') {
      cls = 'map_marker11 cur'
    } else if (status == 'pass_end') {
      cls = 'map_marker11'
    }
    return '<div class="map_marker ' + cls + '" data-x="' + x + '" data-y="' + y + '"  style="top:' + (pos.y - 29) + 'px;left:' + (pos.x - 11) + 'px;"></div>'
  },

  drawLine: function (path) {
    var w = (this.strokeWidth = 8)
    var pack = MCore.createSvgDom('g')
    pack.setAttribute('id', 'g_nav')
    var ele = MCore.createSvgDom('polyline')
    ele.setAttribute('points', path)
    ele.setAttribute('stroke-width', w / MCore.scale)
    ele.setAttribute('stroke', '#496ee3')
    ele.setAttribute('stroke-linecap', 'round')
    ele.setAttribute('fill', 'none')
    ele.setAttribute('id', 'navLine')
    pack.appendChild(ele)
    MCore.vp[0].appendChild(pack)

    // 放缩地图呈现路径
    this.trans_gps(pack)
  },
  drawArrow: function (point) {
    var html = '',
      s = MCore.scale,
      gap = parseInt(50 / s),
      dis = 0
    for (var i = 0, n = point.length; i < n - 1; i++) {
      if (i != 0) {
        var pos1 = MCore.id_calcPos(point[i].X, point[i].Y),
          x = pos1.x - 5,
          y = pos1.y - 5,
          pos2 = MCore.id_calcPos(point[i + 1].X, point[i + 1].Y),
          angle = this.getAngle(pos1.x, pos1.y, pos2.x, pos2.y)
        dis += angle[1]
        if (dis > 60) {
          html +=
            '<div class="arrow" data-x="' +
            point[i].X +
            '" data-y="' +
            point[i].Y +
            '" style="left:' +
            x +
            'px;top:' +
            y +
            'px;-webkit-transform:rotate(' +
            angle[0] +
            'deg)"></div>'
          dis = 0
        }
      }
    }
    $('#pathArrow').html(html)
  },
  // 计算角度
  getAngle: function (x1, y1, x2, y2) {
    // 直角的边长
    var x = Math.abs(x1 - x2)
    var y = Math.abs(y1 - y2)
    // 斜边长
    var z = Math.sqrt(Math.pow(x, 2) + Math.pow(y, 2))
    // 余弦
    var cos = y / z
    // 弧度
    var radina = Math.acos(cos)
    // 角度
    var angle = (180 * radina) / Math.PI
    // 根据象限来计算旋转角度,与传统的度数相反,90度为顺时针90度
    // 注:地图坐标系(左上角0,0),X轴(左-右+),Y轴和传统坐标相反(上-下+)
    if (x1 > x2) {
      if (y1 > y2) {
        // 第2象限
        angle = 270 - angle
      } else if (y1 < y2) {
        // 第3象限
        angle = 90 + angle
      } else {
        angle = 180
      }
    } else if (x1 < x2) {
      if (y1 > y2) {
        // 第1象限
        angle = -(90 - angle)
      } else if (y1 < y2) {
        // 第4象限
        angle = 90 - angle
      } else {
        angle = 0
      }
    } else {
      if (y1 > y2) {
        angle = 270
      } else if (y1 < y2) {
        angle = 90
      }
    }

    return [angle, z]
  },
  /* 提取当前层坐标点
   * 虚拟原始数据[3,2,2,3] 从一栋大厦3层去另一栋大厦3楼
   * 起点在3层下到2层,2层连走续2段(其中一段连体走廊),再去另一大厦3层终点
   *
   * [{id:sid, point:[]},{id:sid, point:[]}],
   */
  format: function (data) {
    var arr = []
    for (var i = 0, n = data.length; i < n; i++) {
      var id = data[i].FloorID,
        len = arr.length,
        last = arr[len - 1],
        points = data[i].Points
      if (arr.length == 0 || last.id != id) {
        // 跨层
        var info = {
          id: id, //楼层
          point: points, //坐标点
          node: [], //节点
        }
        arr.push(info)
        this.steps.push(id)
      } else {
        //紧挨的同楼层 仅合并point
        var temp_arr = []
        temp_arr = temp_arr.concat(last.point, points)
        last.point = temp_arr

        // 接缝处前两个点坐标
        //var pos1 = points[0], pos2 = points[1];
        //last.node.push([pos1.X,pos1.Y,pos2.X,pos2.Y]);
      }
    }
    this.formatData = arr
  },
  // gps放缩
  zoom: function () {
    if (this.step == -1 || pg_para.mode != 'nav' || !$('#navLine').length) {
      return
    }
    var scale = MCore.scale,
      w = this.strokeWidth,
      points = this.formatData[this.step].point
    $('#navLine')[0].setAttribute('stroke-width', w / scale)

    this.drawArrow(points)
  },
  move: function () {
    //
    $('#navMark .map_marker').each(function () {
      var x = $(this).data('x'),
        y = $(this).data('y'),
        pos = MCore.id_calcPos(x, y)
      $(this).css({ left: pos.x - 11, top: pos.y - 29 })
    })
    //
    var x1 = $('#pathTip').data('x'),
      y1 = $('#pathTip').data('y'),
      pos1 = MCore.id_calcPos(x1, y1)
    $('#pathTip').css({ left: pos1.x, top: pos1.y - 55 })
    //
    $('#pathArrow .arrow').each(function () {
      var x = $(this).data('x'),
        y = $(this).data('y'),
        pos = MCore.id_calcPos(x, y)
      $(this).css({ left: pos.x - 5, top: pos.y - 5 })
    })
  },
  // 路线显示比率
  trans_gps: function (ele) {
    var d = ele.getBBox(),
      w = d.width,
      h = d.height,
      x = d.x,
      y = d.y,
      scale = this.ratio_trans_screen(w, h)
    MCore.getPointCenter(scale, x + w / 2, y + h / 2)
  },
  // 矩形与视口的占比,取缩放比率小的
  ratio_trans_screen: function (w, h) {
    var box_w = MCore.box_w,
      box_h = MCore.box_h,
      gap = MCore.opts.gpsGap * 2,
      r = Math.min((box_w - gap) / w, (box_h - gap) / h)
    //return Math.max(Math.min(5, r),1);
    return Math.min(5, r)
  },
}
var MmapNav = new mapNav(mallId)

$(window).bind('mapdata', function () {
  if (pg_para.mode == 'nav') {
    MmapNav.init()
  }
})
$(window).bind('transform', function (event, type, map) {
  if (pg_para.mode != 'nav') {
    return
  }
  if (type == 'drag') {
    MmapNav.move()
  }
  if (type == 'transform' || type == 'transformend') {
    MmapNav.zoom()
    MmapNav.move()
  }
}) // 选点视图
function mapPick(mallId) {}
mapPick.prototype = {
  init: function () {},
  modePoint: function (e) {
    var tar = e.target,
      nodeName = tar.nodeName.toLowerCase(),
      parEle = tar.parentNode,
      cls = parEle.getAttribute('class'),
      name = '',
      g,
      result,
      id
    var p = pg_para.target
    // 商铺g区域
    if ((g = $(tar).closest('._area_merchant')).length) {
      id = g.attr('id')
      name = getname(id)
    }
    // 停车场g区域
    if ((g = $(tar).closest('._area_parking')).length) {
      id = g.attr('id')
      name = getname(id)
    }
    // 设施g区域
    if (cls && (result = MHd.isFacility(cls.replace('_area_', ''))) != null) {
      g = $(tar).closest('._area_' + result)
      id = g.attr('id')
      name = MHd.conf[result]
    }
    this.setSePos(id, p, name)
    function getname(mid) {
      return MShopName.getAreaInfo('mapAreaId', mid, 'name') || '地图点'
    }
  },
  render: function (para) {
    var d = { target: para.target }
    var fid = para.fid != undefined ? para.fid : 0
    d.fname = MFloor.getFloorItem(fid, 'Name')
    var html = new EJS({ url: tpl_root + 'point.ejs?v=1' }).render({ d: d })
    $('.wrap').html(html)
    $('#svgFrame').show()
    widgets.mapArea(0, 0)
    widgets.show(0)
    // 取地图数据
    MData.get(para.fid)
  },
  removeSePos: function () {
    $('#' + this.last_sepoint).removeClass('g_mark')
    $('#sePoint').hide()
    this.last_sepoint = null
  },
  // 插入起始坐标
  setSePos: function (maid, p, name) {
    var src, ele, $area, _ref, x, y, orin_ref, orin_x, orin_y
    // 存在
    if (this.last_sepoint == maid || !$('#' + maid).length) {
      return false
    }
    // 清除已存在的点
    if (this.last_sepoint) {
      this.removeSePos()
    }

    $area = $('#' + maid)
    $area.addClass('g_mark')

    _ref = MCore.id_calcPos(maid)
    x = _ref.x
    y = _ref.y

    orin_ref = MShopName.posEntrance(maid)
    orin_x = orin_ref.x
    orin_y = orin_ref.y

    var params = Mto_place.params || {}

    // 设置
    if (p == 'start') {
      params.sx = orin_x
      params.sy = orin_y
      params.sname = escape(name)
      params.fid = MFloor.fid
    } else {
      params.ex = orin_x
      params.ey = orin_y
      params.ename = escape(name)
      params.efid = MFloor.fid
    }
    var href = Mto_place.formatParam(params)
    $('#sePoint')
      .css({ left: x, top: y })
      .data({ href: '#p=p2&' + href, 'replace-href': '#p=p2&' + href })
      .show()
    this.last_sepoint = maid //记录最后一次点id
  },
  move: function () {
    if (this.last_sepoint == null) {
      return
    }
    var pos = MCore.id_calcPos(this.last_sepoint)
    $('#sePoint').css({ left: pos.x, top: pos.y })
  },
}
var MPick = new mapPick(mallId)
$(window).bind('transform', function (event, type, map) {
  if (pg_para.mode != 'point') {
    return
  }
  MPick.move()
})
/* 响应步骤
 * mapdata 地图加载
 * mapshow 地图渲染完毕
 * transform 地图放缩
 */

//  失败跳转地图首页
var tpl_root = 'http://121.199.25.195:8080/mc/trunk/lapp_v2/assets/tpl/'
// var tpl_root = '/assets/tpl/';

// 开启定位
Mloc.init()
// 默认页
spa.init()
