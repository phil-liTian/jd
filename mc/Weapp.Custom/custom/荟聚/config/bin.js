const { src, dest } = require("gulp")
const path = require("path")
const fs = require("fs-extra")
let _root = path.join(__dirname, "../../../")
const evnLocal = fs.readJsonSync(path.join(_root, ".env.local"))
const customRoot = evnLocal.MALL

function task1() {
  const filePath = "dist/extra/config/custom_msg.js"
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest("dist/utils/config"))
      .on("end", resolve)
  })
}
function task2() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/pages/identity/**/*`], { allowEmpty: true })
      .pipe(dest("dist/pages/identity"))
      .on("end", resolve)
  })
}

function task3() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/views/activity/**/*`], { allowEmpty: true })
      .pipe(dest("dist/views/activity"))
      .on("end", resolve)
  })
}
function task4() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/consumeAssistant2.0/**/*`], {
      allowEmpty: true,
    })
      .pipe(dest("dist/views/consumeAssistant2.0"))
      .on("end", resolve)
  })
}
function task5() {
  return new Promise(resolve => {
    src([`./custom/${customRoot}/components/mc-head/**/*`], {
      allowEmpty: true,
    })
      .pipe(dest("dist/components/mc-head"))
      .on("end", resolve)
  })
}
function copy(name) {
  const filePath = `./custom/${customRoot}/${name}/**/*`
  return new Promise(resolve => {
    src(filePath)
      .pipe(dest(`dist/${name}`))

      .on("end", resolve)
  })
}

function act() {
  return new Promise(async resolve => {
    await Promise.all([
      task1(),
      task2(),
      task3(),
      task4(),
      task5(),
      copy("views/hardwareLease"),
      copy("views/index"),
      copy("views/user"),
      copy("components"),
      copy("views/greenEnergy"),
      copy("extraComponents"),
      copy("views/parkingRental"),
      copy("utils"),
      copy("views/queue"),
      copy("views/park"),
      copy("pages"),
    ])
    resolve()
  })
}

module.exports.act = act
