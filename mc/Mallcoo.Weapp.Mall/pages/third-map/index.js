var thirdMapRouter = require('./utils/router.js')

Page({
  data: {},
  onLoad: function (options) {
    thirdMapRouter.handleNavigation(options)
  },
})