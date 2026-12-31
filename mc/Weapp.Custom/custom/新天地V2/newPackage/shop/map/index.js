const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')

// 图片加载器
const ImageLoader = {
  cache: {},
  
  // 加载并缓存图片
  async load(url, width, height) {
    const cacheKey = `${url}_${width}_${height}`
    if (this.cache[cacheKey]) {
      return this.cache[cacheKey]
    }

    try {
      const optimizedUrl = common.formatImgUrl(url, width, height, 1, 100)
      const imageInfo = await new Promise((resolve, reject) => {
        wx.getImageInfo({
          src: optimizedUrl,
          success: resolve,
          fail: reject,
        })
      })
      this.cache[cacheKey] = imageInfo.path
      return imageInfo.path
    } catch (err) {
      console.error('图片加载失败:', url, err)
      return url
    }
  },

  // 清除缓存
  clear() {
    this.cache = {}
  },
}
Page(
  master.build({
    data: {
      // 主题状态
      theme: 'day',
      // 地图图片
      mapImages: {
        day: '',
        night: '',
      },
      // 背景图片
      backgroundImages: {
        day: '',
        night: '',
      },
      // 当前背景图片
      backgroundImage: '',
      // 背景图片是否已加载
      backgroundLoaded: false,
      // 地图状态
      mapState: {
        scale: 1,
        translateX: 0,
        translateY: 0,
        lastScale: 1,
        imageWidth: 1269,
        imageHeight: 775,
        isDragging: false,
        isPinching: false,
        startDistance: 0,
        startScale: 1,
        startX: 0,
        startY: 0,
        lastTranslateX: 0,
        lastTranslateY: 0,
        baseScale: 1,
        initialScale: 1,
      },
      markers: [],
      shops: [],
      currentShop: null,
      showShopInfoModal: false,
      ctx: null,
      canvasWidth: 0,
      canvasHeight: 0,
      isThemeSwitching: false,
      // 设备信息
      deviceInfo: null,
      // 渲染优化
      renderCache: {
        needsFullRedraw: true,
        lastDrawnTheme: '',
        lastMapState: null,
      },
      // 首页URL
      homeUrl: '',
      statusBarHeight: getApp().globalData.statusBarHeight || 44,
    },

    // 坐标转换函数：将标准坐标转换为屏幕坐标
    // 标准坐标系：地图中心点(0,0)，范围[-1,1]，四个角分别为(-1,1)、(1,1)、(-1,-1)、(1,-1)
    convertCoordinateToScreen(x, y) {
      const { mapState, canvasWidth, canvasHeight } = this.data
      const { scale, translateX, translateY, imageWidth, imageHeight } = mapState
      
      // 将标准坐标 [-1,1] 转换为地图像素坐标，以地图中心为原点
      // 标准坐标 (0,0) 应该对应地图中心 (imageWidth/2, imageHeight/2)
      const mapPixelX = imageWidth / 2 + (x * imageWidth / 2)   // x=0 -> imageWidth/2, x=1 -> imageWidth, x=-1 -> 0
      const mapPixelY = imageHeight / 2 - (y * imageHeight / 2) // y=0 -> imageHeight/2, y=1 -> 0, y=-1 -> imageHeight
      
      // 转换为屏幕坐标
      const screenX = translateX + (mapPixelX * scale)
      const screenY = translateY + (mapPixelY * scale)
      
      return { x: screenX, y: screenY }
    },

    // 坐标转换函数：将屏幕坐标转换为标准坐标
    // 返回以地图中心为原点的标准坐标系坐标
    convertScreenToCoordinate(screenX, screenY) {
      const { mapState } = this.data
      const { scale, translateX, translateY, imageWidth, imageHeight } = mapState
      
      // 转换为地图像素坐标（左上角为原点）
      const mapPixelX = (screenX - translateX) / scale
      const mapPixelY = (screenY - translateY) / scale
      
      // 转换为标准坐标 [-1,1]，以地图中心为原点
      // 地图中心 (imageWidth/2, imageHeight/2) 对应标准坐标 (0,0)
      const x = (mapPixelX - imageWidth / 2) / (imageWidth / 2)   // 中心点 -> 0, 右边界 -> 1, 左边界 -> -1
      const y = (imageHeight / 2 - mapPixelY) / (imageHeight / 2) // 中心点 -> 0, 上边界 -> 1, 下边界 -> -1
      
      return { x, y }
    },

    // 验证坐标是否在有效范围内
    isValidCoordinate(x, y) {
      return x >= -1 && x <= 1 && y >= -1 && y <= 1
    },

    // 获取地图中心点的标准坐标（总是 0, 0）
    getMapCenterCoordinate() {
      return { x: 0, y: 0 }
    },

    // 获取四个角的标准坐标
    getMapCornerCoordinates() {
      return {
        topLeft: { x: -1, y: 1 },     // 左上角：负X正Y
        topRight: { x: 1, y: 1 },     // 右上角：正X正Y
        bottomLeft: { x: -1, y: -1 }, // 左下角：负X负Y
        bottomRight: { x: 1, y: -1 }  // 右下角：正X负Y
      }
    },
    
    onLoad() {
      // 获取并保存设备信息
      const deviceInfo = wx.getSystemInfoSync()
      this.setData({ deviceInfo })

      // 获取Canvas上下文
      this.setData({
        ctx: wx.createCanvasContext('mapCanvas', this),
      })

      // 初始化数据
      this.initData()
    },

    // 初始化数据
    async initData() {
      try {
        // 获取Canvas尺寸
        await this.getCanvasSize()
        
        // 并行加载地图数据和位置信息
        await Promise.all([
          this.getmapImg(),
          this.getmapposition(),
        ])
        
        // 初始化地图状态
        this.initMapState()
      } catch (err) {
        console.error('初始化失败:', err)
      }
    },

    // 初始化地图状态
    initMapState() {
      const { canvasWidth, canvasHeight } = this.data
      const { imageWidth, imageHeight } = this.data.mapState
      
      // 计算最佳缩放比例
      const minScale = Math.min(canvasWidth / imageWidth, canvasHeight / imageHeight)
      const maxScale = Math.max(canvasWidth / imageWidth, canvasHeight / imageHeight)
      const baseScale = maxScale
      const initialScale = baseScale
      
      // 计算初始位置
      const scaledWidth = imageWidth * initialScale
      const scaledHeight = imageHeight * initialScale
      const translateX = (canvasWidth - scaledWidth) / 2
      const translateY = (canvasHeight - scaledHeight) / 2
      
      this.setData({
        'mapState.scale': initialScale,
        'mapState.translateX': translateX,
        'mapState.translateY': translateY,
        'mapState.lastScale': initialScale,
        'mapState.startScale': initialScale,
        'mapState.initialScale': baseScale,
        'mapState.baseScale': baseScale,
        'mapState.lastTranslateX': translateX,
        'mapState.lastTranslateY': translateY,
      }, () => {
        this.drawMap()
        // 地图初始化完成后加载背景图
        this.loadBackgroundImage()
      })
    },
    
    // 返回上一页 - 参考mc-head组件实现
    goBack() {
      console.log('点击返回按钮');
      const common = require("../../../utils/common.js");
      
      // 参考mc-head组件的back方法逻辑
      if (getCurrentPages().length == 1) {
        // 说明当前是第一页，回退功能将不会回到上一页，将会重置到首页
        let url = getApp().globalData.homePageUrl || '/views/home/index_c/index';
        common.goRoutePage(url, 'reLaunch');
      } else {
        wx.navigateBack({
          delta: 1,
          fail: (err) => {
            console.error('返回失败:', err);
            // 如果返回失败，尝试跳转到首页
            this.goHome();
          }
        });
      }
    },

    // 回到首页 - 参考mc-head组件实现
    goHome() {
      console.log('点击首页按钮');
      const common = require("../../../utils/common.js");
      // 参考mc-head组件的backHome方法，使用app.globalData.homePageUrl
      let homeUrl = getApp().globalData.homePageUrl || '/views/home/index_c/index';
      common.goRoutePage(homeUrl, 'reLaunch');
    },

    // 切换主题
    async switchTheme(e) {
      const theme = e.currentTarget.dataset.theme;
      
      // 防止重复点击
      if (this.data.isThemeSwitching || this.data.theme === theme) {
        return;
      }
      
      this.setData({
        isThemeSwitching: true,
        theme,
        backgroundImage: this.data.backgroundLoaded ? this.data.backgroundImages[theme] : '', // 只有在背景已加载时才切换
        'renderCache.needsFullRedraw': true, // 切换主题时需要完全重绘
        markers: [] // 清空当前标记点，强制重新加载
      });
      
      // 根据切换的主题加载对应的数据
      // day主题对应versionType:1，night主题对应versionType:2
      const versionType = theme === 'day' ? 1 : 2;
      
      await this.getmapposition(versionType);
      
      // 重新绘制地图
      this.drawMap();
      
      // 延迟重置状态，防止快速点击
      setTimeout(() => {
        this.setData({ isThemeSwitching: false });
      }, 300);
    },

    // 加载背景图片
    loadBackgroundImage() {
      if (this.data.backgroundLoaded) {
        return;
      }
      
      // 设置当前主题对应的背景图片
      const currentTheme = this.data.theme;
      const backgroundImage = this.data.backgroundImages[currentTheme];
      
      this.setData({
        backgroundImage: backgroundImage,
        backgroundLoaded: true
      });
    },
    
    // 获取Canvas尺寸
    getCanvasSize() {
      return new Promise((resolve) => {
        const query = wx.createSelectorQuery().in(this)
        query.select('.map-canvas').boundingClientRect((rect) => {
          this.setData({
            canvasWidth: rect.width,
            canvasHeight: rect.height,
          }, resolve)
        }).exec()
      })
    },
    
    // 绘制地图和标记点
    async drawMap() {
      const { ctx, theme, mapState, deviceInfo, renderCache, mapImages } = this.data
      if (!ctx) return

      const { scale, translateX, translateY, imageWidth, imageHeight } = mapState
      const { canvasWidth, canvasHeight } = this.data
      const isAndroid = deviceInfo.platform === 'android'
      
      // 清除画布
      ctx.clearRect(0, 0, canvasWidth, canvasHeight)
      ctx.save()

      // 获取当前主题的地图图片
      let mapImage = mapImages[theme]
      
      // 如果当前主题的图片不存在，尝试使用另一个主题的图片
      if (!mapImage) {
        const alternativeTheme = theme === 'day' ? 'night' : 'day'
        mapImage = mapImages[alternativeTheme]
      }
      
      // 绘制地图层
      if (mapImage) {
        const w = imageWidth * scale
        const h = imageHeight * scale
        ctx.drawImage(mapImage, translateX, translateY, w, h)
      }

      // 绘制标记点
      this.drawMarkers(ctx, isAndroid)

      ctx.restore()
      ctx.draw(false, () => {
        // 更新渲染缓存状态
        this.setData({
          'renderCache.needsFullRedraw': false,
          'renderCache.lastDrawnTheme': theme,
          'renderCache.lastMapState': { ...mapState }
        })
      })
    },
    
    // 比较两个地图状态是否相等（用于决定是否需要重绘）
    isMapStateEqual(state1, state2) {
      if (!state1 || !state2) return false
      return (
        Math.abs(state1.scale - state2.scale) < 0.01 &&
        Math.abs(state1.translateX - state2.translateX) < 1 &&
        Math.abs(state1.translateY - state2.translateY) < 1
      )
    },

    // 绘制标记点
    drawMarkers(ctx, isAndroid) {
      const { markers } = this.data

      const fontSize = 12
      const padding = 5
      const bubbleHeight = 24
      const radius = isAndroid ? 6 : 8 // 安卓设备使用更小的圆角
      const triangleHeight = 6
      const triangleWidth = 8

      markers.forEach((marker) => {
        // 使用新的坐标转换函数
        const screenPos = this.convertCoordinateToScreen(marker.x, marker.y)
        const markerX = screenPos.x
        const markerY = screenPos.y
        
        ctx.save()
        
        // 设置文本样式
        ctx.setFontSize(fontSize)
        ctx.setTextBaseline('middle')
        ctx.setTextAlign('center')
        
        const textWidth = ctx.measureText(marker.name).width
        const bubbleWidth = textWidth + padding * 2
        const bubbleY = markerY - bubbleHeight - triangleHeight - 5

        if (isAndroid) {
          // 安卓设备优化渲染
          this.drawAndroidBubble(ctx, {
            x: markerX,
            y: bubbleY,
            width: bubbleWidth,
            height: bubbleHeight,
            radius,
            triangleWidth,
            triangleHeight,
          })
        } else {
          // iOS设备使用原有渲染
          this.drawIOSBubble(ctx, {
            x: markerX,
            y: bubbleY,
            width: bubbleWidth,
            height: bubbleHeight,
            radius,
            triangleWidth,
            triangleHeight,
          })
        }

        // 绘制文本
        ctx.setFillStyle('#333333')
        ctx.fillText(marker.name, markerX, bubbleY + bubbleHeight / 2)
        
        ctx.restore()
      })
    },
    
    // 安卓设备气泡绘制
    drawAndroidBubble(ctx, opts) {
      const { x, y, width, height, radius, triangleWidth, triangleHeight } = opts
      
      ctx.beginPath()
      // 使用简化的路径
      ctx.moveTo(x - width / 2 + radius, y)
      ctx.lineTo(x + width / 2 - radius, y)
      ctx.quadraticCurveTo(x + width / 2, y, x + width / 2, y + radius)
      ctx.lineTo(x + width / 2, y + height - radius)
      ctx.quadraticCurveTo(x + width / 2, y + height, x + width / 2 - radius, y + height)
      
      // 绘制三角形
      ctx.lineTo(x + triangleWidth / 2, y + height)
      ctx.lineTo(x, y + height + triangleHeight)
      ctx.lineTo(x - triangleWidth / 2, y + height)
      
      ctx.lineTo(x - width / 2 + radius, y + height)
      ctx.quadraticCurveTo(x - width / 2, y + height, x - width / 2, y + height - radius)
      ctx.lineTo(x - width / 2, y + radius)
      ctx.quadraticCurveTo(x - width / 2, y, x - width / 2 + radius, y)
      
      ctx.closePath()
      ctx.setFillStyle('#FFFFFF')
      ctx.fill()
      
      // 使用描边代替阴影
      ctx.setStrokeStyle('rgba(0, 0, 0, 0.1)')
      ctx.stroke()
    },

    // iOS设备气泡绘制
    drawIOSBubble(ctx, opts) {
      const { x, y, width, height, radius, triangleWidth, triangleHeight } = opts
      
      ctx.setShadow(0, 2, 4, 'rgba(0, 0, 0, 0.15)')
      ctx.beginPath()
      
      // 绘制圆角矩形
      ctx.moveTo(x - width / 2 + radius, y)
      ctx.arcTo(x + width / 2, y, x + width / 2, y + height, radius)
      ctx.arcTo(x + width / 2, y + height, x - width / 2, y + height, radius)
      ctx.arcTo(x - width / 2, y + height, x - width / 2, y, radius)
      ctx.arcTo(x - width / 2, y, x + width / 2, y, radius)
      
      // 绘制三角形
      ctx.moveTo(x - triangleWidth / 2, y + height)
      ctx.lineTo(x, y + height + triangleHeight)
      ctx.lineTo(x + triangleWidth / 2, y + height)
      
      ctx.closePath()
      ctx.setFillStyle('#FFFFFF')
      ctx.fill()
    },
    
    // 绘制网络图片
    getNetworkImage(url) {
      return new Promise(resolve => {
        const imageCache = this.data.imageCache;
        // 检查缓存
        if (imageCache[url]) {
          resolve(imageCache[url]);
          return;
        }
        
        // 检查是否为网络图片
        if (url.startsWith('http://') || url.startsWith('https://')) {
          // 下载网络图片
          wx.getImageInfo({
            src: url,
            success: (res) => {
              // 缓存图片路径
              imageCache[url] = res.path;
              this.setData({ imageCache });
              resolve(imageCache[url]);
            },
            fail: (err) => {
              console.error('网络图片加载失败:', url, err);
              resolve(url);
            }
          });
        } else {
          resolve(url);
        }
      });
    },

    // 处理触摸开始事件
    handleTouchStart(e) {
      const touches = e.touches;
      const mapState = { ...this.data.mapState }; // 创建状态的副本
      
      // 双指触摸开始（缩放）
      if (touches.length === 2) {
        // 记录缩放状态
        mapState.isPinching = true;
        mapState.isDragging = false; // 确保不会同时拖动
        mapState.startDistance = this.getDistance(touches[0], touches[1]);
        mapState.startScale = mapState.scale;
        
        // 记录两指中心点
        mapState.pinchCenterX = (touches[0].x + touches[1].x) / 2;
        mapState.pinchCenterY = (touches[0].y + touches[1].y) / 2;
        
        // 记录开始时的偏移量
        mapState.startTranslateX = mapState.translateX;
        mapState.startTranslateY = mapState.translateY;
      } 
      // 单指触摸开始（拖动）
      else if (touches.length === 1) {
        mapState.isDragging = true;
        mapState.isPinching = false; // 确保不会同时缩放
        mapState.startX = touches[0].x;
        mapState.startY = touches[0].y;
        // 记录当前的偏移量作为拖动的起始位置
        mapState.lastTranslateX = mapState.translateX;
        mapState.lastTranslateY = mapState.translateY;
      }
      
      this.setData({ mapState });
    },
    
    // 处理触摸移动事件
    handleTouchMove(e) {
      const touches = e.touches;
      const mapState = this.data.mapState;
      const { canvasWidth, canvasHeight } = this.data;
      const { imageWidth, imageHeight, baseScale } = mapState;
      
      // 双指缩放
      if (mapState.isPinching && touches.length === 2) {
        // 计算两指中心点
        const centerX = (touches[0].x + touches[1].x) / 2;
        const centerY = (touches[0].y + touches[1].y) / 2;
        
        // 计算缩放比例变化
        const currentDistance = this.getDistance(touches[0], touches[1]);
        const delta = currentDistance / mapState.startDistance;
        let newScale = mapState.startScale * delta;
        
        // 限制缩放范围
        // 计算能显示完整图片的最小缩放比例
        const minScale = Math.min(canvasWidth / imageWidth, canvasHeight / imageHeight);
        newScale = Math.max(minScale, Math.min(newScale, baseScale * 3));
        
        // 计算缩放前后的偏移差异
        const oldScaledWidth = imageWidth * mapState.scale;
        const oldScaledHeight = imageHeight * mapState.scale;
        const newScaledWidth = imageWidth * newScale;
        const newScaledHeight = imageHeight * newScale;
        
        // 计算鼠标位置相对于地图的比例
        const relativeX = (centerX - mapState.translateX) / oldScaledWidth;
        const relativeY = (centerY - mapState.translateY) / oldScaledHeight;
        
        // 计算新的偏移，保持缩放中心点不变
        const newTranslateX = centerX - newScaledWidth * relativeX;
        const newTranslateY = centerY - newScaledHeight * relativeY;
        
        // 应用新的缩放和位置
        this.setData({
          'mapState.scale': newScale,
          'mapState.translateX': newTranslateX,
          'mapState.translateY': newTranslateY,
          'renderCache.needsFullRedraw': true // 缩放时需要完全重绘
        }, () => {
          // 重新计算边界并限制拖动范围
          this.limitTranslate();
          
          // 使用节流函数减少重绘频率
          this.throttledDrawMap();
        });
      }
      // 单指拖动
      else if (mapState.isDragging && touches.length === 1) {
        // 计算从触摸开始点到当前位置的偏移
        const deltaX = touches[0].x - mapState.startX;
        const deltaY = touches[0].y - mapState.startY;
        
        // 基于初始位置计算新的偏移
        const newTranslateX = mapState.lastTranslateX + deltaX;
        const newTranslateY = mapState.lastTranslateY + deltaY;
        
        // 检查边界
        const limited = this.checkBoundary(newTranslateX, newTranslateY);
        
        // 仅当位置发生较大变化时才更新
        const minDelta = 2; // 最小变化阈值，减少不必要的重绘
        if (Math.abs(limited.x - mapState.translateX) > minDelta ||
            Math.abs(limited.y - mapState.translateY) > minDelta) {
          this.setData({
            'mapState.translateX': limited.x,
            'mapState.translateY': limited.y
          }, () => {
            // 使用节流函数减少重绘频率
            this.throttledDrawMap();
          });
        }
      }
    },
    
    // 节流函数，减少重绘频率
    throttledDrawMap() {
      if (!this._throttleTimer) {
        this._throttleTimer = setTimeout(() => {
          this.drawMap();
          this._throttleTimer = null;
        }, 16); // 约60fps
      }
    },
    
    // 检查边界并返回限制后的坐标
    checkBoundary(translateX, translateY) {
      const { scale, imageWidth, imageHeight } = this.data.mapState;
      const { canvasWidth, canvasHeight } = this.data;
      
      // 计算缩放后的地图尺寸
      const scaledWidth = imageWidth * scale;
      const scaledHeight = imageHeight * scale;
      
      let limitedX = translateX;
      let limitedY = translateY;
      
      // 如果缩放后的尺寸小于或等于画布尺寸，则居中显示
      if (scaledWidth <= canvasWidth) {
        limitedX = (canvasWidth - scaledWidth) / 2;
      } else {
        // 限制水平方向的拖动范围
        const maxTranslateX = 0;
        const minTranslateX = canvasWidth - scaledWidth;
        limitedX = Math.min(maxTranslateX, Math.max(limitedX, minTranslateX));
      }
      
      if (scaledHeight <= canvasHeight) {
        limitedY = (canvasHeight - scaledHeight) / 2;
      } else {
        // 限制垂直方向的拖动范围
        const maxTranslateY = 0;
        const minTranslateY = canvasHeight - scaledHeight;
        limitedY = Math.min(maxTranslateY, Math.max(limitedY, minTranslateY));
      }
      
      return { x: limitedX, y: limitedY };
    },
    
    // 限制拖动范围在边界内
    limitTranslate() {
      const { translateX, translateY } = this.data.mapState;
      const limited = this.checkBoundary(translateX, translateY);
      
      if (limited.x !== translateX || limited.y !== translateY) {
        this.setData({
          'mapState.translateX': limited.x,
          'mapState.translateY': limited.y
        });
      }
    },
    
    // 处理触摸结束事件
    handleTouchEnd() {
      const mapState = this.data.mapState;
      
      // 更新最后的状态
      if (mapState.isDragging) {
        mapState.lastTranslateX = mapState.translateX;
        mapState.lastTranslateY = mapState.translateY;
      }
      
      if (mapState.isPinching) {
        mapState.lastScale = mapState.scale;
      }
      
      // 重置触摸状态
      mapState.isDragging = false;
      mapState.isPinching = false;
      
      // 检查边界
      const limited = this.checkBoundary(mapState.translateX, mapState.translateY);
      if (limited.x !== mapState.translateX || limited.y !== mapState.translateY) {
        mapState.translateX = limited.x;
        mapState.translateY = limited.y;
        mapState.lastTranslateX = limited.x;
        mapState.lastTranslateY = limited.y;
      }
      
      this.setData({
        mapState,
        'renderCache.needsFullRedraw': true // 触摸结束时进行完整重绘
      }, () => {
        this.drawMap();
      });
    },
    
    // 处理Canvas点击事件
    // 计算单行文本内容
    formatTwoLines(text) {
      // 每行最大字符数（按中文字符计算）
      const maxChars = 40;
      let result = '';
      let count = 0;
      
      for (let i = 0; i < text.length; i++) {
        const char = text[i];
        const charCount = /[\u4e00-\u9fa5]/.test(char) ? 2 : 1;
        
        if (count + charCount > maxChars) {
          // 确保不会在单词中间截断
          const lastWord = result.match(/\w+$/);
          if (lastWord) {
            result = result.slice(0, -lastWord[0].length);
          }
          return result.trim() + '...';
        }
        
        count += charCount;
        result += char;
      }
      
      return result;
    },

    handleCanvasTap(e) {
      const x = e.detail.x
      const y = e.detail.y
      
      // 遍历所有标记点
      for (const marker of this.data.markers) {
        // 使用新的坐标转换函数计算标记点的屏幕坐标
        const screenPos = this.convertCoordinateToScreen(marker.x, marker.y)
        const markerX = screenPos.x
        const markerY = screenPos.y
        
        // 检查点击是否在标记点区域内（包括气泡区域）
        const clickRadius = 30 // 增大点击区域
        const dx = x - markerX
        const dy = y - markerY
        const distance = Math.sqrt(dx * dx + dy * dy)
        
        if (distance <= clickRadius) {
          this.getmappositionInfo(marker.id)
          return
        }
      }
    },
    
    // 隐藏店铺信息
    hideShopInfo() {
      this.setData({
        showShopInfoModal: false,
        currentShop: null
      });
    },
    
    // 计算两点之间的距离
    getDistance(touch1, touch2) {
      const dx = touch1.x - touch2.x;
      const dy = touch1.y - touch2.y;
      return Math.sqrt(dx * dx + dy * dy);
    },
    // 获取地图图片
    async getmapImg() {
      wx.showLoading({ title: '加载中...' })
      const { deviceInfo, theme } = this.data
      const isAndroid = deviceInfo.platform === 'android'
      
      try {
        // 优化图片尺寸计算 - 根据实际显示区域计算合适的尺寸
        // 减小初始加载的图片尺寸，提高加载速度
        const screenWidth = deviceInfo.windowWidth
        const screenHeight = deviceInfo.windowHeight
        const pixelRatio = deviceInfo.pixelRatio || 2
        
        // 计算初始加载的较小尺寸（仅为屏幕大小的1.5倍）
        const initialWidth = Math.min(1200, Math.round(screenWidth * pixelRatio * 1.5))
        const aspectRatio = 2276 / 3718
        const initialHeight = Math.round(initialWidth * aspectRatio)
        
        // 计算高质量图片的尺寸（用于后续加载）
        const highQualityWidth = Math.min(2000, Math.round(screenWidth * pixelRatio * 2))
        const highQualityHeight = Math.round(highQualityWidth * aspectRatio)
        
        // 图片质量参数 - 根据设备优化
        const initialQuality = isAndroid ? 85 : 95 // 初始加载使用较低质量
        const highQuality = isAndroid ? 95 : 100    // 高质量图片

        // 获取地图配置
        const res = await new Promise((resolve, reject) => {
          common.invokeAPI(
            `${getApp().globalData.domain}api/customv3/cztd/GetMerchantMapConfig`,
            { mallId: getApp().globalData.mallId },
            {
              successCallback: resolve,
              errorCallback: reject,
            }
          )
        })

        if (res.d.bizCode === 1) {
          const mapConfig = res.d.data
          
          // 优化的图片处理函数
          const processImage = async (url, width, height, quality, isHighQuality = false) => {
            try {
              // 确保使用HTTPS
              const secureUrl = url.replace(/^http:/, 'https:')
              
              // 优化图片URL
              const optimizedUrl = common.formatImgUrl(secureUrl, null, null, 3, 100, "_raw")
              
              // 下载图片到本地
              const downloadRes = await new Promise((resolve, reject) => {
                wx.downloadFile({
                  url: optimizedUrl,
                  success: resolve,
                  fail: reject,
                })
              })

              if (downloadRes.statusCode === 200) {
                return downloadRes.tempFilePath
              }
              throw new Error('下载失败')
            } catch (err) {
              console.error(`${isHighQuality ? '高质量' : '初始'}图片下载失败:`, err)
              
              // 降级策略：尝试直接使用原始URL
              try {
                const fallbackRes = await new Promise((resolve, reject) => {
                  wx.downloadFile({
                    url: url.replace(/^http:/, 'https:'),
                    success: resolve,
                    fail: reject,
                  })
                })
                
                if (fallbackRes.statusCode === 200) {
                  return fallbackRes.tempFilePath
                }
              } catch (fallbackErr) {
                console.error('降级加载失败:', fallbackErr)
              }
              
              throw err
            }
          }

          // 同时加载两个主题的初始图片
          const dayUrl = mapConfig.imageUrlA
          const nightUrl = mapConfig.imageUrlB
          
          try {
            // 并行加载两个主题的初始图片
            const [dayMap, nightMap] = await Promise.all([
              processImage(dayUrl, initialWidth, initialHeight, initialQuality),
              processImage(nightUrl, initialWidth, initialHeight, initialQuality)
            ])
            
            // 设置两个主题的图片
            this.setData({
              mapImages: {
                day: dayMap,
                night: nightMap
              },
              backgroundImages: {
                day: mapConfig.backgroundImageUrlA ? common.formatImgUrl(mapConfig.backgroundImageUrlA, null, null, 3, 100, "_raw") : '',
                night: mapConfig.backgroundImageUrlB ? common.formatImgUrl(mapConfig.backgroundImageUrlB, null, null, 3, 100, "_raw") : ''
              },
              mapConfig,
              'renderCache.needsFullRedraw': true
            }, () => {
              // 立即绘制地图
              this.drawMap()
              
              // 异步加载高质量图片
              setTimeout(() => {
                this.loadHighQualityMaps(mapConfig, highQualityWidth, highQualityHeight, highQuality)
              }, 100)
            })
            
            // 隐藏加载提示
            wx.hideLoading()
          } catch (imgErr) {
            console.error('初始图片加载失败:', imgErr)
            
            // 如果并行加载失败，尝试只加载当前主题
            try {
              const currentThemeUrl = theme === 'day' ? mapConfig.imageUrlA : mapConfig.imageUrlB
              const initialMap = await processImage(currentThemeUrl, initialWidth, initialHeight, initialQuality)
              
              this.setData({
                mapImages: {
                  [theme]: initialMap,
                },
              }, () => {
                this.drawMap()
                wx.hideLoading()
              })
            } catch (finalErr) {
              console.error('所有图片加载方式都失败:', finalErr)
              wx.hideLoading()
              wx.showToast({
                title: '地图加载失败',
                icon: 'none',
                duration: 2000
              })
            }
          }
        }
      } catch (err) {
        console.error('获取地图配置失败:', err)
        wx.hideLoading()
        wx.showToast({
          title: '加载失败，请重试',
          icon: 'none',
          duration: 2000,
        })
      }
    },
    
    // 异步加载高质量地图
    async loadHighQualityMaps(mapConfig, width, height, quality) {
      const { theme } = this.data
      const isAndroid = this.data.deviceInfo.platform === 'android'
      
      try {
        // 处理单个图片的函数
        const processImage = async (url) => {
          try {
            const secureUrl = url.replace(/^http:/, 'https:')
            const optimizedUrl = common.formatImgUrl(secureUrl, null, null, 3, 100, "_raw")
            
            const downloadRes = await new Promise((resolve, reject) => {
              wx.downloadFile({
                url: optimizedUrl,
                success: resolve,
                fail: reject,
              })
            })

            if (downloadRes.statusCode === 200) {
              return downloadRes.tempFilePath
            }
            return null
          } catch (err) {
            console.error('高质量图片加载失败:', err)
            return null
          }
        }
        
        // 优先加载当前主题的高质量图片
        const currentThemeUrl = theme === 'day' ? mapConfig.imageUrlA : mapConfig.imageUrlB
        const otherThemeUrl = theme === 'day' ? mapConfig.imageUrlB : mapConfig.imageUrlA
        
        // 先加载当前主题的高质量图片
        const highQualityMap = await processImage(currentThemeUrl)
        if (highQualityMap) {
          this.setData({
            [`mapImages.${theme}`]: highQualityMap
          }, () => {
            this.drawMap()
            
            // 再异步加载另一个主题的图片
            setTimeout(async () => {
              const otherThemeMap = await processImage(otherThemeUrl)
              if (otherThemeMap) {
                const otherTheme = theme === 'day' ? 'night' : 'day'
                this.setData({
                  [`mapImages.${otherTheme}`]: otherThemeMap
                })
              }
            }, 500)
          })
        }
      } catch (err) {
        console.error('加载高质量地图失败:', err)
      }
    },
    // 获取地图标记点
    async getmapposition(versionType = 1) {
      try {
        const res = await new Promise((resolve, reject) => {
          common.invokeAPI(
            `${getApp().globalData.domain}api/customv3/cztd/GetMerchantPositionList`,
            {
              mallId: getApp().globalData.mallId,
              usePage: false,
              pageIndex: 1,
              pageSize: 10,
              versionType: versionType,
            },
            {
              successCallback: resolve,
              errorCallback: reject,
            }
          )
        })

        if (res.d.bizCode === 1) {
          const mapdata = res.d.data?.data || []
          if (mapdata.length > 0) {
            const markers = mapdata.map((item) => {
              // 将原始坐标直接作为标准坐标系统使用
              // 用户期望原始坐标 (0,0) 显示在地图中心点
              // 标准坐标系统: 地图中心 (0, 0)，范围 [-1, 1]
              let originalX = parseFloat(item.locX) || 0
              let originalY = parseFloat(item.locY) || 0
              
              // 直接使用原始坐标作为标准坐标
              // 原始坐标 (0,0) -> 标准坐标 (0,0) 中心点
              // 原始坐标范围应该在 [-1, 1] 之间
              const standardX = originalX
              const standardY = originalY
              
              return {
                ...item,
                name: item.shopName,
                x: standardX,
                y: standardY,
                // 保留原始坐标用于调试
                originalX: originalX,
                originalY: originalY,
              }
            })
            
            
            this.setData({ markers })
          }
        }
      } catch (err) {
        console.error('获取标记点失败:', err)
      }
    },

    // 获取地图标记点
    getmappositionInfo(num) {
      var postData = {
        mallId: getApp().globalData.mallId,
        id:num,
        usePage:true,
        pageIndex:1,
        pageSize:10,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/cztd/GetMerchantPosition`, postData, {
        successCallback: (res)=>{
          let result = res.d
          if(result.bizCode==1){
            let mapinfo = result.data
            mapinfo.name = mapinfo.shopShortName || mapinfo.shopName
            mapinfo.logo = common.formatImgUrl(mapinfo.logo, 120, 120, 1, 100, '_raw')
            // 显示店铺信息
            this.setData({
              currentShop: mapinfo,
              showShopInfoModal: true,
            });
          }
        },
        errorCallback:(err)=>{
        },
      })
    },
  })
)


