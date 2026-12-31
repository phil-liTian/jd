const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
function forMeTask() {
    return new Promise(resolve => {
      //处理文件
      src([`./custom/TaiKooLi_ForMe/formePackage/**/*`], { allowEmpty: true }).pipe(dest('dist/formePackage'))
      //处理app.json
      let packageObj = fs.readJsonSync(`dist/app.json`)
      const formePackageObj = fs.readJsonSync('./custom/TaiKooLi_ForMe/formePackage.json')
      let app_subpackages = packageObj.subpackages
      // 分包配置
      let sub = app_subpackages.find(i => {
        return i.root === 'formePackage'
      })
  
      if (sub) {
        for (var i = 0; i < formePackageObj.length; i++) {
          sub.pages.push(formePackageObj[i])
        }
      }else{
        app_subpackages.push({
          "root": "formePackage",
          "pages": formePackageObj
        })
      }
      packageObj.subpackages = app_subpackages
      packageObj.preloadRule= {
        "views/user/center/center": {
          "network": "all",
          "packages": ["formePackage"]
        },
        "pages/index/index": {
          "network": "all",
          "packages": ["formePackage"]
        }
      }
      fs.writeJsonSync(path.join(_root, '/dist/app.json'), packageObj)
      //处理routeconfig
      let routeConfig =require(path.join(_root, `/dist/utils/route/routeConfig.js`)) 
      routeConfig.custom = routeConfig.custom || []
      routeConfig.custom.push({
        rule: 'mallcoo.cn\\/a\\/custom\\/\\d*\\/forme\\/index',
        path: "/formePackage/pages/mc_loading/index",
        auth: true,
      })
      let str_route_config = `module.exports=${JSON.stringify(routeConfig)}`
      fs.outputFileSync(path.join(_root, `/dist/utils/route/routeConfig.js`), str_route_config)
      resolve()
    })
  }

  function act() {
    return new Promise(async resolve => {
      await forMeTask()
      resolve()
    })
  }
  
  module.exports.act = act