var mcSession = {
  //瀛樺偍
  set: function (key, value) {
    sessionStorage.setItem(key, JSON.stringify(value));
  },
  //鍙栧嚭鏁版嵁
  get: function (key) {
    const res = sessionStorage.getItem(key);
    return res != 'undefined' ? JSON.parse(res) : '';
  },
  // 鍒犻櫎鏁版嵁
  remove: function (key) {
    sessionStorage.removeItem(key);
  }
};
var Layout = {
  url: {
    api: window.Menu.$SiteDomain_MP,
    url: window.Menu.$SiteDomain_URL,
    static: window.Menu.$SiteDomain_Res,
    pmsn: window.Menu.$SiteDomain_PMSN,
    passport: window.Menu.$SiteDomain_Passport
  },
  //杩愯惀骞冲彴siteID閮芥槸2
  menu_data: {
    AppID: null,
    SiteID: 2,
    GroupID: 0,
    SubGroupID: 0,
    MallID: 0,
    ShopID: 0
  },
  otherlist: ['棣栭〉', '绉垎瑙勫垯閰嶇疆', '浠樿垂浼氬憳'],
  enum_appid: {
    mgroupID: '15',
    mallID: '5',
    operatorID: '4',
  },
  icons: {
    0: 'micon-home',
    1: 'micon-operate',
    3: 'micon-transaction',
    4: 'micon-configure',
    5: 'micon-member',
    6: 'micon-service',
    7: 'micon-page',
    8: 'micon-manage',
    12: 'micon-marketing',
    11: 'micon-log',
    13: 'micon-qy',
  },
  userdata: {},
  MallInfo: {},
  MallLogo: '',
  groupID: '',//涓嶆槸闆嗗洟id,鏄唬琛ㄤ竴绾ц彍鍗曢珮浜�
  mgroupID: '',//闆嗗洟id
  mallID: '',
  sysId: 2,//杩愯惀灞傝彍鍗旾D,榛樿鍊�2 灞曞紑鈥滃晢鍦虹鐞嗏€�(https://mp-t.mallcoo.cn/Mall/List/)
  CustomerServiceUrl: '',//甯姪寮规缁勪欢閲岀殑瀹㈡湇閾炬帴鍦板潃
  init: function () {

    var appId = '4';
    //杩愯惀骞冲彴https://mp-t.mallcoo.cn/MallGroup/List/ AppID鏄�4锛孲iteID鏄�2锛堝弬鏁版病鏈塵allID,娌℃湁mgroupID锛�
    var mgroupID = this.GetParam("mGroupID");
    var subgroupID = +this.GetParam("subgroupID");
    var mallID = this.GetParam("mallID");
    var pageMenuData = window.Menu_Data || {};

    this.groupID = this.GetParam("groupID") || 0;
    this.mgroupID = mgroupID;
    this.mallID = mallID;

    if (mallID) {
      //杩愯惀骞冲彴https://mp-t.mallcoo.cn/Mall/?mallID=11620&groupID=0 AppID鏄�5锛孲iteID鏄�2锛堝弬鏁版湁mallID,娌℃湁mgroupID銆傜嚎涓婁氦鏄揝iteID-13锛涘晢鍦烘湇鍔iteID-7锛涜惀閿€涓績SiteID-20锛岃繖涓猄iteID濂藉儚鏈夐棶棰橈紝搴旇鏄�12锛燂紱鏃ュ織涓績SiteID-38锛�
      appId = this.enum_appid['mallID'];
      this.menu_data.MallID = mallID;

    } else if (mgroupID) {
      //杩愯惀骞冲彴https://mp-t.mallcoo.cn/MallGroup/MallList?mgroupID=575 AppID鏄�15锛孲iteID鏄�2锛堝弬鏁版病鏈塵allID,鏈塵groupID锛�
      appId = this.enum_appid['mGroupID'];
      this.menu_data.GroupID = mgroupID;

    } else if (subgroupID) {
      //浜慶rm鎵嶆湁subgroupID姒傚康
      this.menu_data.subgroupID = subgroupID;
    }


    this.menu_data.AppID = pageMenuData.menuAppId || appId;
    this.menu_data.SiteID = pageMenuData.menuSiteId || 0;
    this.menu_data.Version = pageMenuData.version || '';

    // this.menu_data.AppID = $('appId').val() || 6;
    // this.menu_data.SiteID = $('siteId').val() || 5;

    this.getCur();
    this.eventList();


  },
  initHelpDialog: function () {
    var $that = this;
    var serviceSrc = this.url.url + "a/publicpage/service?mallID=" + this.mallID + '&v=' + Date.now()
    var $iframe = '<div class="nav-dobj" id="navDobj"><iframe src=' + serviceSrc + ' id="iframewindowService" class="nav-sobj" @load="loadServiceHandle" name="publicpage"></iframe></div>'

    $('#rightMenu').after($iframe);

    var $body = $('body');
    var $navDobj = $('#navDobj');
    var $iframewindowService = $('#iframewindowService');

    $iframewindowService.height(window.innerHeight)

    $('#rightTop').on('click', '#mpHelp', function () {
      $that.postMessage({ isShow: true })
      $navDobj.css("width", 545)
      $body.addClass('lockbody')
    });

    var PageUrl = location.href.split("?")[0];

    $iframewindowService.on('load', function (e) {

      e.target.contentWindow.postMessage(
        {
          type: 'mp-pagedocmessage',
          fromSource: { CustomerServiceUrl: $that.CustomerServiceUrl, PageUrl: PageUrl },
        },
        '*'
      )
    })

    window.onresize = function () {
      $iframewindowService.height(window.innerHeight)
    }

  },
  getServiceMessage: function () {
    var $body = $('body');
    var $navDobj = $('#navDobj');

    window.addEventListener('message', function (e) {
      var type = e.data.type
      var fromSource = e.data.fromSource
      if (type == 'mp-servicemessage') {
        let isShow = fromSource.isShow

        if (!isShow) {
          setTimeout(function () {
            $body.removeClass('lockbody')
            $navDobj.css("width", 0)
          }, 500)
        }
      }
    })
  },
  postMessage: function (data) {
    $('#iframewindowService')[0].contentWindow.postMessage(
      {
        type: 'mp-pagedocmessage',
        fromSource: data,
      },
      '*'
    )
  },
  GetParam: function (paramName, search) {
    var reg = new RegExp("(^|&)" + paramName + "=([^&]*)(&|$)", 'i'); //鏋勫缓涓€涓惈鏈夌洰鏍囧弬鏁扮殑姝ｅ垯琛ㄨ揪寮忓璞�
    var search = search ? search : window.location.search
    var r = search.substr(1).match(reg);//鍖归厤鐩爣鍙傛暟
    if (r != null) {
      return decodeURIComponent(r[2]); //杩斿洖鍙傛暟鍊�
    }
    return null;
  },
  eventList: function () {
    var that = this,
      $sideBar = $('#sideBar'),
      $pageCon = $("#pageCon"),
      $rightTop = $('#rightTop');

    //涓€绾�
    $sideBar.on('click', ".sidelist_fir li", function () {

      var $this = $(this),
        isGo = $this.data('item'),
        idx = $this.index() || that.siteID,
        $cur = $sideBar.find(".sidelistall").eq(idx);
      var $toggleBtn = $('#togglebtn');

      if (!isGo) {
        $this.addClass('cur').siblings('li').removeClass('cur')
      }

      $cur.find('.initcur').find('.sidebar_third').stop(true, true);
      $cur.show().siblings(":not('.msidelogo')").find('li').removeClass('active').find('.sidebar_third').slideUp().end().end().hide();

      if (idx) {
        $('#leftMenu > .msidelogo-home').hide();
        $toggleBtn.show().parent().next('.mallname').css('marginLeft', '14px')
        $toggleBtn.removeClass("micon-toggleright").addClass("micon-toggleleft");
        $pageCon.removeClass("hideSidebar");
      } else {
        $('#leftMenu > .msidelogo-home').show();
        $toggleBtn.hide().parent().next('.mallname').css('marginLeft', '0px')
        $toggleBtn.removeClass("micon-toggleleft").addClass("micon-toggleright");
        $pageCon.addClass("hideSidebar");
      }

      if (idx == that.siteID) {
        $cur.find('li:not(".initcur")').removeClass('active').find('.sidebar_third').hide();
        $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').show();
      }

    });

    // $sideBar.on('mouseleave', ".sidelist_fir li", function (event) {
    //   event.stopPropagation();
    //   // var $cur = $("#sideBar .sidelistall");
    //   // $cur.find('.initcur').find('.sidebar_third').stop(true, true);
    // });

    // //sidelist_sec(钀ラ攢涓績杩愯惀灞�)
    // $sideBar.on('mouseleave', '.sidelist_fir,.sidelistall', function () {
    //   that.initCurMenu();
    // });

    // $sideBar.on('mouseleave', '.msidenav', function () {
    //   that.initSysCurMenu();
    // });

    // $sideBar.on('mouseenter', '.sidelist_bot', function () {
    //   that.initCurMenu();
    // });

    //浜岀骇
    $sideBar.on('click', ".sidelist_sec .secitem-title,.sidelist_sec .micon-jiantouyou", function () {
      var $this = $(this),
        $li = $this.parent('li'),
        $ul = $this.parents('.sidelist_sec');

      if ($li.hasClass('initcur')) {
        $li.toggleClass('initcur-inactive');
      } else {
        $li.toggleClass('active');
      }
      if ($li.hasClass('initcur-inactive')) {
        $this.siblings(".sidebar_third").hide();
      } else {
        $this.siblings(".sidebar_third").show();
      }

      if (!$li.hasClass('initcur')) {
        if ($li.hasClass('active')) {
          $this.siblings(".sidebar_third").show();
        } else {
          $this.siblings(".sidebar_third").hide();
        }
      }

      //$ul.siblings('.sidelist_sec').children('li.initcur').addClass('initcur-inactive');
      //$ul.siblings('.sidelist_sec').children('li').removeClass('active').find('.sidebar_third').hide();
    });

    //鏄剧ず闅愯棌宸﹁竟鑿滃崟
    $rightTop.on('click', '.togmenu', function () {
      var $this = $(this),
        mType = $this.data('mtype'),
        $toggleBtn = $('#togglebtn'),
        $pageCon = $("#pageCon");

      var $cur = $sideBar.find(".sidelistall").eq(that.siteID);

      if ($toggleBtn.hasClass("micon-toggleleft")) {
        $toggleBtn.removeClass("micon-toggleleft").addClass("micon-toggleright");
        switch (mType) {
          case 1:
            $pageCon.addClass("hideSidebar");
            $cur.find(".initcur").addClass('initcur-inactive').find('.sidebar_third').slideUp();
            break;
          //mp鍚庡彴鍟嗗満灞傞椤�
          case 2:
            $pageCon.addClass("hideSidebar");
            //$pageCon.addClass("hideSidebar2");
            break;
          case 3:
            $pageCon.addClass("hideSidebar3");
            break;
        }

      } else {
        $toggleBtn.removeClass("micon-toggleright").addClass("micon-toggleleft");
        switch (mType) {
          case 1:
            $pageCon.removeClass("hideSidebar");
            $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
            break;
          //mp鍚庡彴鍟嗗満灞傞椤�
          case 2:
            $pageCon.removeClass("hideSidebar");
            //$pageCon.removeClass("hideSidebar2");
            break;
          case 3:
            $pageCon.removeClass("hideSidebar3");
            $sideBar.find(".sidelist_sec li:not('.initcur')").removeClass('active').find('.sidebar_third').slideUp();
            $sideBar.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
            break;
        }


      }
    })
    $rightTop.on('click', '.signout', function () {
      sessionStorage && sessionStorage.clear();
    })

    //灞曞紑娑堟伅&鐢ㄦ埛淇℃伅
    $rightTop.on("mouseenter", ".item_mes,.item_user", function () {
      $(this).find(".scon").show();
    }).on("mouseleave", ".item_mes,.item_user", function () {
      $(this).find(".scon").hide();
    });

  },
  initCurMenu: function () {
    var $cur = $('#sideBar').find(".sidelistall").eq(this.siteID);//sidelist_sec(钀ラ攢涓績杩愯惀灞�)
    $cur.find('.initcur').find('.sidebar_third').stop(true, true);
    $cur.show().siblings(":not('.msidelogo')").hide();
    $cur.find('li:not(".initcur")').removeClass('active').find('.sidebar_third').slideUp();
    $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
  },
  initSysCurMenu: function () {
    var that = this;
    var $secitem = $('#sideBar').find(".sidelist_sec");
    var $cur = $('#sideBar').find(".sidelist_sec").eq(that.sysSiteId);//sidelist_sec(钀ラ攢涓績杩愯惀灞�)
    $secitem.find('li:not(".initcur")').removeClass('active').find('.sidebar_third').slideUp();
    $cur.find('.initcur').find('.sidebar_third').stop(true, true);
    $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
  },
  getMenu: function (menudata, key, val) {
    var that = this;

    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/auth/Frame/Menu/GetMenu',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(menudata),
      success: function (res) {
        if (res.m == 1) {
          mcSession.set(key, res);
          mcSession.set('mcMallID', that.mallID);
          that.menuHandle(menudata, res, val)

        }
      }
    });
  },
  menuHandle: function (menudata, res, val) {
    var that = this;
    var result = res.d,
      groupID = that.groupID,//涓嶆槸闆嗗洟id,鏄畾浣嶄竴绾ц彍鍗曢珮浜殑鍊�
      sideBarTpl = doT.template(that.sideBarTpl);

    result.MenuList.forEach(function (item) {
      //val==1璇存槑鏄晢鍦哄眰棣栭〉锛岃彍鍗曢兘鍙互鐐瑰嚮璺宠浆
      if (val == 1) {
        //棣栭〉鏀规垚鑿滃崟鐐瑰嚮閮戒笉璺宠浆浜�
        item.isGo = ''
        //item.isGo = 1
      } else {
        if (that.otherlist.indexOf(item.Title) != -1) {
          item.isGo = 1;
        } else {
          item.isGo = ''
        }
      }
    });

    result.groupID = groupID;
    result.icons = that.icons;
    result.MallLogo = that.MallLogo;
    result.url = that.url;
    result.logoText = "杩愯惀骞冲彴";

    if (menudata.AppID == 6 && menudata.SiteID == 5) {
      result.logoText = "浜慍RM"
    }
    if (menudata.AppID == 11 && menudata.SiteID == 23) {
      result.logoText = "浜慍RM"
    }

    that.initSecAndThirdMenu(result.MenuList)//鏁版嵁鎿嶄綔楂樹寒
    var html = sideBarTpl(result);
    $('#sideBar').html(html);
    that.initFirstMenu(result.MenuList);//dom鎿嶄綔楂樹寒

  },
  getSysMenu: function (data) {
    var that = this;
    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/auth/Frame/Menu/GetMenu',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(data),
      success: function (res) {
        if (res.m == 1) {
          var result = res.d,
            sideBarSysTpl = doT.template(that.sideBarSysTpl);

          result.logoText = "杩愯惀骞冲彴"
          if (data.AppID == 10 && data.SiteID == 23) {
            result.logoText = "浼氬憳绠＄悊绯荤粺"
          }
          if (data.AppID == 8 && data.SiteID == 23) {
            result.logoText = "浼氬憳绠＄悊绯荤粺"
          }

          that.initSysMenu(result.MenuList)
          result.sysId = that.sysId;
          result.url = that.url;
          var html = sideBarSysTpl(result);
          $('#sideBar').html(html);
        }
      }
    });
  },
  initSysMenu: function (menus) {
    var that = this;
    var href = location.href,
      pageUrl = href.split('?')[0].split('//')[1];
    if (pageUrl.lastIndexOf('/') == pageUrl.length - 1) {
      pageUrl = pageUrl.slice(0, pageUrl.length - 1)
    }
    var arr = pageUrl.split('/'),
      lastvalue = arr[arr.length - 1];

    if (/^\d+$/.test(lastvalue) || lastvalue == '') {
      arr.splice(arr.length - 1);
      pageUrl = arr.join('/');
    }

    $.each(menus, function (i, o) {
      var omenus = o.ChildMenuList || [];
      $.each(omenus, function (ii, oo) {
        var ooUrl = oo.Url.split('?')[0].split('//')[1];
        if (ooUrl.lastIndexOf('/') == ooUrl.length - 1) {
          ooUrl = ooUrl.slice(0, ooUrl.length - 1)
        }
        var ooarr = ooUrl && ooUrl.split('/') || [],
          oolastvalue = ooarr[ooarr.length - 1];
        if (oolastvalue == '') {
          ooarr.splice(ooarr.length - 1);
          ooUrl = ooarr.join('/');
        }

        if (ooUrl.toLocaleLowerCase() == pageUrl.toLocaleLowerCase()) {
          that.sysSiteId = i;
          that.sysId = o.ID;
          o.active = true;
          if (oo.IsDisPlay) {
            oo.active = true;
          } else {
            for (var t = ii; t--; t >= 0) {
              if (omenus[t].IsDisPlay) {
                omenus[t].active = true;
                break;
              }
            }
          }
          return false;
        }
      })
    })
  },
  initSecAndThirdMenu: function (menus) {
    var that = this;
    var pageUrl = location.href.split('?')[0].split('//')[1];
    if (pageUrl.lastIndexOf('/') == pageUrl.length - 1) {
      pageUrl = pageUrl.slice(0, pageUrl.length - 1)
    }
    var arr = pageUrl.split('/'),
      lastvalue = arr[arr.length - 1];
    var pageChannel = this.GetParam("channel");
    var isSpecChannel = this.GetParam("isSpecChannel");

    if (/^\d+$/.test(lastvalue)) {
      arr.splice(arr.length - 1);
      pageUrl = arr.join('/');
    }

    $.each(menus, function (i, o) {
      var omenus = o.ChildMenuList || [];
      $.each(omenus, function (ii, oo) {
        var oomenus = oo.ChildMenuList || [];
        $.each(oomenus, function (iii, ooo) {
          var oooUrl = ooo.Url.split('?')[0].split('//')[1];
          if (oooUrl.lastIndexOf('/') == oooUrl.length - 1) {
            oooUrl = oooUrl.slice(0, oooUrl.length - 1)
          }
          if (isSpecChannel) {
            var oooSearch = ooo.Url.split('?')[1];
            var oooChanel = oooSearch && that.getParam('channel', oooSearch)
            if (ooo.IsDisPlay && oooChanel == pageChannel) {
              oo.active = true;
              ooo.active = true
              return false;
            }
          }
          else if (oooUrl.toLocaleLowerCase() == pageUrl.toLocaleLowerCase()) {
            oo.active = true;
            if (ooo.IsDisPlay) {
              ooo.active = true;
            } else {
              for (var t = iii; t--; t >= 0) {
                if (oomenus[t].IsDisPlay) {
                  oomenus[t].active = true;
                  break;
                }
              }
            }
            return false;
          }
        })
      })
    });
  },
  initFirstMenu: function (menus) {
    var siteID = 1,
      groupID = this.groupID;//涓嶆槸闆嗗洟id,鏄畾浣嶄竴绾ц彍鍗曢珮浜殑鍊�

    for (var i = 0; i < menus.length; i++) {
      var item = menus[i]
      if (item.GroupID == groupID) {
        siteID = i;
        this.siteID = i;
        break;
      }
    }

    $("#sideBar .sidelistall").eq(siteID).show().siblings(":not('.msidelogo')").removeClass("fadeIn").hide();
  },
  getCur: function () {
    var data = {},
      that = this;
    var mallId = this.mallID;
    var mgroupID = this.mgroupID;
    var groupId = this.groupID;
    var menudata = that.menu_data;
    var menutype = { mall: 0, mallindex: 1 }//0鏄晢鍦哄眰鑿滃崟锛�1鏄晢鍦哄眰棣栭〉

    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/auth/User/Basic/GetCurrentUser',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(data),
      success: function (res) {
        var data = res.d || {};
        if (res.m == 1) {
          if (data.Avatar) data.Avatar = that.formatImgUrl(data.Avatar, 200, 200);
          that.userdata = data;
          var $container = $('#container');

          if (mallId && groupId) {
            $container.addClass('mcontainer-mall');
            that.getMallMenu(menudata, menutype.mall);
          }

          if (mallId && !groupId) {
            //棣栭〉鑿滃崟鏀规垚鏇村晢鍦哄眰涓€鏍风殑鏄剧ず锛�
            $container.addClass('mcontainer-mall');
            $('#pageCon').addClass("hideSidebar");
            //$('#container').addClass('mcontainer-nomall')
            that.getMallMenu(menudata, menutype.mallindex);
          }

          if (!mallId) {
            $container.removeClass('mcontainer').addClass('mcontainer-sys');
            that.getSysMenu(menudata);
            that.getBasic(false);
          }
        }
      }
    });
  },
  getMallMenu: function (menudata, val) {
    var mallID = this.mallID;
    var key = menudata.AppID + menudata.SiteID + menudata.Version;
    var res = mcSession.get(key);
    var mcMallID = mcSession.get('mcMallID')

    if (!res || mcMallID != mallID) {
      this.getMenu(menudata, key, val);
    } else {
      this.menuHandle(menudata, res, val)
    }
    //绗竴涓弬鏁颁紶灏变唬琛ㄦ槸鍟嗗満灞傦紝绗簩涓弬鏁颁唬琛ㄦ槸鍚︽槸鍟嗗満灞傞椤�
    this.getBasic(true, val);
  },
  getBasic: function (isMall, isMallIndex) {
    var that = this,
      mallId = this.mallID,
      mgroupID = this.mgroupID,
      groupID = this.groupID;//涓嶆槸闆嗗洟id,鏄唬琛ㄤ竴绾ц彍鍗曢珮浜�

    var data = { GroupID: mgroupID, MallID: mallId };
    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/pmsn/frame/get/basic',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(data),
      success: function (res) {
        var data = res.d || { MallInfo: {} },
          logo = data.MallInfo && data.MallInfo.MallLogo || '';

        if (res.m == 1) {
          that.MallInfo = res.d.MallInfo || {}
          data.user = that.userdata;
          if (!mallId) {
            data.MallToDoList = [];
            data.MallInfo = {};
          }
          data.groupID = groupID;
          data.url = that.url;
          that.CustomerServiceUrl = data.CustomerServiceUrl
          that.MallLogo = logo && that.formatImgUrl(logo, 42, 42) || that.url.static + 'mp/images/syslogo.jpg';
          $('#sideBar .msidelogo img').attr('src', that.MallLogo)
          that.leftTplHandle(data);

          data.api = that.url.api;
          data.pmsn = that.url.pmsn;
          data.passport = that.url.passport;
          data.callbackurl = that.url.callbackurl;
          data.msgCount = data.MallToDoList && data.MallToDoList.reduce(function (total, item) { return total + item.Count }, 0)
          data.isMall = isMall;
          data.isMallIndex = isMallIndex;
          //var rightTpl = doT.template($("#rightTpl").html());
          var rightTpl = doT.template(that.rightTpl);
          var html = rightTpl(data);
          $('#rightMenu').html(html);
          if (isMall && isMallIndex != 1) {
            that.initHelpDialog();
          }
          that.getServiceMessage();

          that.getMallMaintInfo();

          //that.getMenu(that.menu_data);

          setTimeout(() => {
            initautoboot(that.menu_data.AppID, that.mallID)
          }, 10)
        } else {
          var href = encodeURI(location.href),
            pmsn = that.url.pmsn,
            passport = that.url.passport,
            mp = that.url.api,
            code = res.m;

          switch (code) {
            case 320:
              location.replace(passport + "login?callbackUrl=" + href);
              break;
            case 100:
              location.replace(mp + "Mall/MallTips?mallID=" + mallId);
              break;
            case 101:
              location.replace(pmsn + "Home/MallError?callbackUrl=" + href);
              break;
            case 102:
              location.replace(pmsn + "Home/ShopError?callbackUrl=" + href);
              break;
            default:
              location.replace(pmsn + "Home/PermissionError?callbackUrl=" + href);
              break;
          }
          that.getMallMaintInfo();

        }
      }
    });
  },
  getMallMaintInfo: function () {
    return
    var that = this
    var mallId = that.mallID
    if (!mallId) {
      that.InitUserly()
      return
    }
    var data = { mallId: mallId };
    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/pms/maint/getMallMaintInfo',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(data),
      success: function (res) {
        if (res.m == 1) {
          var wbEndTime = res.d.data.endTime
          that.InitUserly(wbEndTime)
        } else {
          that.InitUserly()
        }
      },
      error: function () {
        that.InitUserly()
      }
    });
  },
  InitUserly: function (endTime) {
    const usertypeobj = {
      1: "鍐呴儴鐢ㄦ埛",
      2: "鍗曞晢鍦虹敤鎴�",
      3: "鍗曞晢鎴风敤鎴�",
      4: "澶氬晢鍦虹敤鎴�",
      5: "杩為攣鍟嗘埛鐢ㄦ埛",
      6: "杩愯惀鐢ㄦ埛",
      7: "渚涘簲鍟�",
      8: "闆嗗洟鐢ㄦ埛"
    }
    var that = this
    var userData = that.userdata
    var visitorId = userData.ID
    var userName = userData.Name
    var userType = userData.IdentityType ? usertypeobj[userData.IdentityType] : ''
    var mallId = that.mallID
    var mallName = that.MallInfo && that.MallInfo.MallName ? that.MallInfo.MallName : ''
    var wbEndTime = endTime || ''
    var wbStatus = ''
    if (endTime) {
      var diff = ((new Date(endTime).getTime() - Date.now()) / 1000) / (24 * 3600)
      if (diff < 0) {
        wbStatus = '宸插埌鏈�'
      } else if (diff > 15) {
        wbStatus = '鏈埌鏈�'
      } else {
        wbStatus = '鍗冲皢鍒版湡'
      }
    }
    var prop = {
      accountId: '1579454873914953730',
      token: '+Hm/miDbwNl+vwxuYJwPVA==',
      visitorId, // 鐢ㄦ埛id
      userType, // 鐢ㄦ埛绫诲瀷
      mallName, // 鍟嗗満鍚嶇О
      mallId, // 鍟嗗満id
      userName, // 鐢ㄦ埛鍚�
      wbEndTime, // 缁翠繚鍒版湡鏃堕棿
      wbStatus, // 缁翠繚鍒版湡鐘舵€�
    }
    that.setUserlyHandle(prop)
  },
  setUserlyHandle(prop) {
    (function (i) {
      if (i !== null && i !== void 0 && i.userlyAPIInited) { return } if (i !== null && i !== void 0 && i.userlyAPILoaded) { n() } else if (i !== null && i !== void 0 && i.addEventListener) { i.addEventListener("Userly.UserClient.onLoad", n) } function n() {
        var n; if (i !== null && i !== void 0 && (n = i.userlyAPI) !== null && n !== void 0 && n.init) {
          i.
            userlyAPI.init(prop); i.userlyAPIInited = true
        }
      }
    })(window);
  },
  leftTplHandle: function (data) {
    var that = this;
    var mType = 1,//榛樿1鏄晢鍦哄眰锛�2鏄晢鍦哄眰鐨勯椤碉紱3鏄彧鏈夊睍寮€鏀剁缉涓ょ骇鑿滃崟
      mallId = this.mallID,
      mgroupID = this.mgroupID,
      groupID = this.groupID;//涓嶆槸闆嗗洟id,鏄唬琛ㄤ竴绾ц彍鍗曢珮浜�

    if (!groupID) {
      mType = 2
    }
    if (!mallId) {
      mType = 3
    }

    data.mType = mType;
    data.url = that.url;

    //闆嗗洟灞傦紝鎶奙allGroupInfo璧嬪€肩粰MallInfo
    if (mgroupID) {
      data.MallToDoList = []
      data.MallInfo = { MallName: data.MallGroupInfo&&data.MallGroupInfo.GroupName }
    }

    //var leftTpl = doT.template($("#leftTpl").html());
    var leftTpl = doT.template(this.leftTpl);
    var html = leftTpl(data);
    $('#leftMenu').html(html);

    if (!groupID && mType == 2) {
      var $togglebtn = $('#togglebtn');
      $togglebtn.hide().parent().next('.mallname').css('marginLeft', 0)
      $togglebtn.removeClass("micon-toggleleft").addClass("micon-toggleright");
    }

  },
  sideBarSysTpl: '<div class="msidebar-sys">' +
    '<div class="msidebar_sec">' +
    '<a class="msidelogo" href="{{=it.url.api}}">' +
    '{{=it.logoText}}' +
    //'<img src="{{=it.url.static}}/mp/images/sidelogo.png" />' +
    '</a>' +
    '<div class="msidenav">' +
    '<div class="msidenav-in">' +
    '{{~it.MenuList:item}}' +
    '<ul class="sidelist_sec">' +
    '<li class="{{=item.ID==it.sysId?"initcur":""}}">' +
    '<i class="micon-jiantouyou"></i>' +
    '<span class="secitem-title">{{=item.Title}}</span>' +
    '<dl class="sidebar_third">' +
    '{{~item.ChildMenuList:secitem}}' +
    '{{?secitem.IsDisPlay}}' +
    '<dd class="{{=secitem.active?"cur":""}}">' +
    '<a href="{{=secitem.Url}}"  target="{{=item.Target}}">{{=secitem.Title}}</a>' +
    '</dd>' +
    '{{?}}' +
    '{{~}}' +
    '</dl>' +
    '</li>' +
    '</ul>' +
    '{{~}}' +
    '</div>' +
    '</div>' +
    '</div>' +
    '</div>',
  sideBarTpl: '<div class="msidebar">' +
    '<div class="msidebar_fir">' +
    '<div class="msidelogo">' +
    '{{? it.MallLogo}}' +
    '<img src="{{=it.MallLogo}}">' +
    '{{??}}' +
    '<img src="{{=it.url.static}}mp/images/syslogo.jpg">' +
    '{{?}}' +
    '</div>' +
    '<ul class="sidelist_fir">' +
    '{{~it.MenuList:item}}' +
    '<li class="{{=item.GroupID==it.groupID?"cur":""}}" data-item="{{=item.isGo}}">' +
    '<a href="{{=item.isGo==1?item.Url:"javascript:void(0)"}}" target="{{=item.Target}}">' +
    '<span class="menu-imgicon"><i class="{{=it.icons[item.GroupID]}}"></i></span>' +
    '<span class="menu-txt">{{=item.Title}}</span>' +
    '</a>' +
    '</li>' +
    '{{~}}' +
    '</ul>' +
    '<div class="sidelist_bot"></div>' +
    '</div>' +
    //'{{? it.groupID}}' +
    '<div class="msidebar_sec">' +
    '<a class="msidelogo" href="{{=it.url.api}}">' +
    '{{=it.logoText}}' +
    //'<img src="{{=it.url.static}}/mp/images/sidelogo-mall.jpg" />' +
    '</a>' +
    '{{~it.MenuList:item}}' +
    '<div class="sidelistall">' +
    '{{~item.ChildMenuList:secitem}}' +
    '<ul class="sidelist_sec">' +
    '<li class="{{=secitem.active?"initcur":""}}">' +
    '<i class="micon-jiantouyou"></i>' +
    '<span class="secitem-title">{{=secitem.Title}}</span>' +
    '<dl class="sidebar_third">' +
    '{{~secitem.ChildMenuList:thirditem}}' +
    '{{?thirditem.IsDisPlay}}' +
    '<dd class="{{=thirditem.active?"cur":""}}">' +
    '<a href="{{=thirditem.Url}}"  target="{{=thirditem.Target}}">{{=thirditem.Title}}</a>' +
    '</dd>' +
    '{{?}}' +
    '{{~}}' +
    '</li>' +
    '</ul>' +
    '{{~}}' +
    '</div>' +
    '{{~}}' +
    '</div>' +
    //'{{?}}' +
    '</div>',
  leftTpl: '{{? it.mType==2}}<a class="msidelogo-home" href="{{=it.url.api}}">杩愯惀骞冲彴</a>{{?}}{{? it.mType}}<div class="togmenu" data-mtype="{{=it.mType}}"><i class="micon-toggleleft" id="togglebtn"></i></div>{{?}}{{? it.MallInfo.MallName}}<span class="mallname">{{=it.MallInfo.MallName}}</span>{{?}}',
  rightTpl: '<div class="rightmenu">' +

    '<div class=" nav_autoboots" style="display: none">' +
    '<img src="https://i1.mallcoo.cn/sp_mall/844cv405-b9ce-47ec-a473-38806fcfcf77.png" id="nav_autoboots_btn1" style="position: fixed;width: 60px;height: 60px;right: 5px;bottom: 20px;user-select: none;z-index: 1000;cursor: pointer;" />' +
    '<div id="nav_autoboots_frame" class="ai-chat-bubble" style="position: fixed;width: 520px;top: 64px;height: calc(100vh - 100px);border-radius: 24px !important;display: none; z-index:1001;">' +
    '<div class="ai-chat-bubble-header" style="border-bottom: none;height: 64px;cursor: move; position: absolute; left: 50%; top: 0; width: 50px; height: 50px;transform: translateX(-50%); ">' +
    '<div class="ai-chat-bubble-header-close" style="position: absolute;right: -175px; top: 0;width: 50px;height: 100%;cursor: pointer;">' +
    '</div>' +
    '</div>' +
    '<div id="nav_autoboots_body" style="height: calc(100%);border-radius: 16px!important;"></div>' +
    '</div>' +
    '</div>' +

    '{{? it.MallToDoList.length}}' +
    '<div class="item item_mes">' +
    '<div class="swrapper">' +
    '<i class="micon-information"></i>娑堟伅<span class="newmes">{{=it.msgCount>99?"99+":it.msgCount}}</span>' +
    '</div>' +
    '<div class="scon">' +
    '<div class="mname">寰呭鐞嗕簨椤�</div>' +
    '<div class="sinfo" id="sinfolist">' +
    '{{~it.MallToDoList:item}}' +
    '<div class="bar">' +
    '<a href="{{=item.Url}}">' +
    '{{=item.Name}}' +
    '<em class="tag">{{=item.Count}}</em>' +
    '</a>' +
    '</div>' +
    '{{~}}' +
    '</div>' +
    '</div>' +
    '</div>' +
    '{{?}}' +
    '{{? it.CustomerServiceUrl}}' +
    '<div class="item item_ask">' +
    '<a href="{{=it.CustomerServiceUrl}}" class="ask-btn" target="_blank"><i class="micon-consulting"></i>鍜ㄨ</a>' +
    '</div>' +
    '{{?}}' +
    '{{? it.isMall&&it.isMallIndex!=1}}' +
    '<div class="item">' +
    '<div class="swrapper service-container right-menu-item hover-effect" id="mpHelp">' +
    '</div>' +
    '</div>' +
    '{{?}}' +
    '<div class="item item_user">' +
    '<div class="swrapper">' +
    '{{? it.user.Avatar}}' +
    '<img src="{{=it.user.Avatar}}" class="userpic" />' +
    '{{?? !it.user.Avatar}}' +
    '<img src="{{=it.url.static}}mp/images/photo-default.png"" class="userpic" />' +
    '{{?}}' +
    '{{? it.user.NickName}}' +
    '<span class="username">{{=it.user.NickName}}</span>' +
    '{{?? it.user.Name}}' +
    '<span class="username">{{=it.user.Name}}</span>' +
    '{{?}}' +
    '<i class="arrow-b"></i>' +
    '</div>' +
    '<div class="scon">' +
    '<div class="sinfo">' +
    '<div class="bar"><a href="{{=it.pmsn}}account/info/">涓汉淇℃伅</a></div>' +
    '<div class="bar"><a href="{{=it.pmsn}}account/editpwd/">淇敼瀵嗙爜</a></div>' +
    '</div>' +
    '<a class="signout" href="{{=it.passport}}login?callbackUrl={{=it.callbackurl}}">閫€鍑虹櫥褰�</a>' +
    '</div>' +
    '</div>' +
    '</div>',
  /**
  * 鏍煎紡鍖栧浘鐗嘦rl
  * @param value 鍥剧墖鍦板潃
  * @param width 瀹藉害
  * @param height 楂樺害
  * @param type 榛樿3 =>  0:绛夋瘮缂╂斁锛�1锛氳鍓紱2锛氳ˉ鐧斤紱3锛氫互瀹藉害涓哄噯杩涜绛夋瘮缂╂斁锛�4锛氫互楂樺害涓哄噯杩涜绛夋瘮缂╂斁
  * @param quality 鍥剧墖璐ㄩ噺锛�1--100锛�
  * @param folder 鏍煎紡(jpg銆乸ng),濡傛灉鏍煎紡涓衡€淿raw鈥濆垯鍙栧師鏍煎紡锛坖pg/png锛�
  */
  formatImgUrl: function (value, width, height, type, quality, folder) {
    var $DynamicImagePath = ''
    if (location.href.indexOf('mp-t') > -1) {
      $DynamicImagePath = 'https://i1-t.mallcoo.cn'
    } else {
      // 鐢熶骇鐜鑰冭檻鏈湴鍖栭」鐩紙棣欐腐锛�
      if (location.href.indexOf('mallcoo.net') > -1) {
        $DynamicImagePath = 'https://i1hk.mallcoo.net'
      } else {
        $DynamicImagePath = 'https://i1.mallcoo.cn'
      }
    }

    type = type || 0;
    quality = quality || 90;
    width = width || 100;
    height = height || 100;
    // http 鍏ㄥ湴鍧€ 鐩存帴杩斿洖
    var reg = /^http|^\/\//;
    if (reg.test(value)) {
      return value;
    }
    var _imgUrl = "";
    var arr = value.toString().split("/");
    var folders = arr[arr.length - 1].split(".");
    var _folder = folders[folders.length - 1];

    if (folder === "png") {
      _folder = "png";
    } else if (!folder && _folder === "png") {
      _folder = "jpg";
    }
    folders.pop();
    var len = folders.join('').split('-')[0].length;
    arr[arr.length - 1] = folders.join("");

    for (var i = arr.length - 1; i >= 0; i--) {
      if ((len == 2 && i >= arr.length - 4) || (len == 8 && i >= arr.length - 1)) {
        _imgUrl = arr[i] + _imgUrl;
      } else {
        _imgUrl = arr[i] + "/" + _imgUrl;
      }
    }

    //_imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
    _imgUrl = $DynamicImagePath + '/' + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
    return _imgUrl;
  },

  /**
   * 鏃堕棿鏍煎紡鍖�
   * @param {Date} date 鏃ユ湡
   * @param {String} format 鏍煎紡锛歽yMMddmmHHss
   * @returns 
   */
  dateFormat: function (date, format) {
    if (!(date instanceof Date)) {
      date = date.replace(/-/g, '/').replace('T', ' ')
      date = new Date(date)
    }
    const o = {
      'y+': date.getYear() + 1,
      //year
      'M+': date.getMonth() + 1,
      //month
      'd+': date.getDate(),
      //day
      'H+': date.getHours(),
      //hour
      'm+': date.getMinutes(),
      //minute
      's+': date.getSeconds(),
      //second
      'q+': Math.floor((date.getMonth() + 3) / 3),
      //quarter
      S: date.getMilliseconds(), //millisecond
    }
    if (/(y+)/.test(format)) {
      format = format.replace(RegExp.$1, (date.getFullYear() + '').substr(4 - RegExp.$1.length))
    }
    for (const k in o) {
      if (new RegExp('(' + k + ')').test(format)) {
        format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ('00' + o[k]).substr(('' + o[k]).length))
      }
    }
    return format
  }

}

