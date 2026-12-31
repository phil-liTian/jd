import Vue from "vue";
import App from "./App.vue";
import router from "./router";
import store from "./store";

import Element from "element-ui";
import "element-ui/lib/theme-chalk/index.css";
import axios from 'axios';
import qs from 'qs';
//import VueAxios from 'vue-axios';
Vue.prototype.axios = axios

Vue.prototype.InvokeAnyApi = function (url, data, { successCallback, catchCallback }, withCredentials) {
  if (withCredentials === undefined) {
    withCredentials = false
  }
  if (data !== null) {
    data = qs.stringify(data);
  }
  axios.post(url, data, {
    headers: {
      'Content-Type': 'application/x-www-form-urlencoded',
      'mp_session':'E017D57777BE3AA0B168A191B2E109F2341489132D297E82B3F9F114B200E7E9F81B9BEBDF4FB84EF33280AB2C07B5ED81E9330FABF29C73',
    },
    //withCredentials: withCredentials
  })
    .then(response => successCallback(response.data))
    .catch(error => catchCallback(error))
}
Vue.prototype.InvokeApi = function (method, data, { successCallback, errorCallback, catchCallback }) {
  var url = "http://wuyue1.mp-t.mallcoo.cn/api/" + method;
  //url = "http://localhost:65450/api/" + method;
  if (typeof (catchCallback) === 'undefined') {
    catchCallback = error => { console.log(error) };
  }
  this.InvokeAnyApi(url, data, {
    successCallback: function (responseData) {
      if (responseData.m === 1) {
        successCallback(responseData);
      } else {
        errorCallback(responseData);
      }
    }, catchCallback
  }, true);
}
Vue.prototype.GotoPage = function (url) {
  this.$router.push(url);
}

Vue.config.productionTip = false;

Vue.use(Element);

new Vue({
  router,
  store,
  render: h => h(App)
}).$mount("#app");
