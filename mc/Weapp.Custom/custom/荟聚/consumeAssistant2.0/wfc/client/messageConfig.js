/*
 * Copyright (c) 2020 WildFireChat. All rights reserved.
 */

import TextMessageContent from '../messages/textMessageContent'
import PTextMessageContent from '../messages/ptextMessageContent'
import ImageMessageContent from '../messages/imageMessageContent'

import MessageContentType from '../messages/messageContentType'

import PersistFlag from '../messages/persistFlag'
import TipNotificationMessageContent from '../messages/notification/tipNotification'
import UnknownMessageContent from '../messages/unknownMessageContent'
import UnsupportMessageContent from '../messages/unsupportMessageConten'
import ChangeGroupNameNotification from '../messages/notification/changeGroupNameNotification'
import KickoffGroupMemberNotification from '../messages/notification/kickoffGroupMemberNotification'
import KickoffGroupMemberVisiableNotification from '../messages/notification/kickoffGroupMemberVisiableNotification'
import AddGroupMemberNotification from '../messages/notification/addGroupMemberNotification'
import ChangeGroupPortraitNotification from '../messages/notification/changeGroupPortraitNotification'
import CreateGroupNotification from '../messages/notification/createGroupNotification'
import DismissGroupNotification from '../messages/notification/dismissGroupNotification'
import ModifyGroupAliasNotification from '../messages/notification/modifyGroupAliasNotification'
import ModifyGroupExtraNotification from '../messages/notification/modifyGroupExtraNotification'
import ModifyGroupMemberExtraNotification from '../messages/notification/modifyGroupMemberExtraNotification'
import QuitGroupNotification from '../messages/notification/quitGroupNotification'
import QuitGroupVisiableNotification from '../messages/notification/quitGroupVisiableNotification'
import TransferGroupOwnerNotification from '../messages/notification/transferGroupOwnerNotification'
import FileMessageContent from '../messages/fileMessageContent'
import VideoMessageContent from '../messages/videoMessageContent'
import StickerMessageContent from '../messages/stickerMessageContent'
import SoundMessageContent from '../messages/soundMessageContent'
import TypingMessageContent from '../messages/typingMessageContent'
import RecallMessageNotification from '../messages/notification/recallMessageNotification'
import DeleteMessageContent from '../messages/deleteMessageContent'

import CallStartMessageContent from '../av/messages/callStartMessageContent'
import CallAnswerMessageContent from '../av/messages/callAnswerMessageContent'
import CallAnswerTMessageContent from '../av/messages/callAnswerTMessageContent'
import CallByeMessageContent from '../av/messages/callByeMessageContent'
import CallSignalMessageContent from '../av/messages/callSignalMessageContent'
import CallModifyMessageContent from '../av/messages/callModifyMessageContent'
import AddParticipantsMessageContent from '../av/messages/addParticipantsMessageContent'
import MuteVideoMessageContent from '../av/messages/muteVideoMessageContent'
import GroupJoinTypeNotificationContent from '../messages/notification/groupJoinTypeNotificationContent'
import GroupMuteNotificationContent from '../messages/notification/groupMuteNotificationContent'
import GroupSetManagerNotificationContent from '../messages/notification/groupSetManagerNotificationContent'
import GroupPrivateChatNotificationContent from '../messages/notification/groupPrivateChatNotificationContent'
import LocationMessageContent from '../messages/locationMessageContent'
import MuteGroupMemberNotification from '../messages/notification/muteGroupMemberNotification'
import AllowGroupMemberNotification from '../messages/notification/allowGroupMemberNotification'
import CardMessageContent from '../messages/cardMessageContent'
import CompositeMessageContent from '../messages/compositeMessageContent'
import ConferenceInviteMessageContent from '../av/messages/conferenceInviteMessageContent'
import ConferenceChangeModeContent from '../av/messages/conferenceChangeModeContent'
import ConferenceKickoffMemberMessageContent from '../av/messages/conferenceKickoffMemberMessageContent'
import MarkUnreadMessageContent from '../messages/markUnreadMessageContent'
import LinkMessageContent from '../messages/linkMessageContent'
import mcMessageContent from '../messages/mcMessageContent'
import FriendAddedNotification from '../messages/notification/friendAddedNotification'
import FriendGreetingNotification from '../messages/notification/friendGreetingNotification'
// import StartSecretChatNotification from "../messages/notification/startSecretChatNotification";
import MultiCallOngoingMessageContent from '../av/messages/multiCallOngoingMessageContent'
import JoinCallRequestMessageContent from '../av/messages/joinCallRequestMessageContent'
import RichNotificationMessageContent from '../messages/notification/richNotificationMessageContent'
import ArticlesMessageContent from '../messages/articlesMessageContent'
import ConferenceCommandMessageContent from '../av/messages/conferenceCommandMessageContent'
import ChannelMenuEventMessageContent from '../messages/channelMenuEventMessageContent'
import EnterChannelChatMessageContent from '../messages/enterChannelChatMessageContent'
import LeaveChannelChatMessageContent from '../messages/leaveChannelChatMessageContent'
import mcImageMessageContent from '../messages/mcImageMessageContent'

