/**
 * @fileoverview MP API 服务 - 非模块化版本
 * @description 提供统一的 API 调用接口，使用全局变量方式，适用于 Nunjucks 项目
 * @version 1.0.0
 * @author Holmes
 */

/**
 * API 配置
 * @type {Object}
 */
var MP_API_CONFIG = {
  baseURL: "/api/user",
  timeout: 30000,
};

/**
 * API 错误类
 * @class MpApiError
 * @param {string} message - 错误消息
 * @param {number} code - 错误代码
 * @param {any} data - 错误数据
 */
function MpApiError(message, code, data) {
  this.name = "MpApiError";
  this.message = message;
  this.code = code;
  this.data = data;
}
MpApiError.prototype = Object.create(Error.prototype);

/**
 * 网络错误类
 * @class MpNetworkError
 * @param {string} message - 错误消息
 */
function MpNetworkError(message) {
  this.name = "MpNetworkError";
  this.message = message || "网络错误，请检查网络连接";
}
MpNetworkError.prototype = Object.create(Error.prototype);

/**
 * MP API 工具类
 * @namespace MpAPI
 */
var MpAPI = {
  /**
   * 获取认证 Token
   * @memberof MpAPI
   * @returns {string|null} Token 字符串或 null
   */
  getAuthToken: function () {
    var cookies = document.cookie.split(";");
    for (var i = 0; i < cookies.length; i++) {
      var parts = cookies[i].trim().split("=");
      if (parts[0] === "auth_token" || parts[0] === "token") {
        return parts[1];
      }
    }
    return localStorage.getItem("auth_token") || localStorage.getItem("token");
  },

  /**
   * 创建请求头
   * @memberof MpAPI
   * @param {Object} customHeaders - 自定义请求头
   * @returns {Object} 完整的请求头对象
   */
  createHeaders: function (customHeaders) {
    customHeaders = customHeaders || {};
    var headers = {
      "Content-Type": "application/json",
    };

    for (var key in customHeaders) {
      if (customHeaders.hasOwnProperty(key)) {
        headers[key] = customHeaders[key];
      }
    }

    var token = this.getAuthToken();
    if (token) {
      headers["Authorization"] = "Bearer " + token;
    }

    return headers;
  },

  /**
   * 处理错误
   * @memberof MpAPI
   * @param {Error} error - 错误对象
   * @param {string} url - 请求 URL
   * @throws {MpApiError|MpNetworkError} 抛出处理后的错误
   */
  handleError: function (error, url) {
    console.error("[MP API Error] " + url, error);

    if (error.name === "AbortError") {
      throw new Error("请求超时，请重试");
    }

    if (error instanceof TypeError) {
      throw new MpNetworkError();
    }

    throw error;
  },

  /**
   * 显示错误提示
   * @memberof MpAPI
   * @param {string} message - 错误消息
   */
  showError: function (message) {
    if (window.App && window.App.showTips) {
      window.App.showTips(message);
    } else {
      alert(message);
    }
  },

  /**
   * GET 请求
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {Object} params - 查询参数
   * @returns {Promise<any>} 响应数据
   * @example
   * MpAPI.get('/checkin/checkInRecordListView', { MallId: 1 }).then(function(data) {
   *   console.log(data);
   * });
   */
  get: function (url, params) {
    var self = this;
    params = params || {};

    var fullURL = MP_API_CONFIG.baseURL + url;
    var queryParts = [];

    for (var key in params) {
      if (
        params.hasOwnProperty(key) &&
        params[key] !== undefined &&
        params[key] !== null
      ) {
        queryParts.push(
          encodeURIComponent(key) + "=" + encodeURIComponent(params[key]),
        );
      }
    }

    if (queryParts.length > 0) {
      fullURL += "?" + queryParts.join("&");
    }

    return fetch(fullURL, {
      method: "GET",
      headers: this.createHeaders(),
    })
      .then(function (response) {
        if (!response.ok) {
          throw new MpApiError(
            "HTTP Error: " + response.status,
            response.status,
            null,
          );
        }
        return response.json();
      })
      .then(function (res) {
        if (res) {
          if (res.Data && res.Data.Data) {
            res.data = res.Data.Data;
          } else {
            res.data = res.Data;
          }
        }
        return res;
      })
      .catch(function (error) {
        self.handleError(error, url);
      });
  },

  /**
   * 拼接 query 字符串
   * @memberof MpAPI
   * @param {Object} params - 查询参数
   * @returns {string} query 字符串（不含问号）
   */
  buildQuery: function (params) {
    params = params || {};
    var queryParts = [];
    for (var key in params) {
      if (
        params.hasOwnProperty(key) &&
        params[key] !== undefined &&
        params[key] !== null
      ) {
        queryParts.push(
          encodeURIComponent(key) + "=" + encodeURIComponent(params[key]),
        );
      }
    }
    return queryParts.join("&");
  },

  /**
   * POST 请求
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {Object} data - 请求体数据
   * @param {Object} [options] - 可选配置
   * @param {Object} [options.query] - 拼接到 URL 的 query 参数
   * @returns {Promise<any>} 响应数据
   * @example
   * MpAPI.post('/checkin/edit', { MallId: 1 }).then(function(data) {
   *   console.log(data);
   * });
   * // 入参作为 query：
   * MpAPI.post('/aiReceiptSaaS/receiptShopRuleConfig', null, { query: { id: 1, mallID: 2 } });
   */
  post: function (url, data, options) {
    var self = this;
    data = data || {};
    options = options || {};

    var fullURL = MP_API_CONFIG.baseURL + url;
    if (options.query) {
      var queryString = this.buildQuery(options.query);
      if (queryString) {
        fullURL += (fullURL.indexOf("?") === -1 ? "?" : "&") + queryString;
      }
    }

    return fetch(fullURL, {
      method: "POST",
      headers: this.createHeaders(),
      body: JSON.stringify(data),
    })
      .then(function (response) {
        if (!response.ok) {
          throw new MpApiError(
            "HTTP Error: " + response.status,
            response.status,
            null,
          );
        }
        return response.json();
      })
      .then(function (res) {
        if (res) {
          if (res.Data && res.Data.Data) {
            res.data = res.Data.Data;
          } else {
            res.data = res.Data;
          }
        }
        return res;
      })
      .catch(function (error) {
        self.handleError(error, url);
      });
  },

  /**
   * POST 请求（FormData 方式）
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {FormData|Object|Array} data - 请求体数据，可直接传入 FormData 或会被转换为 FormData
   * @param {Object} [options] - 可选配置
   * @param {Object} [options.query] - 拼接到 URL 的 query 参数
   * @returns {Promise<any>} 响应数据
   * @example
   * // 直接传入 FormData
   * var fd = new FormData();
   * fd.append('formdata', JSON.stringify([{ ID: 1, MallID: 2 }]));
   * MpAPI.postFormData('/bonus/doEditBonusClearRule', fd).then(function(data) {
   *   console.log(data);
   * });
   */
  postFormData: function (url, data, options) {
    options = options || {};
    options.encoding = 'formData';
    return this.postForm(url, data, options);
  },

  /**
   * POST 请求（x-www-form-urlencoded + JSON 字符串方式）
   * 兼容旧 .NET 后端接口，将数组数据序列化为 formdata=JSON.stringify(array) 格式
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {FormData|Object|Array} data - 请求体数据
   * @param {Object} [options] - 可选配置
   * @param {Object} [options.query] - 拼接到 URL 的 query 参数
   * @param {string} [options.fieldName='formdata'] - 数组数据序列化时的字段名
   * @returns {Promise<any>} 响应数据
   * @example
   * // 数组数据会被序列化为 formdata=[{"ID":1,"MallID":2}]
   * MpAPI.postFormUrlEncoded('/bonus/doEditBonusClearRule', [{ ID: 1, MallID: 2 }], {query: {mallId: 10296}}).then(function(data) {
   *   console.log(data);
   * });
   */
  postFormUrlEncoded: function (url, data, options) {
    options = options || {};
    options.encoding = 'urlEncoded';
    return this.postForm(url, data, options);
  },

  /**
   * POST 表单请求（统一实现）
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {FormData|Object|Array} data - 请求体数据
   * @param {Object} options - 配置
   * @param {Object} [options.query] - 拼接到 URL 的 query 参数
   * @param {string} [options.encoding='formData'] - 编码方式：'formData' 或 'urlEncoded'
   * @param {string} [options.fieldName='formdata'] - urlEncoded 模式下数组序列化的字段名
   * @returns {Promise<any>} 响应数据
   */
  postForm: function (url, data, options) {
    var self = this;
    data = data || {};
    options = options || {};
    var encoding = options.encoding || 'formData';
    var fieldName = options.fieldName || 'formdata';

    var fullURL = MP_API_CONFIG.baseURL + url;
    if (options.query) {
      var queryString = this.buildQuery(options.query);
      if (queryString) {
        fullURL += (fullURL.indexOf("?") === -1 ? "?" : "&") + queryString;
      }
    }

    var body;
    var headers = {};

    if (encoding === 'urlEncoded') {
      // x-www-form-urlencoded + JSON 字符串方式
      // 数组: formdata=[{...}]，对象: key1=val1&key2=val2
      var params = [];
      if (Array.isArray(data)) {
        params.push(encodeURIComponent(fieldName) + '=' + encodeURIComponent(JSON.stringify(data)));
      } else if (typeof data === 'object' && !(data instanceof FormData)) {
        for (var key in data) {
          if (data.hasOwnProperty(key)) {
            params.push(encodeURIComponent(key) + '=' + encodeURIComponent(data[key]));
          }
        }
      }
      body = params.join('&');
      headers['Content-Type'] = 'application/x-www-form-urlencoded; charset=UTF-8';
    } else {
      // FormData 方式（默认）
      if (data instanceof FormData) {
        body = data;
      } else {
        var formData = new FormData();
        if (Array.isArray(data)) {
          data.forEach(function (item, index) {
            for (var key in item) {
              if (item.hasOwnProperty(key)) {
                formData.append("formdata[" + index + "][" + key + "]", item[key]);
              }
            }
          });
        } else if (typeof data === "object") {
          for (var key in data) {
            if (data.hasOwnProperty(key)) {
              formData.append(key, data[key]);
            }
          }
        }
        body = formData;
      }
    }

    return fetch(fullURL, {
      method: "POST",
      headers: headers,
      body: body,
    })
      .then(function (response) {
        if (!response.ok) {
          throw new MpApiError(
            "HTTP Error: " + response.status,
            response.status,
            null,
          );
        }
        return response.json();
      })
      .then(function (res) {
        if (res) {
          if (res.Data && res.Data.Data) {
            res.data = res.Data.Data;
          } else {
            res.data = res.Data;
          }
        }
        return res;
      })
      .catch(function (error) {
        self.handleError(error, url);
      });
  },

  /**
   * 文件上传
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {File} file - 要上传的文件对象
   * @param {string} fieldName - 表单字段名称，默认为 'file'
   * @returns {Promise<any>} 响应数据
   * @example
   * var fileInput = document.querySelector('input[type="file"]');
   * MpAPI.upload('/uploadPosImage', fileInput.files[0]).then(function(data) {
   *   console.log(data);
   * });
   */
  upload: function (url, file, fieldName) {
    var self = this;
    fieldName = fieldName || "file";

    // 验证文件类型
    var allowedTypes = [
      "image/jpeg",
      "image/png",
      "image/gif",
      "image/webp",
      "application/pdf",
    ];
    if (allowedTypes.indexOf(file.type) === -1) {
      throw new Error("不支持的文件类型: " + file.type);
    }

    // 验证文件大小（最大 10MB）
    var maxSize = 10 * 1024 * 1024;
    if (file.size > maxSize) {
      throw new Error("文件大小超过限制: " + maxSize / 1024 / 1024 + "MB");
    }

    var fullURL = MP_API_CONFIG.baseURL + url;
    var formData = new FormData();
    formData.append(fieldName, file);

    return fetch(fullURL, {
      method: "POST",
      body: formData,
    })
      .then(function (response) {
        if (!response.ok) {
          throw new MpApiError(
            "HTTP Error: " + response.status,
            response.status,
            null,
          );
        }
        return response.json();
      })
      .catch(function (error) {
        self.handleError(error, url);
      });
  },

  /**
   * 文件下载
   * @memberof MpAPI
   * @param {string} url - 请求 URL（相对路径）
   * @param {Object} params - 请求参数
   * @returns {Promise<Blob>} 文件 Blob 对象
   * @example
   * MpAPI.download('/checkin/exportCheckInRecordByCondition', { MallId: 1 }).then(function(blob) {
   *   MpAPI.downloadBlob(blob, '签到记录.xlsx');
   * });
   */
  download: function (url, params) {
    var self = this;
    params = params || {};

    var fullURL = MP_API_CONFIG.baseURL + url;

    // 将参数拼接到查询字符串
    var queryString = Object.keys(params)
      .map(function (key) {
        return encodeURIComponent(key) + "=" + encodeURIComponent(params[key]);
      })
      .join("&");

    if (queryString) {
      fullURL += (fullURL.indexOf("?") === -1 ? "?" : "&") + queryString;
    }

    return fetch(fullURL, {
      method: "GET",
      headers: this.createHeaders(),
    })
      .then(function (response) {
        if (!response.ok) {
          throw new MpApiError(
            "HTTP Error: " + response.status,
            response.status,
            null,
          );
        }
        return response.blob();
      })
      .catch(function (error) {
        self.handleError(error, url);
      });
  },

  /**
   * 下载 Blob 文件
   * @memberof MpAPI
   * @param {Blob} blob - Blob 对象
   * @param {string} filename - 文件名
   * @example
   * MpAPI.download('/checkin/exportCheckInRecordByCondition', { MallId: 1 }).then(function(blob) {
   *   MpAPI.downloadBlob(blob, '签到记录.xlsx');
   * });
   */
  downloadBlob: function (blob, filename) {
    var url = window.URL.createObjectURL(blob);
    var a = document.createElement("a");
    a.href = url;
    a.download = filename;
    a.click();
    window.URL.revokeObjectURL(url);
  },
};

// 导出全局对象
window.MpAPI = MpAPI;
window.MpApiError = MpApiError;
window.MpNetworkError = MpNetworkError;
