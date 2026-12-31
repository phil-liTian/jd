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
/******/ 	return __webpack_require__(__webpack_require__.s = 2);
/******/ })
/************************************************************************/
/******/ ({

/***/ 2:
/***/ (function(module, exports, __webpack_require__) {

"use strict";


// components/frame-player/frame-player.js
Component({
    properties: {
        fps: {
            type: Number,
            value: 30
        },
        loop: {
            type: Boolean,
            value: false
        },
        bufferSize: {
            type: Number,
            value: 10
        },
        tkmPath: {
            type: String,
            value: ''
        },
        skipTop: {
            type: Number,
            value: 0
        },
        zIndex: {
            type: Number,
            value: 10
        }
    },
    data: {
        canvasWidth: 0,
        canvasHeight: 0,
        touchStartX: 0,
        currentTranslateX: 0,
        visible: true,
        imageUrls: [],
        imageXOffset: 0
    },
    lifetimes: {
        ready: function ready() {
            var _this = this;

            var systemInfo = wx.getSystemInfoSync();
            var screenHeight = systemInfo.windowHeight;
            var screenWidth = systemInfo.windowWidth;
            // 保持原比例（1080×1440）
            var originalWidth = 1080;
            var originalHeight = 1440;
            // 根据屏幕高度计算 canvas 宽度
            var canvasWidth = screenHeight * originalWidth / originalHeight;
            var canvasHeight = screenHeight;
            // const canvasWidth = screenWidth;
            // const canvasHeight = (screenWidth * originalHeight) / originalWidth;
            var imageUrls = Array.from({ length: 114 }, function (_, i) {
                return String(i + 423).padStart(8, '0');
            }).map(function (i) {
                return 'https://cdn.yuanjingos.com/a/tkm/wechat_open_1020/Untitled1_' + i + '.png';
            });
            this.setData({
                imageUrls: imageUrls,
                canvasWidth: canvasWidth,
                canvasHeight: canvasHeight,
                imageXOffset: (screenWidth - canvasWidth) / 2
            }, function () {
                _this.initCanvas();
            });
        },
        detached: function detached() {
            this.destroy();
        }
    },
    methods: {
        initCanvas: function initCanvas() {
            this.isDestroyed = false;
            this.ctx = wx.createCanvasContext('animationCanvas', this);
            this.images = [];
            this.loadedCount = 0;
            this.currentFrame = 0;
            this.isPlaying = false;
            this.startPreloading();
        },
        startPreloading: function startPreloading() {
            var _this2 = this;

            this.data.imageUrls.forEach(function (url, index) {
                wx.getImageInfo({
                    src: url,
                    success: function success(res) {
                        if (_this2.isDestroyed) return;
                        _this2.images[index] = res.path;
                        _this2.loadedCount++;
                        // 缓冲足够后自动播放
                        if (_this2.loadedCount >= _this2.properties.bufferSize && !_this2.isPlaying) {
                            _this2.play();
                        }
                    },
                    fail: function fail(err) {
                        if (_this2.isDestroyed) return;
                        console.error('图片加载失败:', url, err);
                    }
                });
            });
        },
        play: function play() {
            if (this.isPlaying || !this.images.length) return;
            this.isPlaying = true;
            this.lastTime = Date.now();
            this.interval = 1000 / this.properties.fps;
            this.animate();
        },
        animate: function animate() {
            var _this3 = this;

            if (!this.isPlaying) return;
            var now = Date.now();
            var delta = now - this.lastTime;
            if (delta >= this.interval) {
                this.drawFrame();
                this.lastTime = now - delta % this.interval;
            }
            setTimeout(function () {
                return _this3.animate();
            }, 0);
        },
        drawFrame: function drawFrame() {
            if (!this.images[this.currentFrame]) return;
            this.ctx.clearRect(0, 0, this.data.canvasWidth, this.data.canvasHeight);
            this.ctx.drawImage(this.images[this.currentFrame], this.data.imageXOffset, 0, this.data.canvasWidth, this.data.canvasHeight);
            this.ctx.draw();
            this.currentFrame++;
            if (this.currentFrame >= this.data.imageUrls.length) {
                if (this.properties.loop) {
                    this.currentFrame = 0;
                } else {
                    this.closeView();
                }
            }
        },
        stop: function stop() {
            this.isPlaying = false;
            this.currentFrame = 0;
            this.setData({ visible: false });
        },
        destroy: function destroy() {
            this.isDestroyed = true;
            this.stop();
            this.images = null;
            this.ctx = null;
        },
        closeView: function closeView() {
            this.destroy();
            this.triggerEvent('close', {}, {});
        },
        openTKM: function openTKM() {
            this.closeView();
            wx.navigateTo({
                url: this.properties.tkmPath
            });
        }
    }
});

/***/ })

/******/ });
//# sourceMappingURL=index.js.map