var MCLayoutCommon = {
  init: function () {
    $('body').append(this.$modal_tip);
    $('body').append(this.$_ffConfirm);
    this.eventList();
  },
  $modal_tip: '<div class="modal fade" id="modal_tip" tabindex="-1" role="dialog" aria-labelledby="myModalLabel" aria-hidden="true">' +
    '<div class="modal-dialog">' +
    '<div class="modal-content">' +
    '<div class="modal-header">' +
    '<button type="button" class="close" data-dismiss="modal" aria-hidden="true"></button>' +
    '<h4 class="modal-title">鎻愮ず</h4>' +
    '</div>' +
    '<div class="modal-body">' +
    '<p id="modal_tip_body" style="word-break: break-all; width: 500px; overflow: hidden;"></p>' +
    '</div>' +
    '<div class="modal-footer hide">' +
    '<button type="button" class="btn blue">淇濆瓨</button>' +
    '<button type="button" class="btn default" data-dismiss="modal">鍏抽棴</button>' +
    '</div>' +
    '</div>' +
    '</div>' +
    '</div>',
  $_ffConfirm: '<div id="_ffConfirm" aria-hidden="true" tabindex="-1" class="modal fade" style="display: none;" data-backdrop="static">' +
    '<div class="modal-dialog">' +
    '<div class="modal-content">' +
    '<div class="modal-header" style="padding: 15px;">' +
    '<b>鎻愮ず</b>' +
    '</div>' +
    '<div class="modal-body">' +
    '浣犲凡瓒呰繃<span id="notice_minute"></span>鍒嗛挓鏈仛浠讳綍鎿嶄綔锛岃閲嶆柊鐧诲綍' +
    '</div>' +
    '<div class="modal-footer">' +
    '<a href="javascript:window.location.reload();" class="btn blue">纭</a>' +
    '</div>' +
    '</div>' +
    '</div>' +
    '</div>',
  eventList: function () {
    //缁戝畾鑿滃崟璺宠浆浜嬩欢
    $(document).delegate("a[data-href]", "click", function () {
      var href = $(this).attr("data-href");
      var target = $(this).attr("target");
      if (href) {
        var groupID = App.getQueryStringByName("groupID");
        if (groupID) {
          if (href.indexOf("groupID") < 0) {
            //window.location.href = href + "&groupID=" + groupID;
            href = href + "&groupID=" + groupID;
          }
          else {
            //window.location.href = href;
          }

        } else {
          //window.location.href = href;
        }
        if (target == "_blank") {
          window.open(href);
        }
        else {
          window.location.href = href;
        }
      }
    });
    //var parms = encodeURI("<%= Data.CustomerServiceParams %>");
    $("#customerService").click(function () {
      var hr = $(this).attr("data-href");
      if (hr) {
        window.open(hr);
      }
    });
  }
}

