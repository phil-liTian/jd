module.exports =
/******/ (function(modules) { // webpackBootstrap
/******/ 	// The module cache
/******/ 	var installedModules = {};
/******/
/******/ 	// The require function
/******/ 	function __webpack_require__(moduleId) {
/******/
/******/ 		// Check if module is in cache
/******/ 		if(installedModules[moduleId]) {
/******/ 			return installedModules[moduleId].exports;
/******/ 		}
/******/ 		// Create a new module (and put it into the cache)
/******/ 		var module = installedModules[moduleId] = {
/******/ 			i: moduleId,
/******/ 			l: false,
/******/ 			exports: {}
/******/ 		};
/******/
/******/ 		// Execute the module function
/******/ 		modules[moduleId].call(module.exports, module, module.exports, __webpack_require__);
/******/
/******/ 		// Flag the module as loaded
/******/ 		module.l = true;
/******/
/******/ 		// Return the exports of the module
/******/ 		return module.exports;
/******/ 	}
/******/
/******/
/******/ 	// expose the modules object (__webpack_modules__)
/******/ 	__webpack_require__.m = modules;
/******/
/******/ 	// expose the module cache
/******/ 	__webpack_require__.c = installedModules;
/******/
/******/ 	// define getter function for harmony exports
/******/ 	__webpack_require__.d = function(exports, name, getter) {
/******/ 		if(!__webpack_require__.o(exports, name)) {
/******/ 			Object.defineProperty(exports, name, { enumerable: true, get: getter });
/******/ 		}
/******/ 	};
/******/
/******/ 	// define __esModule on exports
/******/ 	__webpack_require__.r = function(exports) {
/******/ 		if(typeof Symbol !== 'undefined' && Symbol.toStringTag) {
/******/ 			Object.defineProperty(exports, Symbol.toStringTag, { value: 'Module' });
/******/ 		}
/******/ 		Object.defineProperty(exports, '__esModule', { value: true });
/******/ 	};
/******/
/******/ 	// create a fake namespace object
/******/ 	// mode & 1: value is a module id, require it
/******/ 	// mode & 2: merge all properties of value into the ns
/******/ 	// mode & 4: return value when already ns object
/******/ 	// mode & 8|1: behave like require
/******/ 	__webpack_require__.t = function(value, mode) {
/******/ 		if(mode & 1) value = __webpack_require__(value);
/******/ 		if(mode & 8) return value;
/******/ 		if((mode & 4) && typeof value === 'object' && value && value.__esModule) return value;
/******/ 		var ns = Object.create(null);
/******/ 		__webpack_require__.r(ns);
/******/ 		Object.defineProperty(ns, 'default', { enumerable: true, value: value });
/******/ 		if(mode & 2 && typeof value != 'string') for(var key in value) __webpack_require__.d(ns, key, function(key) { return value[key]; }.bind(null, key));
/******/ 		return ns;
/******/ 	};
/******/
/******/ 	// getDefaultExport function for compatibility with non-harmony modules
/******/ 	__webpack_require__.n = function(module) {
/******/ 		var getter = module && module.__esModule ?
/******/ 			function getDefault() { return module['default']; } :
/******/ 			function getModuleExports() { return module; };
/******/ 		__webpack_require__.d(getter, 'a', getter);
/******/ 		return getter;
/******/ 	};
/******/
/******/ 	// Object.prototype.hasOwnProperty.call
/******/ 	__webpack_require__.o = function(object, property) { return Object.prototype.hasOwnProperty.call(object, property); };
/******/
/******/ 	// __webpack_public_path__
/******/ 	__webpack_require__.p = "";
/******/
/******/
/******/ 	// Load entry module and return exports
/******/ 	return __webpack_require__(__webpack_require__.s = 0);
/******/ })
/************************************************************************/
/******/ ([
/* 0 */
/***/ (function(module, exports, __webpack_require__) {

"use strict";


Component({
    /**
     * 组件的属性列表
     */
    properties: {
        zIndex: {
            type: Number,
            value: 10
        },
        tkmPath: {
            type: String,
            value: ''
        },
        initialX: {
            type: Number,
            value: 0
        },
        initialY: {
            type: Number,
            value: 0
        },
        moveMinY: {
            type: Number,
            value: 0
        }
    },
    /**
     * 组件的初始数据
     */
    data: {
        ballX: 0,
        ballY: 0,
        isDragging: false,
        startX: 0,
        startY: 0,
        isMinimized: false,
        ballSize: 60,
        miniBallSize: 40,
        screenWidth: 0,
        screenHeight: 0,
        snapDistance: 20,
        lastMoveTime: 0,
        lastX: 0,
        lastY: 0,
        velocityX: 0,
        velocityY: 0,
        animating: false,
        ballTransition: 'none',
        initialRender: true,
        animateIn: false
    },
    lifetimes: {
        attached: function attached() {
            var _this = this;

            // 修复API错误，使用正确的系统信息API
            var systemInfo = wx.getSystemInfoSync();
            // 获取初始球大小
            var initialBallSize = this.data.isMinimized ? this.data.miniBallSize : this.data.ballSize;
            // 尝试恢复上次位置
            var initialX = void 0,
                initialY = void 0;
            var savedPosition = wx.getStorageSync('floatingBallPosition');
            if (savedPosition) {
                try {
                    var position = JSON.parse(savedPosition);
                    // 确保位置不会超出屏幕
                    var restoredX = this.properties.initialX || position.x;
                    var maxX = systemInfo.windowWidth - this.getCurrentBallSize();
                    if (restoredX > maxX) {
                        restoredX = maxX;
                    }
                    initialX = restoredX;
                    initialY = this.properties.initialY || position.y;
                } catch (e) {
                    console.error('恢复位置失败', e);
                    // 如果恢复失败，使用右侧边缘作为默认位置
                    initialX = systemInfo.windowWidth - initialBallSize;
                    initialY = this.properties.initialY || 100;
                }
            } else {
                // 无保存位置时，使用右侧边缘作为默认位置
                // 精确计算右侧边缘位置，使用 initialBallSize 而不是调用函数
                initialX = systemInfo.windowWidth - initialBallSize;
                initialY = this.properties.initialY || 100;
            }
            var initData = {
                ballX: initialX,
                ballY: initialY,
                screenWidth: systemInfo.windowWidth,
                screenHeight: systemInfo.windowHeight
            };
            console.log('init', initData);
            this.setData(initData);
            // 初始化动画相关属性
            this.animationTimer = null;
            // 强制确保初始位置在屏幕边缘
            wx.nextTick(function () {
                // 在视图层渲染完成后，校准位置到屏幕边缘
                var currentSize = _this.getCurrentBallSize();
                var exactRightEdge = systemInfo.windowWidth - currentSize;
                if (Math.abs(_this.data.ballX - exactRightEdge) > 2) {
                    // 如果误差超过2像素
                    _this.setData({
                        ballX: exactRightEdge
                    });
                }
                // 延迟启用渐入动画，确保位置已经正确
                setTimeout(function () {
                    _this.setData({
                        animateIn: true
                    });
                    // 动画完成后启用位置过渡效果并移除初始渲染标记
                    setTimeout(function () {
                        _this.setData({
                            initialRender: false,
                            ballTransition: 'left 0.3s ease-out, top 0.3s ease-out'
                        });
                    }, 600); // 与动画时长一致
                }, 50);
            });
        },
        detached: function detached() {
            // 组件销毁时清理资源
            if (this.animationTimer) {
                clearTimeout(this.animationTimer);
                this.animationTimer = null;
            }
        }
    },
    /**
     * 组件的方法列表
     */
    methods: {
        onTouchStart: function onTouchStart(e) {
            // 如果正在动画中，停止动画
            if (this.data.animating) {
                this.stopAnimation();
            }
            this.setData({
                isDragging: true,
                startX: e.touches[0].clientX - this.data.ballX,
                startY: e.touches[0].clientY - this.data.ballY,
                lastMoveTime: Date.now(),
                lastX: this.data.ballX,
                lastY: this.data.ballY,
                velocityX: 0,
                velocityY: 0,
                ballTransition: 'none'
            });
        },
        onTouchMove: function onTouchMove(e) {
            if (this.data.isDragging) {
                var touchX = e.touches[0].clientX;
                var touchY = e.touches[0].clientY;
                var currentTime = Date.now();
                var timeElapsed = currentTime - this.data.lastMoveTime;
                // 更新位置
                var newX = touchX - this.data.startX;
                var newY = touchY - this.data.startY;
                // 计算速度 (像素/毫秒)
                if (timeElapsed > 0) {
                    var velocityX = (newX - this.data.lastX) / timeElapsed;
                    var velocityY = (newY - this.data.lastY) / timeElapsed;
                    // 平滑速度计算
                    this.setData({
                        velocityX: velocityX,
                        velocityY: velocityY,
                        lastMoveTime: currentTime,
                        lastX: newX,
                        lastY: newY
                    });
                }
                // 限制边界
                var minX = 0;
                var maxX = this.data.screenWidth - this.getCurrentBallSize();
                var minY = this.properties.moveMinY || 0;
                var maxY = this.data.screenHeight - this.getCurrentBallSize();
                newX = Math.max(minX, Math.min(newX, maxX));
                newY = Math.max(minY, Math.min(newY, maxY));
                this.setData({
                    ballX: newX,
                    ballY: newY
                });
            }
        },
        onTouchEnd: function onTouchEnd() {
            if (!this.data.isDragging) return;
            this.setData({
                isDragging: false,
                ballTransition: 'left 0.3s ease-out, top 0.3s ease-out'
            });
            // 保存位置到本地存储
            this.savePosition();
            // 使用惯性和吸附结合
            var velocity = Math.sqrt(this.data.velocityX * this.data.velocityX + this.data.velocityY * this.data.velocityY);
            // 如果有明显的移动速度，使用惯性滑动
            if (velocity > 5) {
                this.startInertiaAnimation();
            } else {
                // 否则直接吸附
                this.snapToBorder();
            }
        },
        // 开始惯性动画
        startInertiaAnimation: function startInertiaAnimation() {
            var _this2 = this;

            var friction = 0.95; // 摩擦系数
            var vx = this.data.velocityX * 100; // 转换为合适的初始速度
            var vy = this.data.velocityY * 100;
            var x = this.data.ballX;
            var y = this.data.ballY;
            this.setData({
                animating: true,
                ballTransition: 'none'
            });
            // 使用小程序的定时器实现惯性动画
            var doFrame = function doFrame() {
                if (!_this2.data.animating) return;
                // 应用摩擦力
                vx *= friction;
                vy *= friction;
                // 更新位置
                x += vx;
                y += vy;
                // 检查边界
                var minX = 0;
                var maxX = _this2.data.screenWidth - _this2.getCurrentBallSize();
                var minY = 0;
                var maxY = _this2.data.screenHeight - _this2.getCurrentBallSize();
                // 碰撞边界反弹
                if (x < minX) {
                    x = minX;
                    vx = -vx * 0.5; // 反弹时损失能量
                } else if (x > maxX) {
                    x = maxX;
                    vx = -vx * 0.5;
                }
                if (y < minY) {
                    y = minY;
                    vy = -vy * 0.5;
                } else if (y > maxY) {
                    y = maxY;
                    vy = -vy * 0.5;
                }
                // 直接更新视图
                _this2.setData({
                    ballX: x,
                    ballY: y
                });
                // 如果速度足够小，停止动画并吸附
                if (Math.abs(vx) < 0.5 && Math.abs(vy) < 0.5) {
                    _this2.stopAnimation();
                    _this2.snapToBorder();
                    return;
                }
                // 继续下一帧
                _this2.animationTimer = setTimeout(doFrame, 16);
            };
            // 开始第一帧
            this.animationTimer = setTimeout(doFrame, 16);
        },
        // 停止动画
        stopAnimation: function stopAnimation() {
            if (this.animationTimer) {
                clearTimeout(this.animationTimer);
                this.animationTimer = null;
            }
            this.setData({
                animating: false,
                ballTransition: 'left 0.3s ease-out, top 0.3s ease-out'
            });
        },
        // 吸附到边缘
        snapToBorder: function snapToBorder() {
            var _this3 = this;

            var targetX = this.data.ballX;
            var halfWidth = this.data.screenWidth / 2;
            // 判断吸附到哪一边
            if (this.data.ballX < halfWidth) {
                targetX = 0; // 吸附到左边
            } else {
                targetX = this.data.screenWidth - this.getCurrentBallSize(); // 吸附到右边
            }
            // 确保有过渡效果
            this.setData({
                ballTransition: 'left 0.3s ease-out, top 0.3s ease-out',
                ballX: targetX
            }, function () {
                // 保存最终位置
                _this3.savePosition();
            });
        },
        // 保存位置到本地存储
        savePosition: function savePosition() {
            try {
                wx.setStorageSync('floatingBallPosition', JSON.stringify({
                    x: this.data.ballX,
                    y: this.data.ballY
                }));
            } catch (e) {
                console.error('保存位置失败', e);
            }
        },
        onBallClick: function onBallClick() {
            var _this4 = this;

            // 如果是拖动后的点击，不触发状态切换
            if (this.data.isDragging) return;
            if (!this.properties.tkmPath) {
                return;
            }
            wx.navigateTo({
                url: this.properties.tkmPath
            });
            // 切换最小化状态
            var newMinimizedState = false;
            // 获取当前位置
            var newX = this.data.ballX;
            var newY = this.data.ballY;
            // 根据不同的状态切换调整悬浮球位置
            if (newMinimizedState) {
                // 从正常状态切换到最小化状态
                // 如果靠近右边缘，当尺寸变小后保持贴边
                var currentSize = this.data.ballSize;
                var newSize = this.data.miniBallSize;
                var maxX = this.data.screenWidth - currentSize;
                // 如果当前贴近或贴着右边缘
                if (Math.abs(newX - maxX) < this.data.snapDistance || newX >= maxX) {
                    // 重新计算位置，使其贴着右边缘
                    newX = this.data.screenWidth - newSize;
                }
                this.setData({
                    isMinimized: newMinimizedState,
                    ballX: newX,
                    ballTransition: 'left 0.3s ease-out, top 0.3s ease-out'
                });
            } else {
                // 从最小化状态切换到正常状态，需要检查是否需要调整位置
                var _maxX = this.data.screenWidth - this.data.ballSize;
                var maxY = this.data.screenHeight - this.data.ballSize;
                // 如果超出右边界，吸附到右边
                if (newX > _maxX) {
                    newX = _maxX;
                }
                // 如果超出下边界，吸附到下边
                if (newY > maxY) {
                    newY = maxY;
                }
                this.setData({
                    isMinimized: newMinimizedState,
                    ballX: newX,
                    ballY: newY,
                    ballTransition: 'left 0.3s ease-out, top 0.3s ease-out'
                });
            }
            // 保存位置
            this.savePosition();
            // 延迟执行边缘吸附，确保状态已更新
            setTimeout(function () {
                // 自动吸附到边缘
                var halfWidth = _this4.data.screenWidth / 2;
                var currentBallSize = _this4.getCurrentBallSize();
                // 根据悬浮球位置决定吸附方向
                if (Math.abs(_this4.data.ballX) < _this4.data.snapDistance) {
                    // 靠近左边缘，吸附到左边
                    _this4.setData({
                        ballX: 0
                    }, function () {
                        _this4.savePosition();
                    });
                } else if (Math.abs(_this4.data.ballX - (_this4.data.screenWidth - currentBallSize)) < _this4.data.snapDistance) {
                    // 靠近右边缘，吸附到右边
                    _this4.setData({
                        ballX: _this4.data.screenWidth - currentBallSize
                    }, function () {
                        _this4.savePosition();
                    });
                }
            }, 50); // 短暂延迟确保状态已更新
        },
        // 辅助方法：获取当前悬浮球实际大小
        getCurrentBallSize: function getCurrentBallSize() {
            return this.data.isMinimized ? this.data.miniBallSize : this.data.ballSize;
        }
    }
});

/***/ })
/******/ ]);
//# sourceMappingURL=index.js.map