import commonBehavior from '../commonBehavior.js'
import { getChosenProductList, getExpandForList } from '../../apis/common.js'
const common = require('../../../utils/common.js')

Component({
  behaviors: [commonBehavior],
  properties: {
  },
  data: {
    recommendList: [],
  },
  ready() {
    this.getRecommendData();
  },
  methods: {
    // 获取精品推荐数据
    getRecommendData() {
      const params = {
        MallId: getApp().globalData.mallId,
        PageIndex: 1,
        PageSize: 10
      }
      getChosenProductList(params).then(res => {
        if (res != null && res.d != null) {
          const ProductIds = [];
          res.d.map((item) => {
            ProductIds.push(item.ItemID);
            item.Photo = common.formatImgUrl(item.Photo, 216, 176);
          });
          this.getRecommendTag(ProductIds);
          this.setData({
            recommendList: res.d
          })
        }
      }).catch(err => {
        console.error('getRecommendData error', err);
      })
    },

    getRecommendTag(ProductIds) {
      const params = {
        MallId: getApp().globalData.mallId,
        ProductIds,
      }
      getExpandForList(params).then(res => {
        if (res != null && res.d != null) {
          const result = res.d;
          const updatedRecommendList = this.data.recommendList.map(recommendItem => {
            const priceItem = result.ProductPriceList?.find(
              priceItem => priceItem.ProductId === recommendItem.ItemID
            );
            return {
              ...recommendItem,
              PromotionTypeList: priceItem?.PromotionTypeList || []
            };
          });
          this.setData({
            recommendList: updatedRecommendList
          });
        }
      }).catch(err => {
        console.error('getExpandForList error', err);
      })
    },
    gotoProductList() {
      // jumpType=1表示从首页精选推荐跳转到商品列表页(需要过滤出精选商品)
      const gotoUrl = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId +
        `/product/list_c?cateId=0&jumpType=1`
      common.goRoutePage(gotoUrl);
    },
    gotoProductDetail(e) {
      const { item, index } = e.currentTarget.dataset;
      const gotoUrl = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId +
        `/product/detail?id=${item.ItemID}`;
      common.goRoutePage(gotoUrl)
    },
  },
})