var MCAutoLoginOut = {
  url: {
    api: window.Menu.$SiteDomain_MP,
  },
  init: function () {
    this.getAuthConfig();
  },
  getAuthConfig: function () {
    var that = this;
    $.ajax({
      type: 'GET',
      url: this.url.api + 'api/auth/Frame/Basic/GetAuthConfig',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      success: function (res) {
        var d = res.d || {}
        if (res.m == 1 && d.IsAutoLogOut) {
          that._settimeFF(res);
        }
      }
    });
  },
  _settimeFF: function (res) {
    var that = this;
    var OnlineTime = res.d.AutoLogOutMinute;

    $("#notice_minute").html(OnlineTime);
    document.onmousemove = function () {
      if (timeFn(that._getCookieVal("_Leisure")) > 5) {
        that._setCookie("_Leisure", new Date().toUTCString());
      }
    }
    var interCount = setInterval(function () {
      if (timeFn(that._getCookieVal("_Leisure")) >= parseInt(OnlineTime) * 60) {
        clearInterval(interCount);
        clearCookie();
      }
    }, 1000);

    function clearCookie() {
      localStorage.clear();
      sessionStorage.clear();
      var keys = document.cookie.match(/[^ =;]+(?=\=)/g);
      var domain = _getDome();

      if (keys) {
        for (var i = keys.length; i--;) {
          document.cookie = keys[i] + '=0;path=/;domain=' + domain + ';expires=' + new Date(0).toUTCString();
        }
      }

      $("#_ffConfirm").modal("show");
    }

    function timeFn(d1) {//di浣滀负涓€涓彉閲忎紶杩涙潵
      if (d1 == null) {
        return;
      }
      var dateBegin = new Date(d1.replace(/-/g, "/"));//灏�-杞寲涓�/锛屼娇鐢╪ew Date
      var dateEnd = new Date();//鑾峰彇褰撳墠鏃堕棿
      var dateDiff = dateEnd.getTime() - dateBegin.getTime();//鏃堕棿宸殑姣鏁�
      var leave1 = dateDiff % (24 * 3600 * 1000)    //璁＄畻澶╂暟鍚庡墿浣欑殑姣鏁�
      var leave2 = leave1 % (3600 * 1000)    //璁＄畻灏忔椂鏁板悗鍓╀綑鐨勬绉掓暟
      //璁＄畻鐩稿樊绉掓暟
      //console.log("璁＄畻鐩稿樊绉掓暟" + parseInt(leave2 / 1000));
      return parseInt(leave2 / 1000);
    }
  },
  _getDome: function () {
    var domain = document.domain;
    if (domain.indexOf("mp") != 0) {
      var len = domain.length;
      var start = domain.indexOf(".");
      domain = domain.substr(start, len);
    }
    if (domain.indexOf(".") != 0) {
      domain = "." + domain;
    }
    return domain;
  },
  _getCookieVal: function (name) {
    var val = document.cookie.replace(/(?:(?:^|.*;\s*)_Leisure\s*\=\s*([^;]*).*$)|^.*$/, '$1');
    return val;
  },
  _setCookie: function (name, val) {
    document.cookie = name + "= " + val + "; path=/;domain=" + this._getDome();
  }

}

