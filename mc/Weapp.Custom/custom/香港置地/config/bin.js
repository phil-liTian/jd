const { src, dest } = require('gulp')
const fs = require('fs-extra')
const path = require('path')
const del = require('del')
let _root = path.join(__dirname, '../../../')
const evnLocal = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evnLocal.MALL

function copy (name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))
      .on('end', resolve)
  })
}

function task4 () {
  return new Promise(resolve => {
    const packageObj = fs.readJsonSync('dist/app.json')
    packageObj.window.navigationBarTextStyle = 'white'
    packageObj.requiredPrivateInfos = ['getLocation', 'chooseAddress', 'onLocationChange', 'startLocationUpdate']
    fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
    resolve()
  })
}

function task5 () {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/extra/components/mc-quan/**/*`], { allowEmpty: true })
      .pipe(dest('dist/views/commonPackage/components/mc-quan'))
      .on('end', resolve)
  })
}

function task6 () {
  return new Promise(resolve => {
    del(['dist/extra/components/mc-quan'])
    resolve()
  })
}
function act () {
  return new Promise(async resolve => {
    await Promise.all([copy('pages'), copy('views/sns'), copy('views/user'), copy('views/park'), copy('views/tuan'), task4(), task5(), task6(), copy('newPackage/components'), copy('newPackage/apis'), copy('views/home'), copy('utils'),copy('views/gift'), ('views/parkReservation')])
    resolve()
  })
}

module.exports.act = act
