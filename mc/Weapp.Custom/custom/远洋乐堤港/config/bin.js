const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1
function task1() {  //pages/identity/identity
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/pages/identity/identity.wxml', 'utf8')
    testwxml=testwxml.replace(`<button class="borbtn" bindtap="showloginpg">手机号登录</button>`, '<button class="borbtn" bindtap="showloginpg" style="display:none">手机号登录</button>')
    fs.writeFileSync('dist/pages/identity/identity.wxml', testwxml, 'utf8')
    resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await task1()
    resolve()
  })
}

module.exports.act = act