//url璺宠浆
function JumpUrl(href) {
  var groupID = App.getQueryStringByName("groupID");
  if (groupID) {
    if (href.indexOf("groupID") < 0) {
      window.location.href = location.origin + href + "&groupID=" + groupID;
    }
    else {
      window.location.href = location.origin + href;
    }

  } else {
    window.location.href = location.origin + href;
  }

};

// userly
function setUserlySDK() {
  (function (e, t, n) { var l = "userly-client-init"; if (null === t.getElementById(l)) { var a = t.getElementsByTagName(n)[0], i = t.createElement(n); i.async = 1, i.defer = 1, i.src = "//app.userly.cn/assets/InitializationSDK.bundle.js?t=".concat((new Date).getTime()), i.id = l, i.onload = function () { if (null != e && e.userlyAPI) { e.userlyAPILoaded = !0; var n = null; t.createEvent ? (n = t.createEvent("Event")).initEvent("Userly.UserClient.onLoad", !0, !0) : t.createEventObject && ((n = t.createEventObject()).eventType = eventName), t.dispatchEvent && n ? t.dispatchEvent(n) : t.fireEvent && n && t.fireEvent("Userly.UserClient.onLoad", n) } else { var l, a; null == e || null === (l = e.console) || void 0 === l || null === (a = l.log) || void 0 === a || a.call(l, "Userly SDK Fail to load") } }, a.parentNode.insertBefore(i, a) } })(window, document, "script");
}

