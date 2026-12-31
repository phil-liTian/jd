var domain = window.location.origin + '/'
var hg = null
var mcGameObj = null
//获取url中的参数
var $SiteDomain_Res = 'https://res.mallcoo.net/'
var $DynamicImagePath = window.location.origin.includes('.net')
  ? 'https://i1hk.mallcoo.net/'
  : 'https://i1.mallcoo.cn/'
var agent = navigator.userAgent.toLowerCase()
var isInsideWallet =
  new RegExp(/(com.unionpay.chsp)/).test(agent) ||
  new RegExp(/(com.unionpay.mobilepay)/).test(agent) ||
  window.location.href.indexOf('uniH5') > -1
var formatImgUrl = function(
  value,
  width,
  height,
  type,
  quality,
  folder,
  shape
) {
  type = type || 0
  quality = quality || 80
  shape = shape || 1
  if (value == undefined || value == '' || value == 'null') {
    switch (shape) {
      case 1:
        return $SiteDomain_Res + 'img/noimage1.png'
      case 2:
        return $SiteDomain_Res + 'img/noimage2.png'
      case 3:
        return $SiteDomain_Res + 'img/noimage3.png'
      case 4:
        return $SiteDomain_Res + 'img/..png'
    }
  }

  //转成https
  if (value.startsWith('//')) {
    value = 'https:' + value
    return value
  }

  //如果原来就是图片链接
  if (value.startsWith('https')) {
    return value
  }

  if (value.startsWith('http')) {
    return 'https' + value.substring(4)
  }

  var _imgUrl = ''
  var arr = value.toString().split('/')
  var folders = arr[arr.length - 1].split('.')
  var _folder = folders[folders.length - 1]

  if (folder === 'png') {
    _folder = 'png'
  } else if (!folder && _folder === 'png') {
    _folder = 'jpg'
  }
  folders.pop()
  arr[arr.length - 1] = folders.join('')

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }
  _imgUrl =
    $DynamicImagePath +
    _imgUrl +
    '_' +
    width +
    'x' +
    height +
    '_' +
    type +
    '_0_' +
    quality +
    '.' +
    _folder

  return _imgUrl
}
function addClass(element, new_name) {
  if (!element || !new_name) return false
  if (element.className) {
    var old_class_name = element.className
    element.className = old_class_name + ' ' + new_name
  } else {
    element.className = new_name
  }
  return true
}
function removeClass(element, class_name) {
  if (!element || !class_name) return false
  if (!element.className) return false
  var all_names = element.className.split(' ')
  for (var i = 0; i < all_names.length; i++) {
    if (all_names[i] === class_name) {
      all_names.splice(i, 1)
      element.className = ''
      for (var j = 0; j < all_names.length; j++) {
        element.className += ' '
        element.className += all_names[j]
      }
      return true
    }
  }
}
var orderId = null
$(function() {
  $('.close').on('click', function() {
    if (window.isH5) {
      window.history.go(-1)
    } else {
      if (mcGameObj.app == 'alipay') {
        my.navigateBack()
      } else {
        wx.miniProgram.navigateBack()
      }
    }
  })
  document
    .getElementById('levelSwitchBox')
    .addEventListener('webkitAnimationEnd', function() {
      $('#levelSwitchBox').css('display', 'none')
      // $("#levelSwitchBoxMain").attr("src","../img/level_2_mains.jpg?v=1.0.0")
      $('#levelSwitchBox').removeClass('hidden')
    })
  $('#levelSwitchBox').addClass('hidden')
  if (!hg) {
    var a = new Promise(function(res, rej) {
      res()
    }).then((res) => {
      createHg(false)
    })
  }
})
function playAudioInWechat(obj) {
  if (window.WeixinJSBridge) {
    WeixinJSBridge.invoke(
      'getNetworkType',
      {},
      function(e) {
        obj.currentTime = 0
        obj.play()
      },
      false
    )
  } else {
    // document.addEventListener("WeixinJSBridgeReady", function () {
    //     WeixinJSBridge.invoke('getNetworkType', {}, function (e) {
    //         obj.currentTime=0;
    //         obj.play();
    //     });
    //     console.log(22,obj);
    // }, false);
    obj.currentTime = 0
    obj.play()
  }

  // console.log(22,obj);
}
function createHg(GAMEMODE) {
  //初始化游戏, 两个参数分别表示"游戏所处的canvas画布元素"和"关卡设置, 可以省略(省略后将使用默认设置)"
  hg = new HardestGame(document.getElementById('gameStage'), GAMEMODE)
  //游戏成功过关
  hg.levelSuccessHandle = function() {
    if (hg.level < 4) {
      // playAudioInWechat($("#success_audio").get(0));//猫酷隐去
      document
        .getElementById('currentLevel')
        .getElementsByTagName('span')[0].innerHTML = hg.level
      var time = 4
      var interval = setInterval(function() {
        time--
        if (time <= 0) {
          clearInterval(interval)
          hg.gameContinue(true)
        }
      }, 1000)
    } else {
      var level = hg.level - 1
      // var audio = document.getElementById('back_music');
      // audio.pause();
      // playAudioInWechat($("#gameSuccess_audio").get(0));//猫酷隐去
      // $("#app").addClass("blur")
      // $("#gameSuccessBox").css("display","block")

      // $("#gameSuccessBoxBtn").on("click",function(){
      //     if (window.isH5) {
      //         window.history.go(-1);
      //     }else{

      //         wx.miniProgram.getEnv(function (res) {
      //             if (res.miniprogram) {
      //                 var info = {
      //                     game_id: game_id,//参数一
      //                     openid: openid,//参数二
      //                     orderId:orderId,
      //                     level: level,//参数二
      //                     results: 2,//参数二
      //                 };
      //                 var json = JSON.stringify(info);
      //                 wx.miniProgram.postMessage({ data: json });
      //             }
      //         });
      //         setTimeout(function(){
      //             // wx.miniProgram.navigateBack();
      //             wx.miniProgram.redirectTo({
      //                 url: '../my/my?address='+0+'&orderId='+orderId
      //             });
      //         },1000)

      //     }
      // })
      mcGameObj.gameOver(true, level)
    }
  }
  //游戏失败结束
  hg.gameOverHandle = function() {
    clearInterval(timeboxInterval)
    var level = hg.level
    hg = null
    if (hg) {
      delete hg
    }
    // var audio = document.getElementById('back_music');
    // audio.pause();
    // playAudioInWechat($("#gameFail_audio").get(0));//猫酷隐去
    $('#gameOverBox').css('display', 'block')
    $('#app').addClass('blur')
    //调用游戏结束
    mcGameObj.gameOver(false, level)
    // console.log(111,this.level);
    // $("#gameOverBoxBtn").on("click",function(){
    //     if (window.isH5) {
    //         // window.history.go(-1);
    //         window.history.go(0);
    //     }else{

    //         wx.miniProgram.getEnv(function (res) {
    //             if (res.miniprogram) {
    //                 var info = {
    //                     game_id: game_id,//参数一
    //                     openid: openid,//参数二
    //                     orderId:orderId,
    //                     level: level,//参数二
    //                     results: 1,//参数二
    //                 };
    //                 var json = JSON.stringify(info);
    //                 wx.miniProgram.postMessage({ data: json });
    //             }
    //         });
    //         setTimeout(function() {
    //             wx.miniProgram.navigateBack();
    //         },1000)
    //     }
    //     window.history.go(0);
    // })
  }
  //初始化游戏
  hg.init()
  hg.canvas.parentNode.style.width = hg.canvas.width + 'px'
  var CANVAS_WIDTH =
    window.innerWidth ||
    document.documentElement.clientWidth ||
    document.body.clientWidth
  if (CANVAS_WIDTH > 800) {
    hg.canvas.parentNode.style.height = hg.canvas.height + 'px'
  } else {
    hg.canvas.parentNode.style.height = '630px'
  }

  // hg.canvas.parentNode.style.height = "630px";
  //游戏开始
  hg.gameStart()
  document
    .getElementById('currentLevel')
    .getElementsByTagName('span')[0].innerHTML = hg.level
  return true
}

