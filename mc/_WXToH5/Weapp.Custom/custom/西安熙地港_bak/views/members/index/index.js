const app = getApp();
const common = require('../../../utils/common.js');
const master = require('../../../utils/app/master.js');
let { domain } = app.globalData;

Page(master.build({

  data: {
    cjpprcurrent: 0
  },
  onLoad() {
    this.getList();
  },
  onShareAppMessage: function () {
    return {
      title: this.data.Title,
      path: this.shareUrl,
    }
  },
  getList() {
    let data = { MallID: getApp().globalData.mallId };

    common.invokeAPI(domain + "api/custom/XTD/GetMemberDayPage", data, {
      successCallback: (res) => {
        if (res && res.m == 1) {
          let { HeadPicture, _CurrentTime, _EndTime, TemplateCode, Title, PageContent, SeckillGift, SuperBrand, ExcellentValue, Recommendeds = [], } = res.d,
            statustxt = "",
            isActivityEnd = _CurrentTime > _EndTime ? true : false,
            isHasEnd = false;
          HeadPicture = common.formatImgUrl(HeadPicture, 750, 0, 3, 100, '_raw');
          PageContent = JSON.parse(PageContent);

          PageContent.forEach((item) => {
            switch (item.key) {
              case '1':
                //积分秒杀
                SeckillGift = item.Content;
                SeckillGift.Gifts.forEach((item) => {
                  item.Photo = common.formatImgUrl(item.Photo);
                  item.Url = `${domain}a/gift/${getApp().globalData.mallId}/detail?gid=${item.ID}`

                  if (_CurrentTime < item._ExchangeStartTime) {
                    isHasEnd = false;
                    statustxt = "即将开始";
                    item.Time = common.dateFormat(new Date(item._ExchangeStartTime), 'M月dd日 HH:mm');

                  } else if (_CurrentTime > item._ExchangeStartTime && _CurrentTime < item._ExchangeEndTime) {
                    isHasEnd = false;
                    statustxt = "秒杀中";

                  } else {
                    isHasEnd = true;
                    statustxt = "已结束";
                  }

                  if (!item.StockCount) {
                    isHasEnd = false;
                    statustxt = "已抢光";
                  }

                  item.IsHasEnd = isHasEnd;
                  item.StatusTxt = statustxt;
                });
                break;
              case '2':
                //超级品牌日
                SuperBrand = item.Content;
                SuperBrand.Brands.forEach((item) => {
                  item.BrandPicture = common.formatImgUrl(item.BrandPicture, 750, 380, 3, 100, '_raw');
                  item.Gifts.splice(2);
                  item.Gifts.forEach((gift) => {
                    gift.Photo = common.formatImgUrl(gift.Photo);
                    gift.Url = `${domain}a/gift/${getApp().globalData.mallId}/detail?gid=${gift.ID}`
                  })
                });
                break;
              case '3':
                //超值兑礼
                ExcellentValue = item.Content;
                ExcellentValue.Gifts.forEach((item) => {
                  item.Photo = common.formatImgUrl(item.Photo);
                  item.Url = `${domain}a/gift/${getApp().globalData.mallId}/detail?gid=${item.ID}`
                });
                break;
              case '4':
                item.Content.Picture = common.formatImgUrl(item.Content.Picture, 750, 0, 3, 100, '_raw');
                break;
            }
          });

          let result = { ...res.d, HeadPicture };
          this.setData({
            isActivityEnd,
            ...result,
            PageContent
          }, () => {
            wx.createSelectorQuery().selectAll('.cjppr-line').boundingClientRect().exec((res) => {
              let scrollArr = res[0];
              scrollArr.forEach((item) => {
                item.left -= 10;
                item.right -= 10
              });
              this.setData({
                scrollArr
              });
            })
          });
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
  //超级品牌滚动
  scrollHandle(event) {
    let { scrollArr } = this.data,
      { scrollLeft } = event.detail,
      cjpprcurrent = scrollArr.findIndex((item) => {
        return scrollLeft >= item.left - 90 && scrollLeft <= item.right - 90
      });

    this.setData({
      cjpprcurrent
    });

  },
  goBack() {
    if (getCurrentPages().length == 1) { //说明当前是第一页
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    } else {
      wx.navigateBack()
    }
  }
}))