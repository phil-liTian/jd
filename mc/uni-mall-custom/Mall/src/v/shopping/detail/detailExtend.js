import axios from '../../../libs/utils/util/request'

async function shareBtnClickEvent(postData) {
  const res = await axios({ url: `api/shopping/product/share?_mid=${postData.MallId}`, data: postData })
  if (res.m === 1) {
    //console.log('ddd');
  }
} //浏览了分享连接地址后调用接口统计

async function shareURLBrowseEvent(postData) {
  const newPostData = {
    MallId: postData.MallId,
    ShopId: postData.ShopId,
    ProductId: postData.id,
    PropertyValueIds: postData.PropertyValueIds,
    ShareSource: postData.ShareSource,
    ShareUserNo: postData.shareNO,
  }
  const res = await axios({ url: `api/shopping/product/browse?_mid=${newPostData.MallId}`, data: newPostData })
  if (res.m === 1) {
    //console.log('ddd');
  }
}

export default {
  shareBtnClickEvent,
  shareURLBrowseEvent,
}