$(function() {
  //猫酷自定义对象
  mcGameObj = {
    init: function() {
      var str = window.location.search
      var obj = {}
      this.bindEvent()
      if (str.indexOf('ID') > -1 || str.indexOf('id') > -1) {
        // if(str.indexOf('ID') > -1){
        var arr = str.substring(1).split('&')
        arr.map((item) => {
          obj[item.split('=')[0]] = item.split('=')[1]
        })
        this.LipsticID = obj.ID ? obj.ID : obj.id
        // this.LipsticID = obj.ID;
        this.userPoints = obj.points
        this.MallId = obj.mallId
        this.token = obj.token
        this.uid = obj.uid
        this.app = obj.app
        this.isShare = obj.isShare
        this.from = obj.from
        this.appid = obj.appid

        // console.log(this.isShare)
        this.getCookie()
        this.getList()
        this.getPrizeList()
        this.getUserPoints()
        $('#vueapp').show()
        this.$vue = vue2Fn(this)
        if (this.from == 2 && this.appid) {
          this.generateAppletQrCode(
            `${window.location.origin}/a/lipstickmachine/${this.MallId}/winninglist/index?LotteryType=2`
          )
        }
        this.share()
      } else {
        window.history.go(-1)
      }
    },
    generateAppletQrCode(text) {
      var that = this
      let data = {
        MallID: this.MallId,
        Url: encodeURIComponent(text),
        AppId: this.appid ? this.appid : 'wx4b967a22c172d061',
      }

      this.$http({
        path: 'api/fun/Lottery/V1/GlobalConfig/GenerateAppletQrCode',
        data,
        type: 2,
        callback(res) {
          if (res.d) {
            $('#appimg').attr({
              src: `data:image/jpg;base64,${res.d.AppletCode}`,
            })
          }
        },
      })
    },
    share() {
      var that = this
      if (that.isShare == 'share') {
        $('#main-id').show()
      }
      $('#main-id').click(function() {
        if (that.app == 'alipay') {
          let url = domain + 'a/home/' + that.MallId
          my.navigateTo({
            url: '/v/index/index?url=' + url,
          })
        } else if (isInsideWallet) {
          let url = domain + 'a/home/' + that.MallId
          window.location.href =
            window.location.origin + '/v/index/index?url=' + url
        } else {
          let url = domain + 'a/home/' + that.MallId
          wx.miniProgram.navigateTo({
            url: '/pages/index/index?q=' + url,
          })
        }
      })
    },
    getUserPoints() {
      var that = this
      this.$http({
        path: 'api/user/user/GetUserAndMallCard',
        data: {
          MallId: this.MallId,
        },
        type: 2,
        callback(res) {
          if (res.d) {
            that.userPoints = res.d.Bonus
            that.initBody()
          }
        },
      })
    },
    getToken() {
      var ua = window.navigator.userAgent.toLowerCase()
      if (
        ua.match(/CloudPay/i) == 'cloudpay' &&
        localStorage.getItem('_token')
      ) {
        return decodeURIComponent(localStorage.getItem('_token').split('|')[0])
      }
      return decodeURIComponent($.cookie('_token'))
    },
    getUid() {
      var ua = window.navigator.userAgent.toLowerCase()
      if (ua.match(/CloudPay/i) == 'cloudpay' && localStorage.getItem('_uid')) {
        return localStorage.getItem('_uid').split('|')[0]
      }
      return $.cookie('_uid')
    },
    getCookie() {
      var data = {
        UserID: this.getUid() ? this.getUid() : this.uid,
        MallId: this.MallId,
        token: this.getToken() ? this.getToken() : this.token,
      }
      this.userData = data
      // $('#token').html(this.userData.token)
      // document.write(data.MallId)
    },
    parseStringToStar(str) {
      return str.length > 2
        ? str.substr(0, 1) +
            (str.length - 1 >= 3
              ? '***'
              : new Array(str.length - 1).join('*')) +
            str.substr(str.length - 1, 1)
        : str
    },
    // 获取中奖列表
    getPrizeList() {
      var that = this
      this.$http({
        path: '/Lottery/V1/Record/GetWinUser',
        data: {
          // MallId: this.userData.MallId,
          // UserID: this.userData.UserID,
          PageSize: 10,
          pageIndex: 1,
          LotteryID: this.LipsticID,
          LotteryType: 2,
          // DataType: '2'
        },
        callback(res) {
          if (res.d && res.d.DataList.length > 0) {
            var str = ''
            res.d.DataList.forEach((item) => {
              item.UserName = that.parseStringToStar(item.UserName)
              str += `
                                <li>
                                    <div class="left">${item.UserName}</div>
                                    <div class="right">${item.CreateTime}</div>
                                </li>
                            `
            })

            $('#prizeUl').html(str)
          } else {
            str = ''
            str += `
                                <li>
                                    <div style='text-align: center; width: 100%; margin-top: 209px;'>暂无数据</div>
                                </li>
                            `
            $('#prizeUl').html(str)
          }
        },
      })
    },
    //获取活动详情数据
    getList() {
      var that = this
      this.$http({
        path: '/Lottery/V1/Lipstic/GetDetail',
        // path: '/Lottery/V1/Prize/GetPrizeDetail',
        data: {
          MallId: this.userData.MallId,
          UserID: this.userData.UserID,
          LipsticID: this.LipsticID,
        },
        callback(res) {
          if (res.d) {
            that.details = res.d
            that.$vue.setDetails()
            //处理初始界面的展示问题
            that.initBody()
            //获取奖品详情
            that.getPrizeDetails(res.d)
            //分享详情
            if (res.d.WeixinRelay) {
              if (that.app == 'alipay') {
                my.postMessage({
                  data: {
                    title: res.d.WeixinRelay.Title,
                    photo: res.d.WeixinRelay.Photo
                      ? formatImgUrl(res.d.WeixinRelay.Photo)
                      : '',
                  },
                })
              } else if (isInsideWallet) {
                that.getMiniAppid(res.d)
              } else {
                wx.miniProgram.postMessage({
                  data: {
                    title: res.d.WeixinRelay.Title,
                    photo: res.d.WeixinRelay.Photo
                      ? formatImgUrl(res.d.WeixinRelay.Photo)
                      : '',
                  },
                })
              }
            }
          }
        },
      })
    },
    getMiniAppid(data) {
      let that = this
      this.$http({
        path: 'api/user/Yunshanfu/GetAppID',
        data: { MallID: this.userData.MallId },
        callback(res) {
          if (res.m == 1 && res.d) {
            let url = `${window.location.origin}/v/lipstickmachine/webview/index${window.location.search}`,
              homeUrl = encodeURIComponent(
                `${
                  window.location.origin
                }/v/index/index?mid=${localStorage.getItem(
                  'mallId'
                )}&url=${encodeURIComponent(url)}`
              )
            that.pageShare({
              title: data.WeixinRelay.Title,
              desc: '',
              shareUrl: homeUrl,
              picUrl: data.WeixinRelay.Photo
                ? formatImgUrl(data.WeixinRelay.Photo)
                : '',
              miniAppid: res.d.MiniAppID,
            })
          }
        },
        type: 2,
      })
    },
    pageShare({
      title = '',
      desc = '',
      shareUrl = '',
      picUrl = '',
      miniAppid,
    }) {
      const str = JSON.stringify({
        encryptAppId: miniAppid,
        toLink: shareUrl,
      })
      const encodeBase64Url = btoa(str)
      const baseUrl =
        'https://base.95516.com/s/wl/WebAPP/helpAgree/page/help/shareRutineHelp.html?params=' +
        encodeBase64Url
      console.log(encodeBase64Url)
      upsdk.pluginReady(function() {
        upsdk.setAppletShareInfo({
          title,
          desc,
          shareUrl: baseUrl,
          picUrl,
        })
      })
    },
    getPrizeDetails(details) {
      var that = this
      this.$http({
        path: '/Lottery/V1/Prize/GetPrizeDetail',
        data: {
          PrizeID: details.PrizeID,
        },
        callback(res) {
          if (res.d) {
            prizeDetails = res.d
            // $('.shopDetails-main').html(prizeDetails.Desc)
            // debugger
            // $('#poimg').attr('src', formatImgUrl(prizeDetails.Photos[0]))
          }
        },
      })
    },
    initBody() {
      try {
        //每日积分次数
        $('#Bonus').html(this.details.Bonus)
        $('#point').html(this.details.Bonus)
        $('#userPoints').html(this.userPoints)
        //是否开启试玩
        if (this.details.HasFreeTry) {
          $('#try-btn').show()
        }
        //每次免费玩的次数
        if (this.details.FreeCountByUser > 0) {
          $('#start-btn2').html(
            `今日免费次数${this.details.FreeCountByUser}/ ${this.details.FreeCountByDay}`
          )
        }
        // $('#poimg').attr('src', formatImgUrl(this.details.Photo))
        $('.shopDetails-main').html(this.details.Content)
        $('#poimg').attr('src', formatImgUrl(this.details.Photo))
        // $('#sw1').html(this.details.PrizeName)
        $('#sw1').html('奖品介绍')
        $('#prize-name').html(this.details.PrizeName)
        // $('#sw1').html(this.userData.MallId)
        document.title = this.details.Name
        var that = this
        if (isInsideWallet) {
          upsdk.pluginReady(function() {
            upsdk.setNavigationBarTitle({
              title: that.details.Name ? that.details.Name : '口红机游戏',
            })
          })
        }
        //修改积分名称
        if (this.MallId == 11470) {
          $('.point-name').each(function() {
            $(this).html('金币')
          })
        }
      } catch (err) {}
    },
    //确认是否真的开始
    confirmGameStart: function(fn) {
      console.log(hg.start, this.try)
      if (!hg.start && !this.try) {
        mcGameObj.$vue
          .checkJoinLimit()
          .then(() => {
            //未开始
            //判断积分如果够
            if (this.details.FreeCountByUser > 0) {
              //当日有免费次数直接开始
              this.gameStart()
            } else if (!localStorage.getItem('gameTag')) {
              if (!this.startLoading) {
                //超过24小时提醒
                $('#startGamePop').show()
                // localStorage.setItem('gameTag', new Date())
              }
            } else {
              //无免费次数且设置了不再提醒
              var lastDate = new Date(localStorage.getItem('gameTag')).getTime()
              var nowDate = new Date().getTime()
              if (nowDate - lastDate > 86400000) {
                if (!this.startLoading) {
                  //超过24小时提醒
                  $('#startGamePop').show()
                  // localStorage.setItem('gameTag', new Date())
                }
              } else {
                //直接开始
                this.gameStart()
              }
            }
          })
          .catch(() => {})
        return
      } else {
        //已经开始发射子弹
        fn()
      }
    },
    //免费试玩
    tryStart() {
      //直接开始
      // this.gameStart()
      hg.fail = false
      hg.start = true
      $('#start-btn1').html('射击')
      $('#start-btn2').html('试玩中')
      $('.game-btn').addClass('active')
      this.try = true
      $('#try-btn').hide()
      $('#cancel-btn').show()
    },
    gameStart: function() {
      // console.log(D_Json)
      var that = this
      if (this.startLoading) return
      this.startLoading = true

      $('#start-btn1').html('准备射击')
      $('#try-btn').hide()
      // $('#uid1').html(this.userData.UserID)
      //默认正式开始玩
      this.$http({
        path: '/Lottery/V1/Lipstic/Play',
        data: {
          LipsticID: this.LipsticID,
          UserID: this.userData.UserID,
          playType: this.details.FreeCountByUser > 0 ? '0' : '1',
        },
        callback: function(res) {
          that.startLoading = false
          that.ready = false
          $('#startGamePop').hide()
          if (res.d) {
            that.playId = res.d.PlayID
            if (
              hex_md5(that.playId + '01')
                .toLocaleUpperCase()
                .substr(0, 16) == res.d.Tag
            ) {
              hg.fail = false
            } else {
              hg.changeD_Json(14)
            }
            hg.start = true
            $('#start-btn1').html('射击')
            $('#start-btn2').html('挑战中')
            $('.game-btn').addClass('active')
          } else {
            // alert(res.e)
            that.gameOver()
          }
        },
      })
    },
    //游戏结束
    gameOver(isWin, level) {
      //试玩成功接口
      if (this.try) {
        $('#tryGameOverBox').show()
        return
      }
      // $('#uid2').html(this.userData.UserID)
      this.$http({
        path: '/Lottery/V1/Lipstic/GameOver',
        data: {
          PlayID: this.playId,
          UserID: this.userData.UserID,
          IsWin: isWin,
          GamePass: level,
          LipsticID: this.LipsticID,
        },
        callback(res) {
          if ((res.m = 1 && isWin)) {
            // playAudioInWechat($("#gameSuccess_audio").get(0));//猫酷隐去
            $('#app').addClass('blur')
            $('#gameSuccessBox').css('display', 'block')
          }
        },
      })
    },
    //游戏结束绑定事件
    bindEvent() {
      var that = this
      $('#gameOverBoxBtn').click(function() {
        window.history.go(0)
      })

      $('#gameOverBoxBtnTry').click(function() {
        window.history.go(0)
      })

      $('#gameSuccessBoxBtn').click(function() {
        if (that.from == 2) {
          $('#qr-main').show()
        }
        if (that.app == 'alipay') {
          my.navigateTo({
            url: `/v/lipstickmachine/winninglist/index?LotteryType=2`,
          })
        } else if (isInsideWallet) {
          window.location.href =
            window.location.origin +
            '/v/lipstickmachine/winninglist/index?LotteryType=2'
        } else {
          wx.miniProgram.navigateTo({
            url: '/views/lipstickmachine/winninglist/index?LotteryType=2',
          })
        }
      })
      $('#gameSuccessBoxBtn2').click(function() {
        if (that.from == 2) {
          window.location.reload()
          return
        }
        if (that.app == 'alipay') {
          my.navigateBack()
        } else if (isInsideWallet) {
          window.history.back()
        } else {
          wx.miniProgram.navigateBack()
        }
      })
      $('#cancel-btn').click(function() {
        window.history.go(0)
      })
    },
    pop(res) {
      var that = this
      var obj = {
        content: res.e,
        btn: '我知道了',
        shadeClose: false,
        yes: function() {
          if (that.from == 2) {
            window.location.reload()
            return
          }
          if (that.app == 'alipay') {
            my.navigateTo({
              url: `/v/lipstickmachine/index/index`,
            })
          } else if (isInsideWallet) {
            window.location.href =
              window.location.origin + `/v/lipstickmachine/index/index`
          } else {
            wx.miniProgram.navigateTo({
              url: '/views/lipstickmachine/index/index',
            })
          }
        },
      }
      if (that.from == 2) {
        delete obj.btn
      }
      layer.open(obj)
    },
    //游戏成功
    $http({ path, data, callback, type }) {
      var that = this
      if (type == 2) {
        path = domain + path
      } else {
        path = domain + 'api/fun' + path
      }
      data.Header = {
        Token: this.userData.token,
      }

      $.ajax({
        url: path,
        dataType: 'json',
        contentType: 'application/json',
        data: JSON.stringify(data),
        type: 'post',
        success(res) {
          if (res.m == 1) {
            callback(res)
          } else if (res.m == 320 || res.m == 100 || res.m == 311) {
            // var url = encodeURIComponent(window.location.href)
            // window.location.href = domain + 'a/lottery/'+ that.userData.MallId +'/Auth/Login?callBackUrl=' + url;
            if (that.from == 2) {
              layer.open({
                content: '您当前尚未登录，无法参与',
                shadeClose: false,
                yes: function() {
                  window.history.back()
                },
              })
              return
            }

            if (isInsideWallet) {
              window.location.replace(
                `${
                  window.location.origin
                }/v/index/identity?redirectUrl=${encodeURIComponent(
                  window.location.href
                )}`
              )
              return
            }
            if (that.app == 'alipay') {
              let getOpenIDUrl =
                domain +
                'a/user/' +
                that.userData.MallId +
                '/MP/AcceptWeiXinOpenID?'
              let url =
                '/v/index/identity' +
                '?redirectUrl=' +
                encodeURIComponent(
                  `${window.location.origin}${window.location.pathname}?mallId=${that.userData.MallId}&ID=${that.LipsticID}`
                )
              getOpenIDUrl += 'callbackUrl=' + encodeURIComponent(url) //'/胜利views/home/index/index'
              window.location.href = getOpenIDUrl
            } else if (isInsideWallet) {
              let url =
                window.location.origin +
                '/v/index/identity' +
                '?redirectUrl=' +
                encodeURIComponent(window.location.href)
              window.location.replace(url)
            } else {
              let getOpenIDUrl =
                domain +
                'a/user/' +
                that.userData.MallId +
                '/MP/AcceptWeiXinOpenID?'
              getOpenIDUrl +=
                'callbackUrl=' +
                encodeURIComponent(
                  `${window.location.origin}${window.location.pathname}?mallId=${that.userData.MallId}&ID=${that.LipsticID}`
                ) //'/胜利views/home/index/index'
              window.location.replace(getOpenIDUrl)
            }
          } else {
            // alert(res.e)
            // wx.miniProgram.navigateTo({
            //     url: '/views/lipstickmachine/index/index'
            // })
            that.pop(res)
          }
        },
        error(err) {
          if (err.readyState != 0) {
            if (that.app == 'alipay') {
              my.navigateTo({
                url: `/v/lipstickmachine/index/index`,
              })
            } else if (isInsideWallet) {
              window.location.href = `/v/lipstickmachine/index/index`
            } else {
              wx.miniProgram.navigateTo({
                url: '/views/lipstickmachine/index/index',
              })
            }
          }
        },
      })
    },
  }

  mcGameObj.init()
  $('#startGame').click(function() {
    mcGameObj.gameStart()
    $('#startGamePop').hide()
  })
  $('#outGame').click(function() {
    $('#startGamePop').hide()
    $('.checkbox-none').show()
    $('.checkbox-true').hide()
    localStorage.removeItem('gameTag')
  })
  $('#try-btn').click(function() {
    mcGameObj.tryStart()
  })

  //checkbox绑定事件
  $('.checkbox-none').click(function() {
    $(this).hide()
    $('.checkbox-true').show()
    localStorage.setItem('gameTag', new Date())
  })
  $('.checkbox-true').click(function() {
    $(this).hide()
    $('.checkbox-none').show()
    localStorage.removeItem('gameTag')
  })
  $('#rule-show-btn').click(function() {
    $('#rule-main').show()
  })
  $('#rule-btn').click(function() {
    $('#rule-main').hide()
  })

  var ua = navigator.userAgent.toLowerCase()
  if (ua.match(/MicroMessenger/i) == 'micromessenger') {
    //ios的ua中无miniProgram，但都有MicroMessenger（表示是微信浏览器）
    wx.miniProgram.getEnv((res) => {
      if (res.miniprogram) {
        //    alert("在小程序里");
      } else {
        //    alert("不在小程序里");
      }
    })
  } else {
    // window.location.href = "https://www.mallcoo.cn/"
  }

  //
})
function vue2Fn(that) {
  return new Vue({
    el: '#vueapp',
    data() {
      return {
        show: false,
        qwConfig: {
          IsOpenAddWeComContacts: true,
          IsOpenAddWeComCrowd: false,
          WeComContactsQrCode: '410',
          WeComContactsSendChance: 2,
          WeComCrowdQrCode: null,
          WeComCrowdSendChance: 1,
        },
        isWeChat: false,
        isShowBtn: false,
        details: {
          IsOpenWeComSendChance: true,
        },
        lotteryType: '2',
      }
    },
    mounted() {
      this.getConfig()
      this.isWeChat = isMiniProgram() != 3 ? true : false
      this.checkJoin()
    },
    methods: {
      setDetails() {
        this.details = that.details
        console.log(this.details)
      },
      $http: that.$http.bind(that),
      getQueryString(name) {
        var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
        var r = window.location.search.substr(1).match(reg)
        if (r != null) {
          return unescape(r[2])
        }
        return null
      },
      getConfig() {
        let data = {
          mallID: this.getQueryString('mallId'),
          lotteryID: this.getQueryString('ID'),
          lotteryType: 2,
        }
        this.$http({
          path: '/Lottery/V1/WeComRule/GetWecomRule',
          data,
          callback: (res) => {
            console.log(res)
            if (res.d) {
              this.qwConfig = res.d
            }
          },
        })
      },
      close() {
        this.show = !this.show
        if (this.show) {
          this.getConfig()
        }
      },
      clearAllCookie() {
        document.cookie = `_token=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;Domain=.${window.location.hostname}`
      },
      checkUser(sendType) {
        let data = {
          mallID: this.getQueryString('mallId'),
          lotteryID: this.getQueryString('ID'),
          lotteryType: this.lotteryType,
          sendType,
        }
        this.$http({
          path: '/Lottery/V1/WeComRule/IsSendExists',
          data,
          callback: async (res) => {
            if (res.d === false) {
              if (sendType == 1) {
                let code = await this.getCodeId(
                  this.qwConfig.WeComContactsQrCode
                )
                this.gotoWecomPage(code.data.qrCodeId, 1)
              } else {
                let code = await this.getCodeId(this.qwConfig.WeComCrowdQrCode)
                this.gotoWecomPage(code.data.qrCodeId, 2)
              }
            } else {
              layer.open({
                content: res.e,
                btn: ['知道了'],
                shadeClose: false,
              })
            }
          },
        })
      },
      addUser() {
        this.checkUser(1)
      },
      addGroup() {
        this.checkUser(2)
      },
      popUser(data) {
        layer.open({
          content: data.Tips,
          btn: ['点击添加', '取消'],
          shadeClose: false,
          yes: async () => {
            let code = await this.getCodeId(data.TriggerQrCode)
            this.gotoWecomPage(code.data.qrCodeId, 1)
          },
          no: function() {},
        })
      },
      popQun(data) {
        layer.open({
          content: data.Tips,
          btn: ['点击添加', '取消'],
          shadeClose: false,
          yes: async () => {
            let code = await this.getCodeId(data.TriggerQrCode)
            this.gotoWecomPage(code.data.qrCodeId, 2)
          },
          no: function() {},
        })
      },
      gotoWecomPage(qrCodeId, qrCodeType) {
        const url = `${window.location.origin}v/general/wecom/code?qrCodeId=${qrCodeId}&qrCodeType=${qrCodeType}&mid=${window.location.origin}`
        if (isMiniProgram() == 1 && this.qrCodeEnv === 2) {
          wx.miniProgram.navigateTo({
            url: `/pages/index/index?url=${encodeURIComponent(url)}`,
          })
          return
        }
        this.clearAllCookie()
        window.location.href = url
      },
      popType3(data) {
        layer.open({
          content: data.Tips,
          btn: ['知道了'],
          shadeClose: false,
        })
      },
      getCodeId(code) {
        let data = {
          businessConfigId: code,
          mallId: this.getQueryString('mallId'),
        }
        return new Promise((resolve, reject) => {
          this.$http({
            path: 'api/enterprisewx/scan/getBizEnterConfig',
            data,
            type: 2,
            callback: async (res) => {
              if (res.m == 1) {
                resolve(res.d)
              }
            },
          })
        })
      },
      checkJoin() {
        let data = {
          mallID: this.getQueryString('mallId'),
          lotteryID: this.getQueryString('ID'),
          lotteryType: this.lotteryType,
        }
        this.$http({
          path: '/Lottery/V1/Common/GetWeComJoinLimit',
          data,
          callback: async (res) => {
            if (res.m == 1 && !res.d.IsTriggerPrompt) {
              this.isShowBtn = true
            }
          },
        })
      },
      checkJoinLimit(iShow) {
        return new Promise((resolve, reject) => {
          if (!that.details.IsOpenJoinThreshold) {
            resolve()
            return
          }
          let data = {
            mallID: this.getQueryString('mallId'),
            lotteryID: this.getQueryString('ID'),
            lotteryType: this.lotteryType,
          }
          this.$http({
            path: '/Lottery/V1/Common/GetWeComJoinLimit',
            data,
            callback: async (res) => {
              if (res.m == 1 && res.d.IsTriggerPrompt) {
                let d = res.d
                if (isMiniProgram() == 3) {
                  layer.open({
                    content: d.Tips,
                    btn: ['知道了'],
                    shadeClose: false,
                  })
                } else if (d.TriggerType == 1) {
                  this.popUser(d)
                } else if (d.TriggerType == 2) {
                  this.popQun(d)
                } else {
                  this.popType3(d)
                }
                reject()
              } else if (res.m == 1 && !res.d.IsTriggerPrompt) {
                resolve()
                this.isShowBtn = true
              } else {
                layer.open({
                  content: res.e,
                  btn: ['知道了'],
                  shadeClose: false,
                })
                reject()
              }
            },
          })
        })
      },
    },
  })
}
function isMiniProgram() {
  var ua = navigator.userAgent.toLowerCase()

  if (ua.match(/MicroMessenger/i) == 'micromessenger') {
    //ios的ua中无miniProgram，但都有MicroMessenger（表示是微信浏览器）
    var status = 1

    wx.miniProgram.getEnv((res) => {
      if (res.miniprogram) {
        //    alert("在小程序里");
        status = 1
      } else {
        //    alert("不在小程序里");
        status = 2
      }
    })

    return status
  } else {
    // window.location.href = "https://www.mallcoo.cn/"

    return 3
  }
}
