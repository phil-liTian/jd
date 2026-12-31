/*
 * @Descripttion: 
 * @Author: yangbinbin
 * @Date: 2024-02-27 14:11:53
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-16 14:15:17
 */
/*
 * Copyright (c) 2020 WildFireChat. All rights reserved.
 */

import MessageContent from './messageContent'
import wfc from '../client/wfc'
import QuoteInfo from "../model/quoteInfo";

export default class mcImageMessageContent extends MessageContent {
  content;
  quoteInfo;

  constructor(content, mentionedType = 0, mentionedTargets = []) {
    super(1300, mentionedType, mentionedTargets);
    this.content = content;
    this.mentionedType = mentionedType
  }

  digest () {
    return '[图片]';
  }

  encode () {
    let payload = super.encode();
    payload.searchableContent = this.content;
    if (this.quoteInfo) {
      let obj = {
        "quote": this.quoteInfo.encode()
      }
      // JSON.parse 和 JSON.stringify 不能处理java long
      let orgStr = JSON.stringify(obj);
      let str = orgStr.replace(/"u":"([0-9]+)"/, "\"u\":$1");

      payload.binaryContent = wfc.utf8_to_b64(str);
    }
    return payload;
  }

  decode (payload) {
    super.decode(payload);
    this.content = payload.searchableContent;
    if (payload.binaryContent && payload.binaryContent.length > 0) {
      // JSON.parse 和 JSON.stringify 不能处理java long
      let quoteInfoStr = wfc.b64_to_utf8(payload.binaryContent)
      // FIXME node 环境，decodeURIComponent 方法，有时候会在最后添加上@字符，目前尚未找到原因，先规避
      quoteInfoStr = quoteInfoStr.substring(0, quoteInfoStr.lastIndexOf('}') + 1)
      quoteInfoStr = quoteInfoStr.replace(/"u":([0-9]+),/, '"u":"$1",')
      let obj = JSON.parse(quoteInfoStr).quote

      this.quoteInfo = new QuoteInfo();
      this.quoteInfo.decode(obj);
    }
  }

  setQuoteInfo (quoteInfo) {
    this.quoteInfo = quoteInfo;
  }

}
