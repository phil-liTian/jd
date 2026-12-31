
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
let floor = ''
let cateName = ''
let timer = null;
Page(
    master.build({
        data:{
            shopList:[],
            floorData:[],
            showFloor:false,
            showCate:false,
            floorName:'',
            categaryName:'',
            cateData:[],
            hasNextPage:false,
            ShopBannerList:[],
            paramsData:{
                BlockId:'', //街区id
                CategoryID:0, //业态id
                FloorID:null, //楼层id
                pageIndex:1,
                pageSize:20,
                Key:'',
                OrderField:1,
                MallID:getApp().globalData.mallId
            },
        },

        onLoad () {
            this.data.paramsData.BlockId = this.options.blockId || ''
            this.setData({
                paramsData: this.data.paramsData
            })
            this._getShopBanner()
            this._getBlockAndFloor()
            this._getCategory()
        },
        _getShopBanner () {
            const params = {
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/customv3/XTD/StyleInviteNew/GetInviteNewConfig`,params,{
                successCallback:res => {
                    const ShopBannerList = res.d.data?.ShopBannerList || [];
                    for (const item of ShopBannerList) {
                        item.picture = common.formatImgUrl(item.picture,683,387,1, 100, '_raw')
                    }
                    this.setData({
                        ShopBannerList
                    })
                }
            })
        },
        handleInput (e) {
            const {value} = e.detail;
            clearTimeout(timer);
            timer = setTimeout(() =>{
                this.search(value)
            },500)
        },
        search (value) {
            this._resetData()
            this.data.paramsData.Key = value;
            this.setData({
                paramsData:this.data.paramsData
            })
            this._getShopList()
        },
        chooseFloor () {
            const {showFloor} = this.data;
            this.setData({
                showCate:false,
                showFloor:!showFloor
            })
        },
        chooseCate () {
            const {showCate} = this.data;
            this.setData({
                showFloor:false,
                showCate:!showCate
            })
        },
        selectedCateMenu (e) {
            const {code,name} = e.currentTarget.dataset;
            this.data.paramsData.CategoryID = code
            cateName = name;
            this.setData({
                paramsData: this.data.paramsData
            })
        },
        searchByFloor (e) {
            const {floorid,name} = e.currentTarget.dataset;
            floor = name
            this.data.paramsData.FloorID = floorid
            this.setData({
                floorName: name,
                paramsData:this.data.paramsData
            })
        }, 
        closemask () {
            this.resetFloor()
            this.resetCate()
            this.setData({
                showFloor:false,
                showCate:false,
            })
        },
        resetFloor () {
            this.data.paramsData.FloorID = null
            floor=''
            this.setData({
                floorName:'',
                paramsData:this.data.paramsData
            })
        },
        confClick () {
            this._resetData()
            this.setData({
                floorName:floor,
                showFloor:false
            })
            this._getShopList()
        },
        resetCate () {
            this.data.paramsData.CategoryID = 0
            cateName=''
            
            this.setData({
                categaryName:'',
                paramsData:this.data.paramsData
            })
        },
        confCateClick () {
            this._resetData()
            this.setData({
                categaryName:cateName,
                showCate:false
            })
            this._getShopList()
        },
        // 获取业态
        _getCategory () {
            const params = {
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/home/shop/GetListMallCategory`,params,{
                successCallback:res => {
                    console.log('业态数据',res)
                    if (res == null || res.d == null) return;
                    var defCateUrl = "https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png";
                    if (!common.isNullOrEmpty(res.d.Icon)) {
                        defCateUrl = common.formatImgUrl(res.d.Icon, 60, 60, 2);
                    }
                    var result = res.d.List;
                    for (var i = 0; i < result.length; i++) {
                        result[i].imgURL = common.formatImgUrl(result[i].Icon, 60, 60, 2);
                    }
                    var defaultObj = {
                        "Code": 0,
                        "Name": "全部",
                        "imgURL": defCateUrl
                    }
                    result.unshift(defaultObj);
                    this.setData({
                        cateData: result,
                      })
                }
            })
        },
        // 获取街区 楼层数据
        _getBlockAndFloor() {
            const params = {
                MallID: getApp().globalData.mallId,
            }
            common.invokeAPI(`${getApp().globalData.domain}api/home/shop/GetBlockAndFloor`,params,{
                successCallback: res => {
                    console.log('街区数据',res);
                    const BlockList = res.d?.BlockList  //街区数据
                    const blockId = this.options.blockId;
                    const curBlock = BlockList.filter(ele => ele.ID == blockId)
                    if (curBlock.length > 0) {
                        const floorData = curBlock[0].FloorList
                        this.setData({
                            floorData
                        })
                    } else {
                        this.data.paramsData.BlockId = null
                        this.setData({
                            paramsData:this.data.paramsData
                        })
                    }
                    this._getShopList()
                }
            })
        },
      
        _resetData () {
            // https://m.mallcoo.cn/a/home/10764/shop/detail?id=1248889&t=Le%20Templer%20Luxx
            // https://m.mallcoo.cn/10764/shop/detail?id=1248889&t=Le%20Templer%20Luxx
            this.data.paramsData.pageIndex = 1
            this.setData({
                paramsData: this.data.paramsData,
                shopList:[]
            })
        },
        loadMore () {
            console.log('触底')
            const {hasNextPage} = this.data;
            if (hasNextPage) {
                this.data.paramsData.pageIndex++
                this._getShopList()
            }
        },
        _getShopList () {
            wx.showLoading({
                title:'加载中',
                mask:true
            })
            const params = this.data.paramsData
            common.invokeAPI(`${getApp().globalData.domain}api/home/shop/GetList`,params,{
                successCallback:res => {
                    wx.hideLoading()
                    console.log('商户数据',res)
                    const list = res.d.ShopList;
                    const {pageSize} = this.data.paramsData
                    if (list.length < pageSize) {
                        this.setData({
                            hasNextPage:false
                        })
                    } else {
                        this.setData({
                            hasNextPage:true
                        })
                    }
                    const shopList = [...this.data.shopList,...list]
                    for (const item of shopList) {
                       item.dataHref = getApp().globalData.domain +'a/home/'+ getApp().globalData.mallId+ '/shop/detail?id=' + item.ID + '&t=' + encodeURIComponent(item.Name);
                        if (item.Logo) {
                            item.Logo = common.formatImgUrl(item.Logo,312, 312)
                        } else {
                            item.Logo = 'https://res.mallcoo.net/custom_mini/10763/images/shop-default.png';
                        }
                        
                    }
                    this.setData({
                        shopList
                    })
                },
                errorCallback: () => {
                    wx.hideLoading()
                }
            })
        },
       
    })
)