// 鍔ㄦ€佸紩鍏pres绔欑偣涓嬬殑track.js 鍩嬬偣SDk 
function setTrackSDK() {
  (function (e, t, n) { var b = location.href.indexOf("mp-t") > -1 ? "//mpres-t.mallcoo.net" : "//mpres.mallcoo.net"; var l = "mpss-client-init"; if (null === t.getElementById(l)) { var a = t.getElementsByTagName(n)[0], i = t.createElement(n); (i.async = 1), (i.defer = 1), (i.src = b + "/mp/js/track.js?t=".concat(new Date().getTime())), (i.id = l), (i.onload = function () { if (null != e && e.MpStatistics) { e.currEntryTime = Layout.dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"); e.addEventListener("unload", function () { const uid = Layout.userdata && Layout.userdata.ID; if (uid) { MpStatistics.trackView({ uid, url: location.href, vt: e.currEntryTime, lt: Layout.dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"), }) } }, false) } else { var l, a; null == e || null === (l = e.console) || void 0 === l || null === (a = l.log) || void 0 === a || a.call(l, "track SDK Fail to load") } }), a.parentNode.insertBefore(i, a) } })(window, document, "script");
}


function initautoboot(appId, mallID) {
  let $autoboots = document.querySelector('.nav_autoboots')
  if (appId != 5) {
    return
  }
  function loadScript(url, callback) {
    // const script = document.createElement('script')
    // script.src = url
    // script.async = true // 寮傛鍔犺浇锛堥粯璁よ涓猴級

    // script.onload = function () {
    //   callback(null, script)
    // }

    // script.onerror = function () {
    //   callback(new Error(`鏃犳硶鍔犺浇鑴氭湰: ${url}`), script)
    // }

    // document.head.appendChild(script)
    callback()
  }

  loadScript('https://storage.jd.com/taro/aigc-ui/1.0.19/aigcjdfe-autobots-full.umd.js', (err) => {
    if (err) {
      console.error(err)
    } else {
      function getElement(id) {
        return document.getElementById(id)
      }
      $autoboots.style.display = 'block'

      // 澶勭悊鍏冪礌鐨勫畾浣嶅拰鎷栨嫿
      function updatePosition() {
        const viewportHeight = window.innerHeight
        const viewportWidth = window.innerWidth

        // 鏇存柊鎸夐挳鍏冪礌浣嶇疆
        const btnElement = getElement('nav_autoboots_btn1')
        const btnHeight = btnElement.offsetHeight
        btnElement.style.top = viewportHeight - btnHeight - 20 + 'px'
        // 鏇存柊鑱婂ぉ妗嗗厓绱犱綅缃�
        const frameElement = getElement('nav_autoboots_frame')
        if (frameElement.style.display !== 'none') {
          const frameWidth = frameElement.offsetWidth
          frameElement.style.left = viewportWidth - frameWidth - 18 + 'px'
          frameElement.style.top = '64px'
        }
      }

      // 鎸夐挳鎷栨嫿鍔熻兘
      ; (function () {
        const btn = getElement('nav_autoboots_btn1')
        let isDragging = false
        let startY, startTop
        let startTime, endTime

        function startDragging(e) {
          isDragging = true
          startY = e.clientY
          startTop = btn.offsetTop
          startTime = new Date().getTime()
          e.preventDefault()
        }

        function drag(e) {
          if (!isDragging) return
          const dy = e.clientY - startY
          let newTop = startTop + dy

          // 闄愬埗鍙兘涓婁笅鎷栧姩
          const maxTop = window.innerHeight - btn.offsetHeight - 20
          newTop = Math.max(20, Math.min(maxTop, newTop))

          btn.style.top = newTop + 'px'
        }

        function stopDragging(e) {
          if (isDragging) {
            endTime = new Date().getTime()
            const dragDuration = endTime - startTime
            const dragDistance = Math.abs(e.clientY - startY)

            // 濡傛灉鎷栧姩鏃堕棿灏忎簬200姣涓旀嫋鍔ㄨ窛绂诲皬浜�5鍍忕礌锛屽垯璁や负鏄偣鍑�
            if (dragDuration < 200 && dragDistance < 5) {
              toggleChatBubble()
            }
          }
          isDragging = false
        }

        btn.addEventListener('mousedown', startDragging)
        document.addEventListener('mousemove', drag)
        document.addEventListener('mouseup', stopDragging)

        window.addEventListener('resize', updatePosition)
      })()
      function getMallIdIgnoreCase() {
        const urlParams = new URLSearchParams(window.location.search);

        // 閬嶅巻鎵€鏈夊弬鏁帮紝鎵惧埌涓嶅尯鍒嗗ぇ灏忓啓鐨� mallId
        for (let [key, value] of urlParams) {
          if (key.toLowerCase() === 'mallid') {
            return value;
          }
        }
        return null;
      }
      // 鍒囨崲鑱婂ぉ绐楀彛鏄剧ず/闅愯棌
      function toggleChatBubble() {
        const frame = getElement('nav_autoboots_frame')
        const iframeElement = frame.querySelector('#iframeId');

        // 璁剧疆Cookie鐨勫嚱鏁�
        function setCookie(name, value, days) {
          let expires = "";
          if (days) {
            const date = new Date();
            date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
            expires = "; expires=" + date.toUTCString();
          }
          document.cookie = name + "=" + encodeURIComponent(value) + expires + "; path=/; domain=.mallcoo.cn";
        }

        if (frame.style.display === 'none') {
          frame.style.display = 'block'
          frame.style.top = '64px'
          // 娓叉煋AI鑱婂ぉ
          // const autobotsfull = window['autobots-full']
          // autobotsfull.renderAiChat(
          //   {
          //     agentId: '16471',
          //     token: 'e15b3fa7735a46b6beea4c99de257059',
          //     customHost: 'https://mp.mallcoo.cn/api/docs',
          //     extParams: {
          //       isShowFileUpload: false, // 鏄惁鏀寔鏂囦欢涓婁紶
          //       isShowQuestion: false,
          //     },
          //   },
          //   'nav_autoboots_body'
          // )
          frame.style.width = '400px'
          if (!iframeElement) {
            let iframe = document.createElement('iframe')
            let navAutoBootsBody = document.getElementById('nav_autoboots_body')
            iframe.id = 'iframeId'
            iframe.src = location.hostname.includes('-t') ? `https://mp-t.mallcoo.cn/a/aichat/index?mallId=${getMallIdIgnoreCase()}&appCode=3` : `https://mp.mallcoo.cn/a/aichat/index?mallId=${getMallIdIgnoreCase()}&appCode=3`
            iframe.style.width = '100%'
            iframe.style.width = '100%'
            iframe.style.height = '100%'
            iframe.style.border = 'none'
            iframe.style.borderRadius = "16px"
            navAutoBootsBody.appendChild(iframe)
            navAutoBootsBody.style.border = '.5px solid #e4e7ed'
          }
          updatePosition() // 鏇存柊浣嶇疆

          // 璁剧疆mxgStatus涓篵lock
          setCookie('mxgStatus', 'block', 30); // 鏈夋晥鏈�30澶�
          console.log('宸茶缃甿xgStatus涓篵lock');

        } else {
          frame.style.display = 'none'
          // 璁剧疆mxgStatus涓簄one
          setCookie('mxgStatus', 'none', 30); // 鏈夋晥鏈�30澶�
          console.log('宸茶缃甿xgStatus涓簄one');
        }
      }

      // getElement('nav_autoboots_btn2')?.addEventListener('click', function () {
      //   toggleChatBubble()
      // })
      // 鍦ㄧ獥鍙ｅぇ灏忓彉鍖栨椂鏇存柊浣嶇疆
      window.addEventListener('resize', updatePosition)

      // 鑱婂ぉ妗嗘嫋鎷藉姛鑳�
      const frame = getElement('nav_autoboots_frame')
      const header = frame.querySelector('.ai-chat-bubble-header')
      let isDragging = false
      let startX, startY, startLeft, startTop

      function startDragging(e) {
        isDragging = true
        startX = e.clientX
        startY = e.clientY
        startLeft = frame.offsetLeft
        startTop = frame.offsetTop
        e.preventDefault()
      }

      function drag(e) {
        if (!isDragging) return
        const dx = e.clientX - startX
        const dy = e.clientY - startY

        // 璁＄畻鏂颁綅缃�
        let newLeft = startLeft + dx
        let newTop = startTop + dy

        // 鑾峰彇绐楀彛灏哄鍜屽厓绱犲昂瀵�
        const windowWidth = window.innerWidth
        const windowHeight = window.innerHeight
        const frameWidth = frame.offsetWidth
        const frameHeight = frame.offsetHeight

        // 闄愬埗杈圭晫
        newLeft = Math.max(0, Math.min(windowWidth - frameWidth, newLeft))
        newTop = Math.max(0, Math.min(windowHeight - frameHeight, newTop))

        // 搴旂敤鏂颁綅缃�
        frame.style.left = newLeft + 'px'
        frame.style.top = newTop + 'px'
      }

      function stopDragging() {
        isDragging = false
      }
      function checkMxgStatus() {
        // 浣跨敤姝ｅ垯琛ㄨ揪寮忚幏鍙杕xgStatus
        const match = document.cookie.match(/(?:^|; )mxgStatus=([^;]*)/);
        const mxgStatus = match ? decodeURIComponent(match[1]) : null;

        if (mxgStatus === 'block' && typeof toggleChatBubble === 'function') {
          toggleChatBubble();
          console.log('妫€娴嬪埌mxgStatus=block锛屽凡鎵цtoggleChatBubble');
        }
      }
      // 妫€鏌ョ尗灏忓摜鐨勪笂娆＄姸鎬�
      checkMxgStatus();

      header.addEventListener('mousedown', startDragging)
      document.addEventListener('mousemove', drag)
      document.addEventListener('mouseup', stopDragging)

      document.querySelector('.ai-chat-bubble-header-close')?.addEventListener('click', () => {
        // frame.style.display = 'none'
        toggleChatBubble()
      })
    }
  })
}

