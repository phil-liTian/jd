const fs = require('fs-extra')

// 任务1
/* 把微信登录授权隐藏 */
function task1() {
  //pages/identity/identity
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/pages/identity/identity.wxml', 'utf8')
    testwxml = testwxml.replace('bindtap="wxLoginTap"', 'bindtap="wxLoginTap" style="visibility:hidden;"')
    fs.writeFileSync('dist/pages/identity/identity.wxml', testwxml, 'utf8')
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    // await task1()
    resolve()
  })
}

module.exports.act = act
