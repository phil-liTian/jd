const commJS = {
  formatCheck(type, value) {
    let isok = true
    if (type == 'tel') {
      if (!isPoneAvailable(value)) {
        isok = false
      }
    }
    if (type == 'email') {
      if (!isEmailAvailable(value)) {
        isok = false
      }
    }
    if (type == 'weChat') {
      if (!isWeChatAvailable(value)) {
        isok = false
      }
    }
    return isok
  },
}
function isPoneAvailable(poneInput) {
  var myreg = /^[1][1,2,3,4,5,6,7,8,9][0-9]{9}$/
  if (!myreg.test(poneInput)) {
    return false
  } else {
    return true
  }
}
function isEmailAvailable(emailInput) {
  var myreg = /^([a-zA-Z0-9]+[_|\_|\.]?)*[a-zA-Z0-9]+@([a-zA-Z0-9]+[_|\_|\.]?)*[a-zA-Z0-9]+\.[a-zA-Z]{2,3}$/
  if (!myreg.test(emailInput)) {
    return false
  } else {
    return true
  }
}
function isWeChatAvailable(val) {
  var myreg = /^[_A-Za-z0-9\-]{20,40}$/
  if (!myreg.test(val)) {
    return false
  } else {
    return true
  }
}

export default commJS
