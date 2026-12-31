  //记录开卡流程有几个页面
  function setStepList(key,val) {
    const common = require('../common.js');

    let steps = common.getCookie(key);
    if (!!steps) {
      steps = JSON.parse(steps);
    }
    steps = steps || []
    steps.push(val);
    steps = [...new Set(steps)]
    steps = JSON.stringify(steps);
    common.setCookie(key, steps);
  }

  //获取开卡流程的步数
  function getStepCount() {
    const common = require('../common.js');
    const siteCommon = require('../config/site.js')

    let count=0;
    let steps = common.getCookie(siteCommon.Cookie_User_OBC_Steps);
    if (!!steps) {
      steps = JSON.parse(steps);
    }
    count=!!steps?steps.length+1:0;
    return count;
  }

  module.exports = {
    setStepList,
    getStepCount
  }