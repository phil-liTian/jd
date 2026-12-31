const { svg } = require('./bin/svg')
const { watchTs, tsTask } = require('./bin/ts')
const readline = require('readline')
const { src, dest, series, watch, parallel } = require('gulp')
const rename = require('gulp-rename')
const replace = require('gulp-replace')
const del = require('del')
const fs = require('fs-extra')
const path = require('path')
let _root = path.join(__dirname, './')
const eslint = require('gulp-eslint')
const sass = require('gulp-sass')
const plumber = require('gulp-plumber') // 错误处理插件plumber
const {copyWithoutOverwrite} = require('./bin/utils')
sass.compiler = require('node-sass')
const baseDir = '定制通用文件夹'


// 定制目录
const envLocal = fs.readJsonSync('.env.local')
const customRoot = envLocal.MALL

const { createRouteConfig, createPageConfig, customRoute, releaseObjectConfig, releaseProjectConfig } = require('./bin/a')
const { version } = require('os')

const paths = {
  src: 'dist/**/*.scss',
  exclude: ['!dist/node_modules/**/*.scss'], // 排除监听node_modules目录,防止项目编译报错
}

// mall中排除的文件
const mallExcludePaths = ['!Mall/package.json', '!Mall/package-lock.json', '!project.private.config.json', '!Mall/gulpfile.js', '!Mall/checkTrackConfig.js']

let packageConfig = null
// createRouteConfig
function streamTask1 () {
  return new Promise(resolve => {
    createRouteConfig(resolve)
  })
}

// createPageConfig
function streamTask2 (cb, setPlugin = false) {
  return new Promise(resolve => {
    createPageConfig(resolve, setPlugin)
  })
}

// 插入scss变量
async function prependScssVar () {
  const prependFile = require('prepend-file')
  // eslint-disable-next-line camelcase
  const exists_var = fs.pathExistsSync('./dist/extra/_variables.scss')
  // eslint-disable-next-line camelcase
  if (exists_var) {
    try {
      prependFile.sync('./dist/static/asset/_variables.scss', '@import "../../extra/variables";\n')
    } catch (err) {
      // console.log(err)
    }
  }
  // eslint-disable-next-line camelcase
  const exists_extra = fs.pathExistsSync('./dist/extra/extra.scss')
  // eslint-disable-next-line camelcase
  if (exists_extra) {
    try {
      prependFile.sync('./dist/static/asset/reset.scss', '@import "../../extra/extra";\n')
    } catch (err) {
      // console.log(err)
    }
  }

  // 插入APP.js 代码
  let filePath = './dist/extra/customapp.js'
  // eslint-disable-next-line camelcase
  const appjs_var = fs.pathExistsSync(filePath)
  // console.log(appjs_var)
  // eslint-disable-next-line camelcase
  if (appjs_var) {
    try {
      var appJsContent = fs.readFileSync(filePath).toString()
      // console.log(appJsContent)
      prependFile.sync('./dist/app.js', appJsContent)
      fs.unlinkSync(filePath) // 删除
    } catch (err) {
      console.log(err)
    }
  }
  await Promise.resolve()
}

// utils
function utils () {
  return new Promise(resolve => {
    // console.log("add utils");
    src([`custom/${customRoot}/extra/utils/**`], { allowEmpty: true })
      .pipe(dest('dist/utils'))
      .on('end', resolve)
  })
}
async function deleteUtils () {
  let filesPath = 'dist/extra/utils' // `custom/${customRoot}/extra/utils`;
  // console.log(filesPath)
  // 判断给定的路径是否存在
  if (fs.existsSync(filesPath)) {
    // 返回文件和子目录的数组
    var files = fs.readdirSync(filesPath)
    files.forEach(file => {
      var curPath = path.join(filesPath, file)
      fs.unlinkSync(curPath)
    })
    // 清除文件夹
    fs.rmdirSync(filesPath)
  } else {
    // console.log("给定的路径不存在，请给出正确的路径");
  }
}

// ext.json
function ext () {
  return new Promise(resolve => {
    src([`custom/${customRoot}/config/ext.json`], { allowEmpty: true })
      .pipe(dest('dist/'))
      .on('end', resolve)
  })
}