$(document).ready(function () {
  Layout.url.callbackurl = encodeURIComponent(location.href);
  Layout.init();
  MCLayoutCommon.init();
  MCAutoLoginOut.init();
  // setUserlySDK();
  setTrackSDK();
})
window.addEventListener("message", e => {
  let { type } = e.data;
  if (type == "mp-showImage") {
    previewImages(e.data.url);
  }
});
// 鍥剧墖棰勮鎻掍欢 - 绾疛avaScript瀹炵幇
(function () {
  'use strict';

  // 鍒涘缓鏍峰紡
  function createStyles() {
    if (document.getElementById('image-preview-styles')) return;

    const styles = `
            .image-preview-overlay {
                position: fixed;
                top: 0;
                left: 0;
                width: 100%;
                height: 100%;
                background-color: rgba(0, 0, 0, 0.95);
                display: flex;
                justify-content: center;
                align-items: center;
                z-index: 10000;
                opacity: 0;
                transition: opacity 0.3s ease;
            }
            
            .image-preview-overlay.active {
                opacity: 1;
            }
            
            .image-preview-container {
                position: relative;
                width: 95vw;
                height: 95vh;
                display: flex;
                justify-content: center;
                align-items: center;
                overflow: hidden;
            }
            
            .image-preview-content {
                position: relative;
                transition: transform 0.3s ease;
                transform-origin: center center;
            }
            
            .image-preview-img {
                max-width: 100%;
                max-height: 85vh;
                display: block;
                border-radius: 8px;
                box-shadow: 0 10px 30px rgba(0, 0, 0, 0.5);
                cursor: grab;
                transition: transform 0.1s ease;
            }
            
            .image-preview-img:active {
                cursor: grabbing;
            }
            
            .image-preview-close {
                position: absolute;
                top: 20px;
                right: 20px;
                background: rgba(0, 0, 0, 0.5);
                border: none;
                color: white;
                font-size: 28px;
                cursor: pointer;
                width: 50px;
                height: 50px;
                border-radius: 50%;
                display: flex;
                align-items: center;
                justify-content: center;
                z-index: 10001;
                transition: all 0.3s;
                border-radius: 50%!important;
                backdrop-filter: blur(10px);
            }
            
            .image-preview-close:hover {
                background: rgba(255, 0, 0, 0.7);
                transform: scale(1.1);
            }
            
            .image-preview-nav {
                position: absolute;
                top: 50%;
                transform: translateY(-50%);
                background: rgba(0, 0, 0, 0.5);
                border: none;
                color: white;
                font-size: 24px;
                width: 60px;
                height: 60px;
                border-radius: 50%;
                cursor: pointer;
                display: flex;
                align-items: center;
                justify-content: center;
                transition: all 0.3s;
                z-index: 10001;
                backdrop-filter: blur(10px);
            }
            
            .image-preview-nav:hover {
                background: rgba(255, 255, 255, 0.2);
                transform: translateY(-50%) scale(1.1);
            }
            
            .image-preview-prev {
                left: 30px;
            }
            
            .image-preview-next {
                right: 30px;
            }
            
            .image-preview-counter {
                position: absolute;
                top: 20px;
                left: 20px;
                color: white;
                font-size: 16px;
                font-weight: 500;
                background: rgba(0, 0, 0, 0.5);
                padding: 8px 16px;
                border-radius: 20px;
                backdrop-filter: blur(10px);
            }
            
            .image-preview-toolbar {
                position: absolute;
                bottom: 30px;
                left: 50%;
                transform: translateX(-50%);
                display: flex;
                gap: 12px;
                z-index: 10001;
                background: rgba(0, 0, 0, 0.5);
                padding: 12px 20px;
                border-radius: 25px;
                backdrop-filter: blur(10px);
            }
            
            .image-preview-toolbar button {
                background: rgba(255, 255, 255, 0.15);
                border: none;
                color: white;
                padding: 10px 16px;
                border-radius: 20px;
                cursor: pointer;
                transition: all 0.3s;
                font-size: 14px;
                font-weight: 500;
            }
            
            .image-preview-toolbar button:hover {
                background: rgba(255, 255, 255, 0.3);
                transform: scale(1.05);
            }
            
            .image-preview-toolbar button:active {
                transform: scale(0.95);
            }
            
            .zoom-info {
                position: absolute;
                bottom: 30px;
                right: 30px;
                color: white;
                background: rgba(0, 0, 0, 0.5);
                padding: 8px 16px;
                border-radius: 20px;
                font-size: 14px;
                backdrop-filter: blur(10px);
            }
            
            /* 鍔犺浇鍔ㄧ敾 */
            .loading-container {
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                display: flex;
                flex-direction: column;
                align-items: center;
                gap: 20px;
            }
            
            .spinner {
                width: 50px;
                height: 50px;
                border: 4px solid rgba(255, 255, 255, 0.3);
                border-top: 4px solid white;
                border-radius: 50%;
                animation: spin 1s linear infinite;
            }
            
            @keyframes spin {
                0% { transform: rotate(0deg); }
                100% { transform: rotate(360deg); }
            }
            
            .loading-text {
                color: white;
                font-size: 16px;
                font-weight: 500;
            }
            
            .progress-bar {
                width: 200px;
                height: 4px;
                background: rgba(255, 255, 255, 0.3);
                border-radius: 2px;
                overflow: hidden;
            }
            
            .progress {
                height: 100%;
                background: white;
                width: 0%;
                transition: width 0.3s ease;
            }
        `;

    const styleElement = document.createElement('style');
    styleElement.id = 'image-preview-styles';
    styleElement.textContent = styles;
    document.head.appendChild(styleElement);
  }

  // 鍥剧墖棰勮鏂规硶
  window.previewImages = function (images, options = {}) {
    // 纭繚images鏄暟缁�
    const imageArray = Array.isArray(images) ? images : [images];

    // 榛樿閰嶇疆
    const config = {
      startIndex: options.startIndex || 0,
      enableRotation: options.enableRotation !== false,
      enableZoom: options.enableZoom !== false,
      showCounter: options.showCounter !== false,
      closeOnClickOutside: options.closeOnClickOutside !== false
    };

    // 鍒涘缓鏍峰紡
    createStyles();

    // 绉婚櫎宸插瓨鍦ㄧ殑棰勮鍣�
    const existingPreview = document.getElementById('image-preview');
    if (existingPreview) {
      document.body.removeChild(existingPreview);
    }

    // 鍒涘缓棰勮鍣�
    const previewElement = document.createElement('div');
    previewElement.id = 'image-preview';
    previewElement.className = 'image-preview-overlay';

    previewElement.innerHTML = `
            <button class="image-preview-close" title="鍏抽棴 (ESC)">&times;</button>
            <button class="image-preview-nav image-preview-prev" title="涓婁竴寮� (鈫�)">&lt;</button>
            <button class="image-preview-nav image-preview-next" title="涓嬩竴寮� (鈫�)">&gt;</button>
            <div class="image-preview-container">
                <div class="image-preview-content">
                    <div class="loading-container">
                        <div class="spinner"></div>
                        <div class="loading-text">鍔犺浇鍥剧墖涓�...</div>
                        <div class="progress-bar">
                            <div class="progress"></div>
                        </div>
                    </div>
                    <img class="image-preview-img" src="" alt="" style="display: none;">
                </div>
                <div class="image-preview-counter"></div>
                <div class="zoom-info">婊氳疆缂╂斁 路 鎷栧姩绉诲姩</div>
                ${config.enableRotation ? `
                <div class="image-preview-toolbar">
                    <button class="rotate-left" title="鍚戝乏鏃嬭浆">鈫� 宸﹁浆</button>
                    <button class="rotate-right" title="鍚戝彸鏃嬭浆">鈫� 鍙宠浆</button>
                    <button class="reset-transform" title="閲嶇疆">鉄� 閲嶇疆</button>
                    <button class="zoom-in" title="鏀惧ぇ">+ 鏀惧ぇ</button>
                    <button class="zoom-out" title="缂╁皬">- 缂╁皬</button>
                </div>
                ` : ''}
            </div>
        `;

    document.body.appendChild(previewElement);

    // 鐘舵€佸彉閲�
    let currentIndex = config.startIndex;
    let currentRotation = 0;
    let currentScale = 1;
    let isDragging = false;
    let startX, startY, translateX = 0, translateY = 0;

    // DOM鍏冪礌
    const imgElement = previewElement.querySelector('.image-preview-img');
    const counterElement = previewElement.querySelector('.image-preview-counter');
    const closeBtn = previewElement.querySelector('.image-preview-close');
    const prevBtn = previewElement.querySelector('.image-preview-prev');
    const nextBtn = previewElement.querySelector('.image-preview-next');
    const contentElement = previewElement.querySelector('.image-preview-content');
    const loadingContainer = previewElement.querySelector('.loading-container');
    const progressBar = previewElement.querySelector('.progress');
    const zoomInfo = previewElement.querySelector('.zoom-info');

    // 宸ュ叿鏍忔寜閽�
    let rotateLeftBtn, rotateRightBtn, resetTransformBtn, zoomInBtn, zoomOutBtn;
    if (config.enableRotation) {
      rotateLeftBtn = previewElement.querySelector('.rotate-left');
      rotateRightBtn = previewElement.querySelector('.rotate-right');
      resetTransformBtn = previewElement.querySelector('.reset-transform');
      zoomInBtn = previewElement.querySelector('.zoom-in');
      zoomOutBtn = previewElement.querySelector('.zoom-out');
    }

    // 鍔犺浇骞舵樉绀哄浘鐗�
    function loadAndShowImage() {
      loadingContainer.style.display = 'flex';
      imgElement.style.display = 'none';
      resetTransform();

      const img = new Image();
      let loadProgress = 0;
      const progressInterval = setInterval(() => {
        loadProgress += Math.random() * 10;
        if (loadProgress > 90) loadProgress = 90;
        progressBar.style.width = `${loadProgress}%`;
      }, 200);

      img.onload = function () {
        clearInterval(progressInterval);
        progressBar.style.width = '100%';

        setTimeout(() => {
          imgElement.src = imageArray[currentIndex];
          imgElement.alt = `鍥剧墖 ${currentIndex + 1}`;
          loadingContainer.style.display = 'none';
          imgElement.style.display = 'block';
          updateCounter();
          updateZoomInfo();
        }, 300);
      };

      img.onerror = function () {
        clearInterval(progressInterval);
        loadingContainer.querySelector('.loading-text').textContent = '鍥剧墖鍔犺浇澶辫触';
      };

      img.src = imageArray[currentIndex];
    }

    // 鏇存柊璁℃暟鍣�
    function updateCounter() {
      if (config.showCounter && imageArray.length > 1) {
        counterElement.textContent = `${currentIndex + 1} / ${imageArray.length}`;
      } else {
        counterElement.textContent = '';
      }
    }

    // 鏇存柊缂╂斁淇℃伅
    function updateZoomInfo() {
      if (config.enableZoom) {
        zoomInfo.textContent = `缂╂斁: ${Math.round(currentScale * 100)}% 路 鎷栧姩绉诲姩`;
      }
    }

    // 搴旂敤鍙樻崲
    function applyTransform() {
      contentElement.style.transform = `rotate(${currentRotation}deg) scale(${currentScale}) translate(${translateX}px, ${translateY}px)`;
    }

    // 閲嶇疆鎵€鏈夊彉鎹�
    function resetTransform() {
      currentRotation = 0;
      currentScale = 1;
      translateX = 0;
      translateY = 0;
      applyTransform();
      updateZoomInfo();
    }

    // 缂╂斁鍥剧墖
    function zoomImage(factor) {
      if (!config.enableZoom) return;

      const newScale = currentScale * factor;
      if (newScale >= 0.1 && newScale <= 5) {
        currentScale = newScale;
        applyTransform();
        updateZoomInfo();

        // 鏇存柊鍏夋爣鏍峰紡
        imgElement.style.cursor = currentScale > 1 ? 'grab' : 'default';
      }
    }

    // 鏃嬭浆鍥剧墖
    function rotateImage(degrees) {
      if (!config.enableRotation) return;

      currentRotation += degrees;
      applyTransform();
    }

    // 鏄剧ず棰勮
    function showPreview() {
      previewElement.style.display = 'flex';
      setTimeout(() => {
        previewElement.classList.add('active');
      }, 10);
      document.body.style.overflow = 'hidden';
      loadAndShowImage();
    }

    // 鍏抽棴棰勮
    function closePreview() {
      previewElement.classList.remove('active');
      setTimeout(() => {
        if (previewElement.parentNode) {
          document.body.removeChild(previewElement);
        }
        document.body.style.overflow = 'auto';
      }, 300);
    }

    // 涓婁竴寮犲浘鐗�
    function prevImage() {
      currentIndex = (currentIndex - 1 + imageArray.length) % imageArray.length;
      loadAndShowImage();
    }

    // 涓嬩竴寮犲浘鐗�
    function nextImage() {
      currentIndex = (currentIndex + 1) % imageArray.length;
      loadAndShowImage();
    }

    // 榧犳爣鎷栧姩浜嬩欢
    function handleMouseDown(e) {
      if (!config.enableZoom || currentScale <= 1) return;

      isDragging = true;
      startX = e.clientX - translateX;
      startY = e.clientY - translateY;
      imgElement.style.cursor = 'grabbing';
    }

    function handleMouseMove(e) {
      if (!isDragging) return;

      translateX = e.clientX - startX;
      translateY = e.clientY - startY;
      applyTransform();
    }

    function handleMouseUp() {
      isDragging = false;
      imgElement.style.cursor = currentScale > 1 ? 'grab' : 'default';
    }

    // 榧犳爣婊氳疆缂╂斁
    function handleWheel(e) {
      if (!config.enableZoom) return;

      e.preventDefault();
      const zoomFactor = e.deltaY > 0 ? 0.9 : 1.1;
      zoomImage(zoomFactor);
    }

    // 浜嬩欢鐩戝惉
    closeBtn.addEventListener('click', closePreview);
    prevBtn.addEventListener('click', prevImage);
    nextBtn.addEventListener('click', nextImage);

    if (config.enableRotation) {
      rotateLeftBtn.addEventListener('click', () => rotateImage(-90));
      rotateRightBtn.addEventListener('click', () => rotateImage(90));
      resetTransformBtn.addEventListener('click', resetTransform);
      zoomInBtn.addEventListener('click', () => zoomImage(1.2));
      zoomOutBtn.addEventListener('click', () => zoomImage(0.8));
    }

    // 鍥剧墖浜嬩欢
    imgElement.addEventListener('mousedown', handleMouseDown);
    previewElement.addEventListener('mousemove', handleMouseMove);
    previewElement.addEventListener('mouseup', handleMouseUp);
    previewElement.addEventListener('mouseleave', handleMouseUp);
    imgElement.addEventListener('wheel', handleWheel, { passive: false });

    // 鐐瑰嚮鑳屾櫙鍏抽棴
    if (config.closeOnClickOutside) {
      previewElement.addEventListener('click', function (e) {
        if (e.target === previewElement) {
          closePreview();
        }
      });
    }

    // 閿洏浜嬩欢
    function handleKeydown(e) {
      if (previewElement.style.display !== 'flex') return;

      switch (e.key) {
        case 'Escape':
          closePreview();
          break;
        case 'ArrowLeft':
          prevImage();
          break;
        case 'ArrowRight':
          nextImage();
          break;
        case '+':
        case '=':
          if (e.ctrlKey || e.metaKey) {
            e.preventDefault();
            zoomImage(1.2);
          }
          break;
        case '-':
          if (e.ctrlKey || e.metaKey) {
            e.preventDefault();
            zoomImage(0.8);
          }
          break;
        case '0':
          if (e.ctrlKey || e.metaKey) {
            e.preventDefault();
            resetTransform();
          }
          break;
      }
    }

    document.addEventListener('keydown', handleKeydown);

    // 鏄剧ず棰勮
    showPreview();

    // 杩斿洖鎺у埗鏂规硶
    return {
      close: closePreview,
      next: nextImage,
      prev: prevImage,
      zoomIn: () => zoomImage(1.2),
      zoomOut: () => zoomImage(0.8),
      reset: resetTransform
    };
  };

  console.log('鍥剧墖棰勮鎻掍欢宸插姞杞� - 浣跨敤 previewImages() 鏂规硶棰勮鍥剧墖');
})();
/**
 * 通用模态框注入函数
 * 动态创建三个常用模态框：删除确认、提示、消息
 */
