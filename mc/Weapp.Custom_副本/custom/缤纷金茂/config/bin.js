const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/app.js`], { allowEmpty: true })
      .pipe(dest('dist/'))
      .on('end', resolve)
  })
}

// 覆盖标准的pages/identity/identity页面
function task2 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/identity/**/*`], { allowEmpty: true })
      .pipe(dest('dist/pages/identity'))
      .on('end', resolve)
  })
}

function task3 () {
  return new Promise(async resolve => {
    aibeeBin = require(path.join(_root, '/custom/缤纷金茂/aibee_sdk/bin'))
    await aibeeBin.act('ZJGLXC_JS', 'ZJGLXC_JS', '491')
    resolve()
  })
}

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}

function taskocr () {
  return new Promise(resolve => {
    src(['./Mall/views/user/selfintegral/**/*'], { allowEmpty: true })
      .pipe(dest('dist/views/user/selfintegral_ocr'))
      .on('end', resolve)
  })
}

function taskocr_1 () {
  return new Promise(resolve => {
    let html = fs.readFileSync(
      'dist/views/user/selfintegral_ocr/index.wxml',
      'utf8'
    )
    console.log(html)
    html = html.replace(/积分/g, '金珼')
    console.log(html)
    html = html.replace(
      'https://i1.mallcoo.cn/sp_mall/70oamab3-a9c3-4f1c-86fe-7760945b539e.png',
      'https://i1.mallcoo.cn/sp_mall/84075978-7c8e-40f6-9c8f-5be68a868537.png'
    )
    html = html.replace('https://i1.mallcoo.cn/sp_mall/71odm1a1-3854-47ab-a225-9cb830d6fa79.png','https://i1.mallcoo.cn/sp_mall/8801507d-d8e8-4090-89c6-f44d967fb0a6.png')
    console.log(html)
    fs.writeFileSync(
      'dist/views/user/selfintegral_ocr/index.wxml',
      html,
      'utf8'
    )
    resolve()
  })
}

function taskocr_2 () {
  return new Promise(resolve => {
    let js = fs.readFileSync(
      'dist/views/user/selfintegralguide/index.js',
      'utf8'
    )
    console.log(js)
    js = js.replace(/积分/g, '金珼')
    console.log(js)
    fs.writeFileSync(
      'dist/views/user/selfintegralguide/index.js',
      js,
      'utf8'
    )
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    Promise.all([task1(),task2(), task3(), copy('utils'),copy('components'), taskocr()]).then(() => {
      taskocr_1()
      taskocr_2()
      resolve()
    })
  })
}

module.exports.act = act