export default class MessageConfig {
  static getMessageContentClazz(type) {
    console.log(type)
    for (const content of MessageConfig.MessageContents) {
      if (content.type === type) {
        if (content.contentClazz) {
          return content.contentClazz
        } else {
          return UnsupportMessageContent
        }
      }
    }
    console.error(`message type ${type} is unknown`)
    return UnknownMessageContent
  }

  static getMessageContentFlag(type) {
    let flag = PersistFlag.No_Persist
    for (const content of MessageConfig.MessageContents) {
      if (content.type === type) {
        flag = content.flag
      }
    }
    return flag
  }

  static getMessageContentPersitFlag(type) {
    for (const content of MessageConfig.MessageContents) {
      if (content.type === type) {
        return content.flag
      }
    }
    return -1
  }

  static getMessageContentType(messageContent) {
    for (const content of MessageConfig.MessageContents) {
      if (content.contentClazz && messageContent instanceof content.contentClazz) {
        return content.type
      }
    }

    return MessageContentType.Unknown
  }

  static registerMessageContent(name, flag, type, clazz) {
    // TODO validate args

    MessageConfig.MessageContents.push({
      name: name,
      flag: flag,
      type: type,
      contentClazz: clazz,
    })
  }

  static MessageContents = [
    {
      name: 'unknown',
      flag: PersistFlag.Persist,
      type: MessageContentType.Unknown,
      contentClazz: UnknownMessageContent,
    },
    {
      name: 'text',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Text,
      contentClazz: TextMessageContent,
    },
    {
      name: 'mc0',
      flag: PersistFlag.Persist_And_Count,
      type: 1000,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc1',
      flag: PersistFlag.Persist_And_Count,
      type: 1001,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc2',
      flag: PersistFlag.Persist_And_Count,
      type: 1002,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc3',
      flag: PersistFlag.Persist_And_Count,
      type: 1003,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc4',
      flag: PersistFlag.Persist_And_Count,
      type: 1004,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc5',
      flag: PersistFlag.Persist_And_Count,
      type: 1005,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc6',
      flag: PersistFlag.Persist_And_Count,
      type: 1006,
      contentClazz: mcMessageContent,
    },
    {
      name: 'mc7',
      flag: PersistFlag.Persist_And_Count,
      type: 1007,
      contentClazz: mcMessageContent,
    },
    // 公共设施
    {
      name: 'mc18',
      flag: PersistFlag.Persist_And_Count,
      type: 1008,
      contentClazz: mcMessageContent,
    },
    // 常见问题
    {
      name: 'mc19',
      flag: PersistFlag.Persist_And_Count,
      type: 1009,
      contentClazz: mcMessageContent,
    },
    // 欢迎语
    {
      name: 'mc20',
      flag: PersistFlag.Persist_And_Count,
      type: 1010,
      contentClazz: mcMessageContent,
    },
    // 对话推荐
    {
      name: 'mc21',
      flag: PersistFlag.Persist_And_Count,
      type: 1011,
      contentClazz: mcMessageContent,
    },
    // 对话推荐
    {
      name: 'mc21',
      flag: PersistFlag.Persist_And_Count,
      type: 1012,
      contentClazz: mcMessageContent,
    },
    // 新增定制组件 mcType
    // 商户详情（定制）
    {
      name: 'mc4001',
      flag: PersistFlag.Persist_And_Count,
      type: 4001,
      contentClazz: mcMessageContent,
    },
    // 物品租借
    {
      name: 'mc1018',
      flag: PersistFlag.Persist_And_Count,
      type: 1018,
      contentClazz: mcMessageContent,
    },
    // 新店入驻
    {
      name: 'mc1020',
      flag: PersistFlag.Persist_And_Count,
      type: 1020,
      contentClazz: mcMessageContent,
    },
    // 绑车牌列表
    {
      name: 'mc1021',
      flag: PersistFlag.Persist_And_Count,
      type: 1021,
      contentClazz: mcMessageContent,
    },
    // 解绑车牌列表
    {
      name: 'mc1022',
      flag: PersistFlag.Persist_And_Count,
      type: 1022,
      contentClazz: mcMessageContent,
    },
    // 寻车车牌列表
    {
      name: 'mc1023',
      flag: PersistFlag.Persist_And_Count,
      type: 1023,
      contentClazz: mcMessageContent,
    },
    // 寻车详情
    {
      name: 'mc1024',
      flag: PersistFlag.Persist_And_Count,
      type: 1024,
      contentClazz: mcMessageContent,
    },
    // 活动报名记录
    {
      name: 'mc1025',
      flag: PersistFlag.Persist_And_Count,
      type: 1025,
      contentClazz: mcMessageContent,
    },
    // 口令领券
    {
      name: 'mc1030',
      flag: PersistFlag.Persist_And_Count,
      type: 1030,
      contentClazz: mcMessageContent,
    },
    // 荟聚宝贝
    {
      name: 'mc4002',
      flag: PersistFlag.Persist_And_Count,
      type: 4002,
      contentClazz: mcMessageContent,
    },
    // 荟聚快讯
    {
      name: 'mc4003',
      flag: PersistFlag.Persist_And_Count,
      type: 4003,
      contentClazz: mcMessageContent,
    },
    // 物品领用列表
    {
      name: 'mc4005',
      flag: PersistFlag.Persist_And_Count,
      type: 4005,
      contentClazz: mcMessageContent,
    },
    // 退换货
    {
      name: 'mc4006',
      flag: PersistFlag.Persist_And_Count,
      type: 4006,
      contentClazz: mcMessageContent,
    },
    // 积分商城礼品
    {
      name: 'mc4007',
      flag: PersistFlag.Persist_And_Count,
      type: 4007,
      contentClazz: mcMessageContent,
    },
    // 积分方式
    {
      name: 'mc4011',
      flag: PersistFlag.Persist_And_Count,
      type: 4011,
      contentClazz: mcMessageContent,
    },
    // 会员权益
    {
      name: 'mc4010',
      flag: PersistFlag.Persist_And_Count,
      type: 4010,
      contentClazz: mcMessageContent,
    },
    // 游逛指南
    {
      name: 'mc4012',
      flag: PersistFlag.Persist_And_Count,
      type: 4012,
      contentClazz: mcMessageContent,
    },
    // 客服转接
    {
      name: 'mc23',
      flag: PersistFlag.Persist_And_Count,
      type: 1013,
      contentClazz: TipNotificationMessageContent,
    },
    // 正在转接人工客服
    {
      name: 'mc8',
      flag: PersistFlag.Persist_And_Count,
      type: 1101,
      contentClazz: TipNotificationMessageContent,
    },
    // 排队成功，正在转接人工客服
    {
      name: 'mc9',
      flag: PersistFlag.Persist,
      type: 1102,
      contentClazz: TipNotificationMessageContent,
    },
    // 取消排队成功
    {
      name: 'mc10',
      flag: PersistFlag.Persist,
      type: 1103,
      contentClazz: TipNotificationMessageContent,
    },
    // 您已结束人工服务
    {
      name: 'mc11',
      flag: PersistFlag.Persist,
      type: 1104,
      contentClazz: TipNotificationMessageContent,
    },
    // 您好，官方客服{0}即将停止接待服务，将为您重新分配客服，请稍候
    {
      name: 'mc12',
      flag: PersistFlag.Persist,
      type: 1105,
      contentClazz: TipNotificationMessageContent,
    },
    // 你已超过2分钟未回复客户
    {
      name: 'mc13',
      flag: PersistFlag.Persist,
      type: 1201,
      contentClazz: TipNotificationMessageContent,
    },
    {
      name: 'mc13',
      flag: PersistFlag.Persist,
      type: 1230,
      contentClazz: TipNotificationMessageContent,
    },
    // 客户超过{0}分钟未回复，自动结束聊天
    {
      name: 'mc14',
      flag: PersistFlag.Persist,
      type: 1202,
      contentClazz: TipNotificationMessageContent,
    },
    // 聊天已结束
    {
      name: 'mc15',
      flag: PersistFlag.Persist,
      type: 1203,
      contentClazz: TipNotificationMessageContent,
    },
    // AI报错推送
    {
      name: 'mc16',
      flag: PersistFlag.Persist,
      type: 1204,
      contentClazz: TipNotificationMessageContent,
    },
    // 猫酷图片推送
    {
      name: 'mc17',
      flag: PersistFlag.Persist,
      type: 1300,
      contentClazz: mcImageMessageContent,
    },
    {
      name: 'ptext',
      flag: PersistFlag.Persist,
      type: MessageContentType.P_Text,
      contentClazz: PTextMessageContent,
    },
    {
      name: 'voice',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Voice,
      contentClazz: SoundMessageContent,
    },
    {
      name: 'image',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Image,
      contentClazz: ImageMessageContent,
    },
    {
      name: 'location',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Location,
      contentClazz: LocationMessageContent,
    },
    {
      name: 'file',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.File,
      contentClazz: FileMessageContent,
    },
    {
      name: 'video',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Video,
      contentClazz: VideoMessageContent,
    },
    {
      name: 'sticker',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Sticker,
      contentClazz: StickerMessageContent,
    },
    {
      name: 'link',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Link,
      contentClazz: LinkMessageContent,
    },
    {
      name: 'userCard',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.UserCard,
      contentClazz: CardMessageContent,
    },
    {
      name: 'compositeMessage',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Composite_Message,
      contentClazz: CompositeMessageContent,
    },
    {
      name: 'tip',
      flag: PersistFlag.Persist,
      type: MessageContentType.Tip_Notification,
      contentClazz: TipNotificationMessageContent,
    },
    {
      name: 'typing',
      flag: PersistFlag.Transparent,
      type: MessageContentType.Typing,
      contentClazz: TypingMessageContent,
    },
    {
      name: 'friendGreeting',
      flag: PersistFlag.Persist,
      type: MessageContentType.Friend_Added,
      contentClazz: FriendGreetingNotification,
    },
    {
      name: 'friendAdded',
      flag: PersistFlag.Persist,
      type: MessageContentType.Friend_Greeting,
      contentClazz: FriendAddedNotification,
    },
    {
      name: 'addGroupMemberNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.AddGroupMember_Notification,
      contentClazz: AddGroupMemberNotification,
    },
    {
      name: 'changeGroupNameNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.ChangeGroupName_Notification,
      contentClazz: ChangeGroupNameNotification,
    },
    {
      name: 'changeGroupPortraitNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.ChangeGroupPortrait_Notification,
      contentClazz: ChangeGroupPortraitNotification,
    },
    {
      name: 'createGroupNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.CreateGroup_Notification,
      contentClazz: CreateGroupNotification,
    },
    {
      name: 'dismissGroupNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.DismissGroup_Notification,
      contentClazz: DismissGroupNotification,
    },
    {
      name: 'kickoffGroupMemberNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.KickOffGroupMember_Notification,
      contentClazz: KickoffGroupMemberNotification,
    },
    {
      name: 'kickoffGroupMemberVisiableNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.KickOffGroupMember_Visible_Notification,
      contentClazz: KickoffGroupMemberVisiableNotification,
    },
    {
      name: 'modifyGroupAliasNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.ModifyGroupAlias_Notification,
      contentClazz: ModifyGroupAliasNotification,
    },
    {
      name: 'modifyGroupExtraNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.ModifyGroupExtra_Notification,
      contentClazz: ModifyGroupExtraNotification,
    },
    {
      name: 'modifyGroupMemberExtraNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.ModifyGroupMemberExtra_Notification,
      contentClazz: ModifyGroupMemberExtraNotification,
    },
    {
      name: 'quitGroupNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.QuitGroup_Notification,
      contentClazz: QuitGroupNotification,
    },
    {
      name: 'quitGroupVisiableNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.QuitGroup_Visible_Notification,
      contentClazz: QuitGroupVisiableNotification,
    },
    {
      name: 'transferGroupOwnerNotification',
      flag: PersistFlag.Persist,
      type: MessageContentType.TransferGroupOwner_Notification,
      contentClazz: TransferGroupOwnerNotification,
    },
    {
      name: 'groupJoinTypeNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.ChangeJoinType_Notification,
      contentClazz: GroupJoinTypeNotificationContent,
    },
    {
      name: 'groupMuteNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.MuteGroup_Notification,
      contentClazz: GroupMuteNotificationContent,
    },
    {
      name: 'groupPrivateChatNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.ChangePrivateChat_Notification,
      contentClazz: GroupPrivateChatNotificationContent,
    },
    {
      name: 'groupSetManagerNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.SetGroupManager_Notification,
      contentClazz: GroupSetManagerNotificationContent,
    },
    {
      name: 'muteGroupMemberNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.MuteGroupMember_Notification,
      contentClazz: MuteGroupMemberNotification,
    },
    {
      name: 'allowGroupMemberNotificationContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.AllowGroupMember_Notification,
      contentClazz: AllowGroupMemberNotification,
    },
    {
      name: 'recall',
      flag: PersistFlag.Persist,
      type: MessageContentType.RecallMessage_Notification,
      contentClazz: RecallMessageNotification,
    },
    {
      name: 'delete',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.DeleteMessage_Notification,
      contentClazz: DeleteMessageContent,
    },
    {
      name: 'callStartMessageContent',
      flag: PersistFlag.Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_START,
      contentClazz: CallStartMessageContent,
    },
    {
      name: 'callAnswerMessageContent',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_ACCEPT,
      contentClazz: CallAnswerMessageContent,
    },
    {
      name: 'callAnswerTMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.VOIP_CONTENT_TYPE_ACCEPT_T,
      contentClazz: CallAnswerTMessageContent,
    },
    {
      name: 'callByeMessageContent',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_END,
      contentClazz: CallByeMessageContent,
    },
    {
      name: 'callSignalMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.VOIP_CONTENT_TYPE_SIGNAL,
      contentClazz: CallSignalMessageContent,
    },
    {
      name: 'callModifyMessageContent',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_MODIFY,
      contentClazz: CallModifyMessageContent,
    },
    {
      name: 'callAddParticipant',
      flag: PersistFlag.Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_ADD_PARTICIPANT,
      contentClazz: AddParticipantsMessageContent,
    },
    {
      name: 'callMuteVideo',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.VOIP_CONTENT_TYPE_MUTE_VIDEO,
      contentClazz: MuteVideoMessageContent,
    },
    {
      name: 'conferenceInvite',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.CONFERENCE_CONTENT_TYPE_INVITE,
      contentClazz: ConferenceInviteMessageContent,
    },
    {
      name: 'conferenceChangeMode',
      flag: PersistFlag.Transparent,
      type: MessageContentType.CONFERENCE_CONTENT_TYPE_CHANGE_MODE,
      contentClazz: ConferenceChangeModeContent,
    },
    {
      name: 'conferenceKickoffMember',
      flag: PersistFlag.Transparent,
      type: MessageContentType.CONFERENCE_CONTENT_TYPE_KICKOFF_MEMBER,
      contentClazz: ConferenceKickoffMemberMessageContent,
    },
    {
      name: 'multiCallOngoing',
      flag: PersistFlag.Transparent,
      type: MessageContentType.VOIP_Multi_Call_Ongoing,
      contentClazz: MultiCallOngoingMessageContent,
    },
    {
      name: 'joinCallRequest',
      flag: PersistFlag.Transparent,
      type: MessageContentType.VOIP_Join_Call_Request,
      contentClazz: JoinCallRequestMessageContent,
    },
    {
      name: 'markUnreadMessage',
      flag: PersistFlag.No_Persist,
      type: MessageContentType.Mark_Unread_Sync,
      contentClazz: MarkUnreadMessageContent,
    },
    // {
    //     name: 'startSecretChat',
    //     flag: PersistFlag.Persist_And_Count,
    //     type: MessageContentType.StartSecretChat_Notification,
    //     contentClazz: StartSecretChatNotification,
    // },
    {
      name: 'richNotification',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Rich_Notification,
      contentClazz: RichNotificationMessageContent,
    },
    {
      name: 'articlesMessageContent',
      flag: PersistFlag.Persist_And_Count,
      type: MessageContentType.Articles,
      contentClazz: ArticlesMessageContent,
    },
    {
      name: 'channelMenuEventMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.Channel_Menu_Event,
      contentClazz: ChannelMenuEventMessageContent,
    },
    {
      name: 'enterChannelChatMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.Enter_Channel_Chat,
      contentClazz: EnterChannelChatMessageContent,
    },
    {
      name: 'leaveChannelChatMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.Leave_Channel_Chat,
      contentClazz: LeaveChannelChatMessageContent,
    },
    {
      name: 'conferenceCommandMessageContent',
      flag: PersistFlag.Transparent,
      type: MessageContentType.CONFERENCE_CONTENT_TYPE_COMMAND,
      contentClazz: ConferenceCommandMessageContent,
    },
  ]
}