// mall
function mall () {
  return new Promise(resolve => {
    src(['Mall/**', ...mallExcludePaths], { allowEmpty: true })
      .pipe(dest('dist/'))
      .on('end', resolve)
  })
}

async function scss () {
  console.log(`\n当前定制小程序\n    ${customRoot}\n`)
  return new Promise(resolve => {
    src([paths.src, ...paths.exclude], { base: '.' })
      .pipe(sass().on('error', sass.logError))
      .pipe(
        replace(/@-import/g, () => {
          return '@import'
        })
      )
      .pipe(
        rename({
          extname: '.wxss',
        })
      )
      .pipe(dest('./'))
      .on('end', resolve)
  })
}

/**
 * 复制每个定制的path
 * 定制目录与标准版路径保存一致（为了保持资源引用路径不变），后面命名新增 _c 代表定制
 *
 * "path": "/ParkFee/FeeDetails_c/FeeDetails",
 * "subpackage": 'views/park',
 *
 * copySync -> views/park/ParkFee/FeeDetails_c
 */
function custom () {
  return new Promise(async resolve => {
    var stat = fs.pathExistsSync(path.join(_root, `/custom/${customRoot}/extra`))
    // 复制extra 组件样式等
    if (stat) {
      fs.copySync(path.join(_root, `/custom/${customRoot}/extra`), path.join(_root, '/dist/extra'), {
        filter (src) {
          return !/\.ts$/.test(src)
        },
      })
    }

    customRoute.forEach(item => {
      let subpackage = item.subpackage
      if (item.path) {
        if (item.replaceattr) {
          return
        }
        let i = item.path.lastIndexOf('/')
        if (subpackage) {
          // 分包(合并路径)
          fs.copySync(
            path.join(_root, `/custom/${customRoot}/${subpackage}${item.path.slice(0, i)}`),
            path.join(_root, `/dist/${subpackage}${item.path.slice(0, i)}`),
            {
              filter (src) {
                return !/\.ts$/.test(src)
              },
            }
          )
        } else {
          // 主包
          fs.copySync(path.join(_root, `/custom/${customRoot}/${item.path.slice(0, i)}`), path.join(_root, `/dist/${item.path.slice(0, i)}`), {
            filter (src) {
              return !/\.ts$/.test(src)
            },
          })
        }
      }
    })
    await copyCommonDirNotCover()
    resolve()
  })
}
/**
 *
 * @returns 复制插件
 */
function customComponents () {
  return new Promise(async resolve => {
    if (customRoute && customRoute.length > 0) {
      let disCustomRoute = jsonUniq(customRoute, 'subpackage')
      await Promise.all(
        disCustomRoute.map(async item => {
          let subpackage = item.subpackage
          if (subpackage) {
            // 判断是否有分包
            var customComponentsFolder = path.join(_root, `/custom/${customRoot}/${subpackage}/components`)
            let isCustomExistFolder = fs.existsSync(customComponentsFolder)
            if (isCustomExistFolder) {
              // 分包里面有插件
              // await moveComponents(subpackage)
              await new Promise(resolve => {
                src([`./custom/${customRoot}/${subpackage}/components/**/*`], { allowEmpty: true })
                  .pipe(dest(`dist/${subpackage}/components`))
                  .on('end', resolve)
              })
            }
          }
        })
      )
    }
    resolve()
  })
}
// function moveComponents (subpackage) {
//   return new Promise(resolve => {
//     src([`./custom/${customRoot}/${subpackage}/components/**/*`], { allowEmpty: true })
//       .pipe(dest(`dist/${subpackage}/components`))
//       .on('end', resolve)
//   })
// }
/**
 * 判重
 * @param {数组} arr
 * @param {key} key1
 * @returns
 */
function jsonUniq (arr, key1) {
  if (arr) {
    let arr1 = [arr[0]]
    arr.forEach(function (item1) {
      let flag = false
      arr1.forEach(function (item2) {
        if (item1[key1] === item2[key1]) {
          flag = true
          return
        }
      })
      if (!flag) {
        arr1.push(item1)
      }
    })
    return arr1
  }
}

