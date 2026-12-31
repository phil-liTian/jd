const { src, dest } = require('gulp')
var through = require('through2')
// 任务1
function task1() {
  return new Promise(resolve => {
    src([`./dist/**/*`], { allowEmpty: true })
      .pipe(
        (function() {
          return through.obj(function(file, enc, cb) {
            if (file.contents) {
              file.contents = Buffer.from(file.contents.toString().replace(/#f5a623|#f76a49|#ff722b/g, '#d1b37e'))
              this.push(file)
            }
            return cb()
          })
        })(),
      )
      .pipe(dest('./dist'))
      .on('end', resolve)
  })
}

function act() {
  return new Promise(async resolve => {
    await task1()
    resolve()
  })
}

module.exports.act = act
