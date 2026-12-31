'use strict'

const { src, dest, series, watch } = require('gulp')
var sass = require('gulp-sass')
var rename = require('gulp-rename')
const replace = require('gulp-replace')
const path = require('path')

sass.compiler = require('node-sass')
const paths = {
  src: [
    'views/**/*.scss',
    'static/**/*.scss',
    'components/**/*.scss',
    'pages/**/*.scss',
    'uap/**/*.scss'
  ],
}

async function scss() {
  return new Promise(function(resolve) {
    src(paths.src, { base: '.' })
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
      .pipe(dest('./'))
      .on('end', resolve)
  })
}

// 编译 scss
function watchScss() {
  const watcherScss = watch(paths.src)
  function fn(path1) {
    if (path.parse(path1).name.charAt(0) === '_') {
      path1 = paths.src
    }
    src(path1, { base: '.' })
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
      .pipe(dest('./'))
  }
  watcherScss.on('change', function(path) {
    fn(path)
    console.log(`修改编译${path}`)
  })
  watcherScss.on('add', function(path) {
    fn(path)
    console.log(`新增编译${path}`)
  })
  watcherScss.on('unlink', function(path) {
    fn(path)
    console.log(`删除${path}`)
  })
}

async function copy(){
  src(['**/*','!**/*.scss','!**/node_modules{,/**}','!dist','!package-lock.json','!package.json','!gulpfile.js']).pipe(dest('dist'))
}

exports.default = series(scss, watchScss)
exports.build = series(scss)
exports.copy = series(copy)
