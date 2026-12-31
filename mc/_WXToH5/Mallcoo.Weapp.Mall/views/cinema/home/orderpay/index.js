const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");
Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    pageTitle: '',
    maxUsableBonus: 0,
    price: 0,
    mobile: '',
    needPay: 0,
    freeAmount: 0,
    freeAmountDesc: 0,
    isOprate: false,
    isShow_Pay: false,
    istype: 0,
    seatID: '',
    RightsRuleModelList: [],
    discountData: {},

    isShow: false,
    isShowTitle: false,
    cTitle: '',
    content: '',
    cBtnCancel: '取消',
    cBtnCon: '确定',
    btnType: 1,

    discountClick: false,//优惠提示控制
    isTip: false,

    disabledbtn: true,
    isTipServiceFee: false,
    qmmTradeNo: '',
    _sid: 0,
    IsShowPayTicketTreaty: false,
    PayTicketTreaty: "",
    isChecked: true,
    areaList: [],
    isSupportArea: false,
    isSupportAreaDiscount: false,
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
    this.setData({ jifen: getApp().globalData.jifen })
  },
  onLoad: function () {
    this.setData({
      _sid: this.options.SID
    })
    this.getCinemaConfig()
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let that = this;
    that.data._seatInfo = JSON.parse(decodeURIComponent(that.options.seat || '[]'));
    let seatDesc = '', seatID = '';
    if (that.data._seatInfo.length) {
      seatDesc = that.data._seatInfo.map(item => item.desc).join(',')
      seatID = that.data._seatInfo.map(item => item.id).join(',')
      const prices = that.data._seatInfo.map(item => item.price)
      this.data.isSupportAreaDiscount = !this.areAllValuesEqual(prices) // 价格不同使用分区优惠
    }
    that.setData({
      isTipServiceFee: util.hasServiceFee(getApp().globalData.mallId),
      _sid: that.options.SID || 0,
      _cid: that.options.CID || 0,
      _showid: decodeURIComponent(that.options.ShowID || 0),
      _fid: that.options.FID || 0,
      seatDesc,
      seatID,
    })
    that.data.discountClick = false;
    that.getFilmInfo();
  },
  handkeCheckAgreeMent() {
    this.setData({
      isChecked: !this.data.isChecked
    })
  },
  cancelAgreeMent() {
    //返回上一页
    wx.navigateBack({
      delta: 1
    })
  },
  confirmAgreeMent() {
    if (this.data.isChecked) {
      this.setData({
        IsShowPayTicketTreaty: false
      })
    } else {
      wx.showToast({
        title: '请先同意用户协议',
        icon: 'none',
        duration: 2000
      })
    }
  },
  getFilmInfo() {
    const postData = {
      MallID: getApp().globalData.mallId,
      CinemaID: this.data._cid,
      FilmID: this.data._fid,
      PlayID: this.data._showid
    };
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetFilmOthersInfo`, postData, {
      successCallback: (res) => {
        if (res.m == 1) {
          let data = res.d;
          let areaList = [] // 分区金额列表

          // 是否支持分区
          if (data.IsSupportArea) {
            areaList = this.formateAreaPrice(data.AreaPrice)
          }

          this.setData({
            areaList,
            isSupportArea: data.IsSupportArea,
            pageTitle: data.ShopName || '',
            FilmName: data.FilmName || '',
            ShowVersionType: data.ShowVersionType || '',
            HallName: data.HallName || '',
            FilmDateStr: data.FilmDateStr || '',
            price: util.signFigures((data.SettlePrice - 0) || 0),
            FilmImage: data.FilmImage || '',
            showTime: data.showTime || '',
            // maxUsableBonus: data.MaxUsableBonus || 0,
            // UsedBonusDesc: data.UsedBonusDesc|| '',
          });

          // let n = this.data._seatInfo.length || 1;
          this.setData({
            // bonusDesc: util.signFigures(this.data.maxUsableBonus * n),
            priceDesc: util.signFigures(this.getPayPrice()),
            needPay: util.signFigures(this.getPayPrice()),
          }, () => {
            this.setData({
              disabledbtn: false
            })
          })
          this.getDiscount();
        }
      },
      errorCallback: function (res) { }
    })
  },
  areAllValuesEqual(arr) {
    return arr.every(value => value === arr[0]);
  },
  // 格式化分区金额
  formateAreaPrice(areaPrice) {
    const pairs = areaPrice.split(';')
    const result = pairs.map((item) => {
      const [areaStr, priceStr] = item.split(',')
      const areaId = areaStr.split(':')[1]
      const price = priceStr.split(':')[1]
      return { areaId, price: +price };
    }).sort((a, b) => a.price - b.price)
    return result
  },
  // 获取购票金额中的最大数
  getMaxPrice() {
    let maxPrice = 0
    if (this.data.isSupportArea) {
      const price_list = this.data._seatInfo.map((cur) => this.data.areaList.find(item => item.areaId == cur.areaId)?.price || 0)
      maxPrice = Math.max(...price_list)
    } else {
      maxPrice = this.data.price
    }
    return maxPrice
  },
  // 获取购票总金额
  getPayPrice() {
    let pay_price = 0
    if (this.data.isSupportArea) {
      const total_price = this.data._seatInfo.reduce((prev, cur) => {
        const cur_price = this.data.areaList.find(item => item.areaId == cur.areaId)?.price || 0
        return prev + cur_price
      }, 0)
      pay_price = total_price
    } else {
      const length = this.data._seatInfo.length || 1;
      pay_price = this.data.price * length
    }
    return pay_price
  },
  getCinemaConfig() {
    let that = this
    let postData = {
      ShopID: that.data._sid,
      MallID: getApp().globalData.mallId
    }
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetCinemaConfig`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          let data = res.d;
          that.setData({
            IsShowPayTicketTreaty: data.IsShowPayTicketTreaty,
            PayTicketTreaty: data.PayTicketTreaty
          })
        }
      },
      errorCallback: function (res) {
      }
    })
  },
  getDiscount() {
    const postData = {
      MallID: getApp().globalData.mallId,
      CinemaID: this.data._cid,
      FilmID: this.data._fid,
      PlayID: this.data._showid,
      ShopID: this.data._sid,
      UID: this.uid,
      BuyCount: this.data._seatInfo.length,
      NeedPayAmount: util.signFigures(this.getMaxPrice() * 100),
      ExtendFields: JSON.stringify({
        IsSupportArea: this.data.isSupportAreaDiscount
      })
    };
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetDiscountList`, postData, {
      successCallback: (res) => {
        if (res.m == 1) {
          let data = res.d;
          //初始化优惠规则
          this.initDiscount(data);
        }
      },
      errorCallback: (res) => { }
    })
  },
  initDiscount(dataArray) {
    const that = this;
    let list = [];
    if (dataArray != null) {
      for (let i = 0, len = dataArray.length; i < len; i++) {
        if (dataArray[i] != null && dataArray[i].IsShow) {
          var count = Object.keys(that.data.discountData).length + 1, key = "key_" + count;
          dataArray[i].BindID = key;
          dataArray[i].Checked = dataArray[i].Status && dataArray[i].Checked;
          if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {//仅支持”勾选“默认
            that.data.needRefresh = true;
          }
          dataArray[i].NeedMany = dataArray[i].NeedMany || 0;
          dataArray[i].SelectedMaxCountShow = dataArray[i].SelectedMaxCount || 0;
          dataArray[i].isNotU = true;
          that.data.discountData[key] = dataArray[i];
          list.push(dataArray[i])
        }
      }
      console.log(list);
      that.setData({
        RightsRuleModelList: list
      });
      this.RefreshPrice()
    }
  },
  payOrder(e) {
    const that = this;
    let dataset = e.currentTarget.dataset, status = dataset.status
    if (status != '') {
      return
    }
    if (that.data.mobile == '') {
      wx.showToast({
        title: '请填写取票手机号',
        icon: 'none',
        duration: 2000,
      })
      return;
    } else if (!common.isMobile(that.data.mobile)) {
      wx.showToast({
        title: '请填写正确的手机号',
        icon: 'none',
        duration: 2000,
      })
      return;
    }

    if (that.data.isOprate) {
      return;
    }
    that.setData({
      isOprate: true
    })


    let result = that.getRightsModelList();
    let OrderPrice = util.signFigures(parseFloat(that.data.needPay) * 100.0);
    let postData = {
      MallID: getApp().globalData.mallId,
      CinemaID: that.data._cid,
      Seat: that.data.seatDesc,
      SeatID: that.data.seatID,
      UID: that.uid,
      FilmID: that.data._fid,
      PlayID: that.data._showid,
      BuyCount: that.data._seatInfo.length,
      TelPhone: that.data.mobile,
      Price: util.signFigures(parseFloat(that.data.price) * 100.0),
      FreeAmount: util.signFigures(parseFloat(that.data.freeAmount) * 100.0),
      OrderPrice: OrderPrice,
      FilmName: that.data.FilmName,
      HallName: that.data.HallName,
      ShowVersionType: that.data.ShowVersionType,
      RightsModelList: result.list,
      showTime: that.data.showTime,
      FilmImage: that.data.FilmImage,
      ReturnUrl: `${util.constObject().mDomain}home/payresult?orderid=`,
      qmmTradeNo: that.data.qmmTradeNo,
      IsSupportArea: that.data.isSupportArea,
      TotalPrice: util.signFigures(parseFloat(that.getPayPrice()) * 100.0),
    };
    console.log(postData);
    that.data.qmmTradeNo = ''
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/Pay`, postData, {
      successCallback: function (res) {
        //console.log(res); 
        that.setData({
          isOprate: false
        })

        that.data.OrderID = res.d.OrderID;
        if (common.isNullOrEmpty(res.d.PayOrderId)) {
          let url = `${util.constObject().mDomain}home/payresult?OID=${res.d.OrderID}`;
          util.newGoToPage(url, 'redirectTo');
          return;
        } else {
          that.popPay.accquireOrderInfo(res.d.PayOrderId);
          that.paytab(res.d.OrderID);
        }
      },
      errorCallback: function (res) {
        that.setData({
          isOprate: false
        })
        console.log('res, res', res);
        if (res.m == 1216) {
          that.data.qmmTradeNo = res.d != null ? (res.d.PayOrderId || '') : ''
        }
        let opt = {
          isShow: true,
          isShowTitle: true,
          cTitle: `提示`,
          content: `${res.e || ''}`,
          bttype: 1,
          cType: ((res.m == 1213 || res.m == 1214) ? 1 : (res.m == 1216) ? 3 : 0),
          confirmText: ((res.m == 1213 || res.m == 1214) ? `重新选座` : `确认`),
        };
        that.setData(opt);
      }
    });
  },
  getRightsModelList() {
    const that = this;
    let result = {}, list = [], resData = { Minutes: 0, Amount: 0 }, temp = {};
    that.data.RightsRuleModelList.forEach(function (i) {
      temp = {};
      if (i.Checked) {
        temp.RightsName = i.RuleName;
        if (i.ShowType == 0) {
          temp.OrderRecord = i.RightsList[0].OrderRecord;
          temp.Minutes = i.RightsList[0].Minutes;
          temp.Amount = i.RightsList[0].Amount;
          temp.RightsID = i.RightsList[0].RightsID;
          temp.RightsType = i.RightsList[0].RightsType;
          if (temp.RightsType == 0) {
            resData.Amount += parseFloat(temp.Amount);
          } else {
            resData.Minutes += parseFloat(temp.Minutes);
          }
        } else if (i.ShowType == 1 || i.ShowType == 2) {
          let data = {
            Minutes: 0,
            Amount: 0
          }, ids = [];
          i.RightsList.filter((item) => { return item.Checked }).forEach((item) => {
            temp.OrderRecord = item.OrderRecord;
            temp.RightsType = item.RightsType;
            ids.push(item.RightsID);

            if (item.RightsType == 0) {
              data.Amount += parseFloat(item.Amount);
              resData.Amount += parseFloat(item.Amount);
            } else {
              data.Minutes += parseFloat(item.Minutes);
              resData.Minutes += parseFloat(item.Minutes);
            }
          });

          if (i.ShowType == 2) {
            let dh = i.RightsList.filter(function (dhi) { return dhi.RightsType == 2 && dhi.Checked });
            if (dh.length > 0) {
              data.Amount += parseFloat(dh.length / i.NeedMany * that.getMaxPrice() * 100);
              resData.Amount += parseFloat(dh.length / i.NeedMany * that.getMaxPrice() * 100);
            }
          }

          temp.Minutes = data.Minutes;
          temp.Amount = data.Amount;
          temp.RightsID = ids.join(',');
        }

        list.push(temp);
      }
    });
    result.list = list;
    result.freeData = resData;
    return result;
  },
  //弹框
  paytab: function (waitId) {
    let that = this;
    that.setData({
      isBtnDisWrapShow: false,
      isShow_Pay: true,
      waitId_Pay: waitId
    });
  },
  //
  closepal: function (e) {
    let that = this;
    that.setData({
      isShow_Pay: false,
    });
    let url = `${util.constObject().mDomain}order/detail?OID=${that.data.OrderID}`;
    util.newGoToPage(url, 'redirectTo');
    return;
  },
  enterInput(e) {
    let val = e.detail.value
    val = util.trim(val);
    this.setData({
      mobile: val
    })
  },
  RefreshPrice() {
    const data = {
      Minutes: 0,
      Amount: 0
    }
    this.data.RightsRuleModelList.forEach((i, v) => {
      if (i.ShowType == 0) {
        if (i.Checked) {
          if (i.RightsList[0].RightsType == 0) {
            data.Amount += parseFloat(i.RightsList[0].Amount);
          } else {
            data.Minutes += parseFloat(i.RightsList[0].Minutes);
          }
        }
      } else {
        i.RightsList.forEach((item) => {
          if (item.Checked) {
            if (item.RightsType == 0) {
              data.Amount += parseFloat(item.Amount);
            } else if (item.RightsType == 1) {
              data.Minutes += parseFloat(item.Minutes);
            }
          }
        });
      }
      if (i.ShowType == 2) {
        let dh = i.RightsList.filter((dhi) => { return dhi.RightsType == 2 && dhi.Checked });
        if (dh.length > 0) {
          data.Amount += parseFloat(dh.length / i.NeedMany * this.getMaxPrice() * 100);
        }
      }
    });
    this.setData({
      freeAmountDesc: (Math.max(this.getPayPrice() - data.Amount / 100, 0)) == 0 ? this.data.priceDesc : util.signFigures((data.Amount / 100.0).toFixed(2)),
      freeAmount: util.signFigures((data.Amount / 100.0).toFixed(2)),
      needPay: util.signFigures(Math.max(this.getPayPrice() - data.Amount / 100, 0)),
    })
  },
  singleTap(e) {
    //console.log(e);
    let that = this, dataset = e.currentTarget.dataset,
      type = dataset.showtype, disabled = dataset.disabled, rindex = dataset.rindex, index = dataset.index;
    if (disabled) {
      return;
    }

    if (rindex == -1) {
      that.data.RightsRuleModelList[index].RightsList.forEach(function (i, v) {
        i.Checked = false;
      });
      that.data.RightsRuleModelList[index].Checked = false;
      that.data.RightsRuleModelList[index].isNotU = true;

      that.setData({
        [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList,
        [`RightsRuleModelList[${index}].Checked`]: false,
        [`RightsRuleModelList[${index}].isNotU`]: true,
        istype: 0,
      });

      that.RefreshPrice();
      return;
    }

    if (that.data.RightsRuleModelList[index].RightsList[rindex].Checked) {
      return;
    }

    that.data.RightsRuleModelList[index].RightsList.forEach(function (i, v) {
      i.Checked = false;
    });
    that.data.RightsRuleModelList[index].RightsList[rindex].Checked = !that.data.RightsRuleModelList[index].RightsList[rindex].Checked;
    that.data.RightsRuleModelList[index].Checked = that.data.RightsRuleModelList[index].RightsList[rindex].Checked;
    that.data.RightsRuleModelList[index].isNotU = false;

    that.setData({
      [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList,
      [`RightsRuleModelList[${index}].Checked`]: that.data.RightsRuleModelList[index].RightsList[rindex].Checked,
      [`RightsRuleModelList[${index}].isNotU`]: false,
      istype: 0,
    });

    that.RefreshPrice();
  },
  mutiTap(e) {
    let that = this, dataset = e.currentTarget.dataset, index = dataset.index, rindex = dataset.rindex, needmany = dataset.needmany, rightstype = dataset.rightstype, now = that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.RightsType == rightstype }), other = that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.RightsType != rightstype }), nowSelect = that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.RightsType == rightstype && i.CheckedM }), disabled = dataset.disabled

    if (disabled) {
      return;
    }
    if (other.length > 0) {
      if (nowSelect.length == 0 || nowSelect.length == 1) {
        other.forEach((item, i) => {
          item.Dis = !that.data.RightsRuleModelList[index].RightsList[rindex].CheckedM
        })
        that.data.RightsRuleModelList[index].RightsList[rindex].CheckedM = !that.data.RightsRuleModelList[index].RightsList[rindex].CheckedM
        that.setData({
          [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList,
        })
        return;
      }
    }
    that.setData({
      [`RightsRuleModelList[${index}].RightsList[${rindex}].CheckedM`]: !that.data.RightsRuleModelList[index].RightsList[rindex].CheckedM
    })
  },
  tapItem(e) {
    console.log(e);
    let type = e.currentTarget.dataset.type, that = this, disabled = e.currentTarget.dataset.disabled, itemindex = e.currentTarget.dataset.itemindex, isDiscount = (!that.data.RightsRuleModelList[itemindex].Checked && that.data.needPay == 0 && !that.data.discountClick)
    if (disabled || isDiscount) {
      if (isDiscount) {
        that.showDiscount();
      }
      return;
    }

    if (type == 0) {
      that.setData({
        [`RightsRuleModelList[${itemindex}].Checked`]: !that.data.RightsRuleModelList[itemindex].Checked
      })
      that.RefreshPrice();
    } else {
      that.setData({
        istype: type
      })
    }

  },
  tapCancel(e) {
    let that = this, dataset = e.currentTarget.dataset, type = dataset.type, index = dataset.index, opt = {
      istype: 0
    };
    if (type == 2) {//多选
      that.data.RightsRuleModelList[index].RightsList.forEach((item, i) => {
        item.CheckedM = item.Checked;
      })
      that.setData({
        istype: 0,
        [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList
      })
      return
    }
    that.setData(opt)
  },
  couponConfirm(e) { //暂只支持券
    let that = this, dataset = e.currentTarget.dataset, index = dataset.index, needmany = dataset.needmany;
    let filterRes = that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.CheckedM }), fLen = filterRes.length, filterDH = that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.CheckedM && i.RightsType == 2 }), filterDH_len = filterDH.length;
    if (filterDH_len > 0 && needmany > 1 && filterDH_len % needmany != 0) {
      that.data.RightsRuleModelList[index].RightsList.filter(function (i) { return i.CheckedM && !i.Checked }).forEach((item, j) => {
        item.CheckedM = false;
      })
      that.setData({
        [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList,
        isShow: true,
        isShowTitle: true,
        content: `${that.data._seatInfo.length}张电影票需要${needmany * that.data._seatInfo.length}张电影抵扣券进行抵扣`,
        cTitle: '选中的券张数有误'
      })
      return;
    }
    that.data.RightsRuleModelList[index].RightsList.forEach((item, i) => {
      item.Checked = item.CheckedM;
    })

    this.setData({
      istype: 0,
      [`RightsRuleModelList[${index}].RightsList`]: that.data.RightsRuleModelList[index].RightsList,
      [`RightsRuleModelList[${index}].Checked`]: filterRes.length > 0
    });
    that.RefreshPrice();
  },
  confirmCallBack(e) {
    const { ctype } = e.currentTarget.dataset;
    if (ctype == 1) {
      wx.navigateBack({
        delta: 1
      })
    } else if (ctype == 2) {
      //关闭窗口
      this.setData({
        isShow: false,
      })
    } else if (ctype == 3) {
      // 价格变动
      this.setData({
        priceDesc: '-',
        needPay: '-',
        freeAmount: 0,
        isShow: false,
        disabledbtn: true
      })
      this.data.discountClick = false
      this.getFilmInfo()

    } else {
      this.setData({
        priceDesc: util.signFigures(this.getPayPrice()),
        needPay: util.signFigures(this.getPayPrice()),
        freeAmount: 0,
        isShow: false,
      })
      this.getDiscount();
    }
  },
  cancelCallBack(e) {
    this.setData({
      isShow: false
    })
  },
  showDiscount: function () {
    let that = this;
    that.setData({
      isShow: true,
      isShowTitle: true,
      cTitle: "提示",
      content: "当前选择的优惠内容已足够抵扣电影费，不必再选择额外的优惠",
      bttype: 1,
      confirmText: '确认',
      cType: 2
    });
    that.data.discountClick = true;
  },
}))
