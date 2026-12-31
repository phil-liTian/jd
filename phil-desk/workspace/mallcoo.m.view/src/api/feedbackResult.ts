import request from '@/utils/request'

interface BaseResType<T>{
    m:number,
    d:{
        bizCode:number,
        msg:string,
        data:T
    },
    e:string
}
interface GetDetailByNoType{
    actualFeedBackTime:string,
    attachment:string[],
    complaintType:string,
    createTime:string,
    description:string,
    feedBackAttachments:string[],
    feedBackTime:string,
    handleResultDesc:string,
    workOrderNo:string
}


// 获取客户经理数据
export function getDetailByNo(data:any): Promise<BaseResType<GetDetailByNoType>> {
  return request({
    url: 'api/assistantstd/workOrder/getByNo',
    data,
  })
}