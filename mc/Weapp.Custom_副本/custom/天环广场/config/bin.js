const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL
const del = require('del')
// 任务1
function task1 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/probation/asset/*`], { allowEmpty: true })
      .pipe(dest('dist/views/probation/asset'))
      .on('end', resolve)
  })
}


function requiredPrivateInfosTask () {
  return new Promise(resolve => {
    let appJson = fs.readJsonSync('dist/app.json')
    if (appJson) {
      appJson.requiredPrivateInfos = ['getLocation', 'chooseAddress', 'onLocationChange', 'startLocationUpdate']
      fs.writeJsonSync('dist/app.json', appJson)
    }
    resolve()
  })
}
function snsComponents () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/sns/circle/components/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/sns/circle/components'))
      .on('end', resolve)
      .on('error', console.log)
  })
}


function task10 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/page/**/*`], { allowEmpty: true })
      .pipe(dest('dist/utils/page'))
      .on('end', resolve)
  })
}

function task11 () {
  return new Promise(resolve => {
    del(['dist/extra/page'])
    resolve()
  })
}
function task12 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/identity/**/*`], {allowEmpty: true})
      .pipe(dest('dist/pages/identity'))
      .on('end', resolve)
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

function abiee () {
  return new Promise(async resolve => {
    const aibeeBin = require(path.join(_root, `/custom/${customRoot}/aibee_sdk/bin`))
    await aibeeBin.act('','TIANHUAN_GZ_V3',0)
    resolve()
  })
}

function act () {
  return new Promise(async resolve => {
    await task1()
    // await task10()
    // await task11()
    await requiredPrivateInfosTask()
    await snsComponents()
    await Promise.all([task12(), copy('views/user/obc'),  copy('utils'), copy('views')])
    await abiee()
    resolve()
  })
}

module.exports.act = act
