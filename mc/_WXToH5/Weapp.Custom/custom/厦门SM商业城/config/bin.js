const { src, dest } = require('gulp')
const path = require('path')
const fs = require('fs-extra')
const del = require('del')
const inquirer = require('inquirer')
let _root = path.join(__dirname, '../../../')
const evn_local = fs.readJsonSync(path.join(_root, '.env.local'))
const customRoot = evn_local.MALL

const mallListVarScss = [
  {
    mall: '厦门',
    scss: '_variables',
  },
  {
    mall: '晋江',
    scss: '_variables-jj',
  },
]
const promptList = [
  {
    type: 'list',
    message: '请选择要打包的商场:',
    name: 'mall',
    choices: ['厦门', '晋江'],
    filter: function (val) {
      // 使用filter将回答变为小写
      return val.toLowerCase()
    },
  },
]

// eslint-disable-next-line @typescript-eslint/no-unused-vars
function task1 () {
  return new Promise(async resolve => {
    inquirer
      .prompt(promptList)
      .then(answers => {
        const { mall: mallName } = answers
        const scssPath = 'dist/extra/_variables.scss'
        const mallItemScss = mallListVarScss.find(n => n.mall === mallName)?.scss
        /* 如果是默认的则直接打包 */
        console.log('需要定制的主题是文件是', mallItemScss)
        if (mallItemScss === '_variables' || !mallItemScss) {
          resolve()
        } else {
          /* 存在就删除 */
          if (fs.existsSync(scssPath)) {
            del.sync(scssPath)
          }
          fs.rename(`./dist/extra/${mallItemScss}.scss`, scssPath, function (err) {
            if (err) {
              console.error(err)
              process.exit(-1)
            } else {
              console.log(fs.existsSync(`./dist/extra/${mallItemScss}.scss`), fs.existsSync(scssPath))

              resolve()
            }
          })
        }
      })
      .catch(() => {
        process.exit(-1)
      })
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

function act () {
  return new Promise(async resolve => {
    // await task1()
    await Promise.all([copy('views/billOverView')])
    resolve()
    
  })
}

module.exports.act = act
