const getQueryString = (url, name) => {
  if (!url) { return null; }
  var val = url.substring(url.indexOf("?") + 1);
  name = name || "";
  name = name.toLowerCase();
  var array = val.split("&");
  for (var i = 0; i < array.length; i++) {
    var temp = array[i].split("=");
    if (temp[0].toLowerCase() === name) {
      return temp.length > 1 ? temp[1] : null;
    }
  }
  return null;
};

//查询字符串转json
const queryStringToObj = function (val, separator) {
  if (!val) {
    return null;
  }
  var data = {};
  try {
    separator = separator || "&";
    var array = val.split(separator);
    for (var i = 0; i < array.length; i++) {
      var temp = array[i].split("=");
      data[temp[0]] = decodeURIComponent(temp[1]);
    }

    return data;
  }
  catch (e) {
    return null;
  }
}

module.exports = {
  getQueryString: getQueryString,
  queryStringToObj: queryStringToObj
}