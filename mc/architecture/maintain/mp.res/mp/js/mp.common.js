// 动态创建 link 标签，根据环境选择 CSS 文件
(function() {
  var isTestEnvironment = window.location.hostname.includes('-t.')
  var cssUrl = `https://mpres${isTestEnvironment ? '-t' : ''}.mallcoo.net/mp/css/mp.common.css`
  var link = document.createElement('link');
  link.rel = 'stylesheet';
  link.href = cssUrl;
  document.head.appendChild(link);
})();
