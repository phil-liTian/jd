import { LocationQueryValue } from 'vue-router'


export interface GetRefundPageRequest {
    mallID: number
    cardNo:string
    userID:string
    keyword:string
    orderNo:string
    refundNo:string
    auditState:number
    refundState:number
    refundTimeStart?:string
    refundTimeEnd?:string
    pageIndex:number
    pageSize:number
  }

  export interface ReRefundRequest{
  mallID: number
  refundNo:string
  }

  export interface GetRefundDetailRequest{
    mallID: number,
    orderID:LocationQueryValue | LocationQueryValue[],
    refundNo:LocationQueryValue | LocationQueryValue[]
  }


  export interface RefundAuditRequest{
    mallID: number,
    orderID:number,
    refundNo:string,
    auditPass:boolean,
    auditRejectReason:string
  }