// watch custom
function watchCustom () {
  const watcher = watch([`custom/${customRoot}/**/*`, `!custom/${customRoot}/**/*.ts`, `custom/${baseDir}/**/*`])
  function fn (path) {
    /* 格式化文件 */
    if (/(\.js|\.ts)$/.test(path)) {
      src([path], { allowEmpty: true })
        .pipe(plumber())
        .pipe(eslint())
        .pipe(eslint.format())
        .pipe(plumber.stop())
    }
    if(path.includes(baseDir)){
      src(path, { base: `custom/${baseDir}/`, allowEmpty: true }).pipe(dest('dist'))

    }else {
      src(path, { base: `custom/${customRoot}/`, allowEmpty: true }).pipe(dest('dist'))

    }
  }
  watcher.on('change', path => {
    fn(path)
    console.log(`改变${path}`)
  })
  watcher.on('add', path => {
    fn(path)
    console.log(`新增${path}`)
  })
  watcher.on('unlink', path => {
    fn(path)
    console.log(`删除${path}`)
  })
  watcher.on('error', path => {
    fn(path)
    console.log(`error${path}`)
  })
}
function watchCommon () {
  const customRoot = '定制通用文件夹'
  const watcher = watch([`custom/${customRoot}/**/*`, `!custom/${customRoot}/**/*.ts`])
  function fn (path) {
    /* 格式化文件 */
    if (/(\.js|\.ts)$/.test(path)) {
      src([path], { allowEmpty: true })
        .pipe(plumber())
        .pipe(eslint())
        .pipe(eslint.format())
        .pipe(plumber.stop())
    }

    src(path, { base: `custom/${customRoot}/`, allowEmpty: true }).pipe(dest('dist'))
  }
  watcher.on('change', path => {
    fn(path)
    console.log(`改变${path}`)
  })
  watcher.on('add', path => {
    fn(path)
    console.log(`新增${path}`)
  })
  watcher.on('unlink', path => {
    fn(path)
    console.log(`删除${path}`)
  })
  watcher.on('error', path => {
    fn(path)
    console.log(`error${path}`)
  })
}

// 编译 scss
function watchScss () {
  const watcherScss = watch([paths.src, ...paths.exclude])
  function fn (path1) {
    if (path.parse(path1).name.charAt(0) === '_') {
      path1 = paths.src
    }
    src(path1, { base: '.' })
      .pipe(plumber())
      .pipe(sass.sync().on('error', sass.logError))
      .pipe(
        replace(/@-import/g, () => {
          return '@import'
        })
      )
      .pipe(
        rename({
          extname: '.wxss',
        })
      )
      .pipe(plumber.stop())
      .pipe(dest('./'))
  }
  watcherScss.on('change', path => {
    fn(path)
    console.log(`修改编译${path}`)
  })
  watcherScss.on('add', path => {
    fn(path)
    console.log(`新增编译${path}`)
  })
  watcherScss.on('unlink', path => {
    fn(path)
    console.log(`删除${path}`)
  })
}
// 初始化之前清空custom
async function cleanCustom () {
  await del(['dist/*'])
}

function rlPromisify (fn) {
  // eslint-disable-next-line require-await
  return async (...args) => {
    return new Promise(resolve => fn(...args, resolve))
  }
}

async function confirm () {
  // CI 等无 TTY 环境自动跳过确认
  if (!process.stdin.isTTY) {
    console.log(`[非交互模式] 跳过确认，编译【${customRoot}】小程序`)
    return
  }
  const rl = readline.createInterface({
    input: process.stdin,
    output: process.stdout,
  })
  const question = rlPromisify(rl.question.bind(rl))
  const input = await question(`确认编译【${customRoot}】小程序嘛?(y/n)`)
  if (['y', 'Y', 'yes', 'YES', ''].indexOf(input) === -1) process.exit(0)
  rl.close()
}