(function() {
  // 防止重复注入
  if (window.__modalInjected__) return;
  window.__modalInjected__ = true;

  // 创建模态框容器
  var modalContainer = document.createElement("div");
  modalContainer.id = "mc-common-modals";
  modalContainer.innerHTML = [
    // 【删除确认弹出框】
    "<div id=\"div_Delete_Confirm\" class=\"modal fade\" tabindex=\"-1\" data-backdrop=\"static\" data-keyboard=\"false\">",
    "    <div class=\"modal-dialog\">",
    "        <div class=\"modal-content\">",
    "            <div class=\"modal-header\">",
    "                <button type=\"button\" class=\"close\" data-dismiss=\"modal\" aria-hidden=\"true\"></button>",
    "                <h4 class=\"modal-title\">提示</h4>",
    "            </div>",
    "            <div class=\"modal-body\">",
    "                <p id=\"div_Delete_Meessage\">你确定要删除该记录吗？</p>",
    "            </div>",
    "            <div class=\"modal-footer\">",
    "                <button type=\"button\" data-dismiss=\"modal\" class=\"btn green\" id=\"btn_Delete_Confirm\">确定</button>",
    "                <button type=\"button\" data-dismiss=\"modal\" class=\"btn default\" id=\"btn_Delete_Cancel\">取消</button>",
    "            </div>",
    "        </div>",
    "    </div>",
    "</div>",
    // 【提示弹出框】
    "<div class=\"modal fade\" id=\"modal_tip\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"myModalLabel\" aria-hidden=\"true\">",
    "    <div class=\"modal-dialog\">",
    "        <div class=\"modal-content\">",
    "            <div class=\"modal-header\">",
    "                <button type=\"button\" class=\"close\" data-dismiss=\"modal\" aria-hidden=\"true\"></button>",
    "                <h4 class=\"modal-title\">提示</h4>",
    "            </div>",
    "            <div class=\"modal-body\">",
    "                <p id=\"modal_tip_body\"></p>",
    "            </div>",
    "            <div class=\"modal-footer hide\">",
    "                <button type=\"button\" class=\"btn blue\">保存</button>",
    "                <button type=\"button\" class=\"btn default\" data-dismiss=\"modal\">关闭</button>",
    "            </div>",
    "        </div>",
    "    </div>",
    "</div>",
    // 【消息弹出框】
    "<div class=\"modal fade\" id=\"div_Msg\" tabindex=\"-1\" role=\"dialog\" aria-labelledby=\"myModalLabel\">",
    "    <div class=\"modal-dialog\" role=\"document\">",
    "        <div class=\"modal-content\">",
    "            <div class=\"modal-header\">",
    "                <button type=\"button\" class=\"close\" data-dismiss=\"modal\" aria-label=\"Close\"><span aria-hidden=\"true\"></span></button>",
    "                <h4 class=\"modal-title\" id=\"myModalLabel\">提示</h4>",
    "            </div>",
    "            <div class=\"modal-body\">",
    "                <div id=\"div_Message\">MSG</div>",
    "            </div>",
    "            <div class=\"modal-footer\">",
    "                <button type=\"button\" class=\"btn btn-default\" data-dismiss=\"modal\">关闭</button>",
    "            </div>",
    "        </div>",
    "    </div>",
    "</div>"
  ].join("");

  // 插入到 body 末尾
  document.body.appendChild(modalContainer);

  console.log("通用模态框已通过JS注入");
})();
