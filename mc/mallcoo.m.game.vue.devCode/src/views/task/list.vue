<template>
    <div class="main">
        <list :obj='item' v-for="item in list" :key="item.LotteryID" />
        <!-- 底部固底 -->
        <div class="fix-bottom">
            <div class="left active">
                <div><span class="iconfont font40">&#xe632;</span></div>
                <div>活动列表</div>
            </div>
            <div class="right unactive" @click="gotoPage"><span class="iconfont font40">&#xe605;</span>抽奖记录</div>
        </div>
    </div>
</template>

<script>
import scroll from '@/utils/scroll.js'
import list from './components/list'
import jsCookie from 'js-cookie'
const wx = require('weixin-js-sdk')

export default {
    data() {
        return {
            PageIndex: 1,
            list: []
        }
    },
    computed: {
      
    },
    components: {
        // mcRule,
        list
    },

    created() {
        this.routeObj = this.$route.query
        this.list = []
        this.getList()
    },
    mounted() {
        scroll.apply(this)
        this.getConfig()
    },
    destroyed() {
        window.onscroll = null
    },

    methods: {
        getList() {
            this.loading = this.$loading()
            let data = {
                MallID: this.routeObj.mallId,
                LotteryType: 10,
                PageIndex: this.PageIndex,
                PageSize: 10,
                UserId: this.getUid()
            }

            this.$http({
                url: '/api/fun/Lottery/V1/Mission/GetMissionList',
                data
            }).then(res => {
                this.loadingClose()
                if(res.d) {
                    this.list = [...this.list, ...res.d]
                }
            }).catch(() => {
                this.loadingClose()
            })
        },
        getConfig() {
            let obj = this.$route.query
            let data = {
                MallID: obj.mallId,
                LotteryType: 10
            }
            
            this.$http({
                url: '/api/fun/Lottery/V1/Common/GetLotteryGlobalConfig',
                data
            }).then(res => {
                if(res && res.d) {
                    // this.ruleContent = res.d.Content
                    this.shareData = res.d
                    this.shareData.gameName = 'tasklist'
                    document.title = res.d.Title
                    // this.swiperArr = res.d.Banners
                    // this.btnImg = res.d.RuleButtonPhoto
                    this.share()
                }
            })
        },
        onReachBottom() {
            this.PageIndex++
            this.getList()
        },
        loadingClose() {
            document.querySelector('.alert') && document.querySelector('.alert').remove()
        },
        //去抽奖页面
        gotoPage() {
            this.$router.replace({
                path: '/taskprizelist',
                query: this.$route.query
            })
            // if(this.$store.state.app == 'alipay') {
            //     my.navigateTo({
            //         path: '/v/home/index/index'
            //     })
            // }

        }
    }
}
</script>

<style lang='scss'>
@import '@/assets/scss/task';
@import '@/assets/scss/index';
body{
    padding-bottom: 1.15rem;
}

</style>