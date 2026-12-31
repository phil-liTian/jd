'use strict'
// sass compile
const { task, src, dest, watch, series } = require('gulp')
var gulp = require('gulp')
var sass = require('gulp-sass')
var plumber = require('gulp-plumber')
var autoprefixer = require('gulp-autoprefixer')

function build(cb) {
  src('./2.0.0/smc_user/sass/*.scss')
    .pipe(plumber())
    .pipe(sass())
    .pipe(
      autoprefixer({
        browsers: ['> 0.01%'],
        cascade: true,
        remove: true,
      })
    )
    .pipe(dest('./2.0.0/smc_user/css/'))
  cb()
  //.pipe(gulp.dest('./2.0.0/*/css/'));
}

function w() {
  watch('./2.0.0/smc_user/sass/*.scss', build)
}

exports.build = build
exports.default = w