// 发布配置确认
// 非交互模式：设置环境变量 MALL_ID 后跳过 y/n 确认，并按 MallID 自动匹配配置
// 例：MALL_ID=001 npm run release
async function releaseConfirm () {
  // eslint-disable-next-line camelcase
  const exists_var = fs.pathExistsSync(`custom/${customRoot}/config/package_config.json`)
  const mallId = process.env.MALL_ID
  // 非交互模式：设置 MALL_ID 或 CI 无 TTY 环境自动跳过 y/n 确认
  const nonInteractive = (mallId !== undefined && mallId !== '') || !process.stdin.isTTY

  if (nonInteractive) {
    // 非交互模式：跳过 y/n 确认，按 MALL_ID 匹配配置
    console.log(`[非交互模式] 编译【${customRoot}】小程序${mallId ? `，MALL_ID=${mallId}` : ''}`)
    // eslint-disable-next-line camelcase
    if (exists_var) {
      let selectPackage = fs.readJsonSync(`custom/${customRoot}/config/package_config.json`)
      if (selectPackage && selectPackage.length > 0) {
        if (selectPackage.length === 1) {
          packageConfig = selectPackage[0]
        } else {
          const matched = selectPackage.find(item => String(item.MallID) === String(mallId))
          if (matched) {
            packageConfig = matched
          } else {
            console.log(`[非交互模式] 未匹配到 MallID=${mallId} 的配置，回退到第一个配置`)
            packageConfig = selectPackage[0]
          }
        }
      }
    }
  } else {
    // 交互模式：保留原有逻辑
    const rl = readline.createInterface({
      input: process.stdin,
      output: process.stdout,
    })
    const question = rlPromisify(rl.question.bind(rl))
    const input = await question(`确认编译【${customRoot}】小程序嘛?(y/n)`)
    if (['y', 'Y', 'yes', 'YES', ''].indexOf(input) === -1) process.exit(0)
    // eslint-disable-next-line camelcase
    if (exists_var) {
      let selectPackage = fs.readJsonSync(`custom/${customRoot}/config/package_config.json`)
      if (selectPackage && selectPackage.length > 0) {
        if (selectPackage.length === 1) {
          // 一个直接赋值
          packageConfig = selectPackage[0]
        } else {
          selectPackage.forEach((item, index) => {
            console.log(`${index + 1}、小程序APPID:${item.AppID},商场ID:${item.MallID}`)
          })
          const input = await question('请选择编译小程序的配置?(输入编号，例：1)')
          try {
            var index = parseInt(input)
            if (!index || index > selectPackage.length || index <= 0) {
              console.log('请输入正确的编号')
              process.exit(0)
            }
            packageConfig = selectPackage[index - 1]
  } catch (error) {
            console.log(`${error}`)
            process.exit(0)
          }
        }
      }
    }
    rl.close()
  }

  if (packageConfig) {
    console.log(`小程序APPID:${packageConfig.AppID}`)
    console.log(`商场ID:${packageConfig.MallID}`)
    if (packageConfig.plugins && packageConfig.plugins.length > 0) {
      console.log(`支持插件:${packageConfig.plugins.join(',')}`)
    }
  }
}

async function releaseConfig () {
  if (packageConfig) {
    // 没有则不作修改
    await releaseObjectConfig(packageConfig)
  }
}

let customBin = {
  act () {
    return new Promise(resolve => {
      resolve()
    })
  },
}
let customBin2 = {
  act2 () {
    return new Promise(resolve => {
      resolve()
    })
  },
}
try {
  var stat = fs.pathExistsSync(`custom/${customRoot}/config/bin.js`)
  var stat2 = fs.pathExistsSync(`custom/${baseDir}/config/bin.js`)
  // 判断custom下有没有config/bin
  if (stat) {
    customBin = require(`./custom/${customRoot}/config/bin`)
  }
  if (stat2) {
    customBin2 = require(`./custom/${baseDir}/config/bin`)
  }
} catch (e) {
  console.log(e)
}

