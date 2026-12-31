import { Message } from "element-ui";
import store from '../store/index.js';
class XHRRequest {
  constructor(config = {}) {
    this.defaults = {
      baseURL: '',
      timeout: 50000,
      headers: { "Content-Type": "application/json" },
      withCredentials: true,
      ...config
    };
    this.interceptors = {
      request: [],
      response: []
    };
  }

  create(config) {
    return new XHRRequest(config);
  }

  request(config) {
    const finalConfig = { ...this.defaults, ...config };
    let chain = [this.sendRequest.bind(this), undefined];

    this.interceptors.request.forEach(interceptor => {
      chain.unshift(interceptor.fulfilled, interceptor.rejected);
    });

    this.interceptors.response.forEach(interceptor => {
      chain.push(interceptor.fulfilled, interceptor.rejected);
    });

    let promise = Promise.resolve(finalConfig);

    while (chain.length) {
      promise = promise.then(chain.shift(), chain.shift());
    }

    return promise;
  }

  sendRequest(config) {
    return new Promise((resolve, reject) => {
      const xhr = new XMLHttpRequest();
      const url = config.baseURL + config.url;

      xhr.open(config.method.toUpperCase(), url, true);
      xhr.timeout = config.timeout;
      xhr.withCredentials = config.withCredentials;

      Object.keys(config.headers).forEach(key => {
        xhr.setRequestHeader(key, config.headers[key]);
      });

      xhr.onload = () => {
        const response = {
          data: JSON.parse(xhr.responseText),
          status: xhr.status,
          statusText: xhr.statusText,
          headers: xhr.getAllResponseHeaders(),
          config: config,
          request: xhr
        };
        this.handleResponse(response, resolve, reject);
      };

      xhr.onerror = () => {
        reject(new Error('Network Error'));
      };

      xhr.ontimeout = () => {
        reject(new Error('Request Timeout'));
      };

      xhr.send(JSON.stringify(config.data));
    });
  }

  handleResponse(response, resolve, reject) {
    const res = response.data;
    const code = res.m;
    const msg = res.e;

    if (code == 1) {
      resolve(res);
    } else {
      if (response.config.url != "/api/auth/Frame/Basic/GetAuthConfig") {
        Message({
          message: msg,
          type: "error",
          duration: 3 * 1000,
        });
      }
      resolve(res);
    }
  }

  get(url, config = {}) {
    return this.request({ ...config, method: 'get', url });
  }

  post(url, data, config = {}) {
    return this.request({ ...config, method: 'post', url, data });
  }

  // Add other HTTP methods as needed
}

// Create an XHRRequest instance
const service = new XHRRequest();

// Request interceptor
service.interceptors.request.push({
  fulfilled: (config) => {
    return config;
  },
  rejected: (error) => {
    return Promise.reject(error);
  }
});

// Response interceptor
service.interceptors.response.push({
  fulfilled: (response) => {
    return response;
  },
  rejected: (error) => {
    Message({
      message: error.message || 'Error',
      type: "error",
      duration: 5 * 1000,
    });
    return Promise.reject(error);
  }
});

function request(opts) {
  const { VUE_APP_LOCAL } = store.getters;
  

  const opts_mixin = { method: "post", baseURL: '', ...opts };
  // const opts_mixin = { method: "post", baseURL: VUE_APP_LOCAL || '', ...opts };
  

  return new Promise(function(resolve, reject) {
    return service.request(opts_mixin)
      .then((data) => {
        resolve(data);
      })
      .catch((e) => reject(e));
  });
}

export default request;
