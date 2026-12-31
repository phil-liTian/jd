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
    _sid: 0,
    _cid: 0,
    //restrictions: -1,//本场次最多允许售卖的座位数量
    filmDateStr: '',
    filmName: '',
    hallName: '',
    shopName: '',
    maxUsableBonus: -1,

    seatGroup: {}, //后端返回的座位数据
    seatType: ['可选', '已选', '已售', '情侣座'], //可选座位类型
    seatWidth: 42, //座位宽
    seatHeight: 42, //座位高
    seatMargin: 10, //座位之间的边距
    seatData: [], //处理过的座位数据
    selectSeatData: [], //选择的座位数据
    price: 0, //票单价
    scale: 1, //放缩比例
    maxSelectNum: -1,  //最大选座数
    payText: '请先选座', //支付文案提示
    fixbBtnHeight: 0, //座位区域距离底部按钮的距离
    scrollLeft: 0, //顶部厅跟随座位区域偏移距离
    scrollTop: 0, //每次刷新数据后，滚动条回到顶部 0
    moveBodyTop: '',
    scrollRefresh: 0, //滚动条手动刷新中间量
    isSupportArea: false,
    areaList: [],
    pageBottom: '',
    pageTop: '',
    top: '',

    isShow: false,
    cTitle: '',
    isShowTitle: false,
    cBtnCancel: '取消',
    cBtnCon: '确定',
    content: '',
    btnType: 1,
    ctype: 0
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) { },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let that = this;
    that.setData({
      _sid: that.options.SID || 0,
      _cid: that.options.CID || 0,
      _showid: decodeURIComponent(that.options.ShowID || 0),
      _fid: that.options.FID || 0,
      pageTitle: decodeURIComponent(that.options.title || ''),
      payText: '请先选座',
    })

    that.getSeat();
    //this.getData(6,6)
  },
  getSeat() {
    let that = this, postData = {
      MallID: getApp().globalData.mallId,
      CinemaID: that.data._cid,
      FilmID: that.data._fid,
      PlayID: that.data._showid
    };
    common.invokeAPI(`${util.constObject().apiDomain}Cinema/GetSeatList`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          let data = res.d;
          let areaList = [];
          if (data == null || data.seats == null || data.seats.length == 0) {
            that.setData({
              isShow: true,
              content: '座位数据延迟，请再次刷新尝试',
              ctype: 0
            })
            return;
          }

          if (data.IsSupportArea) {
            that.setData({
              isShow: true,
              content: `当前场次支持分区定价，请选择对应座位`,
              ctype: 3
            })
            areaList = that.formateAreaPrice(data.AreaPrice)
          }

          // let showTime = data.FilmShowTime || '';
          // if (showTime != '' && !util.isToday(showTime)) {
          //   showTime = showTime.replace(new RegExp('-', 'g'), '/');
          //   that.setData({
          //     isShow: true,
          //     content: `您选择的是${new Date(showTime).getMonth() + 1}月${new Date(showTime).getDate()}日的场次呦`,
          //     ctype: 1
          //   })
          // }

          that.data.maxUsableBonus = data.MaxUsableBonus;
          that.data.maxColNo = (data.MaxColNo || 0) - 0;
          that.data.maxRowNo = (data.MaxRowNo || 0) - 0;
          that.setData({
            areaList,
            isSupportArea: data.IsSupportArea,
            maxSelectNum: data.restrictions,
            filmDateStr: data.FilmDateStr || '',
            filmName: data.FilmName || '',
            hallName: data.HallName || '',
            shopName: data.ShopName || '',
            showVersionType: data.ShowVersionType || '',
            price: +data.SettlePrice || 0,
          }, () => {
            that.distanceTop(() => {
              that.getData(that.data.maxRowNo, that.data.maxColNo, data.seats)
            })
          });
        }
      },
      errorCallback: function (res) {
        if (res != null && res.errMsg != null && res.errMsg != '' && res.errMsg.indexOf('request:fail') > -1) {
          that.setData({
            isShow: true,
            content: `啊哦，没有网络呦`,
            ctype: 2
          })
        }
      }
    })

  },
  // 格式化分区金额
  formateAreaPrice(areaPrice) {
    const aSeatClass = ['s_a1', 's_a2', 's_a3', 's_a4', 's_a5']
    const pairs = areaPrice.split(';')
    const result = pairs.map((item) => {
      const [areaStr, priceStr] = item.split(',')
      const areaId = areaStr.split(':')[1]
      const price = priceStr.split(':')[1]
      return { areaId, price: +price };
    }).sort((a, b) => a.price - b.price)
    result.forEach((item, index) => {
      item.className = aSeatClass[index]
    })
    return result
  },
  //模拟随机生成座位状态
  randomStatus() {
    let status = [0, 1]
    let i = Math.floor(Math.random() * (2 - 0)) + 0 // 0 1
    return status[i]
  },

  getData(rowsC, colsC, dataI) {
    let seatNo = [], that = this
    let id = 0
    let rows = rowsC,
      cols = colsC, seatData = dataI || [];

    let data = {
      // isgewara: 1,
      // smc: 0,
      // x: cols,
      // y: rows,
      // c: 4,
      // cid: 'VS121024',
      // partnerType: 4,
      // m: 1,
      d: seatData, //seatNo,
      //e: null,
    }

    wx.showLoading({
      title: '加载中',
      mask: true
    });

    this.data.seatGroup = data;
    this.data.rowsMax = rows;
    this.data.colsMax = cols;

    this.formatData()
    this.scrollLeft()
    this.distanceBottom()

    wx.hideLoading();
  },

  //处理数据
  formatData() {

    let arr = [], that = this, result = []
    let data = this.data.seatGroup.d, rowsMax = that.data.rowsMax, colsMax = that.data.colsMax;

    for (let row = 1; row <= rowsMax; row++) {
      let rowsRes = [], rowsData = data.filter(item2 => {
        return item2.rowNo == row + ''
      })
      for (let c = 1; c <= colsMax; c++) {
        let item = rowsData.filter(item2 => {
          return item2.columnNo == c + ''
        })
        if (item.length > 0) {//statusClass：当前状态，cindex：当前列，先用于删除使用

          // if (c - 1 == 11 || c - 1 == 12){
          //   item[0].status = 'LK';
          //   item[0].lovestatus = (c - 1 == 11 ? '1' : '2'); 
          // }
          let statusClass = '';
          const areaSeat = that.data.areaList.find(sitem => sitem.areaId == item[0].areaId)
          if (areaSeat) {
            statusClass = areaSeat.className
          }
          if (item[0].status == 'LK') {
            switch (item[0].lovestatus) {
              case '0':
                statusClass = 's_disable';
                break;
              case '1':
                statusClass = 's_lover_left_disable';
                break;
              case '2':
                statusClass = 's_lover_right_disable';
                break;
            }
          }
          item[0]['statusClass'] = statusClass;
          item[0]['cindex'] = c - 1;
          rowsRes.push(item[0])
        } else {
          rowsRes.push({
            seatId: "",
            rowNo: row + '',
            columnNo: c + '',
            statusClass: 's_null',
            cindex: c - 1
          })
        }
      }

      // rowsRes[11]['lovestatus'] = 1;
      // rowsRes[12]['lovestatus'] = 2;
      // rowsRes[8]['lovestatus'] = 1;
      // rowsRes[9]['lovestatus'] = 2;

      result.push({
        rowsData: rowsRes
      })
    }

    console.log('resultresultresultresultresult', result);

    this.setData({
      seatData: result,
      selectSeatData: [],
      scrollTop: 0,
    })
  },

  //初次进来向左偏移距离
  scrollLeft() {
    wx.createSelectorQuery()
      .select('#scrollID')
      .boundingClientRect()
      .exec(res => {
        if (res[0] == null) return
        let r = res[0].width - getApp().globalData.windowWidth
        if (r > 0) {
          this.setData({
            scrollLeft: r / 2,
          })
        }
      })
  },

  //获取水平方向滚动位置
  getScrollPosition(e) {
    this.setData({
      scrollRefresh: e.detail.scrollLeft,
    })
    // this.getTitlePosition(e)
    this.getLinePosition();
  },

  //计算左侧行号位置
  getLinePosition() {
    wx
      .createSelectorQuery()
      .select('#moveBody')
      .boundingClientRect()
      .exec((res) => {
        if (res[0] == null) return
        this.data.moveBodyTop = res[0].top
        wx.createSelectorQuery()
          .select("#scrollID")
          .boundingClientRect()
          .exec(res => {
            if (res[0] == null) return
            this.setData({
              top: res[0].top - this.data.moveBodyTop
            });
          });
      })
  },

  //解决切换座位时无法实时重绘页面的bug
  repairDedraw() {
    this.setData({
      scrollLeft: this.data.scrollRefresh - 0.01,
    })
    setTimeout(() => {
      this.setData({
        scrollLeft: this.data.scrollRefresh + 0.01,
      })
    }, 1e-20)
  },

  //监听顶部距离
  distanceTop(cb) {
    wx.createSelectorQuery()
      .select('#pageHeader')
      .boundingClientRect()
      .exec(res => {
        if (res[0] != null) {
          this.setData({
            pageTop: res[0].height,
          })
        }
        cb()
      })
  },

  //监听底部距离
  distanceBottom() {
    wx.createSelectorQuery()
      .select('#fixbBtn')
      .boundingClientRect()
      .exec(res => {
        if (res[0] == null) return
        this.setData({
          fixbBtnHeight: res[0].height,
        })

        wx.createSelectorQuery()
          .select('#fixbFooter')
          .boundingClientRect()
          .exec(res2 => {
            if (res2[0] == null) return
            this.setData({
              pageBottom: res2[0].height,
            })
          })
      })
  },

  // 计算金额${this.data.maxUsableBonus * len}积分+
  calcPrice() {
    const totalPrice = this.data.selectSeatData.reduce((prev, cur) => prev + cur.price, 0)
    let len = this.data.selectSeatData.length, msg = `${util.signFigures(totalPrice)}元确认选座`
    this.setData({
      payText: (len == 0) ? '请先选座' : `${msg}`,
    })
  },

  //切换所选座位状态
  changeSeatStatus(ids, rowsData, rows) {
    let idSelect = ids || [];
    idSelect.forEach((item, index) => {
      let statusClass = '';//lovestatus，添加的时候传入对应0,1,2；删除的时候传入-1
      const areaSeat = this.data.areaList.find(sitem => sitem.areaId == item.areaId)
      if (areaSeat) {
        statusClass = areaSeat.className
      }
      switch (item.lovestatus) {
        case 0:
          statusClass = 's_lock';
          break;
        case 1:
          statusClass = 's_lover_left';
          break;
        case 2:
          statusClass = 's_lover_right';
          break;
      }
      this.setData(
        {
          ['seatData[' + rows + '].rowsData[' + item.rowindex + '].statusClass']: (statusClass || ''),
          ['seatData[' + rows + '].rowsData[' + item.rowindex + '].status']: item.status,
        },
        function () {
          this.repairDedraw()
        }
      )
    });
    // rowsData.forEach((item, index) => {
    //   if (idSelect.length > 0 && idSelect.indexOf(item.seatId) > -1) {
    //     this.setData(
    //       {
    //         ['seatData[' + rows + '].rowsData[' + index + '].statusClass']: (statusClass || ''),
    //         ['seatData[' + rows + '].rowsData[' + index + '].status']: status,
    //       },
    //       function() {
    //         this.repairDedraw()
    //       }
    //     )
    //   }
    // })
  },

  // 删除选中座位数据
  delSelectSeat(e) {
    let dataset = e.currentTarget.dataset,
      i = dataset.index,
      id = dataset.id,
      areaId = dataset.areaid,
      rows = dataset.rows - 1,
      cindex = dataset.cindex,
      lovestatus = dataset.lovestatus - 0,
      ids = []

    let selectSeatData = this.data.selectSeatData,
      rowsData = this.data.seatData[rows].rowsData

    ids.push({
      id: id,
      areaId: areaId,
      lovestatus: -1,
      rowindex: cindex,
      status: 'N'
    });
    let num = 1;
    if (lovestatus == 1 || lovestatus == 2) {
      num = 2;
      let newI = (lovestatus == 1 ? cindex + 1 : cindex - 1), itemO = rowsData[newI];
      ids.push({
        id: itemO.seatId,
        areaId: itemO.areaId,
        lovestatus: -1,
        rowindex: newI,
        status: 'N'
      });
      i = (lovestatus == 1 ? i : i - 1)
    }
    selectSeatData.splice(i, num)
    this.setData({
      selectSeatData,
    })

    this.changeSeatStatus(ids, rowsData, rows)

    if (selectSeatData.length == 0) {
      this.distanceBottom()
    }

    this.calcPrice()
  },

  // 点击选择座位数据,status ('LK'锁定【s_disable】,'N'可售【】,'NC'可售一点【s_lock】,情侣座（s_lover，s_lover_left，s_lover_left_disable）)
  seatTap(e) {
    let dataset = e.currentTarget.dataset,
      status = dataset.status,
      id = dataset.id,
      rows = dataset.rows - 1,
      lovestatus = dataset.lovestatus - 0

    let selectSeatData = this.data.selectSeatData,
      rowsData = this.data.seatData[rows].rowsData,
      maxSelectNum = this.data.maxSelectNum

    if (status == 'LK') return

    if (status == 'N' && (selectSeatData.length == maxSelectNum || (selectSeatData.length == maxSelectNum - 1 && lovestatus != 0))) {
      let msg = selectSeatData.length == maxSelectNum ? `最多可选${maxSelectNum}个座位` : `您当前选择的是情侣座，最多可选${maxSelectNum}个座位`;
      wx.showToast({
        title: `${msg}`,
        icon: 'none',
        duration: 2000,
      })
      return
    }

    let ids = [], nowIndex = -1, nowData = [];
    if (status == 'N') {
      rowsData.forEach((item, index) => {

        if (item.seatId == id) {
          nowIndex = index;
          ids.push({
            id: id,
            areaId: item.areaId,
            lovestatus: item.lovestatus - 0,
            rowindex: index,
            status: 'NC'
          });
          let len = nowData.filter(nItem => nItem.id == item.seatId).length
          if (len == 0) {
            nowData.push(item)
          }
        }
      })

      if (lovestatus == 1 || lovestatus == 2) {
        let newI = (lovestatus == 1 ? nowIndex + 1 : nowIndex - 1), itemO = rowsData[newI];
        ids.push({
          id: itemO.seatId,
          areaId: itemO.areaId,
          lovestatus: itemO.lovestatus - 0,
          rowindex: newI,
          status: 'NC'
        });
        itemO.lovestatus = itemO.lovestatus - 0;
        if (lovestatus == 1) {
          let len = nowData.filter(nItem => nItem.id == itemO.seatId).length
          if (len == 0) {
            nowData.push(itemO)
          }
        } else if (lovestatus == 2) {
          nowData.unshift(itemO)
        }
      }

      nowData.forEach(item => {
        item.price = this.data.price
        if (this.data.isSupportArea) {
          const areaSeat = this.data.areaList.find(item2 => item2.areaId == item.areaId)
          if (areaSeat) {
            item.price = areaSeat.price
          }
        }
      })

      this.setData({
        selectSeatData: this.data.selectSeatData.concat(nowData)
      })

      this.changeSeatStatus(ids, rowsData, rows)
    } else if (status == 'NC') {
      let dIndex = -1, dNum = 1;
      selectSeatData.forEach((item, index) => {
        if (item.seatId == id) {

          ids.push({
            id: id,
            areaId: item.areaId,
            lovestatus: -1,
            rowindex: item.cindex,
            status: 'N'
          });
          nowIndex = item.cindex;
          dIndex = index;
          //selectSeatData.splice(index, 1)
        }
      })

      if (lovestatus == 1 || lovestatus == 2) {
        dNum = 2;
        let newI = (lovestatus == 1 ? nowIndex + 1 : nowIndex - 1), itemO = rowsData[newI];
        ids.push({
          id: itemO.seatId,
          areaId: itemO.areaId,
          lovestatus: -1,
          rowindex: itemO.cindex,
          status: 'N'
        });
        dIndex = (lovestatus == 1 ? dIndex : dIndex - 1)
        //selectSeatData.splice(newI, 1)
      }
      selectSeatData.splice(dIndex, dNum)
      this.setData({
        selectSeatData,
      })
      this.changeSeatStatus(ids, rowsData, rows)
    }
    this.calcPrice()
    this.distanceBottom()

  },
  isBound(rowNo, columnNo) {
    let that = this, seatData = that.data.seatData || [];
    let r1 = seatData[rowNo].rowsData[columnNo + 1] || { seatId: "" };
    let r2 = seatData[rowNo].rowsData[columnNo + 2] || { seatId: "" };
    let l1 = seatData[rowNo].rowsData[columnNo - 1] || { seatId: "" };
    let l2 = seatData[rowNo].rowsData[columnNo - 2] || { seatId: "" };
    let rb = r1.seatId != "" && (r1.status != 'LK' && r1.status != 'NC') && (r2.seatId == "" || (r2.seatId != '' && (r2.status == 'LK' || r2.status == 'NC')));
    let lb = l1.seatId != "" && (l1.status != 'LK' && l1.status != 'NC') && (l2.seatId == "" || (l2.seatId != '' && (l2.status == 'LK' && l2.status == 'NC')));
    return rb || lb;
  },
  isGap(selected) {
    let that = this, picked = selected || [], len = picked.length, handledArr = [], seatData = that.data.seatData || [];
    for (let i = 0; i < len; i++) {
      var item = picked[i];
      if (handledArr.indexOf(item.rowNo) > -1) {
        continue;
      }
      let rowArr = picked.filter(x => x.rowNo == item.rowNo);
      if (rowArr.length > 1) {
        let tempArr = rowArr.map(x => x.columnNo - 0).sort((a, b) => {
          return a - b
        });
        for (let j = 0, tLen = tempArr.length - 1; j < tLen; j++) {
          if (Math.abs(tempArr[j] - tempArr[j + 1]) == 2) {
            let columnNo = tempArr[j] > tempArr[j + 1] ? tempArr[j] - 2 : tempArr[j] - 0;
            let tem = seatData[item.rowNo - 1];
            let r1 = seatData[item.rowNo - 1].rowsData[columnNo] || { seatId: "" };
            if (r1.seatId != '' && r1.status != 'LK') {
              return true;
            }
          }
        }
      }
      handledArr.push(item.rowNo);
    }
    return false;
  },
  submitData(e) {
    let that = this, selected = that.data.selectSeatData || [];
    if (selected.length == 0) {
      wx.showToast({
        title: `请先选座`,
        icon: 'none',
        duration: 2000,
      })
      return;
    }
    let picked = [], flag = false;
    flag = that.isGap(selected);
    if (!flag) {
      selected.forEach((item, index) => {
        if (flag) {
          return false;
        }
        let rowNo = item.rowNo - 1, columnNo = item.columnNo - 1;
        flag = that.isBound(rowNo, columnNo);
        if (!flag) {
          picked.push({
            desc: item.seatNo,
            id: item.seatId,
            areaId: item.areaId,
            price: +item.price,
          })
        }
      });
    }
    if (flag) {
      that.setData({
        isShow: true,
        content: `请不要在旁边留下单个座位呦`,
        ctype: 3
      })
      return;
    }

    let url = `${util.constObject().mDomain}home/orderpay?CID=${this.data._cid}&FID=${that.data._fid}&SID=${that.data._sid}&ShowID=${encodeURIComponent(that.data._showid)}&seat=${encodeURIComponent(JSON.stringify(picked))}`;
    util.newGoToPage(url)
  },
  confirmCallBack(e) {
    let that = this, dataset = e.currentTarget.dataset, ctype = dataset.ctype;
    that.setData({
      isShow: false,
      content: ''
    });
    switch (ctype) {
      case 0:
        wx.navigateBack({
          delta: 1
        })
        break;
      case 2:
        that.getSeat();
        break;
    }
  },
  cancelCallBack(e) {

  },
  onHide: function () {
    console.log("onhide");
  }
}))
