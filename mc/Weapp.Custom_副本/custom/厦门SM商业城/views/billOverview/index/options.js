export const  payloadImages = {
  pageBg: 'https://i1.mallcoo.cn/sp_mall/7at3yea1-35a6-4fd7-af21-9d40ab64cae4.png',
  overview1: 'https://i1.mallcoo.cn/sp_mall/7et26498-7416-4032-af04-b45eb398a11e.png',
  overview2: 'https://i1.mallcoo.cn/sp_mall/78t9622d-bce2-4dcc-aa0e-eb4e8a0f98ea.png',
  overview3: 'https://i1.mallcoo.cn/sp_mall/71te6579-bad0-4c2e-ad89-d6abbc5a6c79.png',
  overview4: 'https://i1.mallcoo.cn/sp_mall/78tfu3f7-8125-4238-9de6-581cc20a0ad3.png',
  overview5: 'https://i1.mallcoo.cn/sp_mall/78td6207-233e-460f-8caa-4a46b4bbc9c6.png',
  overview6: 'https://i1.mallcoo.cn/sp_mall/70t96f4f-4f95-48e7-8706-bbf1b8cf4b95.png',
  overview7: 'https://i1.mallcoo.cn/sp_mall/75tetd1c-7aa1-411e-96a0-16d5c5061b59.png',
}

export const overviewResult = {
  5: 'https://i1.mallcoo.cn/sp_mall/7atf756e-839b-4cd7-abb5-a72f02d75990.png',
  4: 'https://i1.mallcoo.cn/sp_mall/7bt97fe8-9bc6-4942-b82b-c71f77fa2705.png',
  1: 'https://i1.mallcoo.cn/sp_mall/7at676f7-83dc-4ac2-aabe-41834069c81a.png',
  2: 'https://i1.mallcoo.cn/sp_mall/7bt779a6-02c3-4273-8914-0539e1e0a88c.png',
  3: 'https://i1.mallcoo.cn/sp_mall/7etb7ef0-8c2d-4ceb-829e-a002d5a982e3.png',
}



export const images = {
  musicOpenBg: 'https://i1.mallcoo.cn/sp_mall/75ta6270-e428-4ab6-8417-92e27a2a5661.png',
  musicCloseBg: 'https://i1.mallcoo.cn/sp_mall/7et76d82-8e8e-46cd-ba6e-47b286d9b1e5.png',
  radio1: 'https://i1.mallcoo.cn/sp_mall/7bt96af6-7a0a-49c9-a888-a03153bd5b83.png',
  radio0: 'https://i1.mallcoo.cn/sp_mall/71t7659f-1d13-4dfa-adbc-07beb4312700.png',
}

export const commercialConfig = {
  '服饰': {
    icon: 'https://i1.mallcoo.cn/sp_mall/7et8y3a0-08a4-4db5-8710-9e0abbc1b3b6.png',
    pre: '服饰消费',
    next: '次，和百变自己贴贴',
  },
  '餐饮': {
    icon: 'https://i1.mallcoo.cn/sp_mall/74te7546-f44a-44be-a196-c2d901cb0801.png',
    pre: ' 和美滋美味贴贴了',
    next: '次',
  },
  '美妆':{
    icon:  'https://i1.mallcoo.cn/sp_mall/76t97c71-4b9d-4202-b0f3-219e78b15d73.png',
    pre: ' 购买了',
    next: '次美妆产品',
    sub: '天天和变美贴贴',
  },
  '生活居家': {
    icon: 'https://i1.mallcoo.cn/sp_mall/73tdy64f-7356-47fd-9405-c7b71432dbdc.png',
    pre: ' 和美好的家居生活贴贴了',
    next: '次',
  },
  '儿童': {
    icon: 'https://i1.mallcoo.cn/sp_mall/79t470c6-7367-4647-9c87-3d328fbfd8b8.png',
    pre: '去了',
    next: '次儿童用品店',
    sub: '偷偷和童心贴贴',
  },
  '配套服务': {
    icon: 'https://i1.mallcoo.cn/sp_mall/79tc7e25-6ddc-4d11-87a6-99d569dee0d3.png',
    pre: '享受了',
    next: '次贴心服务，和好生活贴贴',
  },
}

export  function preloadImage (url) {
  return new Promise((resolve) => {
    wx.downloadFile ({
      url: url,
      success: (res) => {
        if (res.statusCode === 200) {
          resolve(res.tempFilePath)
        } else {
          resolve(url)
        }
      },
      fail: () => {
        resolve(url)
      },
    })
  })
}
