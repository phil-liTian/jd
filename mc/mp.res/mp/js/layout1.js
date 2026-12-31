var mcSession = {
  //存储
  set: function (key, value) {
    sessionStorage.setItem(key, JSON.stringify(value));
  },
  //取出数据
  get: function (key) {
    const res = sessionStorage.getItem(key);
    return res != 'undefined' ? JSON.parse(res) : '';
  },
  // 删除数据
  remove: function (key) {
    sessionStorage.removeItem(key);
  }
};
var Layout = {
  url: {
    api: window.Menu.$SiteDomain_MP,
    static: window.Menu.$SiteDomain_Res,
    pmsn: window.Menu.$SiteDomain_PMSN,
    passport: window.Menu.$SiteDomain_Passport
  },
  //运营平台siteID都是2
  menu_data: {
    AppID: null,
    SiteID: 2,
    GroupID: 0,
    SubGroupID: 0,
    MallID: 0,
    ShopID: 0
  },
  otherlist: ['首页', '积分规则配置', '付费会员'],
  enum_appid: {
    mgroupID: '15',
    mallID: '5',
    operatorID: '4',
  },
  userdata: {},
  MallInfo: {},
  MallLogo: '',
  groupID: '',//保留首页布局判断和跳转传参，不用于菜单高亮
  mgroupID: '',//集团id
  mallID: '',
  sysId: 2,//运营层菜单ID,默认值2 展开“商场管理”(https://mp-t.mallcoo.cn/Mall/List/)
  CustomerServiceUrl: '',//帮助弹框组件里的客服链接地址
  init: function () {

    var appId = '4';
    //运营平台https://mp-t.mallcoo.cn/MallGroup/List/ AppID是4，SiteID是2（参数没有mallID,没有mgroupID）
    var mgroupID = +this.GetParam("mgroupID");
    var subgroupID = +this.GetParam("subgroupID");
    var mallID = +this.GetParam("mallID");
    var pageMenuData = window.Menu_Data || {};

    this.groupID = +this.GetParam("groupID") || 0;
    this.mgroupID = mgroupID;
    this.mallID = mallID;

    if (mallID) {
      //运营平台https://mp-t.mallcoo.cn/Mall/?mallID=11620&groupID=0 AppID是5，SiteID是2（参数有mallID,没有mgroupID。线上交易SiteID-13；商场服务SiteID-7；营销中心SiteID-20，这个SiteID好像有问题，应该是12？；日志中心SiteID-38）
      appId = this.enum_appid['mallID'];
      this.menu_data.MallID = mallID;

    } else if (mgroupID) {
      //运营平台https://mp-t.mallcoo.cn/MallGroup/MallList?mgroupID=575 AppID是15，SiteID是2（参数没有mallID,有mgroupID）
      appId = this.enum_appid['mgroupID'];
      this.menu_data.GroupID = mgroupID;

    } else if (subgroupID) {
      //云crm才有subgroupID概念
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
    var serviceSrc = this.url.api + "a/publicpage/service?mallID=" + this.mallID + '&v=' + Date.now()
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
    var reg = new RegExp("(^|&)" + paramName + "=([^&]*)(&|$)", 'i'); //构建一个含有目标参数的正则表达式对象
    var search = search ? search : window.location.search
    var r = search.substr(1).match(reg);//匹配目标参数
    if (r != null) {
      return decodeURIComponent(r[2]); //返回参数值
    }
    return null;
  },
  eventList: function () {
    var that = this,
      $sideBar = $('#sideBar'),
      $pageCon = $("#pageCon"),
      $rightTop = $('#rightTop');

    //一级
    $sideBar.on('click', ".sidelist_fir li", function () {

      var $this = $(this),
        isGo = $this.data('item'),
        idx = $this.index(),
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

    // //sidelist_sec(营销中心运营层)
    // $sideBar.on('mouseleave', '.sidelist_fir,.sidelistall', function () {
    //   that.initCurMenu();
    // });

    // $sideBar.on('mouseleave', '.msidenav', function () {
    //   that.initSysCurMenu();
    // });

    // $sideBar.on('mouseenter', '.sidelist_bot', function () {
    //   that.initCurMenu();
    // });

    //二级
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

    //显示隐藏左边菜单
    $rightTop.on('click', '.togmenu', function () {
      var $this = $(this),
        mType = $this.data('mtype'),
        $toggleBtn = $('#togglebtn'),
        $pageCon = $("#pageCon");

      var $cur = $sideBar.find(".sidelistall").slice(that.siteID, that.siteID + 1);

      if ($toggleBtn.hasClass("micon-toggleleft")) {
        $toggleBtn.removeClass("micon-toggleleft").addClass("micon-toggleright");
        switch (mType) {
          case 1:
            $pageCon.addClass("hideSidebar");
            $cur.find(".initcur").addClass('initcur-inactive').find('.sidebar_third').slideUp();
            break;
          //mp后台商场层首页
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
          //mp后台商场层首页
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

    //展开消息&用户信息
    $rightTop.on("mouseenter", ".item_mes,.item_user", function () {
      $(this).find(".scon").show();
    }).on("mouseleave", ".item_mes,.item_user", function () {
      $(this).find(".scon").hide();
    });

  },
  initCurMenu: function () {
    if (this.siteID < 0) return;
    var $cur = $('#sideBar').find(".sidelistall").eq(this.siteID);//sidelist_sec(营销中心运营层)
    $cur.find('.initcur').find('.sidebar_third').stop(true, true);
    $cur.show().siblings(":not('.msidelogo')").hide();
    $cur.find('li:not(".initcur")').removeClass('active').find('.sidebar_third').slideUp();
    $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
  },
  initSysCurMenu: function () {
    var that = this;
    var $secitem = $('#sideBar').find(".sidelist_sec");
    var $cur = $('#sideBar').find(".sidelist_sec").eq(that.sysSiteId);//sidelist_sec(营销中心运营层)
    $secitem.find('li:not(".initcur")').removeClass('active').find('.sidebar_third').slideUp();
    $cur.find('.initcur').find('.sidebar_third').stop(true, true);
    $cur.find(".initcur").removeClass('initcur-inactive').find('.sidebar_third').slideDown();
  },
  getMenu: function (menudata, key, val) {
    var that = this;

    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/pmsn/frame/get/sysmenu',
      // url: this.url.api + 'api/auth/Frame/Menu/GetMenu',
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
      sideBarTpl = doT.template(that.sideBarTpl);

    result.MenuList.forEach(function (item) {
      item.IconUrl = item.Icon ? that.formatImgUrl(item.Icon, null, null, null, null, '_raw') : '';
      //val==1说明是商场层首页，菜单都可以点击跳转
      if (val == 1) {
        //首页改成菜单点击都不跳转了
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

    result.MallLogo = that.MallLogo;
    result.url = that.url;
    result.logoText = "运营平台";

    if (menudata.AppID == 6 && menudata.SiteID == 5) {
      result.logoText = "云CRM"
    }
    if (menudata.AppID == 11 && menudata.SiteID == 23) {
      result.logoText = "云CRM"
    }

    that.initSecAndThirdMenu(result.MenuList)//数据操作高亮
    that.matchFirstMenu(result.MenuList);
    var html = sideBarTpl(result);
    $('#sideBar').html(html);
    that.initFirstMenu();//展开匹配的一级菜单

  },
  getSysMenu: function (data) {
    var that = this;
    $.ajax({
      type: 'POST',
      // url: this.url.api + 'api/auth/Frame/Menu/GetMenu',
      url: this.url.api + 'api/pmsn/frame/get/sysmenu',
      dataType: "json",
      xhrFields: { withCredentials: true },
      crossDomain: true,
      contentType: 'application/json;charset=utf-8',
      data: JSON.stringify(data),
      success: function (res) {
        if (res.m == 1) {
          var result = res.d,
            sideBarSysTpl = doT.template(that.sideBarSysTpl);

          result.logoText = "运营平台"
          if (data.AppID == 10 && data.SiteID == 23) {
            result.logoText = "会员管理系统"
          }
          if (data.AppID == 8 && data.SiteID == 23) {
            result.logoText = "会员管理系统"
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
        // 有子菜单的父节点允许 Url 为空，不参与当前地址匹配。
        if (typeof oo.Url !== 'string' || !oo.Url.trim()) return;
        var ooUrl = oo.Url.split('?')[0].split('//')[1];
        if (!ooUrl) return;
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
  getMenuMatchScore: function (menu) {
    var page = new URL(location.href);
    var pagePath = page.pathname.replace(/\/+$/, '').toLowerCase();
    var listPath = pagePath.replace(/\/\d+$/, '');
    var bestScore = -1;

    function match(value, childUrl) {
      if (typeof value !== 'string' || !value.trim() || /^javascript:/i.test(value)) return;
      try {
        var base = menu.Url ? new URL(menu.Url, location.href) : page;
        var url = new URL(value, base);
        if (url.host.toLowerCase() != page.host.toLowerCase()) return;
        var channel = url.searchParams.get('channel');
        if (channel !== null && channel !== page.searchParams.get('channel')) return;
        var path = url.pathname.replace(/\/+$/, '').toLowerCase();
        // 接口的 Controller/Action 使用路径段后缀匹配，完整 URL 和 / 开头的路径精确匹配。
        var relativeChild = childUrl && !/^(?:[a-z][a-z\d+.-]*:|\/)/i.test(value);
        if (relativeChild) path = '/' + value.split(/[?#]/)[0].replace(/^\/+|\/+$/g, '').toLowerCase();
        var exact = relativeChild ? pagePath.endsWith(path) : pagePath == path;
        var detail = relativeChild ? listPath.endsWith(path) : listPath == path;
        if (exact || detail) {
          var score = (childUrl ? 200 : exact ? 300 : 100) + (channel !== null ? 10 : 0);
          bestScore = Math.max(bestScore, score);
        }
      } catch (e) {
        // 无效菜单地址不参与高亮匹配。
      }
    }

    match(menu.Url, false);
    if (Array.isArray(menu.NetChildUrlList)) {
      menu.NetChildUrlList.forEach(function (url) {
        match(url, true);
      });
    }
    return bestScore;
  },
  initSecAndThirdMenu: function (menus) {
    var that = this;
    var bestScore = -1;
    var selected;
    $.each(menus, function (i, first) {
      $.each(first.ChildMenuList || [], function (ii, second) {
        second.active = false;
        var children = second.ChildMenuList || [];
        $.each(children, function (iii, third) {
          third.active = false;
          var score = that.getMenuMatchScore(third);
          if (score > bestScore) {
            bestScore = score;
            selected = { second: second, children: children, index: iii };
          }
        });
      });
    });
    if (selected) {
      selected.second.active = true;
      for (var i = selected.index; i >= 0; i--) {
        if (selected.children[i].IsDisPlay) {
          selected.children[i].active = true;
          break;
        }
      }
    }
  },
  matchFirstMenu: function (menus) {
    var bestScore = -1;
    this.siteID = -1;
    var that = this;

    function match(menu, firstIndex, depth) {
      var score = that.getMenuMatchScore(menu);
      if (score >= 0 && score + depth > bestScore) {
        bestScore = score + depth;
        that.siteID = firstIndex;
      }
      (menu.ChildMenuList || []).forEach(function (child) {
        match(child, firstIndex, depth + 1);
      });
    }

    if (/^park\./i.test(new URL(location.href).hostname)) {
      this.siteID = menus.findIndex(function (menu) {
        return String(menu.ID) === '7';
      });
    }
    if (this.siteID < 0) {
      menus.forEach(function (menu, index) {
        match(menu, index, 0);
      });
    }
    menus.forEach(function (menu, index) {
      menu.firstActive = index == that.siteID;
    });
    this.hasActiveSubMenu = this.siteID >= 0 &&
      (menus[this.siteID].ChildMenuList || []).length > 0;
  },
  initFirstMenu: function () {
    var $menus = $("#sideBar .sidelistall");
    $menus.removeClass("fadeIn").hide();
    if (this.siteID >= 0) {
      $menus.eq(this.siteID).show();
    }
    this.syncMenuLayout();
  },
  syncMenuLayout: function () {
    // 菜单和基础信息并行加载，两者完成时都同步一次，避免加载顺序影响展开。
    if (!this.mallID || typeof this.hasActiveSubMenu !== 'boolean') return;
    var expanded = this.hasActiveSubMenu;
    $('#pageCon').toggleClass('hideSidebar', !expanded);
    $('#leftMenu .togmenu').attr('data-mtype', expanded ? 1 : 2).data('mtype', expanded ? 1 : 2);
    $('#leftMenu .msidelogo-home').toggle(!expanded);
    var $togglebtn = $('#togglebtn');
    $togglebtn.toggle(expanded)
      .toggleClass('micon-toggleleft', expanded)
      .toggleClass('micon-toggleright', !expanded);
    $togglebtn.parent().next('.mallname').css('marginLeft', expanded ? '14px' : 0);
  },
  getCur: function () {
    var data = {},
      that = this;
    var mallId = this.mallID;
    var mgroupID = this.mgroupID;
    var groupId = this.groupID;
    var menudata = that.menu_data;
    var menutype = { mall: 0, mallindex: 1 }//0是商场层菜单，1是商场层首页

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
            //首页菜单改成更商场层一样的显示；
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
    // 过渡阶段暂不缓存，读取时换 key 避开旧缓存；恢复时去掉后缀。
    // var res = mcSession.get(key);
    var res = mcSession.get(key + '_transition_no_cache');
    var mcMallID = mcSession.get('mcMallID')

    if (!res || mcMallID != mallID) {
      this.getMenu(menudata, key, val);
    } else {
      this.menuHandle(menudata, res, val)
    }
    //第一个参数传就代表是商场层，第二个参数代表是否是商场层首页
    this.getBasic(true, val);
  },
  getBasic: function (isMall, isMallIndex) {
    var that = this,
      mallId = this.mallID,
      mgroupID = this.mgroupID,
      groupID = this.groupID;//用于首页布局判断和跳转传参

    var data = { GroupID: mgroupID, MallID: mallId };
    $.ajax({
      type: 'POST',
      url: this.url.api + 'api/auth/Frame/Basic/GetBasic',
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
      1: "内部用户",
      2: "单商场用户",
      3: "单商户用户",
      4: "多商场用户",
      5: "连锁商户用户",
      6: "运营用户",
      7: "供应商",
      8: "集团用户"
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
        wbStatus = '已到期'
      } else if (diff > 15) {
        wbStatus = '未到期'
      } else {
        wbStatus = '即将到期'
      }
    }
    var prop = {
      accountId: '1579454873914953730',
      token: '+Hm/miDbwNl+vwxuYJwPVA==',
      visitorId, // 用户id
      userType, // 用户类型
      mallName, // 商场名称
      mallId, // 商场id
      userName, // 用户名
      wbEndTime, // 维保到期时间
      wbStatus, // 维保到期状态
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
    var mType = 1,//默认1是商场层；2是商场层的首页；3是只有展开收缩两级菜单
      mallId = this.mallID,
      mgroupID = this.mgroupID,
      groupID = this.groupID;//用于首页布局判断

    if (!groupID) {
      mType = 2
    }
    if (mallId && typeof this.hasActiveSubMenu === 'boolean') {
      mType = this.hasActiveSubMenu ? 1 : 2;
    }
    if (!mallId) {
      mType = 3
    }

    data.mType = mType;
    data.url = that.url;

    //集团层，把MallGroupInfo赋值给MallInfo
    if (mgroupID) {
      data.MallToDoList = []
      data.MallInfo = { MallName: data.MallGroupInfo.GroupName }
    }

    //var leftTpl = doT.template($("#leftTpl").html());
    var leftTpl = doT.template(this.leftTpl);
    var html = leftTpl(data);
    $('#leftMenu').html(html);

    if (mType == 2) {
      var $togglebtn = $('#togglebtn');
      $togglebtn.hide().parent().next('.mallname').css('marginLeft', 0)
      $togglebtn.removeClass("micon-toggleleft").addClass("micon-toggleright");
    }
    this.syncMenuLayout();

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
    '<li class="{{=item.firstActive?"cur":""}}" data-item="{{=item.isGo}}">' +
    '<a href="{{=item.isGo==1?item.Url:"javascript:void(0)"}}" target="{{=item.Target}}">' +
    '<span class="menu-imgicon"{{? item.IconUrl}} style="background-image:url({{!item.IconUrl}})"{{?}}></span>' +
    '<span class="menu-txt">{{=item.Title}}</span>' +
    '</a>' +
    '</li>' +
    '{{~}}' +
    '</ul>' +
    '<div class="sidelist_bot"></div>' +
    '</div>' +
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
  leftTpl: '{{? it.mType==2}}<a class="msidelogo-home" href="{{=it.url.api}}">运营平台</a>{{?}}{{? it.mType}}<div class="togmenu" data-mtype="{{=it.mType}}"><i class="micon-toggleleft" id="togglebtn"></i></div>{{?}}{{? it.MallInfo.MallName}}<span class="mallname">{{=it.MallInfo.MallName}}</span>{{?}}',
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
    '<i class="micon-information"></i>消息<span class="newmes">{{=it.msgCount>99?"99+":it.msgCount}}</span>' +
    '</div>' +
    '<div class="scon">' +
    '<div class="mname">待处理事项</div>' +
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
    '<a href="{{=it.CustomerServiceUrl}}" class="ask-btn" target="_blank"><i class="micon-consulting"></i>咨询</a>' +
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
    '<div class="bar"><a href="{{=it.url.api}}a/pmsn/Account/Info">个人信息</a></div>' +
    '<div class="bar"><a href="{{=it.url.api}}a/pmsn/Account/Password">修改密码</a></div>' +
    // '<div class="bar"><a href="{{=it.pmsn}}Account/Info/">个人信息</a></div>' +
    // '<div class="bar"><a href="{{=it.pmsn}}Account/Password/">修改密码</a></div>' +
    '</div>' +
    '<a class="signout" href="{{=it.passport}}LoginOut?callbackUrl={{=it.callbackurl}}">退出登录</a>' +
    '</div>' +
    '</div>' +
    '</div>',
  /**
  * 格式化图片Url
  * @param value 图片地址
  * @param width 宽度
  * @param height 高度
  * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
  * @param quality 图片质量（1--100）
  * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
  */
  formatImgUrl: function (value, width, height, type, quality, folder) {
    var $DynamicImagePath = ''
    if (location.href.indexOf('mp-t') > -1) {
      $DynamicImagePath = 'https://i1-t.mallcoo.cn'
    } else {
      // 生产环境考虑本地化项目（香港）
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
    // http 全地址 直接返回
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

    if (folder === '_raw') {
      return $DynamicImagePath + '/' + _imgUrl + '.' + _folder;
    }

    //_imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
    _imgUrl = $DynamicImagePath + '/' + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
    return _imgUrl;
  },

  /**
   * 时间格式化
   * @param {Date} date 日期
   * @param {String} format 格式：yyMMddmmHHss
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
    '<h4 class="modal-title">提示</h4>' +
    '</div>' +
    '<div class="modal-body">' +
    '<p id="modal_tip_body" style="word-break: break-all; width: 500px; overflow: hidden;"></p>' +
    '</div>' +
    '<div class="modal-footer hide">' +
    '<button type="button" class="btn blue">保存</button>' +
    '<button type="button" class="btn default" data-dismiss="modal">关闭</button>' +
    '</div>' +
    '</div>' +
    '</div>' +
    '</div>',
  $_ffConfirm: '<div id="_ffConfirm" aria-hidden="true" tabindex="-1" class="modal fade" style="display: none;" data-backdrop="static">' +
    '<div class="modal-dialog">' +
    '<div class="modal-content">' +
    '<div class="modal-header" style="padding: 15px;">' +
    '<b>提示</b>' +
    '</div>' +
    '<div class="modal-body">' +
    '你已超过<span id="notice_minute"></span>分钟未做任何操作，请重新登录' +
    '</div>' +
    '<div class="modal-footer">' +
    '<a href="javascript:window.location.reload();" class="btn blue">确认</a>' +
    '</div>' +
    '</div>' +
    '</div>' +
    '</div>',
  eventList: function () {
    //绑定菜单跳转事件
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

    function timeFn(d1) {//di作为一个变量传进来
      if (d1 == null) {
        return;
      }
      var dateBegin = new Date(d1.replace(/-/g, "/"));//将-转化为/，使用new Date
      var dateEnd = new Date();//获取当前时间
      var dateDiff = dateEnd.getTime() - dateBegin.getTime();//时间差的毫秒数
      var leave1 = dateDiff % (24 * 3600 * 1000)    //计算天数后剩余的毫秒数
      var leave2 = leave1 % (3600 * 1000)    //计算小时数后剩余的毫秒数
      //计算相差秒数
      //console.log("计算相差秒数" + parseInt(leave2 / 1000));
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

//url跳转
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

// 动态引入mpres站点下的track.js 埋点SDk
function setTrackSDK() {
  (function (e, t, n) { var b = location.href.indexOf("mp-t") > -1 ? "//mpres-t.mallcoo.net" : "//mpres.mallcoo.net"; var l = "mpss-client-init"; if (null === t.getElementById(l)) { var a = t.getElementsByTagName(n)[0], i = t.createElement(n); (i.async = 1), (i.defer = 1), (i.src = b + "/mp/js/track.js?t=".concat(new Date().getTime())), (i.id = l), (i.onload = function () { if (null != e && e.MpStatistics) { e.currEntryTime = Layout.dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"); e.addEventListener("unload", function () { const uid = Layout.userdata && Layout.userdata.ID; if (uid) { MpStatistics.trackView({ uid, url: location.href, vt: e.currEntryTime, lt: Layout.dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"), }) } }, false) } else { var l, a; null == e || null === (l = e.console) || void 0 === l || null === (a = l.log) || void 0 === a || a.call(l, "track SDK Fail to load") } }), a.parentNode.insertBefore(i, a) } })(window, document, "script");
}


function initautoboot(appId, mallID) {
  let $autoboots = document.querySelector('.nav_autoboots')
  let unAbleArray = [11391]
  if (appId != 5 || unAbleArray.includes(mallID)) {
    return
  }
  function loadScript(url, callback) {
    // const script = document.createElement('script')
    // script.src = url
    // script.async = true // 异步加载（默认行为）

    // script.onload = function () {
    //   callback(null, script)
    // }

    // script.onerror = function () {
    //   callback(new Error(`无法加载脚本: ${url}`), script)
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

      // 处理元素的定位和拖拽
      function updatePosition() {
        const viewportHeight = window.innerHeight
        const viewportWidth = window.innerWidth

        // 更新按钮元素位置
        const btnElement = getElement('nav_autoboots_btn1')
        const btnHeight = btnElement.offsetHeight
        btnElement.style.top = viewportHeight - btnHeight - 20 + 'px'
        // 更新聊天框元素位置
        const frameElement = getElement('nav_autoboots_frame')
        if (frameElement.style.display !== 'none') {
          const frameWidth = frameElement.offsetWidth
          frameElement.style.left = viewportWidth - frameWidth - 18 + 'px'
          frameElement.style.top = '64px'
        }
      }

      // 按钮拖拽功能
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

          // 限制只能上下拖动
          const maxTop = window.innerHeight - btn.offsetHeight - 20
          newTop = Math.max(20, Math.min(maxTop, newTop))

          btn.style.top = newTop + 'px'
        }

        function stopDragging(e) {
          if (isDragging) {
            endTime = new Date().getTime()
            const dragDuration = endTime - startTime
            const dragDistance = Math.abs(e.clientY - startY)

            // 如果拖动时间小于200毫秒且拖动距离小于5像素，则认为是点击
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

        // 遍历所有参数，找到不区分大小写的 mallId
        for (let [key, value] of urlParams) {
          if (key.toLowerCase() === 'mallid') {
            return value;
          }
        }
        return null;
      }
      // 切换聊天窗口显示/隐藏
      function toggleChatBubble() {
        const frame = getElement('nav_autoboots_frame')
        const iframeElement = frame.querySelector('#iframeId');

        // 设置Cookie的函数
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
          // 渲染AI聊天
          // const autobotsfull = window['autobots-full']
          // autobotsfull.renderAiChat(
          //   {
          //     agentId: '16471',
          //     token: 'e15b3fa7735a46b6beea4c99de257059',
          //     customHost: 'https://mp.mallcoo.cn/api/docs',
          //     extParams: {
          //       isShowFileUpload: false, // 是否支持文件上传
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
          updatePosition() // 更新位置

          // 设置mxgStatus为block
          setCookie('mxgStatus', 'block', 30); // 有效期30天
          console.log('已设置mxgStatus为block');

        } else {
          frame.style.display = 'none'
          // 设置mxgStatus为none
          setCookie('mxgStatus', 'none', 30); // 有效期30天
          console.log('已设置mxgStatus为none');
        }
      }

      // getElement('nav_autoboots_btn2')?.addEventListener('click', function () {
      //   toggleChatBubble()
      // })
      // 在窗口大小变化时更新位置
      window.addEventListener('resize', updatePosition)

      // 聊天框拖拽功能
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

        // 计算新位置
        let newLeft = startLeft + dx
        let newTop = startTop + dy

        // 获取窗口尺寸和元素尺寸
        const windowWidth = window.innerWidth
        const windowHeight = window.innerHeight
        const frameWidth = frame.offsetWidth
        const frameHeight = frame.offsetHeight

        // 限制边界
        newLeft = Math.max(0, Math.min(windowWidth - frameWidth, newLeft))
        newTop = Math.max(0, Math.min(windowHeight - frameHeight, newTop))

        // 应用新位置
        frame.style.left = newLeft + 'px'
        frame.style.top = newTop + 'px'
      }

      function stopDragging() {
        isDragging = false
      }
      function checkMxgStatus() {
        // 使用正则表达式获取mxgStatus
        const match = document.cookie.match(/(?:^|; )mxgStatus=([^;]*)/);
        const mxgStatus = match ? decodeURIComponent(match[1]) : null;

        if (mxgStatus === 'block' && typeof toggleChatBubble === 'function') {
          toggleChatBubble();
          console.log('检测到mxgStatus=block，已执行toggleChatBubble');
        }
      }
      // 检查猫小哥的上次状态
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
// 图片预览插件 - 纯JavaScript实现
(function () {
  'use strict';

  // 创建样式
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
            
            /* 加载动画 */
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

  // 图片预览方法
  window.previewImages = function (images, options = {}) {
    // 确保images是数组
    const imageArray = Array.isArray(images) ? images : [images];

    // 默认配置
    const config = {
      startIndex: options.startIndex || 0,
      enableRotation: options.enableRotation !== false,
      enableZoom: options.enableZoom !== false,
      showCounter: options.showCounter !== false,
      closeOnClickOutside: options.closeOnClickOutside !== false
    };

    // 创建样式
    createStyles();

    // 移除已存在的预览器
    const existingPreview = document.getElementById('image-preview');
    if (existingPreview) {
      document.body.removeChild(existingPreview);
    }

    // 创建预览器
    const previewElement = document.createElement('div');
    previewElement.id = 'image-preview';
    previewElement.className = 'image-preview-overlay';

    previewElement.innerHTML = `
            <button class="image-preview-close" title="关闭 (ESC)">&times;</button>
            <button class="image-preview-nav image-preview-prev" title="上一张 (←)">&lt;</button>
            <button class="image-preview-nav image-preview-next" title="下一张 (→)">&gt;</button>
            <div class="image-preview-container">
                <div class="image-preview-content">
                    <div class="loading-container">
                        <div class="spinner"></div>
                        <div class="loading-text">加载图片中...</div>
                        <div class="progress-bar">
                            <div class="progress"></div>
                        </div>
                    </div>
                    <img class="image-preview-img" src="" alt="" style="display: none;">
                </div>
                <div class="image-preview-counter"></div>
                <div class="zoom-info">滚轮缩放 · 拖动移动</div>
                ${config.enableRotation ? `
                <div class="image-preview-toolbar">
                    <button class="rotate-left" title="向左旋转">↶ 左转</button>
                    <button class="rotate-right" title="向右旋转">↷ 右转</button>
                    <button class="reset-transform" title="重置">⟲ 重置</button>
                    <button class="zoom-in" title="放大">+ 放大</button>
                    <button class="zoom-out" title="缩小">- 缩小</button>
                </div>
                ` : ''}
            </div>
        `;

    document.body.appendChild(previewElement);

    // 状态变量
    let currentIndex = config.startIndex;
    let currentRotation = 0;
    let currentScale = 1;
    let isDragging = false;
    let startX, startY, translateX = 0, translateY = 0;

    // DOM元素
    const imgElement = previewElement.querySelector('.image-preview-img');
    const counterElement = previewElement.querySelector('.image-preview-counter');
    const closeBtn = previewElement.querySelector('.image-preview-close');
    const prevBtn = previewElement.querySelector('.image-preview-prev');
    const nextBtn = previewElement.querySelector('.image-preview-next');
    const contentElement = previewElement.querySelector('.image-preview-content');
    const loadingContainer = previewElement.querySelector('.loading-container');
    const progressBar = previewElement.querySelector('.progress');
    const zoomInfo = previewElement.querySelector('.zoom-info');

    // 工具栏按钮
    let rotateLeftBtn, rotateRightBtn, resetTransformBtn, zoomInBtn, zoomOutBtn;
    if (config.enableRotation) {
      rotateLeftBtn = previewElement.querySelector('.rotate-left');
      rotateRightBtn = previewElement.querySelector('.rotate-right');
      resetTransformBtn = previewElement.querySelector('.reset-transform');
      zoomInBtn = previewElement.querySelector('.zoom-in');
      zoomOutBtn = previewElement.querySelector('.zoom-out');
    }

    // 加载并显示图片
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
          imgElement.alt = `图片 ${currentIndex + 1}`;
          loadingContainer.style.display = 'none';
          imgElement.style.display = 'block';
          updateCounter();
          updateZoomInfo();
        }, 300);
      };

      img.onerror = function () {
        clearInterval(progressInterval);
        loadingContainer.querySelector('.loading-text').textContent = '图片加载失败';
      };

      img.src = imageArray[currentIndex];
    }

    // 更新计数器
    function updateCounter() {
      if (config.showCounter && imageArray.length > 1) {
        counterElement.textContent = `${currentIndex + 1} / ${imageArray.length}`;
      } else {
        counterElement.textContent = '';
      }
    }

    // 更新缩放信息
    function updateZoomInfo() {
      if (config.enableZoom) {
        zoomInfo.textContent = `缩放: ${Math.round(currentScale * 100)}% · 拖动移动`;
      }
    }

    // 应用变换
    function applyTransform() {
      contentElement.style.transform = `rotate(${currentRotation}deg) scale(${currentScale}) translate(${translateX}px, ${translateY}px)`;
    }

    // 重置所有变换
    function resetTransform() {
      currentRotation = 0;
      currentScale = 1;
      translateX = 0;
      translateY = 0;
      applyTransform();
      updateZoomInfo();
    }

    // 缩放图片
    function zoomImage(factor) {
      if (!config.enableZoom) return;

      const newScale = currentScale * factor;
      if (newScale >= 0.1 && newScale <= 5) {
        currentScale = newScale;
        applyTransform();
        updateZoomInfo();

        // 更新光标样式
        imgElement.style.cursor = currentScale > 1 ? 'grab' : 'default';
      }
    }

    // 旋转图片
    function rotateImage(degrees) {
      if (!config.enableRotation) return;

      currentRotation += degrees;
      applyTransform();
    }

    // 显示预览
    function showPreview() {
      previewElement.style.display = 'flex';
      setTimeout(() => {
        previewElement.classList.add('active');
      }, 10);
      document.body.style.overflow = 'hidden';
      loadAndShowImage();
    }

    // 关闭预览
    function closePreview() {
      previewElement.classList.remove('active');
      setTimeout(() => {
        if (previewElement.parentNode) {
          document.body.removeChild(previewElement);
        }
        document.body.style.overflow = 'auto';
      }, 300);
    }

    // 上一张图片
    function prevImage() {
      currentIndex = (currentIndex - 1 + imageArray.length) % imageArray.length;
      loadAndShowImage();
    }

    // 下一张图片
    function nextImage() {
      currentIndex = (currentIndex + 1) % imageArray.length;
      loadAndShowImage();
    }

    // 鼠标拖动事件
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

    // 鼠标滚轮缩放
    function handleWheel(e) {
      if (!config.enableZoom) return;

      e.preventDefault();
      const zoomFactor = e.deltaY > 0 ? 0.9 : 1.1;
      zoomImage(zoomFactor);
    }

    // 事件监听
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

    // 图片事件
    imgElement.addEventListener('mousedown', handleMouseDown);
    previewElement.addEventListener('mousemove', handleMouseMove);
    previewElement.addEventListener('mouseup', handleMouseUp);
    previewElement.addEventListener('mouseleave', handleMouseUp);
    imgElement.addEventListener('wheel', handleWheel, { passive: false });

    // 点击背景关闭
    if (config.closeOnClickOutside) {
      previewElement.addEventListener('click', function (e) {
        if (e.target === previewElement) {
          closePreview();
        }
      });
    }

    // 键盘事件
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

    // 显示预览
    showPreview();

    // 返回控制方法
    return {
      close: closePreview,
      next: nextImage,
      prev: prevImage,
      zoomIn: () => zoomImage(1.2),
      zoomOut: () => zoomImage(0.8),
      reset: resetTransform
    };
  };

  console.log('图片预览插件已加载 - 使用 previewImages() 方法预览图片');
})();