function setAppId () {
  // const mode = process.argv[3]?.match(/(?<=--mode=)\w+/)[0]
  const mode = process.argv[3] && process.argv[3].match(/(?<=--mode=)\w+/)?.[0]
  // eslint-disable-next-line no-unused-vars
  return new Promise(resolve => {
    releaseProjectConfig(mode)
    resolve()
  })
}
/**
 * @describe: 把定制通用文件夹中的功能复制到这在使用的项目，不覆盖项目文件
 * @user: holmes
 * @date: 2024/1/4
 * @params:
 * @return:
 */
function copyCommonDirNotCover () {
  return copyWithoutOverwrite(path.resolve(__dirname, `./custom/${baseDir}/**/*`), path.resolve(__dirname, './dist'))
}


exports.scripts = series(
  cleanCustom,
  parallel(custom, mall),
  customComponents,
  setAppId,
  parallel(utils, prependScssVar, ext, streamTask1, cb => streamTask2(cb), deleteUtils),
  customBin.act,
  customBin2.act2,
  scss,
  checkLoginVersion,
  svg,
  parallel(watchCustom, watchCommon,watchScss)
)

exports.build = series(
  releaseConfirm,
  cleanCustom,
  parallel(custom, mall),
  customComponents,
  parallel(utils, prependScssVar, ext, streamTask1, cb => streamTask2(cb, true), deleteUtils),
  customBin.act,
  customBin2.act2,
  scss,
  checkLoginVersion,
  releaseConfig
)

exports.release = series(
  releaseConfirm,
  cleanCustom,
  parallel(custom, mall),
  customComponents,
  parallel(utils, prependScssVar, ext, streamTask1, streamTask2, deleteUtils),
  customBin.act,
  customBin2.act2,
  scss,
  checkLoginVersion,
  releaseConfig
)

exports.toolrelease = series(
  cleanCustom,
  parallel(custom, mall),
  customComponents,
  parallel(utils, prependScssVar, ext, streamTask1, streamTask2, deleteUtils),
  customBin.act,
  customBin2.act2,
  checkLoginVersion,
  scss
)

/**
 * @describe: 该命令会将src中的.ts文件编译成.js到当前目录下，即提交的时候会提交.js文件
 * @user: holmes
 * @date: 2021/11/17
 * @params:
 * @return:
 */

exports.ts = series(
  releaseConfirm,
  cleanCustom,
  tsTask,
  parallel(custom, mall),
  customComponents,
  setAppId,
  parallel(utils, prependScssVar, ext, streamTask1, streamTask2, deleteUtils),
  customBin.act,
  customBin2.act2,
  checkLoginVersion,
  scss,
  releaseConfig,
  parallel(watchCustom,watchCommon, watchScss, watchTs)
)



function checkLoginVersion () {
  const whileList = ['恒隆集团v2', '香港置地', '荟聚']
  return new Promise(async (resolve, reject) => {
    if(whileList.includes(customRoot)) {
      resolve(true)
    }

    const checkFile = async (filePath, checkStr) => {
      const content = await fs.promises.readFile(filePath, 'utf-8')
      return content.includes(checkStr)
    }

    const checkDirectory = async (directory, checkStr) => {
      const files = await fs.promises.readdir(directory)

      for (const file of files) {
        const fullPath = path.join(directory, file)
        const stat = await fs.promises.stat(fullPath)

        if (stat.isDirectory()) {
          const result = await checkDirectory(fullPath, checkStr)
          if (result) return result
        } else if (path.extname(file) === '.js') {
          if (await checkFile(fullPath, checkStr)) {
            return fullPath
          }
        }
      }

      return null
    }

    const customDir1 = path.join(_root, 'dist' )

    try {
      const result1 = await checkDirectory(customDir1, 'options._wxOpenIDX')
      const result2 = await checkDirectory(customDir1, '/WeixinMember/OpenOrBindCardV2')
      console.log('vserion1', result1)
      console.log('vserion2', result2)
      if (result1 && result2 && !result2.includes('privacyApiInterceptor')) {
        reject(new Error('登录版本有问题，请检查'))
      }
      resolve(true)
    } catch (error) {
      console.error('检查登录版本时出错:', error)
      reject(error)
    }
  })
}

exports.iconfont = series(svg)
