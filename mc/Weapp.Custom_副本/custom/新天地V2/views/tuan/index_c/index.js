const app = getApp()
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
let { domain, statusBarHeight, windowHeight } = app.globalData,
  UID = common.getUid(),
  pageGroupScrollTimer = null;

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageTitle: '',
      isFixedtabTitle: false,
      //拼团
      ptList: [],
      isHidePtSeccon: true,
      ptOtherList: [],
      //限量团购
      xltgList: [
      ],
      isHideXltgSeccon: true,
      xltgOtherList: [],
      //精选秒杀
      jxmsList: [],
      isHideJxmsSeccon: true,
      jxmsOtherList: [],
      //秒杀
      msOriginList: [],
      msGroupList: [],
      isHideMsSeccon: true,
      msOtherList: [],

      currentIndex: 0,//当前秒杀tab
      isShowMsOtherDayList: false,//显示秒杀预告
      msOtherDayList: [{ list: [] }],
      seckillConHeight: 0,
      jifen: getApp().globalData.jifen,
      isIphone11: false
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        jifen: getApp().globalData.jifen
      })
      this.getSecKill().then(() => {
        this.getCollage();
        this.getGroupPurchase();
      }).catch((res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      });

      this.getOriginData();

      wx.getSystemInfo({
        success: (res) => {
          let bool = /iPhone 11|iPhone X/.test(res.model);
          this.setData({
            isIphone11: bool
          })
        },
      })
    },
    onUnload: function () {
      this.timerGoupId && clearTimeout(this.timerGoupId)
    },
    onReady: function () {
      this.setData({
        statusBarHeight,
      });
    },
    //拼团
    getCollage: function () {
      let data = { MallID: getApp().globalData.mallId, Count: 200, PageIndex: 0, DataSource: 10, TuanType: 2, QueryCategory: true };
      let { GroupTuanShowType } = this.data;

      common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + "Tuan/List", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { Tuans: ptList, ServerTime: ptServerTime } = res.d,
              ptOtherList = [];

            this.setData({
              ptServerTime: ptServerTime * 1000
            })

            ptList.forEach((item) => {

              item.url = `${domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.Id}`;
              item.BeginTime = item.BeginTime && item.BeginTime * 1000;//接口返回的是秒
              item.EndTime = item.EndTime && item.EndTime * 1000;//接口返回的是秒
              item.BigImage = item.BigImage && common.formatImgUrl(item.BigImage, 230, 230, 1, 100, "_raw");
              item.SmallImage = item.SmallImage && common.formatImgUrl(item.SmallImage, 360, 360, 3, 100, "_raw");

              item.showPriceOnly = true;
              if (item.IsCompatFullScore) {
                item.showPriceOnly = false;
                if (item.Type == 2) {
                  if (!item.IsAllowScoreDeduct) {
                    item.payAmount = item.GroupPrice;
                  } else {
                    item.payScore = item.GroupPayScore;
                    item.payAmount = item.GroupPayAmount;
                    if (item.IsAllowDynamicDeduct) {
                      item.payAmount = item.GroupPrice;
                      item.payScore = 0;
                    }
                  }
                } else {
                  if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                    item.payScore = item.TuanPayScore;
                    item.payAmount = item.TuanPayAmount;
                  } else {
                    item.showPriceOnly = true;
                  }
                }
                if (item.payAmount > 0) {
                  item.payment = item.payAmount;
                  if (item.payScore > 0) {
                    item.payment += " + " + item.payScore + this.data.jifen
                  }
                } else {
                  if (item.payScore > 0) {
                    item.payment = item.payScore + this.data.jifen
                  }
                }
              }
            });
            if (GroupTuanShowType == 2) {
              this.setData({
                ptOtherList: ptList.length > 2 ? ptList.splice(2) : [],
                ptList
              })
            } else if (GroupTuanShowType == 1) {
              this.setData({
                ptList
              })
            }

          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    //限量团购
    getGroupPurchase: function () {
      let data = { MallID: getApp().globalData.mallId, Count: 200, PageIndex: 0, DataSource: 10, TuanType: 1, QueryCategory: true };
      let { CommonTuanShowType } = this.data;

      common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + "Tuan/List", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { Tuans: xltgList, ServerTime: xltgServerTime } = res.d,
              xltgOtherList = [];

            this.setData({
              xltgServerTime: xltgServerTime * 1000
            })

            xltgList.forEach((item) => {
              item.url = `${domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.Id}`;
              item.EndTime = item.EndTime && item.EndTime * 1000;//接口返回的是秒
              item.BigImage = item.BigImage && common.formatImgUrl(item.BigImage, 230, 230, 1, 100, "_raw");
              item.SmallImage = item.SmallImage && common.formatImgUrl(item.SmallImage, 360, 360, 3, 100, "_raw");
              item.showPriceOnly = true;
              if (item.IsCompatFullScore) {
                item.showPriceOnly = false;
                if (item.Type == 2) {
                  if (!item.IsAllowScoreDeduct) {
                    item.payAmount = item.GroupPrice;
                  } else {
                    item.payScore = item.GroupPayScore;
                    item.payAmount = item.GroupPayAmount;
                    if (item.IsAllowDynamicDeduct) {
                      item.payAmount = item.GroupPrice;
                      item.payScore = 0;
                    }
                  }
                } else {
                  if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                    item.payScore = item.TuanPayScore;
                    item.payAmount = item.TuanPayAmount;
                  } else {
                    item.showPriceOnly = true;
                  }
                }
                if (item.payAmount > 0) {
                  item.payment = item.payAmount;
                  if (item.payScore > 0) {
                    item.payment += " + " + item.payScore + this.data.jifen
                  }
                } else {
                  if (item.payScore > 0) {
                    item.payment = item.payScore + this.data.jifen
                  }
                }
              }
            });

            if (CommonTuanShowType == 2) {
              this.setData({
                xltgOtherList: xltgList.length > 2 ? xltgList.splice(2) : [],
                xltgList
              })
            } else if (CommonTuanShowType == 1) {
              this.setData({
                xltgList
              })
            }

          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    //获取精选秒杀和排列方式
    getSecKill: function () {
      let promise = new Promise((resolve, reject) => {
        common.invokeAPI(domain + "api/custom/XTD/GetGrouponConfig", { MallID: getApp().globalData.mallId }, {
          successCallback: (res) => {
            if (res && res.m == 1) {
              let { Title: pageTitle, CommonTuanShowType, GroupTuanShowType, FlashSale, CurrentTime } = res.d,
                jxmsOtherList = [],
                { Tuans: jxmsList, FlashTuanShowType } = FlashSale;
              this.setData({
                pageTitle,
                CurrentTime: new Date(CurrentTime).getTime(),
                CommonTuanShowType,
                GroupTuanShowType,
                FlashTuanShowType
              });

              jxmsList.forEach((item) => {
                item.url = `${domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.ID}`;
                item.EndTime = item.EndTime && new Date(item.EndTime).getTime();
                item.BigImage = item.BigImage && common.formatImgUrl(item.BigImage, 230, 230, 1, 100, "_raw");
                item.SmallImage = item.SmallImage && common.formatImgUrl(item.SmallImage, 360, 360, 3, 100, "_raw");
                item.showPriceOnly = true;
                if (item.IsCompatFullScore) {
                  item.showPriceOnly = false;
                  if (item.Type == 2) {
                    if (!item.IsAllowScoreDeduct) {
                      item.payAmount = item.GroupPrice;
                    } else {
                      item.payScore = item.GroupPayScore;
                      item.payAmount = item.GroupPayAmount;
                      if (item.IsAllowDynamicDeduct) {
                        item.payAmount = item.GroupPrice;
                        item.payScore = 0;
                      }
                    }
                  } else {
                    if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                      item.payScore = item.TuanPayScore;
                      item.payAmount = item.TuanPayAmount;
                    } else {
                      item.showPriceOnly = true;
                    }
                  }
                  if (item.payAmount > 0) {
                    item.payment = item.payAmount;
                    if (item.payScore > 0) {
                      item.payment += " + " + item.payScore + this.data.jifen
                    }
                  } else {
                    if (item.payScore > 0) {
                      item.payment = item.payScore + this.data.jifen
                    }
                  }
                }
              });

              if (FlashTuanShowType == 2) {
                this.setData({
                  jxmsOtherList: jxmsList.length > 4 ? jxmsList.splice(4) : [],
                  jxmsList
                })
              } else if (FlashTuanShowType == 1) {
                this.setData({
                  jxmsList
                })
              }

              resolve();
            }
          },
          errorCallback: function (res) {
            reject(res);
          }
        });
      });

      return promise;
    },
    //tab选项点击
    navClickHandle(e) {
      let { index } = e.currentTarget.dataset,
        { msOtherDayList } = this.data;
      if (index == '-1') {
        this.setData({
          isShowMsOtherDayList: true,
          msOtherDayList,
          currentIndex: -1
        });
        return;
      }
      this.setData({
        isShowMsOtherDayList: false,//是否显示秒杀预告
        currentIndex: index
      })
      this.renderData(index);
    },
    //获取秒杀原始数据
    getOriginData: function () {
      let { msOriginList, msOtherDayList } = this.data;

      let data = { MallID: getApp().globalData.mallId, Count: 300, PageIndex: 0, DataSource: 10, TuanType: 3, QueryCategory: true };

      common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + "Tuan/List", data, {
        successCallback: (res) => {
          if (res && res.m == 1) {
            let { Tuans: msOriginList, ServerTime: msCurrentTime } = res.d;
            if (!msOriginList.length) {
              return
            }

            msOriginList.forEach((item, index) => {
              item.url = `${domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.Id}`;
              item.selfOrder = index;//添加记录顺序字段
              item.BeginTime = item.BeginTime && item.BeginTime * 1000;//接口返回的是秒
              item.EndTime = item.EndTime && item.EndTime * 1000;//接口返回的是秒
              item.BeginTime2 = item.BeginTime && common.dateFormat(new Date(item.BeginTime), 'yyyy/MM/dd HH:mm:ss');
              item.EndTime2 = item.EndTime && common.dateFormat(new Date(item.EndTime), 'yyyy/MM/dd HH:mm:ss');
              item.BigImage = item.BigImage && common.formatImgUrl(item.BigImage, 230, 230, 1, 100, "_raw");
              item.SmallImage = item.SmallImage && common.formatImgUrl(item.SmallImage, 360, 360, 3, 100, "_raw");
              item.showPriceOnly = true;
              if (item.IsCompatFullScore) {
                item.showPriceOnly = false;
                if (item.Type == 2) {
                  if (!item.IsAllowScoreDeduct) {
                    item.payAmount = item.GroupPrice;
                  } else {
                    item.payScore = item.GroupPayScore;
                    item.payAmount = item.GroupPayAmount;
                    if (item.IsAllowDynamicDeduct) {
                      item.payAmount = item.GroupPrice;
                      item.payScore = 0;
                    }
                  }
                } else {
                  if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                    item.payScore = item.TuanPayScore;
                    item.payAmount = item.TuanPayAmount;
                  } else {
                    item.showPriceOnly = true;
                  }
                }
                if (item.payAmount > 0) {
                  item.payment = item.payAmount;
                  if (item.payScore > 0) {
                    item.payment += " + " + item.payScore + this.data.jifen
                  }
                } else {
                  if (item.payScore > 0) {
                    item.payment = item.payScore + this.data.jifen
                  }
                }
              }
            });

            //按开始时间升序12:00->13:00 排序(tab项)
            msOriginList.sort(function (a, b) {
              return a.BeginTime - b.BeginTime;
            });

            msOriginList = msOriginList.filter((item, index, arr) => {
              let date = common.dateFormat(new Date(), 'yyyy/MM/dd');
              //大于今天的
              if (item.BeginTime > new Date(`${date} 23:59`).getTime()) {
                msOtherDayList[0].list.push(item);
              }

              return item.BeginTime < new Date(`${date} 23:59`).getTime();

            });

            let msGroupList = this.groupArr(msOriginList, 'BeginTime2');

            this.setData({
              msCurrentTime: msCurrentTime * 1000,
              msOriginList,
              msOtherDayList
            }, () => {
              this.dataHandle({ msGroupList });
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    //判断前一个时间标签里的数据有没有需要放在下一个时间标签里的
    dataHandle: function ({ msGroupList }) {
      let { msCurrentTime } = this.data,
        clienttime = new Date().getTime(),
        difftime = msCurrentTime - clienttime,
        nowtime = clienttime + difftime,
        msNewGroupList = [],
        msCopyGroupList = [];
      msCopyGroupList = [...msGroupList];

      msCopyGroupList.length && msCopyGroupList.forEach((item, index, arr) => {
        let passedlist = item.list,
          passedlength = passedlist.length;

        if (new Date(item.starttime).getTime() > nowtime) {
          item.type = 0;
          item.text = "即将开始";
        }
        else {
          item.type = 1;
          item.text = "抢购中";
        }

        passedlength && passedlist.forEach((list, secindex, secarr) => {
          let endtime = new Date(list.EndTime).getTime();
          //(结束时间大于现在当前时间并且当前时间大于下一个tab标签的时间，才能放到下一个标签里)
          if (endtime > nowtime && arr[index + 1] && nowtime > new Date(arr[index + 1].starttime).getTime()) {
            arr[index + 1].list.push(list);
          }
        });
      });


      //拿到未开抢的和未开抢的前一个数组
      msCopyGroupList.forEach((item, index, arr) => {
        //当前时间小于项目里的时间（就是取项目里的时间大于现在时间的商品）说明有还没开抢的
        if (nowtime < new Date(item.starttime).getTime()) {
          let prev = arr[index - 1];//prev是已开始抢购的
          msNewGroupList = arr.splice(index);//msNewGroupList没开始抢购的
          prev && msNewGroupList.unshift(prev);
          return false;
        }
        //当天没有场次，当天之前还没结束的
        else {
          msNewGroupList = [arr[arr.length - 1]]
        }
      });

      //重新按最初接口返回的顺序排序
      msNewGroupList.forEach((item, index) => {
        item.list.sort((a, b) => {
          return a.selfOrder - b.selfOrder
        })
      });

      if (msNewGroupList.length == 1 || !msNewGroupList.length) {
        let isHasNoList = msNewGroupList.length ? msNewGroupList[0].list.every((item) => {
          return item.EndTime <= nowtime;
        }) : true;
        let { msOtherDayList } = this.data,
          otherdaylength = msOtherDayList[0].list.length;

        if (isHasNoList) {
          msNewGroupList = [];
        }

        if (isHasNoList && otherdaylength) {
          this.setData({
            isShowMsOtherDayList: true
          })
        }
      }

      msCurrentTime += 1000;
      this.setData({
        msCurrentTime,
        msGroupList: msNewGroupList
      }, () => {
        this.timerGoupId && clearTimeout(this.timerGoupId);
        this.timerGoupId = setTimeout(() => {
          let { msOriginList } = this.data,
            msGroupList = this.groupArr(msOriginList, 'BeginTime2');
          this.dataHandle({ msGroupList })
        }, 1000);
      })
    },
    //渲染数据
    renderData: function (i = 0) {
      let { msGroupList } = this.data;
      if (!msGroupList.length) {
        return;
      }
      this.setData({
        msList: msGroupList[i].list,
        msGroupList
      });
    },
    //数据分组
    groupArr: function (list, field) {
      let fieldList = [], newarr = [];
      list.map((item) => {
        fieldList.push(item[field])
      })

      fieldList = fieldList.filter((item, i, self) => {
        return self.indexOf(item) == i
      })
      for (let j = 0; j < fieldList.length; j++) {
        let arr = list.filter((item) => {
          return item[field] == fieldList[j];
        }),
          time = arr[0][field].split(' ')[1];

        time = time.split(':');
        newarr.push({
          starttime: arr[0][field],
          hourminute: `${time[0]}:${time[1]}`,
          list: arr
        })
      }
      return newarr;
    },
    //拼团、限量团购、精选秒杀查看更多
    moreHandle: function (e) {
      let { id } = e.currentTarget.dataset,
        key = `isHide${id}Seccon`;
      let value = this.data[key];
      this.setData({
        [key]: !value
      })
    },
    //我的订单
    goMyOrder: function () {
      let url = domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/myordertype'
      if (common.isLogin()) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage(url)
      }
    },
    //我的卷包
    goMyCoupon: function () {
      let url = domain + 'a/coupon/' + getApp().globalData.mallId + '/mycoupon/index'
      if (common.isLogin()) {
        common.goRoutePage(url)
      } else {
        common.goAuthPage(url)
      }
    },
    goMySecondSkill: function () {

    },
    //tab选项固定
    tabFixedHandle() {
      const query = wx.createSelectorQuery();

      query
        .select('.container-navout')
        .boundingClientRect(rect => {
          // console.log(rect, rect.top);
          let bool = rect && rect.top < 64 ? true : false;

          if (bool) {
            let seckillConHeight = getApp().globalData.windowHeight - 64 + 'px';
            this.setData({
              seckillConHeight
            })
          } else {
            this.setData({
              seckillConHeight: 'auto'
            })
          }
          this.setData({ isFixedtabTitle: bool });
        })
        .exec()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/index'),
      }
    },
    onPageScroll() {
      pageGroupScrollTimer && clearTimeout(pageGroupScrollTimer);
      pageGroupScrollTimer = setTimeout(() => {
        this.tabFixedHandle()
      }, 0)

    },
  })
)
