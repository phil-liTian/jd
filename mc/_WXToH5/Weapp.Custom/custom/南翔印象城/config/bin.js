const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

// 任务1
function task1() {  //变更layout.wxml ,添加<mc-gotoback></mc-gotoback>
  return new Promise(resolve => {
    let testwxml = fs.readFileSync('dist/template/layout/layout.wxml', 'utf8')
    testwxml=testwxml.replace("</template>", '<mc-gotoback></mc-gotoback></template>')
    fs.writeFileSync('dist/template/layout/layout.wxml', testwxml, 'utf8')
    resolve()
  })
}

// 任务1
function task2() {//添加全局的组件mc-gotoback
  return new Promise(resolve => {
     let appJson = fs.readJsonSync(`dist/app.json`);
     if(appJson){
        if(!appJson.hasOwnProperty("usingComponents")){
          appJson.usingComponents={}
        }
        if(!appJson.usingComponents.hasOwnProperty("mc-gotoback"))
        {
          appJson.usingComponents["mc-gotoback"]="extra/components/mc-gotoback/mc-gotoback"
        }
        fs.writeJsonSync(`dist/app.json`, appJson)
     }
     resolve()
  })
}
function act() {
  return new Promise(async resolve => {
    await task1()
    await task2()
    resolve()
  })
}

module.exports.act = act
