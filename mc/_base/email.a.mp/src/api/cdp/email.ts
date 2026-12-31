import request from '@/utils/request_cdp'
import { DataInfo } from '@/typedec/email'
import { LocationQueryValue } from 'vue-router'
const api = '/api/email'

/**
 * @Author: fdb
 * @Date: 2022-02-15 14:55:26
 * @Desc: 获取项目
 */
export function getMailList(): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/getMailList',
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-12 10:44:52
 * @Desc: 获取未绑定邮箱账户的项目
 */
export function getNoBindMailList(): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/getNoBindMailList',
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-06 11:40:22
 * @Desc: 获取账号列表
 */
interface MailAccountList {
  mallId?: number | string
  mailAccount?: number | string
  mailAccountStatus?: number | string
  pageIndex: number
  pageSize: number
}
export function getMallMailAccountList(data: MailAccountList): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/getMallMailAccountList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-06 11:40:40
 * @Desc:获取邮箱列表信息
 */
interface MailAccount {
  mailAccountId: number
}
export function getMailboxList(data: MailAccount): Promise<unknown> {
  return request({
    url: api + '/mailMailbox/getMailboxList',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-06 17:15:17
 * @Desc: 保存邮箱账户
 */
interface MailBox {
  id?: number
  mailAccountId: number
}
export function mallMailboxBind(data: MailBox): Promise<unknown> {
  return request({
    url: api + '/mailMailbox/mallMailboxBind',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-07 15:41:55
 * @Desc: 删除邮箱账户
 */
export function mallMailboxDelete(data: MailBox): Promise<unknown> {
  return request({
    url: api + '/mailMailbox/mallMailboxDelete',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-07 20:02:46
 * @Desc: 邮件平台账户绑定
 */
interface MallMailBox {
  id?: number | string
}
export function mallMailAccountDomainBind(data: MallMailBox): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/mallMailAccountDomainBind',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-10 11:14:31
 * @Desc: 获取账户详情
 */
interface MallMailDetailBox {
  id: LocationQueryValue | LocationQueryValue[]
}
export function getMailAccountDetail(data: MallMailDetailBox): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/getMailAccountDetail',
    data,
  })
}

/**
 * @Author: fdb
 * @Date: 2022-01-14 20:33:27
 * @Desc: 更改状态
 */
interface MallMailUpdateBox {
  id: LocationQueryValue | LocationQueryValue[]
  mailAccountStatus: number
  revision: number
}
export function updateMallMailAccountStatus(data: MallMailUpdateBox): Promise<unknown> {
  return request({
    url: api + '/mallMailAccount/updateMallMailAccountStatus',
    data,
  })
}