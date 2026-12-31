Component({
    data:{
        current:0
    },
    properties:{
        swiperInfo:{
            type:Object,
            value:{}
        }
    },
    methods:{
        onSwiperChange(e) {
            this.setData({
            current: e.detail.current
            });
        }
    }
})