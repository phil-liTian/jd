Component({
    options: {
        multipleSlots: true // 在组件定义时的选项中启用多slot支持
    },
    properties:{
        showModal:{
            type:Boolean,
            value:false
        },
        modalType:{
            type:String,
            value:'message' // confirm
        },
        msg:{
            type:String,
            value:'添加成功'
        },
        time:{
            type:Number,
            value:2000
        },
        title:{
            type:String,
            value:''
        },
        subTitle:{
            type:String,
            value:''
        },
        bottomText:{ // 最下排的文字
            type:String,
            value:'' 
        },
        isAlert:{ // 是否是一个按钮
            type:Boolean,
            value:false
        }
    },
    data:{
        isAnimating:false
    },
    observers: {
        'showModal'(val) {
            if (val) {
                this.setData({ isAnimating: true });
                if (this.data.modalType === 'message') {
                    this.closeAnima(this.data.time).then(()=>{
                        this.setData({ showModal: false })
                        this.triggerEvent('cancel')
                    })
                }
            }
        }
    },
    methods:{
        closeAnima(time){
            return new Promise(resolve=>{
                clearTimeout(this.timer)
                this.timer = setTimeout(() => {
                    this.setData({ isAnimating: false })
                    setTimeout(()=>{
                        resolve()
                    },500)
                },time);
            })
        },
        onSubmit(){
            this.closeAnima(0).then(()=>{
                this.triggerEvent('confirm')
            })
        },
        onCancel(){
            this.closeAnima(0).then(()=>{
                this.triggerEvent('cancel')
            })
        }
    }
})