var ajax = {
  get: function (url, fn) {
    var xhr = new XMLHttpRequest();
    xhr.open("GET", url, true);
    xhr.onreadystatechange = function () {
      if ((xhr.readyState == 4 && xhr.status == 200) || xhr.status == 304) {
        fn.call(this, xhr.responseText);
      }
    };
    xhr.send();
  },
  post: function (url, data, fn) {
    var xhr = new XMLHttpRequest();
    xhr.open("POST", url, true);
    xhr.setRequestHeader("Content-Type", "application/x-www-form-urlencoded");
    xhr.onreadystatechange = function () {
      if (xhr.readyState == 4 && (xhr.status == 200 || xhr.status == 304)) {
        fn.call(this, xhr.responseText);
      }
    };
    xhr.send(data);
  },
};

var ajaxUrl = location.protocol + "//" + location.host + "/api/pmsn/frame/authConfig/current"

ajax.get(ajaxUrl, (res) => {
  res = eval("(" + res + ")");
  if (res && res.d && res.d.autoLogout) {
    _settimeFF(res.d.autoLogoutMinute);
    _setCookie("_Leisure", new Date());
  }
});
function _settimeFF(autoLogoutMinute) {
  document.onmousemove = function () {
    if (timeFn(_getCookieVal("_Leisure")) > 5) {
      _setCookie("_Leisure", new Date());
    }
  };
  var interCount = setInterval(function () {
    if (timeFn(_getCookieVal("_Leisure")) >= parseInt(autoLogoutMinute) * 60) {
      clearInterval(interCount);
      clearCookie();
    }
  }, 1000);

  function clearCookie() {
    localStorage.clear();
    sessionStorage.clear();
    var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
    var domain = _getDome();
    if (keys) {
      for (var i = keys.length; i--;) {
        document.cookie =
          keys[i] +
          "=;path=/;domain=" +
          domain +
          ";expires=" +
          new Date(0).toUTCString();
      }
      location.href =
        location.protocol + "//" + location.host + "/a/crm/gologin/index";
    }
  }

  function timeFn(d1) {
    // di作为一个变量传进来
    if (d1 == null) {
      return;
    }
    var dateBegin = new Date(d1.replace(/-/g, "/")); // 将-转化为/，使用new Date
    var dateEnd = new Date(); // 获取当前时间
    var dateDiff = dateEnd.getTime() - dateBegin.getTime(); // 时间差的毫秒数
    var leave1 = dateDiff % (24 * 3600 * 1000); // 计算天数后剩余的毫秒数
    var leave2 = leave1 % (3600 * 1000); // 计算小时数后剩余的毫秒数
    // 计算相差秒数
    // console.log("计算相差秒数" + parseInt(leave2 / 1000));
    return parseInt(leave2 / 1000);
  }
}

function _getDome() {
  var domain = document.domain;
  if (domain.indexOf("mp") != 0) {
    var len = domain.length;
    var start = domain.indexOf(".");
    domain = domain.substr(start, len);
  }
  if (domain.indexOf(".") != 0) {
    domain = "." + domain;
  }
  return domain;
}

function _getCookieVal(name) {
  var val = document.cookie.replace(
    /(?:(?:^|.*;\s*)_Leisure\s*\=\s*([^;]*).*$)|^.*$/,
    "$1"
  );
  return val;
}

function _setCookie(name, val) {
  document.cookie = name + "= " + val + ";path=/;domain=" + _getDome();
}
