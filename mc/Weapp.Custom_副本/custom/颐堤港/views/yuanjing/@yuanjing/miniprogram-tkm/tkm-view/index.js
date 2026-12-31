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
/******/ 	return __webpack_require__(__webpack_require__.s = 1);
/******/ })
/************************************************************************/
/******/ ([
/* 0 */,
/* 1 */
/***/ (function(module, exports, __webpack_require__) {

"use strict";


var _typeof = typeof Symbol === "function" && typeof Symbol.iterator === "symbol" ? function (obj) { return typeof obj; } : function (obj) { return obj && typeof Symbol === "function" && obj.constructor === Symbol && obj !== Symbol.prototype ? "symbol" : typeof obj; };

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    ticket: {
      type: String,
      value: ''
    },
    authPath: {
      type: String,
      value: ''
    },
    mallCode: {
      type: String,
      value: ''
    },
    debug: {
      type: Boolean,
      value: false
    },
    env: {
      type: String,
      value: 'prod'
    },
    transferPath: {
      type: String,
      value: ''
    },
    extraParams: {
      type: Object,
      value: null
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    ticket: '',
    authPath: '',
    mallCode: '',
    webViewUrl: ''
  },

  /**
   * 组件的方法列表
   */
  methods: {},
  lifetimes: {
    attached: function attached() {
      var _data = this.data,
          mallCode = _data.mallCode,
          authPath = _data.authPath,
          transferPath = _data.transferPath;

      if (!mallCode || !authPath) {
        console.error('\u7F3A\u5C11\u5FC5\u586B\u53C2\u6570 authPath = ' + authPath + ' mallCode = ' + mallCode);
        return;
      }

      var accountInfo = wx.getAccountInfoSync();
      var host = 'https://tkmates.swireproperties.com.cn';
      if (this.properties.env === 'pre') {
        host = 'https://uat-tkmates.swireproperties.com.cn';
      }
      var url = host + '/?mallCode=' + mallCode + '&authPath=' + encodeURIComponent(authPath) + '&miniAppId=' + accountInfo.miniProgram.appId;

      if (transferPath) {
        url = url.concat('&transferPath=' + encodeURIComponent(transferPath));
      }

      var extraParams = this.properties.extraParams;

      if (extraParams && (typeof extraParams === 'undefined' ? 'undefined' : _typeof(extraParams)) === 'object') {
        var qs = Object.keys(extraParams).filter(function (k) {
          return extraParams[k] !== undefined && extraParams[k] !== null && extraParams[k] !== '';
        }).map(function (k) {
          var v = extraParams[k];
          var val = (typeof v === 'undefined' ? 'undefined' : _typeof(v)) === 'object' ? JSON.stringify(v) : String(v);
          return encodeURIComponent(k) + '=' + encodeURIComponent(val);
        }).join('&');
        if (qs) url = url.concat('&' + qs);
      }

      if (this.properties.debug) {
        url = url.concat('&devtool=true');
      }

      this.setData({ webViewUrl: url });
    }
  }
});

/***/ })
/******/ ]);
//# sourceMappingURL=index.js.map