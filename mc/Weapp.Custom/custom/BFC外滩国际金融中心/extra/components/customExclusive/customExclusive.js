const common = require('../../../utils/common.js')
Component({
    data:{
        // tabList:[''],
        currentIndex:0,
        title:{},
        // btnInfo:{},
    },
    properties:{
        tabList:{
            type:Object,
            value:{},
        },
        btnInfo:{
            type:Object,
            value:{},
        },
    },
    methods:{
        changeTab (e){
            const idx = e.currentTarget.dataset.idx
            this.setData({
                currentIndex:idx,
            })
        },
        goMore (){
            if(!this.data.btnInfo.url) return
            common.goRoutePage(this.data.btnInfo.url)
        },
        toPage(e){
            const url = e.currentTarget.dataset.url
            common.goRoutePage(url)
        },
    },
    lifetimes:{
        attached (){
            // this.getPageTemplate()
            // this.getUserTagList()
        },
    },
})